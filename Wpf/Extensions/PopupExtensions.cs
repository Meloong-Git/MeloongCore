using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace MeloongCore.Wpf.Extensions;

public static class PopupExtensions {
    [ThreadStatic] private static FrameworkElement? activePopup;
    [ThreadStatic] private static UIElement? trigger;

    /// <summary>
    /// 打开浮窗。
    /// 再次点击同一个触发控件 <paramref name="trigger"/> 时，只会关闭浮窗，不会重新打开。
    /// </summary>
    public static void Open(this Popup popup, UIElement trigger) {
        WatchTrigger(popup, trigger);
        if (!popup.IsOpen) popup.IsOpen = true;
    }

    /// <summary>
    /// 打开菜单。
    /// 再次点击同一个触发控件 <paramref name="trigger"/> 时，只会关闭菜单，不会重新打开。
    /// 菜单默认相对触发控件定位，也可通过 <paramref name="placementTarget"/> 指定定位控件。
    /// </summary>
    public static void Open(this ContextMenu menu, UIElement trigger, UIElement? placementTarget = null) {
        menu.PlacementTarget = placementTarget ?? trigger;
        WatchTrigger(menu, trigger);
        menu.IsOpen = true;
    }

    private static void WatchTrigger(FrameworkElement popup, UIElement element) {
        trigger = element;
        if (activePopup == popup) return;
        if (activePopup == null) InputManager.Current.PreProcessInput += BeforeInput;
        activePopup = popup;
        if (popup is Popup panel) panel.Closed += OnClosed;
        else ((ContextMenu)popup).Closed += OnClosed;
    }

    private static void BeforeInput(object sender, PreProcessInputEventArgs e) {
        // WPF 在预览阶段关闭浮窗并释放鼠标捕获，到冒泡阶段才能判断鼠标是否落在原按钮上
        if (e.StagingItem.Input is MouseButtonEventArgs { ChangedButton: MouseButton.Left } input && input.RoutedEvent == Mouse.MouseDownEvent && trigger!.IsMouseOver) input.Handled = true;
    }

    private static void OnClosed(object sender, EventArgs e) {
        if (sender is Popup { IsOpen: true } or ContextMenu { IsOpen: true }) return;
        if (sender is Popup popup) popup.Closed -= OnClosed;
        else ((ContextMenu)sender).Closed -= OnClosed;
        // 切换入口时，旧浮窗的关闭通知可能晚于新浮窗的打开
        if (sender != activePopup) return;
        InputManager.Current.PreProcessInput -= BeforeInput;
        activePopup = null;
        trigger = null;
    }
}
