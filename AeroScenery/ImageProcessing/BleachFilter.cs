namespace AeroScenery.ImageProcessing
{
    /// <summary>
    /// SweetFX bleach from the Aerofly generic shader. Zero leaves the pixel unchanged.
    /// </summary>
    public class BleachFilter : ArgbPixelFilter
    {
        private readonly float bleach;

        public BleachFilter(float bleach)
        {
            this.bleach = Saturate(bleach);
        }

        protected override void Transform(ref float r, ref float g, ref float b)
        {
            if (this.bleach <= 0.0001f)
            {
                return;
            }

            float lum = 0.2126f * r + 0.7152f * g + 0.0722f * b;
            float light = Saturate(10f * (lum - 0.45f));

            r = ApplyChannel(r, lum, light);
            g = ApplyChannel(g, lum, light);
            b = ApplyChannel(b, lum, light);
        }

        private float ApplyChannel(float channel, float lum, float light)
        {
            float amount = this.bleach * channel;
            float result1 = 2f * channel * lum;
            float result2 = 1f - 2f * (1f - lum) * (1f - channel);
            float blended = Lerp(result1, result2, light);
            return channel + (1f - amount) * (amount * blended);
        }
    }
}
