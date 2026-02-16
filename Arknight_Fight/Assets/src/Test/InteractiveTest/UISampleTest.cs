using System;
using Arch.Tools;
using Core.Interactive.UI;
using Cysharp.Threading.Tasks;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;

namespace InteractiveTest
{
    /// <summary>
    /// 场景里挂一个空物体添加本脚本，进入 Play 会自动演示 UI.Open/Close/Back。
    /// 需要在 Resources 下准备一个与 addressKey 同名的 Prefab：UI/Prefabs/SamplePopup。
    /// </summary>
    public class UISampleEntry : MonoBehaviour
    {
        private async void Start()
        {
            UIManager UI = LayerHub.ResolveInstance<InteractiveLayer>().GetService<UIManager>();
            // 打开 Popup，传入参数
            var view = await UI.Open<SamplePopup>(new SamplePopup.Args
            {
                Message = "Hello UI Service"
            }, UILayer.Popup);

            // 1 秒后再打开一次，演示 closeOthersOnOpen=false 的并存
            await UniTask.Delay(TimeSpan.FromSeconds(1));
            await UI.Open<SamplePopup>(new SamplePopup.Args
            {
                Message = "Second Instance"
            }, UILayer.Popup);

            // 2 秒后 Back 关闭顶部
            await UniTask.Delay(TimeSpan.FromSeconds(2));
            await UI.Back();

            // 3 秒后关闭全部该类型
            await UniTask.Delay(TimeSpan.FromSeconds(3));
            await UI.Close<SamplePopup>(UICloseMode.All);
        }
    }

    /// <summary>
    /// 示例界面，使用 UIView 特性注册。
    /// </summary>
    [UIView("UI/Prefabs/SamplePopup", UILayer.Popup, closeOthersOnOpen: false, usePoolByDefault: true)]
    public class SamplePopup : UIViewBase
    {
        public struct Args
        {
            public string Message;
        }

        protected override void OnCreate()
        {
            ArchLog.LogInfo("SamplePopup OnCreate");
        }

        protected override void OnShow(object arg)
        {
            var a = arg is Args typed ? typed : default;
            ArchLog.LogInfo($"SamplePopup OnShow: {a.Message}");
        }

        protected override void OnHide()
        {
            ArchLog.LogInfo("SamplePopup OnHide");
        }

        protected override void OnRecycle()
        {
            ArchLog.LogInfo("SamplePopup OnRecycle");
        }

        protected override void OnDestroyView()
        {
            
        }
    }
}
