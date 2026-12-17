using AeroScenery.OrthoPhotoSources;

namespace AeroScenery.OrthophotoSources
{
    /// <summary>
    /// ArcGIS (Clarity) imagery. Same XYZ grid as ArcGIS World Imagery, often sharper in cities. No API key. The download folder stays esric.
    /// </summary>
    public class EsriClarityOrthophotoSource : GenericOrthophotoSource
    {
        public static string DefaultUrlTemplate = "https://clarity.maptiles.arcgis.com/arcgis/rest/services/World_Imagery/MapServer/tile/{zoom}/{y}/{x}";

        public EsriClarityOrthophotoSource()
        {
            this.urlTemplate = DefaultUrlTemplate;
            this.width = 256;
            this.height = 256;
            this.imageExtension = "jpg";
            this.source = OrthophotoSourceDirectoryName.EsriClarity;
            this.tiledWebMapType = TiledWebMapType.Google;
            this.AdditionalHttpHeaders = new System.Collections.Generic.Dictionary<string, string>();
            this.AdditionalHttpHeaders.Add("Referer", "https://www.arcgis.com/");
        }
    }
}
