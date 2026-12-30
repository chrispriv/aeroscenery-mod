using System;

namespace AeroScenery.ImageProcessing
{
    /// <summary>
    /// Winter snow ground cover from the Aerofly winter shader.
    /// Snow tint stays fixed at 0.30. No flakes and no cockpit mask.
    /// </summary>
    public class SnowGroundCoverFilter : ArgbPixelFilter
    {
        private const float SnowTint = 0.30f;

        private readonly float groundCover;

        public SnowGroundCoverFilter(float groundCover)
        {
            if (groundCover < 0f)
            {
                groundCover = 0f;
            }
            else if (groundCover > 3f)
            {
                groundCover = 3f;
            }

            this.groundCover = groundCover;
        }

        protected override void Transform(ref float r, ref float g, ref float b)
        {
            if (this.groundCover <= 0.0001f)
            {
                return;
            }

            float amount = Saturate(GroundHue(r, g, b) * this.groundCover);
            if (amount <= 0f)
            {
                return;
            }

            float drive = Saturate(this.groundCover);
            // Values above 2 keep increasing the cover. The shader stops at 2.
            float extra = this.groundCover > 1f ? this.groundCover - 1f : 0f;
            if (extra > 2f)
            {
                extra = 2f;
            }
            float brightness = (r + g + b) * 0.333333f;

            float target = Lerp(0.76f, 0.83f, drive);
            target = Lerp(target, 0.86f, extra);
            float already = SmoothStep(0.62f, 0.84f, brightness);
            target = Lerp(target, Math.Min(target, brightness + 0.025f), already);

            float cover = Saturate(Lerp(Lerp(0.62f, 0.90f, drive), 0.94f, extra));
            float lifted = Lerp(brightness, target, cover);
            float detail = Math.Max(0f, Lerp(Lerp(0.22f, 0.08f, drive), 0.04f, extra));
            lifted = Saturate(lifted + (brightness - 0.42f) * detail * (1f - already));

            float tintKeep = Lerp(0.46f, 0.24f, drive);
            tintKeep = Lerp(tintKeep, 0.40f, already);
            tintKeep = Math.Max(0f, Lerp(tintKeep, tintKeep * 0.85f, extra));
            float stainedR = Saturate(lifted + (r - brightness) * tintKeep);
            float stainedG = Saturate(lifted + (g - brightness) * tintKeep);
            float stainedB = Saturate(lifted + (b - brightness) * tintKeep);

            float whiteCover = Saturate(Lerp(Lerp(0.45f, 0.92f, drive), 1f, extra));
            float whiteDetail = Math.Max(0f, Lerp(Lerp(0.70f, 0.22f, drive), 0.05f, extra));
            float whiteLift = Lerp(brightness, Lerp(0.96f, 1f, extra), whiteCover);
            whiteLift = Saturate(whiteLift + (brightness - 0.40f) * whiteDetail);
            float whiteR = Saturate(whiteLift);
            float whiteG = Saturate(whiteLift + 0.004f);
            float whiteB = Saturate(whiteLift + 0.010f);

            float snowR = Lerp(whiteR, stainedR, SnowTint);
            float snowG = Lerp(whiteG, stainedG, SnowTint);
            float snowB = Lerp(whiteB, stainedB, SnowTint);

            r = Lerp(r, snowR, amount);
            g = Lerp(g, snowG, amount);
            b = Lerp(b, snowB, amount);
        }

        private static float GroundHue(float r, float g, float b)
        {
            float brightness = (r + g + b) * 0.333333f;
            float maxc = Math.Max(r, Math.Max(g, b));
            float minc = Math.Min(r, Math.Min(g, b));
            float chroma = maxc - minc;
            float greenLead = g - Math.Max(r, b);
            bool greenish = greenLead > 0.012f;

            if (brightness < 0.030f)
            {
                return 0f;
            }

            if (!greenish && brightness < 0.06f)
            {
                return 0f;
            }

            if (greenish && chroma < 0.012f)
            {
                return 0f;
            }

            if (!greenish && chroma < 0.040f)
            {
                return 0f;
            }

            if (b > g + 0.015f && b > r + 0.015f)
            {
                return 0f;
            }

            float redShareG = g / Math.Max(r, 0.001f);
            float redShareB = b / Math.Max(r, 0.001f);
            if (r > g + 0.10f && r > b + 0.10f && redShareG < 0.42f && redShareB < 0.38f)
            {
                return 0f;
            }

            float green = Saturate(greenLead * 9f);
            if (greenish && brightness < 0.14f)
            {
                green = Math.Max(green, Saturate((greenLead - 0.010f) * 16f));
            }

            float aboveBlue = Math.Min(r, g) - b;
            float meadow = Saturate(aboveBlue * 5f);
            meadow *= Saturate(1.15f - Math.Abs(g - r) * 3.5f);

            float brown = Saturate((r - b) * 4.5f);
            brown *= Saturate((g - b + 0.03f) * 4f);
            brown *= Saturate(1f - Math.Max(greenLead, 0f) * 6f);

            float soil = 0f;
            if (r >= g && g >= b)
            {
                float rg = g / Math.Max(r, 0.001f);
                float rb = b / Math.Max(r, 0.001f);
                soil = Saturate(1f - Math.Abs(rg - 0.62f) * 2.6f);
                soil *= Saturate(1f - Math.Abs(rb - 0.52f) * 2.8f);
                soil *= Saturate((r - b) * 6f);
            }

            float darkGreen = SmoothStep(0.012f, 0.030f, Math.Max(greenLead, 0f));
            darkGreen *= 1f - SmoothStep(0.09f, 0.15f, brightness);
            float keep = Lerp(1f, 0.08f, darkGreen);

            return Saturate(Math.Max(green, Math.Max(meadow, Math.Max(brown, soil))) * keep);
        }
    }
}
