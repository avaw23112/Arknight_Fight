using Arch.Tools;

namespace UI
{
    public static class StartPanelLogic
    {
        public static void OnStartButtonClick(this StartPanel self)
        {
            ArchLog.LogDebug("Start");
        } 
        public static void OnSettingButtonClick(this StartPanel self)
        {
            ArchLog.LogDebug("Setting");
        } 
        public static void OnHelpButtonClick(this StartPanel self)
        {
            ArchLog.LogDebug("Help");
        }  
        public static void OnExitButtonClick(this StartPanel self)
        {
            ArchLog.LogDebug("Exit");
        }
    }
}