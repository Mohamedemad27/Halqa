// Halqa's logo (src/Halqa.App/Assets/Icons/halqa.svg) drawn from its paths, so it can assemble itself: the ring runs
// round from its open end, then the drop springs out of the gap. Without animations (or after 1.4 s) it is the logo.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Halqa.Setup.Controls;

public sealed class DonutLogo : Control
{
    /// <summary>Plays the entrance when shown; off draws the finished logo.</summary>
    public static readonly StyledProperty<bool> AnimateProperty =
        AvaloniaProperty.Register<DonutLogo, bool>(nameof(Animate), true);

    private const double ViewBox = 512;
    private static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(1400);

    // halqa.svg: the ring runs clockwise from StartAngle (from the top) for Sweep, with round ends.
    private static readonly Point Middle = new(256, 256);
    private const double Radius = 150, Thickness = 92, StartAngle = 84, Sweep = 288;
    private static readonly IBrush RingBrush = Gradient(new Point(90, 80), new Point(410, 440), ("#B9B3FF", 0), ("#7466FF", 0.45), ("#3A2BD0", 1));
    private static readonly IBrush DropBrush = Gradient(new Point(350, 112), new Point(410, 186), ("#8DFFDC", 0), ("#2FDCA8", 0.5), ("#0B9A70", 1));
    private static readonly IPen RingPen = new Pen(RingBrush, Thickness, lineCap: PenLineCap.Round);
    private static readonly IPen ShinePen = new Pen(White(0.85), 13, lineCap: PenLineCap.Round);
    private static readonly IPen GlintPen = new Pen(White(0.38), 9, lineCap: PenLineCap.Round);
    private static readonly IPen DropShinePen = new Pen(White(0.9), 8, lineCap: PenLineCap.Round);
    private static readonly Geometry Shine = Geometry.Parse("M75.05 214.24 A185.66 185.66 0 0 1 249.52 70.45");
    private static readonly Geometry Glint = Geometry.Parse("M361.60 323.80 A125.4 125.4 0 0 1 277.78 379.50");
    private static readonly Geometry DropShine = Geometry.Parse("M352.4 147 A28 28 0 0 1 376 118.4");
    private static readonly Point Drop = new(380, 146);
    private const double DropRadius = 42;

    private readonly FrameLoop _loop;
    private double _progress;

    static DonutLogo()
    {
        AffectsRender<DonutLogo>(AnimateProperty);
    }

    public DonutLogo()
    {
        // The logo is never mirrored, also in Arabic.
        FlowDirection = FlowDirection.LeftToRight;
        _progress = SetupMotion.Enabled ? 0 : 1;
        _loop = new FrameLoop(this, elapsed =>
        {
            _progress = Math.Min(1, elapsed / Duration);
            InvalidateVisual();
            return _progress < 1;
        });
    }

    public bool Animate { get => GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }

    /// <summary>Plays the entrance again.</summary>
    public void Replay()
    {
        if (!SetupMotion.Enabled || !Animate)
            return;
        _progress = 0;
        _loop.Restart();
    }

    private static IBrush White(double opacity) => new ImmutableSolidColorBrush(Color.FromArgb((byte)Math.Round(255 * opacity), 255, 255, 255));

    private static IBrush Gradient(Point from, Point to, params (string Color, double At)[] stops)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(from, RelativeUnit.Absolute),
            EndPoint = new RelativePoint(to, RelativeUnit.Absolute),
        };
        foreach (var (color, at) in stops)
            brush.GradientStops.Add(new GradientStop(Color.Parse(color), at));
        return brush;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var side = Math.Min(double.IsInfinity(availableSize.Width) ? 96 : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? 96 : availableSize.Height);
        return new Size(side, side);
    }

    public override void Render(DrawingContext context)
    {
        var progress = Animate && SetupMotion.Enabled ? _progress : 1;
        var side = Math.Min(Bounds.Width, Bounds.Height);
        if (side <= 0)
            return;
        var scale = side / ViewBox;
        using var view = context.PushTransform(Matrix.CreateScale(scale, scale) *
                                               Matrix.CreateTranslation((Bounds.Width - side) / 2, (Bounds.Height - side) / 2));

        var drawn = EaseOut(Math.Min(1, progress / 0.7));
        if (drawn > 0)
        {
            var arc = new StreamGeometry();
            using (var path = arc.Open())
            {
                path.BeginFigure(At(StartAngle), false);
                path.ArcTo(At(StartAngle + Sweep * drawn), new Size(Radius, Radius), 0, Sweep * drawn > 180, SweepDirection.Clockwise);
                path.EndFigure(false);
            }
            context.DrawGeometry(null, RingPen, arc);
        }
        var light = Math.Clamp((progress - 0.55) / 0.25, 0, 1);
        if (light > 0)
            using (context.PushOpacity(light))
            {
                context.DrawGeometry(null, ShinePen, Shine);
                context.DrawGeometry(null, GlintPen, Glint);
            }

        var drop = Math.Clamp((progress - 0.6) / 0.4, 0, 1);
        if (drop <= 0)
            return;
        // Out of the gap, from the ring's own line to where it rests.
        var size = Math.Max(0, BackOut(drop));
        using (context.PushTransform(Matrix.CreateTranslation(-Drop.X, -Drop.Y) * Matrix.CreateScale(size, size) *
                                     Matrix.CreateTranslation(Drop.X, Drop.Y)))
        {
            context.DrawEllipse(DropBrush, null, Drop, DropRadius, DropRadius);
            context.DrawGeometry(null, DropShinePen, DropShine);
        }
    }

    private static Point At(double degrees)
    {
        var angle = degrees * Math.PI / 180;
        return new Point(Middle.X + Radius * Math.Sin(angle), Middle.Y - Radius * Math.Cos(angle));
    }

    internal static double EaseOut(double t) => 1 - Math.Pow(1 - t, 3);

    internal static double BackOut(double t)
    {
        const double c1 = 1.70158;
        const double c3 = c1 + 1;
        return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2);
    }
}
