using AeroScenery.OrthoPhotoSources;
using System;
using System.Globalization;

namespace AeroScenery.OrthophotoSources
{
    /// <summary>
    /// Amap (Gaode) satellite, style=6. High detail mainly over China. No API key.
    /// The download step resamples these GCJ-02 tiles onto the WGS84 bounds
    /// written to the .aero file, so the saved JPEG matches ArcGIS, Bing and Google.
    /// </summary>
    public class AmapOrthophotoSource : GenericOrthophotoSource
    {
        public static string DefaultUrlTemplate = "https://webst0{s}.is.autonavi.com/appmaptile?style=6&x={x}&y={y}&z={zoom}";

        public static string SourceTileUrl(int tileX, int tileY, int zoomLevel)
        {
            int z = zoomLevel < 0 ? 0 : zoomLevel;
            int max = (1 << z) - 1;
            int x = Math.Min(Math.Max(tileX, 0), max);
            int y = Math.Min(Math.Max(tileY, 0), max);
            int subdomain = Math.Abs(x + y + z) % 4 + 1;
            return string.Format(
                CultureInfo.InvariantCulture,
                "https://webst0{0}.is.autonavi.com/appmaptile?style=6&x={1}&y={2}&z={3}",
                subdomain,
                x,
                y,
                z);
        }

        public AmapOrthophotoSource()
        {
            this.urlTemplate = DefaultUrlTemplate;
            this.urlSubdomains = new[] { "1", "2", "3", "4" };
            this.width = 256;
            this.height = 256;
            this.imageExtension = "jpg";
            this.source = OrthophotoSourceDirectoryName.Amap;
            this.tiledWebMapType = TiledWebMapType.Google;
            this.AdditionalHttpHeaders = new System.Collections.Generic.Dictionary<string, string>();
            this.AdditionalHttpHeaders.Add("Referer", "https://www.amap.com/");
        }
    }
}
