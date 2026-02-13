using System;
using System.Collections.Generic;
using Arch.Tools;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Interactive.UI
{
    public class UIManager
    {
        private readonly UIViewRegistry registry;
        private readonly IUIAssetService assetService;
        private readonly IUIPoolService poolService;
        private readonly IUITransitionService transitionService;

        private readonly Dictionary<UILayer, Transform> layerRoots = new Dictionary<UILayer, Transform>();
        private readonly Dictionary<UILayer, List<UIViewBase>> openedByLayer = new Dictionary<UILayer, List<UIViewBase>>();
        private readonly List<UIViewBase> openStack = new List<UIViewBase>();

        public UIManager(UIViewRegistry registry, IUIAssetService assetService, IUIPoolService poolService, IUITransitionService transitionService)
        {
            this.registry = registry;
            this.assetService = assetService;
            this.poolService = poolService;
            this.transitionService = transitionService;

            CreateLayerRoots();
        }

        public async UniTask<TView> Open<TView>(object arg = null, UILayer layer = UILayer.Default, bool closeOthers = false, bool usePool = true) where TView : UIViewBase
        {
            var viewType = typeof(TView);
            if (!registry.TryGetDescriptor(viewType, out var descriptor))
            {
                ArchLog.LogError($"未找到 {viewType.Name} 的 UIViewAttribute 注册信息");
                return null;
            }

            var targetLayer = layer == UILayer.Default ? descriptor.DefaultLayer : layer;
            var finalCloseOthers = closeOthers || descriptor.CloseOthersOnOpen;
            var finalUsePool = usePool && descriptor.UsePoolByDefault;

            var view = await AcquireViewInstance<TView>(descriptor, targetLayer, finalUsePool);
            if (view == null)
            {
                return null;
            }

            if (finalCloseOthers)
            {
                await CloseLayerInternal(targetLayer, viewType);
            }

            AttachToLayer(view, targetLayer);

            await view.HandleShow(arg);
            await transitionService.PlayShowAsync(view);

            TrackOpen(view);
            return (TView)view;
        }

        public async UniTask Close<TView>(UICloseMode mode = UICloseMode.TopMost) where TView : UIViewBase
        {
            var viewType = typeof(TView);
            if (mode == UICloseMode.TopMost)
            {
                for (var i = openStack.Count - 1; i >= 0; i--)
                {
                    if (openStack[i].GetType() == viewType)
                    {
                        await CloseInstance(openStack[i]);
                        break;
                    }
                }
            }
            else
            {
                var snapshot = openStack.ToArray();
                foreach (var view in snapshot)
                {
                    if (view.GetType() == viewType)
                    {
                        await CloseInstance(view);
                    }
                }
            }
        }

        public async UniTask Back(int steps = 1)
        {
            for (var i = 0; i < steps; i++)
            {
                if (openStack.Count == 0)
                {
                    return;
                }

                var top = openStack[openStack.Count - 1];
                await CloseInstance(top);
            }
        }

        public bool IsOpen<TView>() where TView : UIViewBase
        {
            var viewType = typeof(TView);
            foreach (var view in openStack)
            {
                if (view.GetType() == viewType && view.IsVisible)
                {
                    return true;
                }
            }

            return false;
        }

        private async UniTask<UIViewBase> AcquireViewInstance<TView>(ViewDescriptor descriptor, UILayer targetLayer, bool usePool) where TView : UIViewBase
        {
            var viewType = typeof(TView);

            if (usePool && poolService.TryGet(viewType, out var pooled))
            {
                pooled.Layer = targetLayer;
                pooled.AddressKey = descriptor.AddressKey;
                pooled.Owner = this;
                pooled.AllowPool = usePool;
                return pooled;
            }

            var prefab = await assetService.LoadPrefabAsync(descriptor.AddressKey);
            if (prefab == null)
            {
                ArchLog.LogError($"UI 资源加载失败: {descriptor.AddressKey}");
                return null;
            }

            var instance = UnityEngine.Object.Instantiate(prefab);
            instance.name = prefab.name;

            var view = instance.GetComponent<TView>();
            if (view == null)
            {
                view = instance.AddComponent<TView>();
                ArchLog.LogWarning($"{prefab.name} 未挂载 {viewType.Name}，已自动添加");
            }

            view.Layer = targetLayer;
            view.AddressKey = descriptor.AddressKey;
            view.Owner = this;
            view.AllowPool = usePool;
            view.EnsureCreated();

            return view;
        }

        private async UniTask CloseInstance(UIViewBase view)
        {
            if (view == null)
            {
                return;
            }

            await transitionService.PlayHideAsync(view);
            await view.HandleHide();

            RemoveTrack(view);

            if (view.AllowPool)
            {
                poolService.Return(view);
            }
            else
            {
                UnityEngine.Object.Destroy(view.gameObject);
            }
        }

        private async UniTask CloseLayerInternal(UILayer layer, Type excludeType = null)
        {
            if (!openedByLayer.TryGetValue(layer, out var list) || list.Count == 0)
            {
                return;
            }

            var snapshot = list.ToArray();
            foreach (var view in snapshot)
            {
                if (excludeType != null && view.GetType() == excludeType)
                {
                    continue;
                }

                await CloseInstance(view);
            }
        }

        private void AttachToLayer(UIViewBase view, UILayer targetLayer)
        {
            var parent = layerRoots[targetLayer];
            view.transform.SetParent(parent, false);
        }

        private void TrackOpen(UIViewBase view)
        {
            if (!openedByLayer.TryGetValue(view.Layer, out var list))
            {
                list = new List<UIViewBase>();
                openedByLayer[view.Layer] = list;
            }

            list.Add(view);
            openStack.Add(view);
        }

        private void RemoveTrack(UIViewBase view)
        {
            if (openedByLayer.TryGetValue(view.Layer, out var list))
            {
                list.Remove(view);
            }

            openStack.Remove(view);
        }

        private void CreateLayerRoots()
        {
            var root = new GameObject("UIRoot");
            UnityEngine.Object.DontDestroyOnLoad(root);

            void AddLayer(UILayer layer, int sortingOrder)
            {
                var go = new GameObject(layer.ToString());
                go.transform.SetParent(root.transform, false);

                var canvas = go.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = sortingOrder;

                var scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;

                go.AddComponent<GraphicRaycaster>();

                layerRoots[layer] = go.transform;
            }

            AddLayer(UILayer.FullScreen, (int)UILayer.FullScreen);
            AddLayer(UILayer.HUD, (int)UILayer.HUD);
            AddLayer(UILayer.Popup, (int)UILayer.Popup);
            AddLayer(UILayer.Toast, (int)UILayer.Toast);
            AddLayer(UILayer.Overlay, (int)UILayer.Overlay);
        }
    }
}
