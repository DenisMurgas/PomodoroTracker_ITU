// Autor: xmurgad00

using Microsoft.Maui.Layouts;

namespace PomodoroTracker.App.Controls;

public class PinnedTrailingLayout : Layout
{
    public static readonly BindableProperty SpacingProperty =
        BindableProperty.Create(nameof(Spacing), typeof(double), typeof(PinnedTrailingLayout), 6d,
            propertyChanged: (bindable, _, _) => ((PinnedTrailingLayout)bindable).InvalidateMeasure());

    public double Spacing
    {
        get => (double)GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    protected override ILayoutManager CreateLayoutManager()
        => new PinnedTrailingLayoutManager(this);

    private sealed class PinnedTrailingLayoutManager(PinnedTrailingLayout layout) : ILayoutManager
    {
        public Size Measure(double widthConstraint, double heightConstraint)
        {
            if (layout.Count < 2)
            {
                return Size.Zero;
            }

            Size trailing = layout[1].Measure(double.PositiveInfinity, heightConstraint);
            double available = Math.Max(0, widthConstraint - trailing.Width - layout.Spacing);
            Size content = layout[0].Measure(available, heightConstraint);

            return new Size(
                Math.Min(content.Width, available) + layout.Spacing + trailing.Width,
                Math.Max(content.Height, trailing.Height));
        }

        public Size ArrangeChildren(Rect bounds)
        {
            if (layout.Count < 2)
            {
                return bounds.Size;
            }

            double trailingWidth = layout[1].DesiredSize.Width;
            double available = Math.Max(0, bounds.Width - trailingWidth - layout.Spacing);
            double contentWidth = Math.Min(layout[0].DesiredSize.Width, available);

            layout[0].Arrange(new Rect(bounds.X, bounds.Y, contentWidth, bounds.Height));
            layout[1].Arrange(new Rect(bounds.X + contentWidth + layout.Spacing, bounds.Y, trailingWidth, bounds.Height));

            return bounds.Size;
        }
    }
}
