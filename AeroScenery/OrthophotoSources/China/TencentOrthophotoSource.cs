using AeroScenery.OrthoPhotoSources;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace AeroScenery.OrthophotoSources
{
    /// <summary>
    /// Tencent satellite. High detail mainly over China. No API key.
    /// Rows are numbered from the south (TMS), and the path groups tiles into 16×16 blocks.
    /// Using the unflipped XYZ row returns a blank white JPEG.
    /// The download step resamples these GCJ-02 tiles onto the WGS84 bounds
    /// written to the .aero file, so the saved JPEG matches ArcGIS, Bing and Google.
    /// </summary>
    public class TencentOrthophotoSource : GenericOrthophotoSource
    {
        private static readonly string[] Subdomains = { "1", "2", "3" };

        public static string SourceTileUrl(int tileX, int tileY, int zoomLevel)
        {
            int z = zoomLevel < 0 ? 0 : zoomLevel;
            int max = (1 << z) - 1;
            int tx = Math.Min(Math.Max(tileX, 0), max);
            int ty = max - Math.Min(Math.Max(tileY, 0), max);
            int subdomain = Math.Abs(tx + ty + z) % Subdomains.Length;
            return string.Format(
                CultureInfo.InvariantCulture,
                "https://p{0}.map.gtimg.com/sateTiles/{1}/{2}/{3}/{4}_{5}.jpg",
                Subdomains[subdomain],
                z,
                tx / 16,
                ty / 16,
                tx,
                ty);
        }

        public TencentOrthophotoSource()
        {
            this.urlTemplate = "https://p{s}.map.gtimg.com/sateTiles/{zoom}/{x16}/{y16}/{x}_{ty}.jpg";
            this.width = 256;
            this.height = 256;
            this.imageExtension = "jpg";
            this.source = OrthophotoSourceDirectoryName.Tencent;
            this.tiledWebMapType = TiledWebMapType.Google;
            this.AdditionalHttpHeaders = new Dictionary<string, string>();
            this.AdditionalHttpHeaders.Add("Referer", "https://map.qq.com/");
        }

        protected override string FormatTileUrl(Dictionary<string, object> urlParamsLookup, int tileX, int tileY, int zoomLevel)
        {
            return SourceTileUrl(tileX, tileY, zoomLevel);
        }
    }
}
