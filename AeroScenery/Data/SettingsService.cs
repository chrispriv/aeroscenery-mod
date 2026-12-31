using AeroScenery.AFS2;
using AeroScenery.Common;
using AeroScenery.Controls;
using AeroScenery.Download;
using AeroScenery.OrthophotoSources;
using AeroScenery.OrthoPhotoSources;
using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace AeroScenery.Data
{
    public class SettingsService
    {
        private readonly ILog log = LogManager.GetLogger("AeroScenery");

        private RegistryService registryService;

        private string settingsFilePath;

        public SettingsService()
        {
            this.registryService = new RegistryService();
        }

        public Settings GetSettings()
        {
            Settings settings = null;

            string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            this.settingsFilePath = String.Format("{0}{1}AeroScenery{2}settings.xml", myDocumentsPath, 
                Path.DirectorySeparatorChar, Path.DirectorySeparatorChar);

            if (File.Exists(this.settingsFilePath))
            {
                // We have a settings.xml file so let's try to read it
                try
                {
                    using (var streamReader = new StreamReader(this.settingsFilePath))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(Settings));
                        settings = (Settings)serializer.Deserialize(streamReader);
                    }

                }
                catch (Exception ex)
                {
                    log.Error("Error parsing settings.xml");
                    log.Error(ex.Message);
                    if (ex.InnerException != null)
                    {
                        log.Error(ex.InnerException.Message);

                    }

                    var messageBox = new CustomMessageBox("There was an error reading the AeroScenery settings.xml file.\n" +
                        "If this persists, you can delete the file and let AeroScenery recreate it.",
                        "AeroScenery",
                        MessageBoxIcon.Error);

                    messageBox.ShowDialog();
                }

            }
            else
            {
                // There was no settings.xml. 
                // Do we need to migrate old registry based settings?
                if (registryService.HasRegistrySettings())
                {
                    settings = registryService.GetSettingsLegacy();

                    // Save before we delete the registry key
                    this.SetDefaultSettingsWhereNull(settings);
                    this.SaveSettings(settings);

                    registryService.DeleteRegistrySubKeyTree();
                }
                else
                {
                    settings = new Settings();
                }


            }

            // Any settings that are null will be set to their default value
            this.SetDefaultSettingsWhereNull(settings);
            this.SaveSettings(settings);

            return settings;
        }

        public void SaveSettings(Settings settings)
        {
            try
            {
                using (var streamWriter = new StreamWriter(this.settingsFilePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(Settings));
                    serializer.Serialize(streamWriter, settings);
                }

            }
            catch (Exception ex)
            {
                log.Error("Error saving settings.xml");
                log.Error(ex.Message);
                if (ex.InnerException != null)
                {
                    log.Error(ex.InnerException.Message);

                }

                var messageBox = new CustomMessageBox("There was an error reading the AeroScenery settings.xml file.\n" +
                    "If this persists, you can delete the file and let AeroScenery recreate it.",
                    "AeroScenery",
                    MessageBoxIcon.Error);

                messageBox.ShowDialog();
            }
        }

        public void LogSettings(Settings settings)
        {
            string afsLevelsCsv = "";

            if (settings.AFSLevelsToGenerate.Count > 0)
            {
                afsLevelsCsv = String.Join(",", settings.AFSLevelsToGenerate.Select(x => x.ToString()).ToArray());
            }

            log.Info(String.Format("AFS2SDKDirectory: {0}", settings.AFS2SDKDirectory));
            log.Info(String.Format("AFS2Directory: {0}", settings.AFS2Directory));
            log.Info(String.Format("AFS2UserDirectory: {0}", settings.AFS2UserDirectory));
            log.Info(String.Format("FsgWorkingDirectory: {0}", settings.FsgWorkingDirectory));
            log.Info(String.Format("AFSSceneryFolder: {0}", settings.AFSSceneryFolder));
            log.Info(String.Format("WorkingDirectory: {0}", settings.WorkingDirectory));
            log.Info(String.Format("AeroSceneryDBDirectory: {0}", settings.AeroSceneryDBDirectory));
            log.Info(String.Format("OrthophotoSource: {0}", settings.OrthophotoSource));
            log.Info(String.Format("ZoomLevel: {0}", settings.ZoomLevel));
            log.Info(String.Format("DownloadImageTiles: {0}", settings.DownloadImageTiles));
            log.Info(String.Format("StitchImageTiles: {0}", settings.StitchImageTiles));
            log.Info(String.Format("GenerateAIDAndTMCFiles: {0}", settings.GenerateAIDAndTMCFiles));
            log.Info(String.Format("RunGeoConvert: {0}", settings.RunGeoConvert));
            log.Info(String.Format("RunTreesDetection: {0}", settings.RunTreesDetection));
            log.Info(String.Format("RunTreesDetectionMask: {0}", settings.RunTreesDetectionMask));
            log.Info(String.Format("RunTreesDetectionDetection: {0}", settings.RunTreesDetectionDetection));

            log.Info(String.Format("InstallScenery: {0}", settings.InstallScenery));
            log.Info(String.Format("CopySceneryToFsgWorkingFolder: {0}", settings.CopySceneryToFsgWorkingFolder));
            log.Info(String.Format("ActionSet: {0}", settings.ActionSet));
            log.Info(String.Format("AFSLevelsToGenerate: {0}", afsLevelsCsv));
            log.Info(String.Format("UserAgent: {0}", settings.UserAgent));
            log.Info(String.Format("DownloadWaitMs: {0}", settings.DownloadWaitMs));
            log.Info(String.Format("DownloadWaitRandomMs: {0}", settings.DownloadWaitRandomMs));
            log.Info(String.Format("SimultaneousDownloads: {0}", settings.SimultaneousDownloads));
            log.Info(String.Format("MaximumStitchedImageSize: {0}", settings.MaximumStitchedImageSize));
            log.Info(String.Format("GeoConvertWriteImagesWithMask: {0}", settings.GeoConvertWriteImagesWithMask));
            log.Info(String.Format("GeoConvertWriteRawFiles: {0}", settings.GeoConvertWriteRawFiles));
            log.Info(String.Format("GeoConvertDoMultipleSmallerRuns: {0}", settings.GeoConvertDoMultipleSmallerRuns));
            log.Info(String.Format("UseBuiltInTtcConverter: {0}", settings.UseBuiltInTtcConverter));
            log.Info(String.Format("RunBuiltInElevationConverter: {0}", settings.RunBuiltInElevationConverter));
            log.Info(String.Format("ConverterThreads: {0}", settings.ConverterThreads));
            log.Info(String.Format("BuiltInConvertTarget: {0}", settings.BuiltInConvertTarget));
            log.Info(String.Format("ShowMultipleConcurrentSquaresWarning: {0}", settings.ShowMultipleConcurrentSquaresWarning));
            log.Info(String.Format("WaterMaskingEnable: {0}", settings.WaterMaskingEnable));
            log.Info(String.Format("WaterMaskingProcessing: {0}", settings.WaterMaskingProcessing));
            log.Info(String.Format("AllowShiftCorrectionEnable: {0}", settings.AllowShiftCorrectionEnable));
            log.Info(String.Format("AllowShiftCorrectionProcessing: {0}", settings.AllowShiftCorrectionProcessing));
            log.Info(String.Format("AllowShiftCorrectionLevel: {0}", settings.AllowShiftCorrectionLevel));

            log.Info(String.Format("USGSUsername: {0}", settings.USGSUsername));
            //log.Info(String.Format("USGSPassword: {0}", settings.USGSPassword);
            log.Info(String.Format("MapControlLastMapType: {0}", settings.MapControlLastMapType));
            log.Info(String.Format("ShowAirports: {0}", settings.ShowAirports));

            log.Info(String.Format("MapControlLastZoomLevel: {0}", settings.MapControlLastZoomLevel));
            log.Info(String.Format("MapControlLastX: {0}", settings.MapControlLastX));
            log.Info(String.Format("MapControlLastY: {0}", settings.MapControlLastY));

            log.Info(String.Format("ShrinkTMCGridSquareCoords: {0}", settings.ShrinkTMCGridSquareCoords));

            log.Info(String.Format("EnableImageProcessing: {0}", settings.EnableImageProcessing));
            log.Info(String.Format("BrightnessAdjustment: {0}", settings.BrightnessAdjustment));
            log.Info(String.Format("ContrastAdjustment: {0}", settings.ContrastAdjustment));
            log.Info(String.Format("SaturationAdjustment: {0}", settings.SaturationAdjustment));
            log.Info(String.Format("SharpnessAdjustment: {0}", settings.SharpnessAdjustment));
            log.Info(String.Format("RedAdjustment: {0}", settings.RedAdjustment));
            log.Info(String.Format("GreenAdjustment: {0}", settings.GreenAdjustment));
            log.Info(String.Format("BlueAdjustment: {0}", settings.BlueAdjustment));
            log.Info(String.Format("GammaAdjustment: {0}", settings.GammaAdjustment));
            log.Info(String.Format("BleachAdjustment: {0}", settings.BleachAdjustment));
            log.Info(String.Format("VibranceAdjustment: {0}", settings.VibranceAdjustment));
            log.Info(String.Format("SnowGroundCover: {0}", settings.SnowGroundCover));
            log.Info(String.Format("RemoveAlphaChannelAdjustment: {0}", settings.RemoveAlphaChannelAdjustment));

        }

        private void SetDefaultSettingsWhereNull(Settings settings)
        {
            log.Info("Setting default settings");

            if (settings.ActionSet == null)
                settings.ActionSet = ActionSet.Default;

            if (settings.DownloadImageTiles == null)
                settings.DownloadImageTiles = true;

            if (settings.StitchImageTiles == null)
                settings.StitchImageTiles = false;

            if (settings.GenerateAIDAndTMCFiles == null)
                settings.GenerateAIDAndTMCFiles = false;

            if (settings.RunGeoConvert == null)
                settings.RunGeoConvert = false;

            if (settings.RunTreesDetection == null)
                settings.RunTreesDetection = false;

            if (settings.RunTreesDetectionMask == null)
                settings.RunTreesDetectionMask = false;

            if (settings.RunTreesDetectionDetection == null)
                settings.RunTreesDetectionDetection = false;

            if (settings.InstallScenery == null)
                settings.InstallScenery = false;

            if (settings.OrthophotoSource == null)
                settings.OrthophotoSource = OrthophotoSource.Bing;

            if (settings.ZoomLevel == null)
                settings.ZoomLevel = 15;

            if (settings.AFSLevelsToGenerate == null)
            {
                settings.AFSLevelsToGenerate = new List<int>();
                settings.AFSLevelsToGenerate.Add(9);
                settings.AFSLevelsToGenerate.Add(10);
                settings.AFSLevelsToGenerate.Add(11);
                settings.AFSLevelsToGenerate.Add(12);
                //settings.AFSLevelsToGenerate.Add(14);
            }

            // HTTP User-Agent sent with image-tile requests.
            settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/60.0.3112.113 Safari/537.36";
            //settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.85 Safari/537.36 Edg/90.0.818.46";
            //settings.UserAgent = "Mozilla / 5.0(Windows NT 10.0; Win64; x64) AppleWebKit / 537.36(KHTML, like Gecko) Chrome / 42.0.2311.135 Safari / 537.36 Edge / 12.246";
            //settings.UserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)";

            if (settings.UserAgent == null)
                settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/60.0.3112.113 Safari/537.36";

            if (settings.DownloadWaitMs == null)
                settings.DownloadWaitMs = 10;

            if (settings.DownloadWaitRandomMs == null)
                settings.DownloadWaitRandomMs = 3;

            if (settings.SimultaneousDownloads == null)
                settings.SimultaneousDownloads = 8;

            if (settings.SimultaneousDownloads < 1)
                settings.SimultaneousDownloads = 1;

            if (settings.SimultaneousDownloads > DownloadManager.MaxSimultaneousDownloads)
                settings.SimultaneousDownloads = DownloadManager.MaxSimultaneousDownloads;

            if (settings.AFS2SDKDirectory == null)
                settings.AFS2SDKDirectory = "";

            if (settings.AFS2Directory == null)
                settings.AFS2Directory = "";

            if (settings.AeroSceneryDBDirectory == null)
            {
                string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string aeroSceneryDBDirectoryPath = myDocumentsPath + @"\AeroScenery\database\";


                if (!Directory.Exists(aeroSceneryDBDirectoryPath))
                {
                    Directory.CreateDirectory(aeroSceneryDBDirectoryPath);
                }

                settings.AeroSceneryDBDirectory = aeroSceneryDBDirectoryPath;

            }

            if (settings.WorkingDirectory == null)
            {
                string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                // Create the Aerofly DB & working directory
                string aeroSceneryWorkingDirectoryPath = myDocumentsPath + @"\AeroScenery\working\";

                if (!Directory.Exists(aeroSceneryWorkingDirectoryPath))
                {
                    Directory.CreateDirectory(aeroSceneryWorkingDirectoryPath);
                }
                settings.WorkingDirectory = aeroSceneryWorkingDirectoryPath;
            }

            OurAirportsImporter.GetCsvDirectory();

            if ((settings.AFSSceneryFolder == null) || (settings.AFSSceneryFolder == ""))
                settings.AFSSceneryFolder = "myscenery\\";

            if ((settings.MaximumStitchedImageSize == null) || (settings.MaximumStitchedImageSize == 0))
                settings.MaximumStitchedImageSize = 66;

            if (settings.GeoConvertWriteImagesWithMask == null)
                settings.GeoConvertWriteImagesWithMask = true;

            if (settings.GeoConvertWriteRawFiles == null)
                settings.GeoConvertWriteRawFiles = true;

            if (settings.GeoConvertDoMultipleSmallerRuns == null)
                settings.GeoConvertDoMultipleSmallerRuns = false;

            if (settings.GeoConvertUseWrapper == null)
                settings.GeoConvertUseWrapper = true;

            if (settings.UseBuiltInTtcConverter == null)
                settings.UseBuiltInTtcConverter = true;

            if (settings.ConverterThreads == null || settings.ConverterThreads < 1)
                settings.ConverterThreads = TtcConverter.DefaultThreads();

            if (settings.BuiltInConvertTarget == null
                || settings.BuiltInConvertTarget < 0
                || settings.BuiltInConvertTarget > 2)
            {
                settings.BuiltInConvertTarget = 0;
            }

            int maxConverterThreads = Math.Max(1, Environment.ProcessorCount);
            if (settings.ConverterThreads > maxConverterThreads)
                settings.ConverterThreads = maxConverterThreads;

            if (settings.ShowMultipleConcurrentSquaresWarning == null)
                settings.ShowMultipleConcurrentSquaresWarning = true;

            if (settings.USGSUsername == null)
                settings.USGSUsername = "";

            if (settings.USGSPassword == null)
                settings.USGSPassword = "";

            if (settings.LinzApiKey == null)
                settings.LinzApiKey = "";

            if (settings.MapboxApiKey == null)
                settings.MapboxApiKey = "";
            
            if (settings.OpenTopographyApiKey == null)
                settings.OpenTopographyApiKey = "";
            if (settings.OpenTopographyDataSet == null)
                settings.OpenTopographyDataSet = "";

            if (settings.HereWeGoApiKey == null)
                settings.HereWeGoApiKey = "";

            if (settings.CartoDBApiKey == null)
                settings.CartoDBApiKey = "";

            if (settings.MapControlLastZoomLevel == null)
                settings.MapControlLastZoomLevel = 3;

            if (settings.MapControlLastX == null)
                settings.MapControlLastX = 0;

            if (settings.MapControlLastY == null)
                settings.MapControlLastY = 0;

            if (settings.MapControlLastMapType == null)
                settings.MapControlLastMapType = "GoogleHybridMap";


            if (settings.ShowAirports == null)
                settings.ShowAirports = false;

            if (settings.ShrinkTMCGridSquareCoords == null)
                settings.ShrinkTMCGridSquareCoords = 0.01;

            if (string.IsNullOrEmpty(settings.AFS2UserDirectory))
                settings.AFS2UserDirectory = DirectoryHelper.DefaultFs4InstallDirectory();

            if (settings.FsgWorkingDirectory == null)
                settings.FsgWorkingDirectory = "";

            if (settings.CopySceneryToFsgWorkingFolder == null)
                settings.CopySceneryToFsgWorkingFolder = false;

            if (settings.EnableImageProcessing == null)
                settings.EnableImageProcessing = false;

            if (settings.BrightnessAdjustment == null)
                settings.BrightnessAdjustment = 0;
            settings.BrightnessAdjustment = Clamp(settings.BrightnessAdjustment.Value, -50, 50);

            if (settings.ContrastAdjustment == null)
                settings.ContrastAdjustment = 0;
            settings.ContrastAdjustment = Clamp(settings.ContrastAdjustment.Value, -50, 50);

            if (settings.SaturationAdjustment == null)
                settings.SaturationAdjustment = 0;
            settings.SaturationAdjustment = Clamp(settings.SaturationAdjustment.Value, -50, 50);

            if (settings.SharpnessAdjustment == null)
                settings.SharpnessAdjustment = 0;
            settings.SharpnessAdjustment = Clamp(settings.SharpnessAdjustment.Value, 0, 10);

            if (settings.RedAdjustment == null)
                settings.RedAdjustment = 0;
            settings.RedAdjustment = Clamp(settings.RedAdjustment.Value, -20, 20);

            if (settings.GreenAdjustment == null)
                settings.GreenAdjustment = 0;
            settings.GreenAdjustment = Clamp(settings.GreenAdjustment.Value, -20, 20);

            if (settings.BlueAdjustment == null)
                settings.BlueAdjustment = 0;
            settings.BlueAdjustment = Clamp(settings.BlueAdjustment.Value, -20, 20);

            if (settings.GammaAdjustment == null)
                settings.GammaAdjustment = 1.0;
            settings.GammaAdjustment = Clamp(settings.GammaAdjustment.Value, 0.5, 2.0);

            if (settings.BleachAdjustment == null)
                settings.BleachAdjustment = 0.0;
            settings.BleachAdjustment = Clamp(settings.BleachAdjustment.Value, 0.0, 1.0);

            if (settings.VibranceAdjustment == null)
                settings.VibranceAdjustment = 0.0;
            settings.VibranceAdjustment = Clamp(settings.VibranceAdjustment.Value, -1.0, 1.0);

            if (settings.SnowGroundCover == null)
                settings.SnowGroundCover = 0.0;
            settings.SnowGroundCover = Clamp(settings.SnowGroundCover.Value, 0.0, 3.0);

            if (settings.RemoveAlphaChannelAdjustment == null)
                settings.RemoveAlphaChannelAdjustment = false;

            if (settings.OrthophotoSourceSettings.GM_OrthophotoSourceUrlTemplate == null)
                settings.OrthophotoSourceSettings.GM_OrthophotoSourceUrlTemplate = GoogleOrthophotoSource.DefaultUrlTemplate;

            if (settings.OrthophotoSourceSettings.BN_OrthophotoSourceUrlTemplate == null)
                settings.OrthophotoSourceSettings.BN_OrthophotoSourceUrlTemplate = BingOrthophotoSource.DefaultUrlTemplate;

            if (settings.FixMissingTilesEnable == null)
                settings.FixMissingTilesEnable = false;
            if (settings.FixMissingTilesProcessing == null)
                settings.FixMissingTilesProcessing = false;

            if (settings.DownloadOSMDataEnable == null)
                settings.DownloadOSMDataEnable = false;

            if (settings.DownloadOsmData == null)
                settings.DownloadOsmData = false;

            if (settings.DownloadElevationData == null)
                settings.DownloadElevationData = false;

            if (settings.RunBuiltInElevationConverter == null)
                settings.RunBuiltInElevationConverter = false;

            if (settings.WaterMaskingEnable == null)
                settings.WaterMaskingEnable = false;
            if (settings.WaterMaskingProcessing == null)
                settings.WaterMaskingProcessing = false;
            if (settings.WaterFadeThresholdDistance == null)
                settings.WaterFadeThresholdDistance = 2;
            if (settings.WaterReplaceThresholdDistance == null)
                settings.WaterReplaceThresholdDistance = 5;

            if (settings.AllowShiftCorrectionEnable == null)
                settings.AllowShiftCorrectionEnable = false;
            if (settings.AllowShiftCorrectionProcessing == null)
                settings.AllowShiftCorrectionProcessing = false;
            if (settings.AllowShiftCorrectionLevel == null)
                settings.AllowShiftCorrectionLevel = 0;

        }

        public void CheckConfiguredDirectories(Settings settings)
            {
                string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (!Directory.Exists(settings.AeroSceneryDBDirectory))
                {
                    string aeroSceneryDBDirectoryPath = myDocumentsPath + @"\AeroScenery\database\";

                    if (!Directory.Exists(aeroSceneryDBDirectoryPath))
                    {
                        Directory.CreateDirectory(aeroSceneryDBDirectoryPath);
                    }

                    settings.AeroSceneryDBDirectory = aeroSceneryDBDirectoryPath;

                    var messageBox = new CustomMessageBox("The configured AeroScenery database directory does not exist. It will be reset to " + aeroSceneryDBDirectoryPath + ".",
                        "AeroScenery",
                        MessageBoxIcon.Warning);

                    messageBox.ShowDialog();
                }

                if (!Directory.Exists(Path.Combine(settings.AeroSceneryDBDirectory, "elevation")))
                {
                    Directory.CreateDirectory(Path.Combine(settings.AeroSceneryDBDirectory, "elevation"));
                }

                OurAirportsImporter.GetCsvDirectory();

                if (!Directory.Exists(settings.WorkingDirectory))
                {
                    string aeroSceneryWorkingDirectoryPath = myDocumentsPath + @"\AeroScenery\working\";

                    if (!Directory.Exists(aeroSceneryWorkingDirectoryPath))
                    {
                        Directory.CreateDirectory(aeroSceneryWorkingDirectoryPath);
                    }

                    settings.WorkingDirectory = aeroSceneryWorkingDirectoryPath;


                    var messageBox = new CustomMessageBox("The configured AeroScenery working directory does not exist. It will be reset to " + aeroSceneryWorkingDirectoryPath + ".",
                        "AeroScenery",
                        MessageBoxIcon.Warning);

                    messageBox.ShowDialog();
                }

                if (!string.IsNullOrEmpty(settings.AFS2SDKDirectory))
                {
                    string geoConvertExe = GeoConvertSdkPath.NormalizeToExe(settings.AFS2SDKDirectory);
                    if (!File.Exists(geoConvertExe))
                    {
                        settings.AFS2SDKDirectory = "";

                        var messageBox = new CustomMessageBox("The configured aerofly_fs_2_geoconvert.exe path does not exist. It will be reset as blank.",
                            "AeroScenery",
                            MessageBoxIcon.Warning);

                        messageBox.ShowDialog();
                    }
                    else
                    {
                        settings.AFS2SDKDirectory = geoConvertExe;
                    }
                }

                this.SaveSettings(settings);
            }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

    }
}
