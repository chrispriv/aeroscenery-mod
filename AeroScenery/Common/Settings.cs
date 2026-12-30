using AeroScenery.OrthoPhotoSources;
using System.Collections.Generic;

namespace AeroScenery.Common
{
    public enum ActionSet
    {
        Default,
        Custom
    }

    public class Settings
    {
        public Settings()
        {
            this.OrthophotoSourceSettings = new OrthophotoSourceSettings();
        }

        /// <summary>
        /// Path to aerofly_fs_2_geoconvert.exe. Older settings may still hold the SDK root.
        /// </summary>
        public string AFS2SDKDirectory { get; set; }

        public string AFS2Directory { get; set; }

        public string WorkingDirectory { get; set; }

        public string AeroSceneryDBDirectory { get; set; }

        public OrthophotoSource? OrthophotoSource { get; set; }

        public int? ZoomLevel { get; set; }

        public bool? DownloadImageTiles { get; set; }

        public bool? FixMissingTilesEnable { get; set; }
        public bool? FixMissingTilesProcessing { get; set; }

        public bool? StitchImageTiles { get; set; }

        public bool? GenerateAIDAndTMCFiles { get; set; }

        public bool? RunGeoConvert { get; set; }

        public bool? DownloadOSMDataEnable { get; set; }
        public bool? DownloadOsmData { get; set; }
  
        public bool? DownloadElevationData { get; set; }

        /// <summary>
        /// Built-in elevation converter. Loads the saved GeoTIFF, writes .tth files,
        /// and copies them into the working scenery elevation folder.
        /// </summary>
        public bool? RunBuiltInElevationConverter { get; set; }

        public bool? RunTreesDetection { get; set; }
        public bool? RunTreesDetectionMask { get; set; }
        public bool? RunTreesDetectionDetection { get; set; }
                
        public bool? InstallScenery { get; set; }

        public ActionSet? ActionSet { get; set; }

        public List<int> AFSLevelsToGenerate { get; set; }

        public string UserAgent { get; set; }


        public int? DownloadWaitMs { get; set; }

        public int? DownloadWaitRandomMs { get; set; }

        public int? SimultaneousDownloads { get; set; }

        public int? MaximumStitchedImageSize { get; set; }

        public bool? GeoConvertWriteImagesWithMask { get; set; }

        public bool? GeoConvertWriteRawFiles { get; set; }

        public bool? GeoConvertDoMultipleSmallerRuns { get; set; }

        public bool? GeoConvertUseWrapper { get; set; }

        /// <summary>
        /// True: in-process TTC converter. False: Aerofly FS2 GeoConvert from the SDK.
        /// </summary>
        public bool? UseBuiltInTtcConverter { get; set; }

        /// <summary>
        /// Worker threads for the built-in converter. Null means half the logical processors.
        /// </summary>
        public int? ConverterThreads { get; set; }

        /// <summary>
        /// Built-in converter output. Ignored when using SDK GeoConvert.
        /// 0 = Aerofly FS4 (DXT1), 1 = FSG Android (ETC2), 2 = both.
        /// </summary>
        public int? BuiltInConvertTarget { get; set; }

        public bool? ShowMultipleConcurrentSquaresWarning { get; set; }

        public string USGSUsername { get; set; }
        public string USGSPassword { get; set; }

        public string LinzApiKey { get; set; }

        public string MapboxApiKey { get; set; }
        public string OpenTopographyApiKey { get; set; }
        public string OpenTopographyDataSet { get; set; }
        public string HereWeGoApiKey { get; set; }

        public string CartoDBApiKey { get; set; }

        public int? MapControlLastZoomLevel { get; set;}
        public double? MapControlLastX { get; set; }
        public double? MapControlLastY { get; set; }
        public string MapControlLastMapType { get; set; }
        public bool? ShowAirports { get; set; }
        public double? ShrinkTMCGridSquareCoords { get; set; }
        public string AFS2UserDirectory { get; set; }

        /// <summary>
        /// Folder where FSG Android scenery is assembled for the user to zip as a .tme.
        /// Not the Aerofly FS4 addons path.
        /// </summary>
        public string FsgWorkingDirectory { get; set; }

        public bool? CopySceneryToFsgWorkingFolder { get; set; }

        public string QGISDirectory { get; set; }
        public string GeoTiffElevationMapFilename { get; set; }
        public string AFSSceneryFolder { get; set; }

        // Image procesing
        public bool? EnableImageProcessing { get; set; }
        public int? BrightnessAdjustment { get; set; }
        public int? ContrastAdjustment { get; set; }
        public int? SaturationAdjustment { get; set; }
        public int? SharpnessAdjustment { get; set; }
        public int? RedAdjustment { get; set; }
        public int? GreenAdjustment { get; set; }
        public int? BlueAdjustment { get; set; }
        public double? GammaAdjustment { get; set; }
        public double? BleachAdjustment { get; set; }
        public double? VibranceAdjustment { get; set; }
        public double? SnowGroundCover { get; set; }

        public bool? RemoveAlphaChannelAdjustment { get; set; }

        public bool? WaterMaskingEnable { get; set; }
        public bool? WaterMaskingProcessing { get; set; }
        public int? WaterFadeThresholdDistance { get; set; }
        public int? WaterReplaceThresholdDistance { get; set; }

        public bool? AllowShiftCorrectionEnable { get; set; }
        public bool? AllowShiftCorrectionProcessing { get; set; }
        public int? AllowShiftCorrectionLevel { get; set; }    


        public OrthophotoSourceSettings OrthophotoSourceSettings { get; set; }

    }
}
