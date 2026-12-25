// The Liquid Glass material as a Skia shader: a pane with a rounded bevel. The bevel bends what is behind it (more
// towards the edge, each colour a little differently), the middle shows it blurred, and light from the top left runs
// along the edge. Shapes are signed distance fields, so the bevel follows a donut slice, the hub, the progress plate
// and a card alike.
//
// The colours behind can be anything, the label on top always has to read: the blurred picture is pressed into a range
// of brightness the text colour contrasts with (Tone), whatever the wallpaper.

using SkiaSharp;

namespace Halqa.App.Controls.Glass;

internal static class GlassShader
{
    private const string Source = """
        uniform shader softPicture;
        uniform shader deepPicture;
        uniform float3x3 toPicture;
        uniform float deepScale;
        uniform float hasPicture;
        uniform float kind;
        uniform float2 center;
        uniform float4 ring;
        uniform float2 axis;
        uniform float2 side;
        uniform float2 bulge;
        uniform float2 halfSize;
        uniform float3 lens;
        uniform float4 tint;
        uniform float4 accent;
        uniform float2 tone;
        uniform float2 light;
        uniform float2 rim;
        uniform float3 glow;
        uniform float alpha;
        uniform float pixel;

        float smoothMax(float a, float b, float k) {
            float h = max(k - abs(a - b), 0.0) / k;
            return max(a, b) + h * h * k * 0.25;
        }

        // Distance to the two pairs of edges of a slice or a card (negative inside).
        float2 edges(float2 q) {
            if (kind > 2.5) return abs(q) - halfSize;
            float r = length(q);
            float outward = dot(q, axis);
            float along = abs(dot(q, float2(-axis.y, axis.x)));
            return float2(max(ring.x - r, r - ring.y), along * side.x - outward * side.y + ring.z);
        }

        float disc(float2 q) {
            float hub = length(q) - ring.y;
            if (length(bulge) < 0.05) return hub;
            float drop = length(q - bulge) - ring.y * 0.70;
            return -smoothMax(-hub, -drop, 16.0);
        }

        // The outline itself, with its rounded corners.
        float outline(float2 p) {
            float2 q = p - center;
            if (kind > 1.5 && kind < 2.5) return disc(q);
            if (kind > 0.5 && kind < 1.5) return max(ring.x - length(q), length(q) - ring.y);
            float2 d = edges(q) + ring.w;
            return length(max(d, float2(0.0))) + min(max(d.x, d.y), 0.0) - ring.w;
        }

        // The height of the glass: like the outline, but two edges meet in a wide curve instead of a crease, which
        // the bent picture would show.
        float field(float2 p) {
            float2 q = p - center;
            if (kind > 1.5 && kind < 2.5) return disc(q);
            if (kind > 0.5 && kind < 1.5) return max(ring.x - length(q), length(q) - ring.y);
            float2 d = edges(q);
            return smoothMax(d.x, d.y, 30.0);
        }

        float2 place(float2 p) {
            return (toPicture * float3(p, 1.0)).xy;
        }

        float luma(float3 c) {
            return dot(c, float3(0.2126, 0.7152, 0.0722));
        }

        half4 main(float2 p) {
            float d = outline(p);
            float cover = kind > 1.5 && kind < 2.5 ? clamp(0.5 - d / pixel, 0.0, 1.0) : 1.0;
            if (cover <= 0.0) return half4(0.0);

            const float e = 0.75;
            float2 n = float2(field(p + float2(e, 0.0)) - field(p - float2(e, 0.0)),
                              field(p + float2(0.0, e)) - field(p - float2(0.0, e)));
            n /= max(length(n), 0.0001);

            float depth = max(-d, 0.0);
            float t = clamp(-field(p) / lens.x, 0.0, 1.0);
            // A rounded edge: steep right at the rim, easing into the flat middle.
            float s = 1.0 - t;
            float bend = 0.45 * s * s + 0.55 * (1.0 - sqrt(max(1.0 - s * s, 0.0)));
            float2 shift = -n * bend * lens.y;

            float3 c;
            float body = 1.0;
            if (hasPicture > 0.5) {
                float3 deep = deepPicture.eval(place(p + shift) * deepScale).rgb;
                float3 bent = float3(softPicture.eval(place(p + shift * (1.0 - lens.z))).r,
                                     softPicture.eval(place(p + shift)).g,
                                     softPicture.eval(place(p + shift * (1.0 + lens.z))).b);
                c = mix(deep, bent, 0.88 * smoothstep(0.05, 0.75, s));
                c = max(mix(float3(luma(c)), c, 1.45), float3(0.0));
                c = mix(c, tint.rgb, tint.a);
                if (tone.y < 1.0) {
                    float l = max(luma(c), 0.001);
                    c *= tone.y * (1.0 - exp(-l / tone.y)) / l;
                }
                c = tone.x + (1.0 - tone.x) * c;
            } else {
                c = tint.rgb;
                body = clamp(0.30 + tint.a, 0.0, 0.94);
            }

            c = mix(c, accent.rgb * (0.94 + 0.10 * luma(c)), accent.a);
            body = max(body, accent.a);

            float facing = dot(n, light);
            float hairline = smoothstep(1.9, 0.4, depth);
            float shine = 0.20 + 0.80 * pow(max(facing, 0.0), 1.3) + 0.55 * pow(max(-facing, 0.0), 1.8);
            float inner = s * s;
            c *= 1.0 - 0.16 * inner * max(-facing, 0.0);
            c *= 1.0 - rim.y * hairline * (1.0 - shine);
            float lit = hairline * shine * rim.x + inner * (0.05 + 0.17 * max(facing, 0.0) + 0.06 * max(-facing, 0.0)) * rim.x;
            float2 g = p - glow.xy;
            lit += glow.z * exp(-dot(g, g) / 3600.0) * (1.0 - 0.6 * accent.a);
            c += lit;
            body = clamp(body + lit * 0.7, 0.0, 1.0);

            float a = cover * alpha * body;
            return half4(half3(clamp(c, 0.0, 1.0)) * half(a), half(a));
        }
        """;

    private static readonly Lazy<SKRuntimeEffect?> Compiled = new(() =>
    {
        var effect = SKRuntimeEffect.CreateShader(Source, out var errors);
        if (effect is null)
            Errors = errors;
        return effect;
    });

    /// <summary>What Skia said when the shader didn't compile; null when it did (or was never needed).</summary>
    public static string? Errors { get; private set; }

    /// <summary>False when this Skia can't run it: the donut then keeps its plain look.</summary>
    public static bool IsAvailable => Compiled.Value is not null;

    // Stands in for the pictures where there are none: a shader's children can't be left empty.
    private static readonly SKShader NoPicture = SKShader.CreateColor(SKColors.Transparent);

    public static SKShader? Create(in GlassPane pane, in GlassMaterial material, GlassBackdrop? backdrop, float alpha)
    {
        if (Compiled.Value is not { } effect)
            return null;
        var m = pane.ToPicture;
        var uniforms = new SKRuntimeEffectUniforms(effect)
        {
            // Column by column.
            ["toPicture"] = new[]
            {
                (float)m.M11, (float)m.M12, (float)m.M13,
                (float)m.M21, (float)m.M22, (float)m.M23,
                (float)m.M31, (float)m.M32, (float)m.M33,
            },
            ["deepScale"] = 1f / GlassBackdrop.DeepShrink,
            ["hasPicture"] = backdrop is null ? 0f : 1f,
            ["kind"] = (float)pane.Kind,
            ["center"] = new[] { (float)pane.Center.X, (float)pane.Center.Y },
            ["ring"] = new[] { (float)pane.InnerRadius, (float)pane.OuterRadius, (float)pane.HalfGap, (float)pane.Corner },
            ["axis"] = new[] { (float)Math.Sin(pane.Mid), (float)-Math.Cos(pane.Mid) },
            ["side"] = new[] { (float)Math.Cos(pane.Span / 2), (float)Math.Sin(pane.Span / 2) },
            ["bulge"] = new[] { (float)pane.Bulge.X, (float)pane.Bulge.Y },
            ["halfSize"] = new[] { (float)pane.HalfSize.X, (float)pane.HalfSize.Y },
            ["lens"] = new[] { material.Bevel, material.Refraction, material.Dispersion },
            ["tint"] = material.Tint,
            ["accent"] = new[] { pane.Accent.R / 255f, pane.Accent.G / 255f, pane.Accent.B / 255f, (float)Math.Clamp(pane.AccentAmount, 0, 1) },
            ["tone"] = new[] { material.Darkest, material.Brightest },
            ["light"] = new[] { -0.555f, -0.832f },
            ["rim"] = new[] { material.Shine, material.EdgeShade },
            ["glow"] = new[] { (float)pane.Glow.X, (float)pane.Glow.Y, (float)pane.GlowAmount },
            ["alpha"] = alpha,
            ["pixel"] = (float)pane.PixelSize,
        };
        if (backdrop is null)
        {
            using var none = new SKRuntimeEffectChildren(effect) { ["softPicture"] = NoPicture, ["deepPicture"] = NoPicture };
            return effect.ToShader(uniforms, none);
        }
        using var soft = backdrop.Soft.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, new SKSamplingOptions(SKFilterMode.Linear));
        using var deep = backdrop.Deep.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, new SKSamplingOptions(SKCubicResampler.Mitchell));
        using var children = new SKRuntimeEffectChildren(effect) { ["softPicture"] = soft, ["deepPicture"] = deep };
        return effect.ToShader(uniforms, children);
    }
}
