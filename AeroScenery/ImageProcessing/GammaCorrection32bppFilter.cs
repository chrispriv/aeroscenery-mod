using System;

namespace AeroScenery.ImageProcessing
{
    /// <summary>
    /// Shader gamma: pow(channel, gamma). 1.0 leaves the image unchanged.
    /// </summary>
    public class GammaCorrection32bppFilter : ArgbPixelFilter
    {
        private readonly byte[] table;

        public GammaCorrection32bppFilter(double gamma)
        {
            double used = Math.Max(0.1, Math.Min(5.0, gamma));
            this.table = new byte[256];
            for (int i = 0; i < 256; i++)
            {
                this.table[i] = (byte)Math.Min(255, (int)(Math.Pow(i / 255.0, used) * 255.0 + 0.5));
            }
        }

        protected override void Transform(ref float r, ref float g, ref float b)
        {
            r = this.table[ToIndex(r)] / 255f;
            g = this.table[ToIndex(g)] / 255f;
            b = this.table[ToIndex(b)] / 255f;
        }

        private static int ToIndex(float value)
        {
            int index = (int)Math.Round(Saturate(value) * 255f);
            if (index < 0)
            {
                return 0;
            }

            if (index > 255)
            {
                return 255;
            }

            return index;
        }
    }
}
