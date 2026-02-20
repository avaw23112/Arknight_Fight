using Core.Interactive.UI;
using Core.Interactive.UI.Tools.UITools;

namespace UI
{
    [UIView(nameof(StartPanel),UILayer.FullScreen,false,false)]
    public class StartPanel : UIViewBase
    {
        protected override void OnCreate()
        {
            UITool.AddButtonClick(gameObject, "StartButton",this.OnStartButtonClick);
            UITool.AddButtonClick(gameObject, "SettingButton",this.OnSettingButtonClick);
            UITool.AddButtonClick(gameObject, "HelpButton",this.OnHelpButtonClick);
            UITool.AddButtonClick(gameObject, "ExitButton",this.OnExitButtonClick);
        }
        protected override void OnShow(object arg)
        {
        }

        protected override void OnHide()
        {
        }

        protected override void OnRecycle()
        {
        }

        protected override void OnDestroyView()
        {
        }
    }
}