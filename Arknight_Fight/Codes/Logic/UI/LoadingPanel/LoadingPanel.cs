using Core.Interactive.UI;
using Core.Interactive.UI.Tools.UITools;
using Core.Net.NetEvent.ClientEvent;
using LayerBase.Core.Event;
using LayerBase.LayerHub;
using Layers;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    [UIView(nameof(LoadingPanel), UILayer.FullScreen, true)]
    public class LoadingPanel : UIViewBase
    {
        [SerializeField] private int triangleCount = 28;

        private TriangleOrbitAnimator triangleAnimator;

        protected override void OnCreate()
        {
            var animationRoot = transform.Find("AnimationNode") as RectTransform;
            if (animationRoot != null)
            {
                triangleAnimator = animationRoot.GetComponent<TriangleOrbitAnimator>();
                if (triangleAnimator == null)
                {
                    triangleAnimator = animationRoot.gameObject.AddComponent<TriangleOrbitAnimator>();
                }

                triangleAnimator.Initialize(animationRoot, triangleCount);
            }

            var tips = UITool.FindComponentInChild<Text>(gameObject, "Tips");
            tips.text = "Loading...";
            
            var slider = UITool.FindComponentInChild<Slider>(gameObject, "Slider");
            slider.value = 0;
            
            var progress = UITool.FindComponentInChild<Text>(gameObject, "Progress");
            progress.text = "0 %";
            
            Layer.InteractiveLayer.Subscribe<LocalManagerSceneChangingEvent>(OnProgress);
        }

        private EventHandledState OnProgress(in LocalManagerSceneChangingEvent value)
        {
            var slider = UITool.FindComponentInChild<Slider>(gameObject, "Slider");
            var progress = UITool.FindComponentInChild<Text>(gameObject, "Progress");
            if (value.isLoading)
            {
                slider.value = value.progress;
                progress.text = $"{value.progress * 100:0} %";
            }
            else
            {
                slider.value = 1;
            }
            return EventHandledState.Handled;
        }

        protected override void OnShow(object arg)
        {
            triangleAnimator?.Play();
        }

        protected override void OnHide()
        {
            triangleAnimator?.Stop();
        }

        protected override void OnRecycle()
        {
            triangleAnimator?.Stop();
        }

        protected override void OnDestroyView()
        {
            triangleAnimator?.Release();
        }
        
        
    }
}
