using System;

namespace AeroScenery.ImageProcessing
{
    /// <summary>
    /// qUINT Lightroom vibrance. Positive values lift pale colors first.
    /// </summary>
    public class VibranceFilter : ArgbPixelFilter
    {
        private readonly float vibrance;

        public VibranceFilter(float vibrance)
        {
            if (vibrance < -1f)
            {
                vibrance = -1f;
            }
            else if (vibrance > 1f)
            {
                vibrance = 1f;
            }

            this.vibrance = vibrance;
        }

        protected override void Transform(ref float r, ref float g, ref float b)
        {
            if (Math.Abs(this.vibrance) <= 0.0001f)
            {
                return;
            }

            float h;
            float s;
            float l;
            RgbToHsl(r, g, b, out h, out s, out l);
            s = (float)Math.Pow(Math.Max(s, 0f), Math.Pow(2.0, -this.vibrance));
            HslToRgb(Saturate(h), Saturate(s), Saturate(l), out r, out g, out b);
        }

        private static void RgbToHsl(float r, float g, float b, out float h, out float s, out float l)
        {
            r = Saturate(r);
            g = Saturate(g);
            b = Saturate(b);

            float px;
            float py;
            float pz;
            float pw;
            if (g < b)
            {
                px = b;
                py = g;
                pz = -1f;
                pw = 2f / 3f;
            }
            else
            {
                px = g;
                py = b;
                pz = 0f;
                pw = -1f / 3f;
            }

            float qx;
            float qy;
            float qz;
            float qw;
            if (r < px)
            {
                qx = px;
                qy = py;
                qz = pw;
                qw = r;
            }
            else
            {
                qx = r;
                qy = px;
                qz = pz;
                qw = py;
            }

            float chroma = qx - Math.Min(qw, qy);
            h = Math.Abs((qw - qy) / (6f * chroma + 1.0e-10f) + qz);
            l = qx - chroma * 0.5f;
            s = chroma / (1.0000001f - Math.Abs(l * 2f - 1f));
        }

        private static void HslToRgb(float h, float s, float l, out float r, out float g, out float b)
        {
            h = Saturate(h);
            s = Saturate(s);
            l = Saturate(l);

            float hr = Saturate(Math.Abs(h * 6f - 3f) - 1f);
            float hg = Saturate(2f - Math.Abs(h * 6f - 2f));
            float hb = Saturate(2f - Math.Abs(h * 6f - 4f));
            float chroma = (1f - Math.Abs(2f * l - 1f)) * s;
            r = (hr - 0.5f) * chroma + l;
            g = (hg - 0.5f) * chroma + l;
            b = (hb - 0.5f) * chroma + l;
        }
    }
}
