using System.Windows;
using System.Windows.Input;

namespace MeloongCore.Wpf;
public static class Main {

    private static bool initialized;
    public static void Init() {
        if (initialized) return;
        initialized = true;
        // 初始化
        ModernTooltipService.Init();
        // 防止鼠标指向仅露出一部分的控件时，WPF 自动滚动以显示整个控件
        EventManager.RegisterClassHandler(typeof(FrameworkElement), FrameworkElement.RequestBringIntoViewEvent,
            new RequestBringIntoViewEventHandler(static (sender, e) => {
                if (sender == e.TargetObject && e.TargetRect.IsEmpty && ((FrameworkElement)sender).IsMouseOver &&
                    InputManager.Current.MostRecentInputDevice is MouseDevice) {
                    e.Handled = true;
                }
            }));
    }

}
