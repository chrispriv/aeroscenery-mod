using AForge.Imaging;
using AForge.Imaging.Filters;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace AeroScenery.ImageProcessing
{
    /// <summary>
    /// In-place RGB filter for 24 bpp and 32 bpp preview and stitch bitmaps.
    /// Alpha is left unchanged.
    /// </summary>
    public abstract class ArgbPixelFilter : IInPlaceFilter
    {
        // Keep each LockBits region small. A full 16896 px stitch canvas is about 1 GB.
        private const int StripHeight = 128;

        public void ApplyInPlace(Bitmap image)
        {
            if (image == null)
            {
                throw new ArgumentNullException("image");
            }

            PixelSize(image.PixelFormat);

            for (int y = 0; y < image.Height; y += StripHeight)
            {
                int height = Math.Min(StripHeight, image.Height - y);
                Rectangle rect = new Rectangle(0, y, image.Width, height);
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
        }

        public unsafe void ApplyInPlace(BitmapData imageData)
        {
            if (imageData == null)
            {
                throw new ArgumentNullException("imageData");
            }

            if (imageData.Scan0 == IntPtr.Zero)
            {
                throw new InvalidOperationException("Image processing could not lock the bitmap bits.");
            }

            int pixelSize = PixelSize(imageData.PixelFormat);
            int width = imageData.Width;
            int height = imageData.Height;
            int stride = imageData.Stride;
            int rowBytes = width * pixelSize;

            if (width <= 0 || height <= 0 || rowBytes <= 0 || stride == 0)
            {
                return;
            }

            if (Math.Abs((long)stride) < rowBytes)
            {
                throw new InvalidOperationException("Image processing stride is smaller than one pixel row.");
            }

            byte[] rowBuffer = new byte[rowBytes];
            byte* scan0 = (byte*)imageData.Scan0;
            long stride64 = stride;

            for (int y = 0; y < height; y++)
            {
                // 64-bit offsets keep large stitch canvases inside the locked bits.
                // A 32-bit y * stride multiply overflows once the canvas passes 2 GB.
                IntPtr rowPtr = (IntPtr)(scan0 + (stride64 * y));
                Marshal.Copy(rowPtr, rowBuffer, 0, rowBytes);

                for (int x = 0; x < width; x++)
                {
                    int index = x * pixelSize;
                    float b = rowBuffer[index] / 255f;
                    float g = rowBuffer[index + 1] / 255f;
                    float r = rowBuffer[index + 2] / 255f;
                    this.Transform(ref r, ref g, ref b);
                    rowBuffer[index] = ToByte(b);
                    rowBuffer[index + 1] = ToByte(g);
                    rowBuffer[index + 2] = ToByte(r);
                }

                Marshal.Copy(rowBuffer, 0, rowPtr, rowBytes);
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
