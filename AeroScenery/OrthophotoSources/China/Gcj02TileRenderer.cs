using AeroScenery.OrthoPhotoSources;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace AeroScenery.OrthophotoSources
{
    /// <summary>
    /// Amap and Tencent serve imagery in GCJ-02 ("Mars coordinates"). The tile index
    /// is still the usual Web Mercator XYZ grid, but the picture belongs to a point
    /// a few hundred metres away from the WGS84 bounds stored in the .aero file.
    /// This renderer samples the GCJ-02 tiles back onto those WGS84 bounds so the
    /// saved JPEG lines up with ArcGIS, Bing and Google.
    /// </summary>
    public static class Gcj02TileRenderer
    {
        public const int TileSize = 256;

        private const double EarthA = 6378245.0;
        private const double EarthEe = 0.00669342162296594323;
        private const long JpegQuality = 90L;

        private static readonly object GdiLock = new object();

        public static bool UsesGcj02(OrthophotoSource source)
        {
            return source == OrthophotoSource.Amap || source == OrthophotoSource.Tencent;
        }

        /// <summary>
        /// URL of the provider tile whose XYZ index is the GCJ-02 Web Mercator cell.
        /// Tencent rows are numbered from the south; the flip stays inside that URL.
        /// </summary>
        public static string SourceTileUrl(OrthophotoSource source, int tileX, int tileY, int zoom)
        {
            if (source == OrthophotoSource.Tencent)
            {
                return TencentOrthophotoSource.SourceTileUrl(tileX, tileY, zoom);
            }

            return AmapOrthophotoSource.SourceTileUrl(tileX, tileY, zoom);
        }

        /// <summary>
        /// Writes a 256 JPEG for the WGS84 tile. fetchSource is called with GCJ-02
        /// XYZ indices and returns the encoded tile, or null when that cell has no image.
        /// Returns false when nothing could be sampled, and does not write a file then.
        /// </summary>
        public static bool TryRender(int tileX, int tileY, int zoom, Func<int, int, byte[]> fetchSource, string outputPath)
        {
            if (fetchSource == null || string.IsNullOrEmpty(outputPath) || zoom < 0 || zoom > 22)
            {
                return false;
            }

            int minTileX;
            int maxTileX;
            int minTileY;
            int maxTileY;
            CoveringTiles(tileX, tileY, zoom, out minTileX, out maxTileX, out minTileY, out maxTileY);

            var sources = new Dictionary<long, byte[]>();
            for (int sy = minTileY; sy <= maxTileY; sy++)
            {
                for (int sx = minTileX; sx <= maxTileX; sx++)
                {
                    byte[] encoded = fetchSource(sx, sy);
                    byte[] rgb = DecodeToRgb(encoded);
                    if (rgb != null)
                    {
                        sources[Key(sx, sy)] = rgb;
                    }
                }
            }

            if (sources.Count == 0)
            {
                return false;
            }

            using (var canvas = new Bitmap(TileSize, TileSize, PixelFormat.Format32bppArgb))
            {
                var rect = new Rectangle(0, 0, TileSize, TileSize);
                BitmapData data = canvas.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                int sampled = 0;
                try
                {
                    unsafe
                    {
                        byte* row = (byte*)data.Scan0;
                        int stride = data.Stride;
                        double originX = tileX * (double)TileSize;
                        double originY = tileY * (double)TileSize;

                        for (int py = 0; py < TileSize; py++)
                        {
                            byte* pixel = row + (py * stride);
                            for (int px = 0; px < TileSize; px++)
                            {
                                double gcjX;
                                double gcjY;
                                WgsPixelToGcjPixel(originX + px + 0.5, originY + py + 0.5, zoom, out gcjX, out gcjY);

                                byte b;
                                byte g;
                                byte r;
                                if (Sample(sources, gcjX - 0.5, gcjY - 0.5, out b, out g, out r))
                                {
                                    pixel[0] = b;
                                    pixel[1] = g;
                                    pixel[2] = r;
                                    pixel[3] = 255;
                                    sampled++;
                                }
                                else
                                {
                                    pixel[0] = 0;
                                    pixel[1] = 0;
                                    pixel[2] = 0;
                                    pixel[3] = 255;
                                }

                                pixel += 4;
                            }
                        }
                    }
                }
                finally
                {
                    canvas.UnlockBits(data);
                }

                if (sampled == 0)
                {
                    return false;
                }

                return SaveJpeg(canvas, outputPath);
            }
        }

        private static void CoveringTiles(int tileX, int tileY, int zoom, out int minTileX, out int maxTileX, out int minTileY, out int maxTileY)
        {
            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            for (int cornerY = 0; cornerY <= TileSize; cornerY += TileSize)
            {
                for (int cornerX = 0; cornerX <= TileSize; cornerX += TileSize)
                {
                    double gcjX;
                    double gcjY;
                    WgsPixelToGcjPixel((tileX * (double)TileSize) + cornerX, (tileY * (double)TileSize) + cornerY, zoom, out gcjX, out gcjY);
                    if (gcjX < minX) minX = gcjX;
                    if (gcjX > maxX) maxX = gcjX;
                    if (gcjY < minY) minY = gcjY;
                    if (gcjY > maxY) maxY = gcjY;
                }
            }

            int world = TileSize << zoom;
            minTileX = ClampTile((int)Math.Floor((minX - 1.0) / TileSize), zoom);
            maxTileX = ClampTile((int)Math.Floor((maxX + 1.0) / TileSize), zoom);
            minTileY = ClampTile((int)Math.Floor((minY - 1.0) / TileSize), zoom);
            maxTileY = ClampTile((int)Math.Floor((maxY + 1.0) / TileSize), zoom);

            if (minTileX > maxTileX)
            {
                int swap = minTileX;
                minTileX = maxTileX;
                maxTileX = swap;
            }

            if (minTileY > maxTileY)
            {
                int swap = minTileY;
                minTileY = maxTileY;
                maxTileY = swap;
            }

            // A GCJ-02 shift is well under one tile. Cap the fetch so a bad
            // coordinate cannot pull the whole world.
            if (maxTileX - minTileX > 2)
            {
                maxTileX = minTileX + 2;
            }

            if (maxTileY - minTileY > 2)
            {
                maxTileY = minTileY + 2;
            }

            if (world < 0)
            {
                minTileX = 0;
                maxTileX = 0;
                minTileY = 0;
                maxTileY = 0;
            }
        }

        private static int ClampTile(int tile, int zoom)
        {
            int max = (1 << zoom) - 1;
            if (tile < 0)
            {
                return 0;
            }

            if (tile > max)
            {
                return max;
            }

            return tile;
        }

        private static void WgsPixelToGcjPixel(double pixelX, double pixelY, int zoom, out double gcjPixelX, out double gcjPixelY)
        {
            double latitude;
            double longitude;
            PixelToLatLon(pixelX, pixelY, zoom, out latitude, out longitude);

            double gcjLat;
            double gcjLon;
            Wgs84ToGcj02(latitude, longitude, out gcjLat, out gcjLon);
            LatLonToPixel(gcjLat, gcjLon, zoom, out gcjPixelX, out gcjPixelY);
        }

        private static void PixelToLatLon(double pixelX, double pixelY, int zoom, out double latitude, out double longitude)
        {
            double mapSize = TileSize * (double)(1 << zoom);
            double x = (pixelX / mapSize) - 0.5;
            double y = 0.5 - (pixelY / mapSize);
            latitude = 90.0 - 360.0 * Math.Atan(Math.Exp(-y * 2.0 * Math.PI)) / Math.PI;
            longitude = 360.0 * x;
        }

        private static void LatLonToPixel(double latitude, double longitude, int zoom, out double pixelX, out double pixelY)
        {
            double siny = Math.Sin(latitude * Math.PI / 180.0);
            if (siny > 0.9999) siny = 0.9999;
            if (siny < -0.9999) siny = -0.9999;

            double worldX = TileSize * (0.5 + longitude / 360.0);
            double worldY = TileSize * (0.5 - Math.Log((1.0 + siny) / (1.0 - siny)) / (4.0 * Math.PI));
            double scale = 1 << zoom;
            pixelX = worldX * scale;
            pixelY = worldY * scale;
        }

        private static void Wgs84ToGcj02(double wgsLat, double wgsLon, out double gcjLat, out double gcjLon)
        {
            if (wgsLon < 72.004 || wgsLon > 137.8347 || wgsLat < 0.8293 || wgsLat > 55.8271)
            {
                gcjLat = wgsLat;
                gcjLon = wgsLon;
                return;
            }

            double dLat = TransformLat(wgsLon - 105.0, wgsLat - 35.0);
            double dLon = TransformLon(wgsLon - 105.0, wgsLat - 35.0);
            double radLat = wgsLat / 180.0 * Math.PI;
            double magic = Math.Sin(radLat);
            magic = 1.0 - EarthEe * magic * magic;
            double sqrtMagic = Math.Sqrt(magic);
            dLat = (dLat * 180.0) / ((EarthA * (1.0 - EarthEe)) / (magic * sqrtMagic) * Math.PI);
            dLon = (dLon * 180.0) / (EarthA / sqrtMagic * Math.Cos(radLat) * Math.PI);
            gcjLat = wgsLat + dLat;
            gcjLon = wgsLon + dLon;
        }

        private static double TransformLat(double x, double y)
        {
            double ret = -100.0 + 2.0 * x + 3.0 * y + 0.2 * y * y + 0.1 * x * y + 0.2 * Math.Sqrt(Math.Abs(x));
            ret += (20.0 * Math.Sin(6.0 * x * Math.PI) + 20.0 * Math.Sin(2.0 * x * Math.PI)) * 2.0 / 3.0;
            ret += (20.0 * Math.Sin(y * Math.PI) + 40.0 * Math.Sin(y / 3.0 * Math.PI)) * 2.0 / 3.0;
            ret += (160.0 * Math.Sin(y / 12.0 * Math.PI) + 320.0 * Math.Sin(y * Math.PI / 30.0)) * 2.0 / 3.0;
            return ret;
        }

        private static double TransformLon(double x, double y)
        {
            double ret = 300.0 + x + 2.0 * y + 0.1 * x * x + 0.1 * x * y + 0.1 * Math.Sqrt(Math.Abs(x));
            ret += (20.0 * Math.Sin(6.0 * x * Math.PI) + 20.0 * Math.Sin(2.0 * x * Math.PI)) * 2.0 / 3.0;
            ret += (20.0 * Math.Sin(x * Math.PI) + 40.0 * Math.Sin(x / 3.0 * Math.PI)) * 2.0 / 3.0;
            ret += (150.0 * Math.Sin(x / 12.0 * Math.PI) + 300.0 * Math.Sin(x / 30.0 * Math.PI)) * 2.0 / 3.0;
            return ret;
        }

        private static long Key(int tileX, int tileY)
        {
            return ((long)tileX << 32) | (uint)tileY;
        }

        private static bool Sample(Dictionary<long, byte[]> sources, double pixelX, double pixelY, out byte b, out byte g, out byte r)
        {
            int x0 = (int)Math.Floor(pixelX);
            int y0 = (int)Math.Floor(pixelY);
            double fx = pixelX - x0;
            double fy = pixelY - y0;

            byte b00, g00, r00, b10, g10, r10, b01, g01, r01, b11, g11, r11;
            bool ok00 = TryPixel(sources, x0, y0, out b00, out g00, out r00);
            bool ok10 = TryPixel(sources, x0 + 1, y0, out b10, out g10, out r10);
            bool ok01 = TryPixel(sources, x0, y0 + 1, out b01, out g01, out r01);
            bool ok11 = TryPixel(sources, x0 + 1, y0 + 1, out b11, out g11, out r11);

            if (!(ok00 && ok10 && ok01 && ok11))
            {
                if (ok00) { b = b00; g = g00; r = r00; return true; }
                if (ok10) { b = b10; g = g10; r = r10; return true; }
                if (ok01) { b = b01; g = g01; r = r01; return true; }
                if (ok11) { b = b11; g = g11; r = r11; return true; }
                b = 0;
                g = 0;
                r = 0;
                return false;
            }

            b = (byte)((b00 * (1.0 - fx) + b10 * fx) * (1.0 - fy) + (b01 * (1.0 - fx) + b11 * fx) * fy);
            g = (byte)((g00 * (1.0 - fx) + g10 * fx) * (1.0 - fy) + (g01 * (1.0 - fx) + g11 * fx) * fy);
            r = (byte)((r00 * (1.0 - fx) + r10 * fx) * (1.0 - fy) + (r01 * (1.0 - fx) + r11 * fx) * fy);
            return true;
        }

        private static bool TryPixel(Dictionary<long, byte[]> sources, int pixelX, int pixelY, out byte b, out byte g, out byte r)
        {
            b = 0;
            g = 0;
            r = 0;
            if (pixelX < 0 || pixelY < 0)
            {
                return false;
            }

            int tileX = pixelX >> 8;
            int tileY = pixelY >> 8;
            byte[] rgb;
            if (!sources.TryGetValue(Key(tileX, tileY), out rgb) || rgb == null)
            {
                return false;
            }

            int localX = pixelX & 255;
            int localY = pixelY & 255;
            int index = (localY * TileSize + localX) * 3;
            b = rgb[index];
            g = rgb[index + 1];
            r = rgb[index + 2];
            return true;
        }

        private static byte[] DecodeToRgb(byte[] encoded)
        {
            if (encoded == null || encoded.Length < 8)
            {
                return null;
            }

            bool jpeg = encoded[0] == 0xFF && encoded[1] == 0xD8;
            bool png = encoded[0] == 0x89 && encoded[1] == 0x50 && encoded[2] == 0x4E && encoded[3] == 0x47;
            if (!jpeg && !png)
            {
                return null;
            }

            lock (GdiLock)
            {
                try
                {
                    using (var stream = new MemoryStream(encoded, false))
                    using (var source = new Bitmap(stream))
                    using (var normalized = new Bitmap(TileSize, TileSize, PixelFormat.Format24bppRgb))
                    {
                        using (var graphics = Graphics.FromImage(normalized))
                        {
                            graphics.DrawImage(source, new Rectangle(0, 0, TileSize, TileSize));
                        }

                        var rect = new Rectangle(0, 0, TileSize, TileSize);
                        BitmapData data = normalized.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                        try
                        {
                            byte[] rgb = new byte[TileSize * TileSize * 3];
                            int stride = data.Stride;
                            unsafe
                            {
                                byte* scan = (byte*)data.Scan0;
                                for (int y = 0; y < TileSize; y++)
                                {
                                    System.Runtime.InteropServices.Marshal.Copy((IntPtr)(scan + (y * stride)), rgb, y * TileSize * 3, TileSize * 3);
                                }
                            }

                            return rgb;
                        }
                        finally
                        {
                            normalized.UnlockBits(data);
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        private static bool SaveJpeg(Bitmap canvas, string outputPath)
        {
            lock (GdiLock)
            {
                try
                {
                    var encoder = GetJpegEncoder();
                    using (var parameters = new EncoderParameters(1))
                    {
                        // The long overload on .NET Framework treats the value as a count and writes a JPEG GDI+ cannot reopen.
                        parameters.Param[0] = new EncoderParameter(Encoder.Quality, new long[] { JpegQuality });
                        canvas.Save(outputPath, encoder, parameters);
                    }

                    using (var check = new Bitmap(outputPath))
                    {
                        if (check.Width != TileSize || check.Height != TileSize)
                        {
                            return false;
                        }
                    }

                    return true;
                }
                catch (Exception)
                {
                    try
                    {
                        if (File.Exists(outputPath))
                        {
                            File.Delete(outputPath);
                        }
                    }
                    catch (Exception)
                    {
                    }

                    return false;
                }
            }
        }

        private static ImageCodecInfo GetJpegEncoder()
        {
            foreach (var codec in ImageCodecInfo.GetImageEncoders())
            {
                if (codec.FormatID == ImageFormat.Jpeg.Guid)
                {
                    return codec;
                }
            }

            return null;
        }
    }
}
