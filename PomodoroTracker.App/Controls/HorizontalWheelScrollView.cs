// Autor: xmurgad00

namespace PomodoroTracker.App.Controls;

public class HorizontalWheelScrollView : ScrollView
{
#if WINDOWS
    private readonly Microsoft.UI.Xaml.Input.PointerEventHandler _wheelHandler = OnPointerWheelChanged;
#endif

    public HorizontalWheelScrollView()
    {
        Orientation = ScrollOrientation.Horizontal;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Never;
    }

    protected override void OnHandlerChanging(HandlerChangingEventArgs args)
    {
        base.OnHandlerChanging(args);

#if WINDOWS
        if (args.OldHandler?.PlatformView is Microsoft.UI.Xaml.Controls.ScrollViewer oldViewer)
        {
            oldViewer.RemoveHandler(Microsoft.UI.Xaml.UIElement.PointerWheelChangedEvent, _wheelHandler);
        }
#endif
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

#if WINDOWS
        if (Handler?.PlatformView is Microsoft.UI.Xaml.Controls.ScrollViewer viewer)
        {
            viewer.AddHandler(Microsoft.UI.Xaml.UIElement.PointerWheelChangedEvent, _wheelHandler, true);
        }
#endif
    }

#if WINDOWS
    private static void OnPointerWheelChanged(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
    {
        Microsoft.UI.Xaml.Controls.ScrollViewer viewer = (Microsoft.UI.Xaml.Controls.ScrollViewer)sender;
        Microsoft.UI.Input.PointerPointProperties properties = e.GetCurrentPoint(viewer).Properties;

        if (properties.IsHorizontalMouseWheel)
        {
            return;
        }

        viewer.ChangeView(viewer.HorizontalOffset - properties.MouseWheelDelta, null, null);
        e.Handled = true;
    }
#endif
}
