namespace Core.Interactive.UI
{
    /// <summary>
    /// UI 层级定义，排序由枚举顺序控制。
    /// </summary>
    public enum UILayer
    {
        FullScreen = 0,
        HUD = 100,
        Popup = 200,
        Toast = 300,
        Overlay = 400,
        Default = HUD
    }
}
