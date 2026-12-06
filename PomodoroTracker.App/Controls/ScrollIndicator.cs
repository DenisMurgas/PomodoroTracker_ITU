// Autor: xmurgad00

using System.ComponentModel;

namespace PomodoroTracker.App.Controls;

public class ScrollIndicator : GraphicsView, IDrawable
{
    public static readonly BindableProperty TargetProperty =
        BindableProperty.Create(nameof(Target), typeof(ScrollView), typeof(ScrollIndicator), null, propertyChanged: OnTargetChanged);

    public static readonly BindableProperty ThumbColorProperty =
        BindableProperty.Create(nameof(ThumbColor), typeof(Color), typeof(ScrollIndicator), Colors.Gray, propertyChanged: Redraw);

    public static readonly BindableProperty ThumbThicknessProperty =
        BindableProperty.Create(nameof(ThumbThickness), typeof(float), typeof(ScrollIndicator), 3f, propertyChanged: Redraw);

    private double _dragStartOffset;

    public ScrollIndicator()
    {
        Drawable = this;
        BackgroundColor = Colors.Transparent;

        PanGestureRecognizer pan = new();
        pan.PanUpdated += OnPanUpdated;
        GestureRecognizers.Add(pan);
    }

    public ScrollView? Target
    {
        get => (ScrollView?)GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    public Color ThumbColor
    {
        get => (Color)GetValue(ThumbColorProperty);
        set => SetValue(ThumbColorProperty, value);
    }

    public float ThumbThickness
    {
        get => (float)GetValue(ThumbThicknessProperty);
        set => SetValue(ThumbThicknessProperty, value);
    }

    private bool IsVertical => Target?.Orientation == ScrollOrientation.Vertical;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (!TryGetScrollInfo(out double scrollable, out double thumbLength, out double movable))
        {
            return;
        }

        double offset = IsVertical ? Target!.ScrollY : Target!.ScrollX;
        float thumbStart = (float)(movable * Math.Clamp(offset / scrollable, 0, 1));
        float thickness = Math.Min(ThumbThickness, IsVertical ? dirtyRect.Width : dirtyRect.Height);

        RectF thumb = IsVertical
            ? new RectF(dirtyRect.Right - thickness, dirtyRect.Y + thumbStart, thickness, (float)thumbLength)
            : new RectF(dirtyRect.X + thumbStart, dirtyRect.Bottom - thickness, (float)thumbLength, thickness);

        canvas.FillColor = ThumbColor;
        canvas.FillRoundedRectangle(thumb, thickness / 2);
    }

    private bool TryGetScrollInfo(out double scrollable, out double thumbLength, out double movable)
    {
        scrollable = thumbLength = movable = 0;
        if (Target is null)
        {
            return false;
        }

        double contentLength = IsVertical ? Target.ContentSize.Height : Target.ContentSize.Width;
        double viewportLength = IsVertical ? Target.Height : Target.Width;
        double trackLength = IsVertical ? Height : Width;
        if (viewportLength <= 0 || trackLength <= 0 || contentLength <= viewportLength + 1)
        {
            return false;
        }

        scrollable = contentLength - viewportLength;
        thumbLength = trackLength * viewportLength / contentLength;
        movable = trackLength - thumbLength;
        return movable > 0;
    }

    private void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
    {
        if (Target is null || !TryGetScrollInfo(out double scrollable, out _, out double movable))
        {
            return;
        }

        if (e.StatusType == GestureStatus.Started)
        {
            _dragStartOffset = IsVertical ? Target.ScrollY : Target.ScrollX;
            return;
        }

        if (e.StatusType != GestureStatus.Running)
        {
            return;
        }

        double moved = IsVertical ? e.TotalY : e.TotalX;
        double offset = Math.Clamp(_dragStartOffset + moved * scrollable / movable, 0, scrollable);

        _ = IsVertical
            ? Target.ScrollToAsync(Target.ScrollX, offset, false)
            : Target.ScrollToAsync(offset, Target.ScrollY, false);
    }

    private static void OnTargetChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ScrollIndicator indicator = (ScrollIndicator)bindable;

        if (oldValue is ScrollView oldTarget)
        {
            oldTarget.Scrolled -= indicator.OnTargetScrolled;
            oldTarget.PropertyChanged -= indicator.OnTargetPropertyChanged;
        }

        if (newValue is ScrollView newTarget)
        {
            newTarget.Scrolled += indicator.OnTargetScrolled;
            newTarget.PropertyChanged += indicator.OnTargetPropertyChanged;
        }

        indicator.Invalidate();
    }

    private void OnTargetScrolled(object? sender, ScrolledEventArgs e)
        => Invalidate();

    private void OnTargetPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ScrollView.ContentSize) or nameof(Width) or nameof(Height))
        {
            Invalidate();
        }
    }

    private static void Redraw(BindableObject bindable, object oldValue, object newValue)
        => ((ScrollIndicator)bindable).Invalidate();
}
