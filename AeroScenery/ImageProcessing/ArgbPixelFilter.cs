using AForge.Imaging;
using AForge.Imaging.Filters;
using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace AeroScenery.ImageProcessing
{
    /// <summary>
    /// In-place RGB filter for 24 bpp and 32 bpp preview and stitch bitmaps.
    /// Alpha is left unchanged.
    /// </summary>
    public abstract class ArgbPixelFilter : IInPlaceFilter
    {
        public void ApplyInPlace(Bitmap image)
        {
            if (image == null)
            {
                throw new ArgumentNullException("image");
            }

            Rectangle rect = new Rectangle(0, 0, image.Width, image.Height);
            BitmapData data = image.LockBits(rect, ImageLockMode.ReadWrite, image.PixelFormat);
            try
            {
                this.ApplyInPlace(data);
            }
            finally
            {
                image.UnlockBits(data);
            }
        }

        public unsafe void ApplyInPlace(BitmapData imageData)
        {
            int pixelSize = PixelSize(imageData.PixelFormat);
            byte* basePtr = (byte*)imageData.Scan0;

            for (int y = 0; y < imageData.Height; y++)
            {
                byte* row = basePtr + y * imageData.Stride;
                for (int x = 0; x < imageData.Width; x++)
                {
                    byte* pixel = row + x * pixelSize;
                    float b = pixel[0] / 255f;
                    float g = pixel[1] / 255f;
                    float r = pixel[2] / 255f;
                    this.Transform(ref r, ref g, ref b);
                    pixel[0] = ToByte(b);
                    pixel[1] = ToByte(g);
                    pixel[2] = ToByte(r);
                }
            }
        }

        public void ApplyInPlace(UnmanagedImage image)
        {
            throw new NotSupportedException("Unmanaged images are not used by AeroScenery image processing.");
        }

        protected abstract void Transform(ref float r, ref float g, ref float b);

        protected static float Saturate(float value)
        {
            if (value < 0f)
            {
                return 0f;
            }

            if (value > 1f)
            {
                return 1f;
            }

            return value;
        }

        protected static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        protected static float SmoothStep(float edge0, float edge1, float x)
        {
            float t = Saturate((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static int PixelSize(PixelFormat format)
        {
            if (format == PixelFormat.Format24bppRgb)
            {
                return 3;
            }

            if (format == PixelFormat.Format32bppArgb || format == PixelFormat.Format32bppRgb || format == PixelFormat.Format32bppPArgb)
            {
                return 4;
            }

            throw new UnsupportedImageFormatException("Image processing filters need 24 bpp or 32 bpp bitmaps.");
        }

        private static byte ToByte(float value)
        {
            int scaled = (int)Math.Round(Saturate(value) * 255f);
            if (scaled < 0)
            {
                return 0;
            }

            if (scaled > 255)
            {
                return 255;
            }

            return (byte)scaled;
        }
    }
}
