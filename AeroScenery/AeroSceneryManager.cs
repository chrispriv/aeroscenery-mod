using AeroScenery.AFS2;
using AeroScenery.Common;
using AeroScenery.Controls;
using AeroScenery.Data;
using AeroScenery.Data.Mappers;
using AeroScenery.Data.Models;
using AeroScenery.Download;
using AeroScenery.Extensions.Models;
using AeroScenery.Extensions.Services;
using AeroScenery.ImageProcessing;
using AeroScenery.OrthophotoSources;
using AeroScenery.OrthophotoSources.Japan;
using AeroScenery.OrthophotoSources.NewZealand;
using AeroScenery.OrthophotoSources.Norway;
using AeroScenery.OrthophotoSources.Spain;
using AeroScenery.OrthophotoSources.Sweden;
using AeroScenery.OrthophotoSources.Switzerland;
using AeroScenery.OrthophotoSources.UnitedStates;
using AeroScenery.OrthoPhotoSources;
using log4net;
using MaxRev.Gdal.Core;
using OSGeo.GDAL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AeroScenery
{
    public class AeroSceneryManager
    {
        private MainForm mainForm;

        private BingOrthophotoSource bingOrthophotoSource;
        private GoogleOrthophotoSource googleOrthophotoSource;
        private USGSOrthophotoSource usgsOrthophotoSource;
        private GSIOrthophotoSource gsiOrthophotoSource;
        private LinzOrthophotoSource linzOrthophotoSource;
        private NorgeBilderOrthophotoSource norgeBilderOrthophotoSource;
        private IDEIBOrthophotoSource ideibOrthophotoSource;
        private IGNOrthophotoSource ignOrthophotoSource;
        private LantmaterietOrthophotoSource lantmaterietOrthophotoSource;
        private GeoportalOrthophotoSource geoportalOrthophotoSource;
        private ArcGISOrthophotoSource arcGISOrthophotoSource;
        private EsriClarityOrthophotoSource esriClarityOrthophotoSource;
        private AmapOrthophotoSource amapOrthophotoSource;
        private TencentOrthophotoSource tencentOrthophotoSource;
        private HittaOrthophotoSource hittaOrthophotoSource;
        private HereWeGoOrthophotoSource hereWeGoOrthophotoSource;
        private GuleSiderOrthophotoSource guleSiderOrthophotoSource;
        private MapboxOrthophotoSource mapboxOrthophotoSource;
        private GoogleOrthomapSource googleOrthomapSource;
        private GoogleOrthoroadmapSource googleOrthoroadmapSource;
        private OSMMapsOrthomapSource osmMapsOrthomapSource;
        private CartoDBLightOrthomapSource cartoDBLightOrthomapSource;

        private DownloadManager downloadManager;

        private GeoConvertManager geoConvertManager;
        private TtcConverterManager ttcConverterManager;

        private bool UseBuiltInTtcConverter
        {
            get { return this.settings.UseBuiltInTtcConverter.GetValueOrDefault(true); }
        }
        private TerrainData _terrainData;

        //private DownloadFailedForm downloadFailedForm;

        private TileStitcher tileStitcher;

        private static AeroSceneryManager aeroSceneryManager;

        private ImageTileService imageTileService;

        private Common.Settings settings;

        private SettingsService settingsService;

        private IDataRepository dataRepository;

        private GridSquareMapper gridSquareMapper;

        private AFSFileGenerator afsFileGenerator;

        private List<ImageTile> imageTiles;
        private readonly ILog log = LogManager.GetLogger("AeroScenery");
        private string version;
        private int incrementalVersion;

        // Overall download progress is the sum of all workers, not the fastest worker.
        private readonly int[] downloadThreadFilesDownloaded = new int[DownloadManager.MaxSimultaneousDownloads];
        private readonly int[] downloadThreadFilesTotal = new int[DownloadManager.MaxSimultaneousDownloads];

        public AeroSceneryManager()
        {
            downloadManager = new DownloadManager();
            geoConvertManager = new GeoConvertManager();
            ttcConverterManager = new TtcConverterManager();
            imageTileService = new ImageTileService();
            tileStitcher = new TileStitcher();
            settingsService = new SettingsService();
            gridSquareMapper = new GridSquareMapper();
            afsFileGenerator = new AFSFileGenerator();
            dataRepository = new SqlLiteDataRepository();

            imageTiles = null;
            version = ".1.1.3 DEVL m by @chrispriv";
            incrementalVersion = 13;
        }

        public Settings Settings
        {
            get
            {
                return this.settings;
            }
        }

        public string Version
        {
            get
            {
                return this.version;
            }
        }

        public int IncrementalVersion
        {
            get
            {
                return this.incrementalVersion;
            }
        }

        public static AeroSceneryManager Instance
        {
            get
            {
                if (AeroSceneryManager.aeroSceneryManager == null)
                {
                    aeroSceneryManager = new AeroSceneryManager();
                }

                return aeroSceneryManager;
            }
        }

        public bool ActionsAreRunning
        {
            get { return this.mainForm != null && this.mainForm.ActionsRunning; }
        }

        public void Initialize()
        {
            // Create settings if required and read them
            this.settings = settingsService.GetSettings();
            settingsService.LogSettings(this.settings);
            settingsService.CheckConfiguredDirectories(this.settings);

            this.dataRepository.Settings = settings;
            this.dataRepository.UpgradeDatabase();

            bingOrthophotoSource = new BingOrthophotoSource(settings.OrthophotoSourceSettings.BN_OrthophotoSourceUrlTemplate);
            googleOrthophotoSource = new GoogleOrthophotoSource(settings.OrthophotoSourceSettings.GM_OrthophotoSourceUrlTemplate);
            usgsOrthophotoSource = new USGSOrthophotoSource();
            gsiOrthophotoSource = new GSIOrthophotoSource();
            linzOrthophotoSource = new LinzOrthophotoSource();
            norgeBilderOrthophotoSource = new NorgeBilderOrthophotoSource();
            ideibOrthophotoSource = new IDEIBOrthophotoSource();
            ignOrthophotoSource = new IGNOrthophotoSource();
            lantmaterietOrthophotoSource = new LantmaterietOrthophotoSource();
            geoportalOrthophotoSource = new GeoportalOrthophotoSource();
            arcGISOrthophotoSource = new ArcGISOrthophotoSource();
            esriClarityOrthophotoSource = new EsriClarityOrthophotoSource();
            amapOrthophotoSource = new AmapOrthophotoSource();
            tencentOrthophotoSource = new TencentOrthophotoSource();
            hittaOrthophotoSource = new HittaOrthophotoSource();
            hereWeGoOrthophotoSource = new HereWeGoOrthophotoSource();
            guleSiderOrthophotoSource = new GuleSiderOrthophotoSource();
            mapboxOrthophotoSource = new MapboxOrthophotoSource();
            googleOrthomapSource = new GoogleOrthomapSource(); 
            googleOrthoroadmapSource = new GoogleOrthoroadmapSource(); 
            osmMapsOrthomapSource = new OSMMapsOrthomapSource();
            cartoDBLightOrthomapSource = new CartoDBLightOrthomapSource();

            this.mainForm = new MainForm();
            this.mainForm.StartStopClicked += async (sender, eventArgs) =>
            {
                // Bug fix: Adding a delay for Start & Stops reduces the occurrence of an unhandled error when stopping the download (bug appears since the number of download threads has been increased from 4 to 8)
                await Task.Delay(600);

                if (this.mainForm.ActionsRunning)
                {

                    bool installFs4 = this.mainForm.InstallSceneryForFs4IsApplicable()
                        && this.settings.InstallScenery.GetValueOrDefault(false);
                    bool copyFsg = this.mainForm.CopySceneryToFsgIsApplicable()
                        && this.settings.CopySceneryToFsgWorkingFolder.GetValueOrDefault(false);

                    if (installFs4 || copyFsg)
                    {
                        string message = "AeroScenery waits for the conversion process to finish and then installs the scenery automatically.\n";
                        message += "Any existing files in the same destination folder will be overwritten.\n";
                        message += "...\n";

                        if (installFs4)
                        {
                            string fs4Directory = DirectoryHelper.FindAFSSceneryInstallDirectory(this.settings)
                                ?? "(FS4 scenery folder not set)";
                            message += "FS4 install: " + fs4Directory + "\n";
                        }

                        if (copyFsg)
                        {
                            string fsgDirectory = DirectoryHelper.GetFsgSceneryCopyDirectoryPath(this.settings)
                                ?? "(FSG working folder not set)";
                            message += "FSG copy: " + fsgDirectory + "\n";
                        }

                        var messageBox = new CustomMessageBox(message,
                            "AeroScenery",
                            MessageBoxIcon.Question);

                        messageBox.SetButtons(
                            new string[] { "OK", "Cancel" },
                            new DialogResult[] { DialogResult.OK, DialogResult.Cancel });

                        var result = messageBox.ShowDialog();

                        if (result != DialogResult.OK)
                        {
                            this.mainForm.ActionsRunning = false;
                            this.mainForm.ActionsComplete();
                            return;
                        }
                    }

                    // Bug fix: Sometimes it's still occured, than even mainForm.ActionRunning value is false download will starts instead of stops!?! Handle this critical exception to to avoid an abort of the app (is there a nother approach?)  
                    try
                    {
                        await StartSceneryGenerationProcessAsync(sender, eventArgs);
                    }
                    catch (Exception ex)
                    {
                        log.Error("Scenery generation stopped with an error after the start confirmation.", ex);
                        StopSceneryGenerationProcess(sender, eventArgs);
                        this.mainForm.ActionsComplete();
                    }

                }
                else
                {
                    StopSceneryGenerationProcess(sender, eventArgs);
                }
            };

            this.mainForm.ResetGridSquare += (sender, name) =>
            {
                this.ResetGridSquare(name);
            };

            this.mainForm.Initialize();
            Application.Run(this.mainForm);

        }


        private string GetTileDownloadDirectory(string afsGridSquareDirectory)
        {
            var tileDownloadDirectory = afsGridSquareDirectory;

            switch (this.settings.OrthophotoSource)
            {
                case OrthophotoSource.Bing:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.Bing);
                    break;
                case OrthophotoSource.Google:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.Google);
                    break;
                case OrthophotoSource.ArcGIS:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.ArcGIS);
                    break;
                case OrthophotoSource.EsriClarity:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.EsriClarity);
                    break;
                case OrthophotoSource.Amap:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.Amap);
                    break;
                case OrthophotoSource.Tencent:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.Tencent);
                    break;
                case OrthophotoSource.US_USGS:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.US_USGS);
                    break;
                case OrthophotoSource.NZ_Linz:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.NZ_Linz);
                    break;
                case OrthophotoSource.ES_IDEIB:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.ES_IDEIB);
                    break;
                case OrthophotoSource.CH_Geoportal:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.CH_Geoportal);
                    break;
                case OrthophotoSource.NO_NorgeBilder:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.NO_NorgeBilder);
                    break;
                case OrthophotoSource.SE_Lantmateriet:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.SE_Lantmateriet);
                    break;
                case OrthophotoSource.ES_IGN:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.ES_IGN);
                    break;
                case OrthophotoSource.JP_GSI:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.JP_GSI);
                    break;
                case OrthophotoSource.SE_Hitta:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.SE_Hitta);
                    break;
                case OrthophotoSource.HereWeGo:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.HereWeGo);
                    break;
                case OrthophotoSource.NO_GuleSider:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.NO_GuleSider);
                    break;
                case OrthophotoSource.Mapbox:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.Mapbox);
                    break;
                case OrthophotoSource.GoogleMaps:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.GoogleMaps);
                    break;
                case OrthophotoSource.GoogleRoads:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.GoogleRoads);
                    break;
                case OrthophotoSource.OSMMaps:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.OSMMaps);
                    break;
                case OrthophotoSource.CartoDBLight:
                    tileDownloadDirectory += String.Format("\\{0}\\", OrthophotoSourceDirectoryName.CartoDBLight);
                    break;
            }

            return tileDownloadDirectory;
        }

        public void StopSceneryGenerationProcess(object sender, EventArgs e)
        {
            downloadManager.StopDownloads();

            if (this.imageTiles != null)
            {
                this.imageTiles.Clear();
                this.imageTiles = null;
                System.GC.Collect();
            }

        }

        private void ActionsComplete()
        {
            this.mainForm.ActionsComplete();

            if (this.imageTiles != null)
            {
                this.imageTiles.Clear();
                this.imageTiles = null;
                System.GC.Collect();
            }

        }


        public async Task StartSceneryGenerationProcessAsync(object sender, EventArgs e)
        {
            try
            {
                this.mainForm.StartElapsedClock();

                // Set settings on orthophoto sources
                this.linzOrthophotoSource.ApiKey = settings.LinzApiKey;
                this.mapboxOrthophotoSource.ApiKey = settings.MapboxApiKey;
                this.hereWeGoOrthophotoSource.ApiKey = settings.HereWeGoApiKey;
                this.cartoDBLightOrthomapSource.ApiKey = settings.CartoDBApiKey;

                double selectedTilesEastLongitude = -180;
                double selectedTilesWestLongitude = 180;
                double selectedTilesNorthLatitude = -90;
                double selectedTilesSouthLatitude = 90;

                int i = 0;
                foreach (AFS2GridSquare afs2GridSquare in this.mainForm.SelectedAFS2GridSquares.Values.Select(x => x.AFS2GridSquare))
                {
                    var currentGrideSquareMessage = String.Format("Working on AFS Grid Square {0} of {1}", i + 1, this.mainForm.SelectedAFS2GridSquares.Count());
                    this.mainForm.UpdateParentTaskLabel(currentGrideSquareMessage);
                    await Task.Delay(50);
                    log.Info(currentGrideSquareMessage);

                    // Determine maximum coverage of all selected tiles/area (actually not needed anymore)
                    if (selectedTilesEastLongitude < afs2GridSquare.EastLongitude) { selectedTilesEastLongitude = afs2GridSquare.EastLongitude; }
                    if (selectedTilesWestLongitude > afs2GridSquare.WestLongitude) { selectedTilesWestLongitude = afs2GridSquare.WestLongitude; }
                    if (selectedTilesNorthLatitude < afs2GridSquare.NorthLatitude) { selectedTilesNorthLatitude = afs2GridSquare.NorthLatitude; }
                    if (selectedTilesSouthLatitude > afs2GridSquare.SouthLatitude) { selectedTilesSouthLatitude = afs2GridSquare.SouthLatitude; }

                    // If Action Running Check at the level of tiles check and create the working folders and subfolders (not done if only "Downlaod Elevation Data (30m) for selected area" selected) 
                    var afsGridSquareDirectory = this.settings.WorkingDirectory + afs2GridSquare.Name;

                    var tileDownloadDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"\";
                    var stitchedTilesDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-stitched\";

                    // Carto/OSM mask tiles live under c-mask so they never overwrite the orthophoto download.
                    var afsGridSquareDirectoryMask = this.settings.WorkingDirectory + afs2GridSquare.Name;

                    var tileDownloadDirectoryMask = afsGridSquareDirectoryMask + @"\c-mask\" + this.settings.ZoomLevel + @"\";
                    var stitchedTilesDirectoryMask = afsGridSquareDirectoryMask + @"\c-mask\" + +this.settings.ZoomLevel + @"-stitched\";

                    // 1.
                    // Download of the masking images for Trees Detection if Mask Image or Water Masking on stiched images is selected (both optional) by overriding the image tiles of the orthophoto source
                    // (do this new as first step, so that the images are available for optional water masking after stiching)
                    if (((this.Settings.RunTreesDetectionMask.GetValueOrDefault(false) && this.Settings.RunTreesDetection.GetValueOrDefault(false)) || this.Settings.WaterMaskingProcessing.GetValueOrDefault(false)) && this.mainForm.ActionsRunning)
                    {
                        await this.EnsureCartoMaskImagesAsync(afs2GridSquare, tileDownloadDirectoryMask, stitchedTilesDirectoryMask);
                    }

                    // 2.Download of the image tiles
                    // Download of the image tiles for the orthophoto source selected in the settings
                    if ((this.Settings.DownloadImageTiles.GetValueOrDefault(false)
                        || this.Settings.FixMissingTilesProcessing.GetValueOrDefault(false)
                        || this.Settings.StitchImageTiles.GetValueOrDefault(false)
                        || this.Settings.GenerateAIDAndTMCFiles.GetValueOrDefault(false)
                        || this.Settings.RunGeoConvert.GetValueOrDefault(false)
                        || this.Settings.RunTreesDetection.GetValueOrDefault(false))
                        && this.mainForm.ActionsRunning) 
                    {
                        // Do we have a directory for this afs grid square in our working directory?
                        if (!Directory.Exists(this.settings.WorkingDirectory + afs2GridSquare.Name))
                        {
                            Directory.CreateDirectory(this.settings.WorkingDirectory + afs2GridSquare.Name);
                        }

                        // The zoom download folder is created only by Download Image Tiles.
                        // Stitch and later steps must not leave an empty ## folder behind.

                        if (!Directory.Exists(stitchedTilesDirectory))
                        {
                            Directory.CreateDirectory(stitchedTilesDirectory);
                        }
                    }

                    // Download Image Tiles
                    if (this.Settings.DownloadImageTiles.Value && this.mainForm.ActionsRunning)
                    {
                        if (!Directory.Exists(tileDownloadDirectory))
                        {
                            Directory.CreateDirectory(tileDownloadDirectory);
                        }

                        this.mainForm.UpdateChildTaskLabel($"Calculating Image Tiles To Download");
                        log.Info("Calculating Image Tiles To Download");

                        GenericOrthophotoSource orthophotoSourceInstance = null;

                        var imageTilesTask = Task.Run(() => {

                            // Get a list of all the image tiles we need to download
                            switch (settings.OrthophotoSource)
                            {
                                case OrthophotoSource.Bing:
                                    imageTiles = bingOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = bingOrthophotoSource;
                                    break;
                                case OrthophotoSource.Google:
                                    imageTiles = googleOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = googleOrthophotoSource;
                                    break;
                                case OrthophotoSource.ArcGIS:
                                    imageTiles = arcGISOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = arcGISOrthophotoSource;
                                    break;
                                case OrthophotoSource.EsriClarity:
                                    imageTiles = esriClarityOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = esriClarityOrthophotoSource;
                                    break;
                                case OrthophotoSource.Amap:
                                    imageTiles = amapOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = amapOrthophotoSource;
                                    break;
                                case OrthophotoSource.Tencent:
                                    imageTiles = tencentOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = tencentOrthophotoSource;
                                    break;
                                case OrthophotoSource.US_USGS:
                                    imageTiles = usgsOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = usgsOrthophotoSource;
                                    break;
                                case OrthophotoSource.NZ_Linz:
                                    imageTiles = linzOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = linzOrthophotoSource;
                                    break;
                                case OrthophotoSource.ES_IDEIB:
                                    imageTiles = ideibOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = ideibOrthophotoSource;
                                    break;
                                case OrthophotoSource.CH_Geoportal:
                                    imageTiles = geoportalOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = geoportalOrthophotoSource;
                                    break;
                                case OrthophotoSource.NO_NorgeBilder:
                                    imageTiles = norgeBilderOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = norgeBilderOrthophotoSource;
                                    break;
                                case OrthophotoSource.SE_Lantmateriet:
                                    imageTiles = lantmaterietOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = lantmaterietOrthophotoSource;
                                    break;
                                case OrthophotoSource.ES_IGN:
                                    imageTiles = ignOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = ignOrthophotoSource;
                                    break;
                                case OrthophotoSource.JP_GSI:
                                    imageTiles = gsiOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = gsiOrthophotoSource;
                                    break;
                                case OrthophotoSource.SE_Hitta:
                                    imageTiles = hittaOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = hittaOrthophotoSource;
                                    break;
                                case OrthophotoSource.HereWeGo:
                                    imageTiles = hereWeGoOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = hereWeGoOrthophotoSource;
                                    break;
                                case OrthophotoSource.NO_GuleSider:
                                    imageTiles = guleSiderOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = guleSiderOrthophotoSource;
                                    break;
                                case OrthophotoSource.Mapbox:
                                    imageTiles = mapboxOrthophotoSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = mapboxOrthophotoSource;
                                    break;
                                case OrthophotoSource.GoogleMaps:
                                    imageTiles = googleOrthomapSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = googleOrthomapSource;
                                    break;
                                case OrthophotoSource.GoogleRoads:
                                    imageTiles = googleOrthoroadmapSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = googleOrthoroadmapSource;
                                    break;
                                case OrthophotoSource.OSMMaps:
                                    imageTiles = osmMapsOrthomapSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = osmMapsOrthomapSource;
                                    break;
                                case OrthophotoSource.CartoDBLight:
                                    imageTiles = cartoDBLightOrthomapSource.ImageTilesForGridSquares(afs2GridSquare, settings.ZoomLevel.Value);
                                    orthophotoSourceInstance = cartoDBLightOrthomapSource;
                                    break;
                            }
                        });

                        await imageTilesTask;

                        this.mainForm.UpdateChildTaskLabel($"Downloading Image Tiles");
                        log.Info("Downloading Image Tiles");

                        // Capture the progress of each thread
                        var downloadThreadProgress = new Progress<DownloadThreadProgress>();
                        downloadThreadProgress.ProgressChanged += DownloadThreadProgress_ProgressChanged;
                        this.ResetDownloadThreadProgressTotals();

                        // Send the image tiles to the download manager
                        await downloadManager.DownloadImageTiles(settings.OrthophotoSource.Value, imageTiles, downloadThreadProgress, tileDownloadDirectory, orthophotoSourceInstance, Convert.ToInt16(settings.SimultaneousDownloads));

                        // Only finalise if we weren't cancelled
                        if (this.mainForm.ActionsRunning)
                        {
                            var existingGridSquare = this.dataRepository.FindGridSquare(afs2GridSquare.Name);

                            if (existingGridSquare == null)
                            {
                                this.dataRepository.CreateGridSquare(this.gridSquareMapper.ToModel(afs2GridSquare));
                                this.mainForm.AddDownloadedGridSquare(afs2GridSquare);
                            }
                            //MOD_k
                            else if (existingGridSquare.ElevationDownloaded == 1 || existingGridSquare.Fixed == 0)
                            {
                                existingGridSquare.Fixed = 1;
                                dataRepository.UpdateGridSquare(existingGridSquare);
                                this.mainForm.PromoteElevationOnlySquareToDownloaded(afs2GridSquare);
                            }
                        }

                    }

                    // Check & Fix missing Image Tiles using a PS1 PowerShell-Script (PowerSell-Script has been written before, as a part of DownloadMagaer-Process)
                    if (this.Settings.FixMissingTilesProcessing.Value && this.mainForm.ActionsRunning) 
                    {
                        if (!Directory.Exists(tileDownloadDirectory) || !File.Exists(tileDownloadDirectory + "_imagetiles_download_catalog.ps1"))
                        {
                            log.WarnFormat("Downloaded image tiles are missing for grid square {0} in {1}. Fix missing tiles was skipped.", afs2GridSquare.Name, tileDownloadDirectory);
                        }
                        else
                        {
                        log.Info("Check & Fix missing Image Tiles using a PS1 PowerShell-Script");
                        var proc = new Process
                        {
                        StartInfo = new ProcessStartInfo
                            {
                                FileName = @"powershell.exe",
                                Arguments = $@"-NoProfile -ExecutionPolicy ByPass -File ""{tileDownloadDirectory}\_imagetiles_download_catalog.ps1""",
                                UseShellExecute = false,
                                RedirectStandardOutput = false,
                                RedirectStandardError = false,
                                CreateNoWindow = false,
                                WorkingDirectory = $@"{tileDownloadDirectory}\"
                            }
                        };

                        proc.Start();
                        //Wait for termination of tile fix, before go on with stiching image, if Stich Image is selected as next step (else going on without waiting)
                        if (this.Settings.StitchImageTiles.Value == true) 
                        {
                            proc.WaitForExit();
                        }
                        await Task.Delay(100);
                        }
                    }

                    // 3. Stitching Tiles to Images incl. optinal colorisation and water masking 
                    if (this.Settings.StitchImageTiles.Value && this.mainForm.ActionsRunning)
                    {
                        // Capture the progress of the tile stitcher
                        var tileStitcherProgress = new Progress<TileStitcherProgress>();
                        tileStitcherProgress.ProgressChanged += TileStitcherProgress_ProgressChanged;

                        if (!this.HasDownloadedImageTiles(tileDownloadDirectory))
                        {
                            bool adjusted = await this.TryAdjustExistingStitchedImagesAsync(
                                afs2GridSquare,
                                tileDownloadDirectory,
                                stitchedTilesDirectory,
                                tileDownloadDirectoryMask,
                                stitchedTilesDirectoryMask,
                                tileStitcherProgress);
                            if (!adjusted && !this.mainForm.ActionsRunning)
                            {
                                break;
                            }
                        }
                        else
                        {
                            this.mainForm.UpdateChildTaskLabel($"Stitching Image Tiles");
                            log.Info("Stitching Image Tiles");
                            await this.tileStitcher.StitchImageTilesAsync(tileDownloadDirectory, stitchedTilesDirectory, stitchedTilesDirectoryMask, true, settings.OrthophotoSource.Value, tileStitcherProgress);
                        }
                    }

                    // 4. Generate AFS Metadata Files (incl. optional working structure for convertion for mobile devices)
                    // Generate AID and TMC Files
                    if (this.Settings.GenerateAIDAndTMCFiles.Value && this.mainForm.ActionsRunning)
                    {
                        this.mainForm.UpdateChildTaskLabel($"Generating AFS Metadata Files");
                        log.Info("Generating AFS Metadata Files");

                        // Capture the progress of the tile stitcher
                        var afsFileGeneratorProgress = new Progress<AFSFileGeneratorProgress>();
                        afsFileGeneratorProgress.ProgressChanged += AFSFileGeneratorProgress_ProgressChanged;


                        // Generate AID files for the image tiles
                        
                        await afsFileGenerator.GenerateAFSFilesAsync(afs2GridSquare, stitchedTilesDirectory, GetTileDownloadDirectory(afsGridSquareDirectory), afsFileGeneratorProgress);

                        if (this.mainForm.ActionsRunning)
                        {
                            this.SaveGenerateAidTmcRecord(afs2GridSquare);
                        }

                    }

                    // SDK GeoConvert: TMC for the FS2 Content Converter plus ##-geoconvert-ttc-mobile.
                    // Built-in writes ETC2 into that folder later and must not emit this TMC.
                    if (!UseBuiltInTtcConverter && this.Settings.GenerateAIDAndTMCFiles.Value
                        && this.mainForm.ActionsRunning)
                    {
                        var afsAddForMobileWorkingDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + @"\" + this.settings.ZoomLevel + "-geoconvert-ttc-mobile";
                        Directory.CreateDirectory(afsAddForMobileWorkingDirectory);

                        string inputFolderImages = $"./{this.settings.ZoomLevel}-geoconvert-raw/";
                        string outputFolderTTC = $"./{this.settings.ZoomLevel}-geoconvert-ttc-mobile/";

                        var textTMCImages = new TMCImagesFile(inputFolderImages, outputFolderTTC);
                        string outputFilePath = $@"{GetTileDownloadDirectory(afsGridSquareDirectory)}\content_converter_config_mobile.tmc";
                        File.WriteAllText(outputFilePath, textTMCImages.GeneratedContent);
                    }

                    // 5. Download OSM Data from opemstreetmap.org
                    if (this.settings.DownloadOsmData.Value && this.mainForm.ActionsRunning)
                    {
                        // Create subdirectory for osm data, if it not allready existing
                        if (!Directory.Exists(afsGridSquareDirectory + "/osm"))
                        {
                            Directory.CreateDirectory(afsGridSquareDirectory + "/osm");
                        }

                        this.mainForm.UpdateChildTaskLabel($"Downloading OSM Data");
                        log.Info($"Downloading OSM Data for the tile {afs2GridSquare.Name}");

                        var boarderCorr = 0.0005; // Correction of the boarder box to avoid flickering houses (actually fix value)
                        var eastLngCorr = afs2GridSquare.EastLongitude - boarderCorr;
                        var westLngCorr = afs2GridSquare.WestLongitude + boarderCorr;
                        var northLatCorr = afs2GridSquare.NorthLatitude - boarderCorr;
                        var southLatCorr = afs2GridSquare.SouthLatitude + boarderCorr;

                        string eastLngText = eastLngCorr.ToString("#.####", CultureInfo.InvariantCulture);
                        string westLngText = westLngCorr.ToString("#.####", CultureInfo.InvariantCulture);
                        string northLatText = northLatCorr.ToString("#.####", CultureInfo.InvariantCulture);
                        string southLatText = southLatCorr.ToString("#.####", CultureInfo.InvariantCulture);

                        string boundingBox = $@"{westLngText},{southLatText},{eastLngText},{northLatText}";

                        string overpassApiUrl = "https://overpass-api.de/api/map"; 
                        string outputDirectory = $@"{afsGridSquareDirectory}\osm\";  
                        string tileName = $@"{afs2GridSquare.Name}"; 

                        var downloader = new OSMDataDownloader(overpassApiUrl, outputDirectory, tileName, boundingBox);

                        try
                        {
                            // Start task to perform asynchronous download
                            await Task.Run(() => downloader.DownloadOSMData());
                            this.mainForm.UpdateChildTaskLabel($"Downloading OSM Data completed");
                            log.Info("Downloading OSM Data completed");

                            if ((this.settings.DownloadElevationData == false) && (this.mainForm.ActionsRunning)) 
                            {
                                var downloadActionProgressPercentage = this.mainForm.CurrentActionProgressPercentage;
                                int downloadOSMDataProgressPercentage = (i + 1) * 100 / this.mainForm.SelectedAFS2GridSquares.Count();

                                if (downloadOSMDataProgressPercentage > downloadActionProgressPercentage)
                                {
                                    this.mainForm.CurrentActionProgressPercentage = downloadOSMDataProgressPercentage;
                                }

                                var existingGridSquare = this.dataRepository.FindGridSquare(afs2GridSquare.Name);

                                if (existingGridSquare == null)
                                {
                                    this.dataRepository.CreateGridSquare(this.gridSquareMapper.ToModel(afs2GridSquare));
                                    this.mainForm.AddDownloadedGridSquare(afs2GridSquare);
                                }
                            }

                            if (this.mainForm.ActionsRunning)
                            {
                                this.dataRepository.SetOsmDownloaded(afs2GridSquare.Name);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Error handling
                            this.mainForm.UpdateChildTaskLabel($"Error while downloading OSM Data (refer to Log)");
                            log.Info($"Error while downloading OSM data for the tile {afs2GridSquare.Name} : {ex.Message}");
                        }

                    }

                    // 5. Download Elevation Data, and optionally convert the saved GeoTIFF
                    // ...
                    bool downloadElevation = this.settings.DownloadElevationData == true && this.mainForm.ActionsRunning;
                    int elevationGridLevel = Convert.ToInt32(afs2GridSquare.Name.Split('_')[1]);
                    bool convertElevation = UseBuiltInTtcConverter
                        && this.settings.RunBuiltInElevationConverter.GetValueOrDefault(false)
                        && !String.IsNullOrEmpty(this.settings.OpenTopographyApiKey)
                        && this.mainForm.ActionsRunning
                        && DirectTthWriter.SupportsGridSquareLevel(elevationGridLevel);

                    if ((settings.OpenTopographyApiKey == "") && downloadElevation)
                    {
                        var messageBox = new CustomMessageBox("API Key need to be add in Settings to access OpenTopography for the download of elevation data of the selected area).\r\r Abort download ...",
                        "AeroScenery",
                        MessageBoxIcon.Warning);

                        messageBox.ShowDialog();
                    }
                    //else if ((this.settings.DownloadElevationData == true) && (this.mainForm.ActionsRunning) && ((this.mainForm.SelectedAFS2GridSquares.Count() != 2) || (i != 1)))
                    else if (downloadElevation || convertElevation)
                        {
                        GdalBase.ConfigureAll();
                        Gdal.AllRegister();

                        if (downloadElevation)
                        {
                            this.mainForm.UpdateChildTaskLabel($"Downloading Elevation Data");
                            log.Info($"Downloading Elevation Data for the tile {afs2GridSquare.Name}");
                        }
                        else
                        {
                            this.mainForm.UpdateChildTaskLabel($"Converting Elevation Data");
                            log.Info($"Converting Elevation Data for the tile {afs2GridSquare.Name}");
                        }

                        //
                        //string meshResolution = settings.OpenTopographyDataSet.Split(' ')[0];
                        string meshResolution = Regex.Match(settings.OpenTopographyDataSet, @"\b\d{2,3}m\b").Value.TrimEnd('m');
                        string gridSquareLevel = afs2GridSquare.Name.Split('_')[1];

                        string openTopographyAPIUrl = "https://portal.opentopography.org/API/globaldem?demtype=";
                        if (settings.OpenTopographyDataSet.Substring(0, 4) == "USGS")
                        {
                            openTopographyAPIUrl = "https://portal.opentopography.org/API/usgsdem?datasetName=";
                        }
                        //string openTopographyDemType = settings.OpenTopographyDataSet.Substring(0, settings.OpenTopographyDataSet.IndexOf(" "));
                        string openTopographyDemType = settings.OpenTopographyDataSet.Split(' ')[0];

                        //
                        string elevationDirectory = afsGridSquareDirectory + "/elevation-" + openTopographyDemType;
                        // Create subdirectory for elevation data, if it not allready existing
                        if (!Directory.Exists(elevationDirectory))
                        {
                            Directory.CreateDirectory(elevationDirectory);
                        }
                        if (!Directory.Exists(elevationDirectory + "/geoconvert-tth"))
                        {
                            Directory.CreateDirectory(elevationDirectory + "/geoconvert-tth");
                        }
                        var outputDirectory = elevationDirectory + "/input_aerial_images";
                        if (!Directory.Exists(outputDirectory))
                        {
                            Directory.CreateDirectory(outputDirectory);
                        }

                        // SDK GeoConvert still needs its shader and texture folders.
                        // The built-in converter writes the same folders except those two.
                        if (!UseBuiltInTtcConverter)
                        {
                        if (String.IsNullOrEmpty(this.settings.AFS2SDKDirectory)
                            || !File.Exists(GeoConvertSdkPath.NormalizeToExe(this.settings.AFS2SDKDirectory)))
                        {
                            var messageBox = new CustomMessageBox("Please set the path to aerofly_fs_2_geoconvert.exe in Settings to convert elevation meshes with GeoConvert.",
                                "AeroScenery",
                                MessageBoxIcon.Warning);

                            messageBox.ShowDialog();
                        }
                        else
                        {
                            string geoConvertDirectory = GeoConvertSdkPath.GetDirectory(this.settings.AFS2SDKDirectory);
                            string shaderSource = Path.Combine(geoConvertDirectory, "shader_dx11");
                            string textureSource = Path.Combine(geoConvertDirectory, "texture");

                            // Creates and Copy subfolders 'shader_dx11\' & 'texures\' from the GeoConvert, else GeoCDonvert wil not work outside of the installation-path 
                            if (!Directory.Exists(elevationDirectory + "/shader_dx11"))
                            {
                                Directory.CreateDirectory(elevationDirectory + "/shader_dx11");
                                foreach (string newPath in Directory.GetFiles(shaderSource, "*.*", SearchOption.AllDirectories))
                                {
                                    File.Copy(newPath, newPath.Replace(shaderSource, elevationDirectory + "/shader_dx11"), true);
                                }
                            }
                            if (!Directory.Exists(outputDirectory + "/texture"))
                            {
                                Directory.CreateDirectory(elevationDirectory + "/texture");
                                foreach (string newPath in Directory.GetFiles(textureSource, "*.*", SearchOption.AllDirectories))
                                {
                                    File.Copy(newPath, newPath.Replace(textureSource, elevationDirectory + "/texture"), true);
                                }
                            }
                        }
                        }

                        //
                        double boarderCorr = 0.0010 * (15 - Convert.ToInt16(gridSquareLevel)); // Enlarging of the boarder box for a small overlapping of the GeoTiff-images to avoid bugs at the boarder depending of the ZoomLevel
                        // double eastLng, westLng, northLat, southLat;
                        //if ((this.mainForm.SelectedAFS2GridSquares.Count() != 2) || (i == 0)) //..
                        //{
                            double eastLng = afs2GridSquare.EastLongitude;
                            double westLng = afs2GridSquare.WestLongitude;
                            double northLat = afs2GridSquare.NorthLatitude;
                            double southLat = afs2GridSquare.SouthLatitude;
                        //}
                        //else //..
                        //{
                        //    eastLng = selectedTilesEastLongitude;
                        //    westLng = selectedTilesWestLongitude;
                        //    northLat = selectedTilesNorthLatitude;
                        //    southLat = selectedTilesSouthLatitude;
                        //}

                        string eastLngText = eastLng.ToString("#.#######", CultureInfo.InvariantCulture);
                        string westLngText = westLng.ToString("#.#######", CultureInfo.InvariantCulture);
                        string northLatText = northLat.ToString("#.#######", CultureInfo.InvariantCulture);
                        string southLatText = southLat.ToString("#.#######", CultureInfo.InvariantCulture);

                        string afsBoundingBox = $@"south={southLatText}&north={northLatText}&west={westLngText}&east={eastLngText}";

                        eastLng = eastLng + boarderCorr;
                        westLng = westLng - boarderCorr;
                        northLat = northLat + boarderCorr;
                        southLat = southLat - boarderCorr;

                        eastLngText = eastLng.ToString("#.######", CultureInfo.InvariantCulture);
                        westLngText = westLng.ToString("#.######", CultureInfo.InvariantCulture);
                        northLatText = northLat.ToString("#.######", CultureInfo.InvariantCulture);
                        southLatText = southLat.ToString("#.######", CultureInfo.InvariantCulture);

                        string demBoundingBox = $@"south={southLatText}&north={northLatText}&west={westLngText}&east={eastLngText}";

                        string tileName = $@"dem_area_{meshResolution}m";
                        string demPath = Path.Combine(outputDirectory, tileName + ".tif");
                        string demPathTemp = Path.Combine(outputDirectory,tileName + "_temp.tif");

                        // Creates *.bat File for starting GeoConvert-Process (elevation data processing)
                        if (!UseBuiltInTtcConverter)
                        {
                        using (StreamWriter textBatConvert = new StreamWriter($@"{elevationDirectory}/mesh_conv.bat"))
                        {
                            string geoConvertExe = GeoConvertSdkPath.NormalizeToExe(Settings.AFS2SDKDirectory);
                            textBatConvert.WriteLine("start \"\" \"" + geoConvertExe + "\" mesh_conv.tmc");
                        }
                        }

                        // Creates *.tmc File needed for the GeoConvert-Process (depending of meshresolution and gridSquareLevel)
                        string inputFolderImages = $"./input_aerial_images/";
                        string outputFolderTTC = $"./geoconvert-tth/";
                        var textTMCImages = new TMCElevationFile(inputFolderImages, outputFolderTTC, afsBoundingBox, meshResolution, gridSquareLevel); // this.settings.ZoomLevel
                        string outputFilePath = $@"{elevationDirectory}\mesh_conv.tmc";
                        File.WriteAllText(outputFilePath, UseBuiltInTtcConverter ? textTMCImages.GenerateBuiltInContent() : textTMCImages.GeneratedContent);

                        bool elevationReady = !downloadElevation;
                        if (downloadElevation)
                        {
                        //
                        var downloader = new ElevationDataDownloader(openTopographyAPIUrl, outputDirectory, tileName + "_temp", openTopographyDemType, demBoundingBox, settings.OpenTopographyApiKey);
                        try
                        {
                            // Task starten, um den Download asynchron durchzuführen
                            await Task.Run(() =>
                            {
                                downloader.DownloadElevationData();
                                var loader = new GeoTiffLoader();
                                _terrainData = loader.Load(demPathTemp);
                                GeoTiffExporter.SaveCutoutAsGeoTiff(_terrainData.HeightMap, _terrainData, _terrainData.OriginLongitude, _terrainData.OriginLatitude, demPath);
                                File.Delete(demPathTemp );
                            });

                            // Creates *.aid-File for running GeoConvert-Process (elevation data processing)
                            outputFilePath = $@"{outputDirectory}\dem_area_{meshResolution}m.aid";
                            var textAIDElevation = new AIDElevationFile(_terrainData.OriginLongitude, _terrainData.OriginLatitude, _terrainData.PixelSizeX, _terrainData.PixelSizeY, meshResolution);
                            File.WriteAllText(outputFilePath, textAIDElevation.GeneratedContent);

                            this.mainForm.UpdateChildTaskLabel($"Download of Elevation Data completed");
                            log.Info("Downloading and fixing of Elevation Data completed");

                            var downloadActionProgressPercentage = this.mainForm.CurrentActionProgressPercentage;
                            int downloadElevationDataProgressPercentage = (i + 1) * 100 / this.mainForm.SelectedAFS2GridSquares.Count();

                            if (downloadElevationDataProgressPercentage > downloadActionProgressPercentage)
                            {
                                this.mainForm.CurrentActionProgressPercentage = downloadElevationDataProgressPercentage;
                            }

                            var existingGridSquare = this.dataRepository.FindGridSquare(afs2GridSquare.Name);

                            if (existingGridSquare == null)
                            {
                                this.dataRepository.CreateDataSquare(this.gridSquareMapper.ToModel(afs2GridSquare));
                                this.mainForm.AddDataGridSquare(afs2GridSquare);
                            }

                            this.dataRepository.SetElevationDownloaded(afs2GridSquare.Name);
                            if (this.settings.DownloadOsmData.GetValueOrDefault(false))
                            {
                                this.dataRepository.SetOsmDownloaded(afs2GridSquare.Name);
                            }

                            elevationReady = true;
                        }
                        catch (Exception ex)
                        {
                            // Fehlerbehandlung
                            this.mainForm.UpdateChildTaskLabel($"Error while downloading Elevation Data (refer to Log)");
                            log.Info($"Error while downloading and transforming Elevation Data for the tile {afs2GridSquare.Name} : {ex.Message}");
                        }
                        }

                        if (convertElevation && elevationReady)
                        {
                            await this.ConvertAndInstallElevationAsync(
                                afs2GridSquare,
                                elevationDirectory,
                                demPath,
                                meshResolution,
                                gridSquareLevel,
                                openTopographyDemType);
                        }
                    }

                    i++;

                }

                // 6. Run Geoconvert Process
                // If required Move on to running Geoconvert for each tile (Image-Processing)
                /*
                if (this.settings.RunGeoConvert.Value && this.mainForm.ActionsRunning)
                {
                    this.StartGeoConvertProcess();
                }
                */
                if (this.settings.RunGeoConvert.Value && this.mainForm.ActionsRunning)
                {
                    // SDK GeoConvert without sequential/install: start the EXE and return so Start
                    // is available again. Sequential mode and Install/FSG copy wait for completion.
                    await this.StartGeoConvertProcessAsync();
                }

                // Delete stitched image tiles is not implemented.
                //if (this.Settings.DeleteStitchedImageTiles)
                //{
                //    this.mainForm.UpdateChildTaskLabel("Deleting Stitched Image Tiles");

                //    // If we haven't just downloaded image tiles we need to load aero files to get image tile objects
                //    if (imageTiles == null)
                //    {
                //        imageTiles = await this.imageTileService.LoadImageTilesAsync(tileDownloadDirectory);
                //    }

                //}


                // Install Scenery
                // Install Scenery
                if (this.mainForm.InstallSceneryForFs4IsApplicable()
                    && this.settings.InstallScenery.Value && this.mainForm.ActionsRunning)
                {
                    await this.InstallSceneryAsync();
                }

                if (this.mainForm.CopySceneryToFsgIsApplicable()
                    && this.settings.CopySceneryToFsgWorkingFolder.GetValueOrDefault(false)
                    && this.mainForm.ActionsRunning)
                {
                    await this.CopySceneryToFsgWorkingFolderAsync();
                }

                this.ActionsComplete();

            }
            finally
            {
                if (this.imageTiles != null)
                {
                    this.imageTiles.Clear();
                    this.imageTiles = null;
                    System.GC.Collect();
                }

                // Shut down the computer after the complete scenery generation process
                // has finished.
                if (this.mainForm.ShutdownComputerWhenDone)
                {
                    log.Info("Shut Down Computer When Done is enabled. Shutting down computer.");

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "shutdown.exe",
                        Arguments = "/s /t 30",
                        UseShellExecute = true,
                        CreateNoWindow = true
                    });
                }

            }

        }

        //@NEW_k
        public async Task StartGeoConvertProcessAsync()
        {
            if (this.mainForm.ActionsRunning)
            {
                if (!UseBuiltInTtcConverter && String.IsNullOrEmpty(this.settings.AFS2SDKDirectory))
                {
                    var messageBox = new CustomMessageBox("Please set the path to aerofly_fs_2_geoconvert.exe in Settings before running GeoConvert",
                        "AeroScenery",
                        MessageBoxIcon.Warning);

                    messageBox.ShowDialog();
                }
                else
                {
                    if (settings.AFSLevelsToGenerate.Count == 0)
                    {
                        var messageBox = new CustomMessageBox("Please choose one or more AFS levels to generate before running Geoconvert",
                            "AeroScenery",
                            MessageBoxIcon.Warning);

                        messageBox.ShowDialog();
                    }
                    else
                    {

                        if (!UseBuiltInTtcConverter
                            && this.mainForm.SelectedAFS2GridSquares.Count > 1 &&
                            this.settings.GeoConvertUseWrapper.Value == false)
                        {
                            if (this.settings.ShowMultipleConcurrentSquaresWarning.HasValue && this.settings.ShowMultipleConcurrentSquaresWarning.Value)
                            {
                                string message = "When running GeoConvert on multiple squares it's advisable to run GeoConvert sequentially.\n";
                                message += "This will make GeoConvert instances run sequentially rather than in parallel.\n";
                                message += "You can enable run GeoConvert sequentially in the GeoConvert tab of the settings form.\n";
                                //message += "See the AeroScenery wiki for more information on how this works.\n";


                                var messageBox = new CustomMessageBox(message,
                                    "AeroScenery",
                                    MessageBoxIcon.Information);

                                messageBox.ShowDialog();
                            }
                        }

                        await RunGeoConvertProcessAsync();

                    }

                }

            }

        }

        public async Task RunGeoConvertProcessAsync()
        {
            log.Info(UseBuiltInTtcConverter
                ? "Starting built-in TTC converter"
                : "Starting GeoConvert Process");

            // Without sequential processing the grid squares convert in parallel; processes are
            // collected here and waited on only when a later step needs the TTC files.
            var pendingRuns = new List<GeoConvertRun>();

            int i = 0;

            // Run the Geoconvert process for each selected grid square
            foreach (AFS2GridSquare afs2GridSquare in this.mainForm.SelectedAFS2GridSquares.Values.Select(x => x.AFS2GridSquare))
            {
                if (this.mainForm.ActionsRunning)
                {
                    var currentGrideSquareMessage = String.Format("Working on AFS Grid Square {0} of {1}", i + 1, this.mainForm.SelectedAFS2GridSquares.Count());
                    this.mainForm.UpdateParentTaskLabel(currentGrideSquareMessage);
                    log.Info(currentGrideSquareMessage);

                    // Do we have a directory for this afs grid square in our working directory?
                    var afsGridSquareDirectory = this.settings.WorkingDirectory + afs2GridSquare.Name;

                    if (Directory.Exists(afsGridSquareDirectory))
                    {
                        var stitchedTilesDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-stitched\";

                        if (Directory.Exists(stitchedTilesDirectory))
                        {
                            // Create raw and ttc directories if required. They could have been deleted manually.
                            var rawDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-geoconvert-raw\";
                            var ttcDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-geoconvert-ttc\";

                            if (!Directory.Exists(rawDirectory))
                            {
                                Directory.CreateDirectory(rawDirectory);
                            }

                            if (!Directory.Exists(ttcDirectory))
                            {
                                Directory.CreateDirectory(ttcDirectory);
                            }

                            if (UseBuiltInTtcConverter)
                            {
                                int target = this.settings.BuiltInConvertTarget.GetValueOrDefault(0);
                                bool writeDxt1 = target != 1;
                                bool writeEtc2 = target != 0;
                                string mobileDirectory = null;
                                if (writeEtc2)
                                {
                                    mobileDirectory = GetTileDownloadDirectory(afsGridSquareDirectory)
                                        + this.settings.ZoomLevel + @"-geoconvert-ttc-mobile\";
                                    Directory.CreateDirectory(mobileDirectory);
                                }

                                await this.ttcConverterManager.ConvertAllAsync(
                                    stitchedTilesDirectory,
                                    ttcDirectory,
                                    this.mainForm,
                                    this.settings.GeoConvertWriteRawFiles.GetValueOrDefault() ? rawDirectory : null,
                                    this.settings.ConverterThreads,
                                    mobileDirectory,
                                    writeDxt1,
                                    writeEtc2);
                            }
                            else
                            {
                                pendingRuns.AddRange(await this.geoConvertManager.RunGeoConvertAsync(stitchedTilesDirectory, ttcDirectory, this.mainForm, this.settings.GeoConvertUseWrapper.Value));
                            }
                        }
                        else
                        {
                            var messageBox = new CustomMessageBox(String.Format("Could not find any stitched images for the grid square {0}", afs2GridSquare.Name),
                                "AeroScenery",
                                MessageBoxIcon.Error);

                            messageBox.ShowDialog();
                        }

                    }
                    else
                    {
                        // Working directory does not exist
                    }

                    i++;
                }
            }

            if (pendingRuns.Count > 0 && ShouldWaitForExternalGeoConvert())
            {
                await this.geoConvertManager.WaitForRunsAsync(pendingRuns, this.mainForm);
            }
            else if (pendingRuns.Count > 0)
            {
                this.mainForm.UpdateChildTaskLabel("GeoConvert started");
            }
        }

        private bool ShouldWaitForExternalGeoConvert()
        {
            if (UseBuiltInTtcConverter)
            {
                return true;
            }

            return this.settings.GeoConvertUseWrapper.GetValueOrDefault(false)
                || (this.mainForm.InstallSceneryForFs4IsApplicable()
                    && this.settings.InstallScenery.GetValueOrDefault(false))
                || (this.mainForm.CopySceneryToFsgIsApplicable()
                    && this.settings.CopySceneryToFsgWorkingFolder.GetValueOrDefault(false));
        }

        /*
        public void StartGeoConvertProcess()
        {
            if (this.mainForm.ActionsRunning)
            {
                if (String.IsNullOrEmpty(this.settings.AFS2SDKDirectory))
                {
                    var messageBox = new CustomMessageBox("Please set the path to aerofly_fs_2_geoconvert.exe in Settings before running GeoConvert",
                        "AeroScenery",
                        MessageBoxIcon.Warning);

                    messageBox.ShowDialog();
                }
                else
                {
                    if (settings.AFSLevelsToGenerate.Count == 0)
                    {
                        var messageBox = new CustomMessageBox("Please choose one or more AFS levels to generate before running Geoconvert",
                            "AeroScenery",
                            MessageBoxIcon.Warning);

                        messageBox.ShowDialog();
                    }
                    else
                    {

                        if (this.mainForm.SelectedAFS2GridSquares.Count > 1 && 
                            this.settings.GeoConvertUseWrapper.Value == false)
                        {
                            if (this.settings.ShowMultipleConcurrentSquaresWarning.HasValue && this.settings.ShowMultipleConcurrentSquaresWarning.Value)
                            {
                                string message = "When running GeoConvert on multiple squares it is advisable to convert them sequentially.\n";
                                message += "That runs one GeoConvert job after another instead of several in parallel.\n";
                                message += "Enable sequential GeoConvert on the GeoConvert tab of Settings.\n";
                                message += "Install Scenery and shutdown-when-finished also wait for sequential jobs to complete.\n";


                                var messageBox = new CustomMessageBox(message,
                                    "AeroScenery",
                                    MessageBoxIcon.Information);

                                messageBox.ShowDialog();
                            }
                        }

                        RunGeoConvertProcess();

                    }

                }

            }

        }

        public void RunGeoConvertProcess()
        {
            log.Info("Starting GeoConvert Process");

            int i = 0;

            // Run the Geoconvert process for each selected grid square
            foreach (AFS2GridSquare afs2GridSquare in this.mainForm.SelectedAFS2GridSquares.Values.Select(x => x.AFS2GridSquare))
            {
                if (this.mainForm.ActionsRunning)
                {
                    var currentGrideSquareMessage = String.Format("Working on AFS Grid Square {0} of {1}", i + 1, this.mainForm.SelectedAFS2GridSquares.Count());
                    this.mainForm.UpdateParentTaskLabel(currentGrideSquareMessage);
                    log.Info(currentGrideSquareMessage);

                    // Do we have a directory for this afs grid square in our working directory?
                    var afsGridSquareDirectory = this.settings.WorkingDirectory + afs2GridSquare.Name;

                    if (Directory.Exists(afsGridSquareDirectory))
                    {
                        var stitchedTilesDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-stitched\";

                        if (Directory.Exists(stitchedTilesDirectory))
                        {
                            // Create raw and ttc directories if required. They could have been deleted manually.
                            var rawDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-geoconvert-raw\";
                            var ttcDirectory = GetTileDownloadDirectory(afsGridSquareDirectory) + this.settings.ZoomLevel + @"-geoconvert-ttc\";

                            if (!Directory.Exists(rawDirectory))
                            {
                                Directory.CreateDirectory(rawDirectory);
                            }

                            if (!Directory.Exists(ttcDirectory))
                            {
                                Directory.CreateDirectory(ttcDirectory);
                            }

                            this.geoConvertManager.RunGeoConvert(stitchedTilesDirectory, this.mainForm, this.settings.GeoConvertUseWrapper.Value);
                        }
                        else
                        {
                            var messageBox = new CustomMessageBox(String.Format("Could not find any stitched images for the grid square {0}", afs2GridSquare.Name),
                                "AeroScenery",
                                MessageBoxIcon.Error);

                            messageBox.ShowDialog();
                        }

                    }
                    else
                    {
                        // Working directory does not exist
                    }

                    i++;
                }
            }
        }
        */

        /// <summary>
        /// Makes sure stitched CartoDB mask images exist. Downloads and stitches them when they are missing.
        /// </summary>
        private async Task EnsureCartoMaskImagesAsync(
            AFS2GridSquare afs2GridSquare,
            string tileDownloadDirectoryMask,
            string stitchedTilesDirectoryMask)
        {
            if (this.HasStitchedMaskImages(stitchedTilesDirectoryMask))
            {
                log.InfoFormat("CartoDB mask images are already present in {0}", stitchedTilesDirectoryMask);
                return;
            }

            if (!Directory.Exists(tileDownloadDirectoryMask))
            {
                Directory.CreateDirectory(tileDownloadDirectoryMask);
            }

            if (!Directory.Exists(stitchedTilesDirectoryMask))
            {
                Directory.CreateDirectory(stitchedTilesDirectoryMask);
            }

            if (!this.HasDownloadedImageTiles(tileDownloadDirectoryMask))
            {
                this.mainForm.UpdateChildTaskLabel("Calculating Masking Image Tiles To Download");
                log.Info("Calculating Masking Image Tiles To Download");

                this.imageTiles = this.cartoDBLightOrthomapSource.ImageTilesForGridSquares(afs2GridSquare, this.settings.ZoomLevel.Value);

                this.mainForm.UpdateChildTaskLabel("Downloading Masking Image Tiles");
                log.Info("Downloading Masking Image Tiles");

                var downloadThreadProgress = new Progress<DownloadThreadProgress>();
                downloadThreadProgress.ProgressChanged += DownloadThreadProgress_ProgressChanged;
                this.ResetDownloadThreadProgressTotals();

                await this.downloadManager.DownloadImageTiles(
                    OrthophotoSource.CartoDBLight,
                    this.imageTiles,
                    downloadThreadProgress,
                    tileDownloadDirectoryMask,
                    this.cartoDBLightOrthomapSource,
                    Convert.ToInt16(this.settings.SimultaneousDownloads));

                if (!this.mainForm.ActionsRunning)
                {
                    return;
                }
            }

            string catalogPath = tileDownloadDirectoryMask + "_imagetiles_download_catalog.ps1";
            if (File.Exists(catalogPath))
            {
                log.Info("Check & Fix missing Masking Image Tiles using a PS1 PowerShell-Script");
                var proc = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = @"powershell.exe",
                        Arguments = $@"-NoProfile -ExecutionPolicy ByPass -File ""{catalogPath}""",
                        UseShellExecute = false,
                        RedirectStandardOutput = false,
                        RedirectStandardError = false,
                        CreateNoWindow = false,
                        WorkingDirectory = tileDownloadDirectoryMask
                    }
                };

                proc.Start();
                proc.WaitForExit();
                await Task.Delay(100);
            }

            if (!this.mainForm.ActionsRunning)
            {
                return;
            }

            this.mainForm.UpdateChildTaskLabel("Stitching Masking Image Tiles");
            log.Info("Stitching Masking Image Tiles");

            var tileStitcherProgress = new Progress<TileStitcherProgress>();
            tileStitcherProgress.ProgressChanged += TileStitcherProgress_ProgressChanged;
            await this.tileStitcher.StitchImageTilesAsync(tileDownloadDirectoryMask, stitchedTilesDirectoryMask, "", true, OrthophotoSource.CartoDBLight, tileStitcherProgress);
        }

        private bool HasStitchedMaskImages(string stitchedTilesDirectoryMask)
        {
            return Directory.Exists(stitchedTilesDirectoryMask)
                && Directory.EnumerateFiles(stitchedTilesDirectoryMask, "c-mask_*_stitch_*.png").Any();
        }

        private bool HasDownloadedImageTiles(string tileDownloadDirectory)
        {
            return Directory.Exists(tileDownloadDirectory)
                && Directory.EnumerateFiles(tileDownloadDirectory, "*.aero").Any();
        }

        private bool HasStitchedImages(string stitchedTilesDirectory)
        {
            return this.tileStitcher.GetCanonicalStitchedImageFiles(stitchedTilesDirectory).Length > 0;
        }

        /// <summary>
        /// When the downloaded tiles are gone, offer to apply Adjust Stitched Images to the existing stitched PNGs.
        /// Returns true when those images were adjusted. Cancel stops the rest of the run.
        /// </summary>
        private async Task<bool> TryAdjustExistingStitchedImagesAsync(
            AFS2GridSquare afs2GridSquare,
            string tileDownloadDirectory,
            string stitchedTilesDirectory,
            string tileDownloadDirectoryMask,
            string stitchedTilesDirectoryMask,
            IProgress<TileStitcherProgress> progress)
        {
            log.WarnFormat("Downloaded image tiles are missing for grid square {0} in {1}.", afs2GridSquare.Name, tileDownloadDirectory);

            bool adjustEnabled = this.settings.EnableImageProcessing.GetValueOrDefault(false);
            bool stitchedPresent = this.HasStitchedImages(stitchedTilesDirectory);
            bool overlaySource = this.settings.OrthophotoSource == OrthophotoSource.GoogleMaps
                || this.settings.OrthophotoSource == OrthophotoSource.GoogleRoads
                || this.settings.OrthophotoSource == OrthophotoSource.OSMMaps
                || this.settings.OrthophotoSource == OrthophotoSource.CartoDBLight;

            if (!stitchedPresent || !adjustEnabled || overlaySource)
            {
                string reason;
                if (!stitchedPresent)
                {
                    reason = "No stitched images were found either, so stitching cannot run.";
                }
                else if (!adjustEnabled)
                {
                    reason = "Stitched images are present. Turn on Adjust Stitched Images in Settings if you want to adjust those existing images instead.";
                }
                else
                {
                    reason = "The current image source does not use Adjust Stitched Images, so the existing stitched images were left unchanged.";
                }

                this.ShowActionMessage(
                    String.Format("Downloaded image tiles are missing for grid square {0}.\n{1}", afs2GridSquare.Name, reason),
                    MessageBoxIcon.Warning);
                return false;
            }

            DialogResult choice = this.AskToAdjustExistingStitchedImages(afs2GridSquare.Name);
            if (choice != DialogResult.Yes)
            {
                log.InfoFormat("Adjusting existing stitched images was cancelled for grid square {0}.", afs2GridSquare.Name);
                this.StopActionsFromDialog();
                return false;
            }

            bool applyWaterMasking = this.settings.WaterMaskingEnable.GetValueOrDefault(false)
                && this.settings.WaterMaskingProcessing.GetValueOrDefault(false);
            if (applyWaterMasking)
            {
                await this.EnsureCartoMaskImagesAsync(afs2GridSquare, tileDownloadDirectoryMask, stitchedTilesDirectoryMask);
                if (!this.mainForm.ActionsRunning)
                {
                    return false;
                }
            }

            this.mainForm.UpdateChildTaskLabel("Adjusting stitched images");
            log.InfoFormat("Adjusting existing stitched images for grid square {0}", afs2GridSquare.Name);
            await this.tileStitcher.AdjustExistingStitchedImagesAsync(
                stitchedTilesDirectory,
                stitchedTilesDirectoryMask,
                this.settings.OrthophotoSource.Value,
                progress);
            return this.mainForm.ActionsRunning;
        }

        private DialogResult AskToAdjustExistingStitchedImages(string gridSquareName)
        {
            string message =
                "Downloaded image tiles are missing for grid square " + gridSquareName + ".\n" +
                "Stitching cannot run without those tiles.\n\n" +
                "Stitched images are present and Adjust Stitched Images is on.\n" +
                "Apply the current image adjustments directly to the existing stitched images?\n\n" +
                "The stitched files will be overwritten.\n" +
                "A backup copy is created once in the backup folder if it is not already there.";

            return this.ShowActionChoice(message);
        }

        private DialogResult ShowActionChoice(string message)
        {
            DialogResult result = DialogResult.Cancel;
            Action show = () =>
            {
                var messageBox = new CustomMessageBox(message, "AeroScenery", MessageBoxIcon.Warning);
                messageBox.SetButtons(
                    new string[] { "Cancel", "Apply" },
                    new DialogResult[] { DialogResult.Cancel, DialogResult.Yes },
                    1);
                result = messageBox.ShowDialog(this.mainForm);
            };

            if (this.mainForm.InvokeRequired)
            {
                this.mainForm.Invoke(show);
            }
            else
            {
                show();
            }

            return result;
        }

        private void ShowActionMessage(string message, MessageBoxIcon icon)
        {
            Action show = () =>
            {
                var messageBox = new CustomMessageBox(message, "AeroScenery", icon);
                messageBox.ShowDialog(this.mainForm);
            };

            if (this.mainForm.InvokeRequired)
            {
                this.mainForm.Invoke(show);
            }
            else
            {
                show();
            }
        }

        private void StopActionsFromDialog()
        {
            Action stop = () => { this.mainForm.ActionsRunning = false; };
            if (this.mainForm.InvokeRequired)
            {
                this.mainForm.Invoke(stop);
            }
            else
            {
                stop();
            }
        }

        /// <summary>Stores Generate AID/TMC options for this square so Tile Info can show them later.</summary>
        private void SaveGenerateAidTmcRecord(AFS2GridSquare afs2GridSquare)
        {
            bool waterMasking = this.settings.WaterMaskingProcessing.GetValueOrDefault(false);
            bool imageProcessing = this.settings.EnableImageProcessing.GetValueOrDefault(false);
            bool shiftCorrection = this.settings.AllowShiftCorrectionProcessing.GetValueOrDefault(false);

            var record = this.gridSquareMapper.ToModel(afs2GridSquare);
            record.ConvertedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            record.ImageSource = this.settings.OrthophotoSource.HasValue
                ? this.settings.OrthophotoSource.Value.ToString()
                : "";
            record.ImageZoomLevel = this.settings.ZoomLevel;
            record.WaterMasking = waterMasking ? 1 : 0;
            record.WaterMaskingParams = waterMasking
                ? String.Format(CultureInfo.InvariantCulture, "{0} / {1}",
                    this.settings.WaterFadeThresholdDistance.GetValueOrDefault(2),
                    this.settings.WaterReplaceThresholdDistance.GetValueOrDefault(5))
                : "";
            record.ImageProcessing = imageProcessing ? 1 : 0;
            record.ImageProcessingParams = imageProcessing
                ? String.Format(CultureInfo.InvariantCulture, "{0} / {1} / {2} / {3}",
                    this.settings.BrightnessAdjustment.GetValueOrDefault(0),
                    this.settings.ContrastAdjustment.GetValueOrDefault(0),
                    this.settings.SaturationAdjustment.GetValueOrDefault(0),
                    this.settings.SharpnessAdjustment.GetValueOrDefault(0))
                : "";
            record.ImageProcessingRgb = imageProcessing
                ? String.Format(CultureInfo.InvariantCulture, "{0} / {1} / {2}",
                    this.settings.RedAdjustment.GetValueOrDefault(0),
                    this.settings.GreenAdjustment.GetValueOrDefault(0),
                    this.settings.BlueAdjustment.GetValueOrDefault(0))
                : "";
            record.ImageProcessingFilters = imageProcessing
                ? String.Format(CultureInfo.InvariantCulture, "{0:0.0} / {1:0.0} / {2:0.0} / {3:0.0}",
                    this.settings.GammaAdjustment.GetValueOrDefault(1.0),
                    this.settings.BleachAdjustment.GetValueOrDefault(0.0),
                    this.settings.VibranceAdjustment.GetValueOrDefault(0.0),
                    this.settings.SnowGroundCover.GetValueOrDefault(0.0))
                : "";
            record.ShiftCorrection = shiftCorrection ? 1 : 0;
            record.ShiftCorrectionLevel = shiftCorrection
                ? this.settings.AllowShiftCorrectionLevel
                : (int?)null;

            this.dataRepository.SaveBuiltInConversion(record);
        }

        /// <summary>
        /// Installs the generated ttc files of every selected grid square into the Aerofly scenery
        /// folder. Choosing the action is the confirmation, so the user is not prompted per square -
        /// a run left unattended has to be able to finish on its own.
        /// </summary>
        /// <summary>
        /// Loads the saved elevation GeoTIFF, writes .tth files, and copies them into
        /// the working scenery elevation folder. The GeoTIFF is read again so a file
        /// edited in QGIS is the source of the conversion.
        /// </summary>
        private async Task ConvertAndInstallElevationAsync(
            AFS2GridSquare afs2GridSquare,
            string elevationDirectory,
            string demPath,
            string meshResolution,
            string gridSquareLevel,
            string elevationSource)
        {
            if (!File.Exists(demPath))
            {
                this.mainForm.UpdateChildTaskLabel("Elevation GeoTIFF not found");
                log.ErrorFormat("Elevation GeoTIFF not found for {0}: {1}", afs2GridSquare.Name, demPath);
                return;
            }

            this.mainForm.UpdateChildTaskLabel("Converting Elevation Data");
            log.InfoFormat("Converting elevation GeoTIFF for {0}", afs2GridSquare.Name);

            try
            {
                List<string> written = null;
                await Task.Run(() =>
                {
                    GdalBase.ConfigureAll();
                    Gdal.AllRegister();
                    var loader = new GeoTiffLoader();
                    TerrainData terrain = loader.Load(demPath);
                    written = DirectTthWriter.WriteFromTerrain(
                        terrain,
                        elevationDirectory,
                        Convert.ToInt32(gridSquareLevel),
                        Convert.ToInt32(meshResolution),
                        afs2GridSquare.WestLongitude,
                        afs2GridSquare.SouthLatitude,
                        afs2GridSquare.EastLongitude,
                        afs2GridSquare.NorthLatitude);
                });

                int target = this.settings.BuiltInConvertTarget.GetValueOrDefault(0);
                bool installFs4 = target != 1;
                bool installFsg = target != 0;
                var installDirectories = new List<string>();

                if (installFs4)
                {
                    string fs4Directory = DirectoryHelper.FindAFSElevationInstallDirectory(this.settings, elevationSource);
                    if (fs4Directory == null)
                    {
                        log.Error("FS4 elevation install folder could not be created.");
                    }
                    else
                    {
                        installDirectories.Add(fs4Directory);
                    }
                }

                if (installFsg)
                {
                    string fsgDirectory = DirectoryHelper.FindFsgElevationInstallDirectory(this.settings, elevationSource);
                    if (fsgDirectory == null)
                    {
                        log.Error("FSG elevation install folder could not be created. Set the FSG Working Folder in Settings.");
                    }
                    else
                    {
                        installDirectories.Add(fsgDirectory);
                    }
                }

                if (installDirectories.Count == 0)
                {
                    this.mainForm.UpdateChildTaskLabel("Elevation conversion finished, install folder missing");
                    return;
                }

                foreach (string installDirectory in installDirectories)
                {
                    foreach (string sourcePath in written)
                    {
                        string destinationPath = Path.Combine(installDirectory, Path.GetFileName(sourcePath));
                        File.Copy(sourcePath, destinationPath, true);
                    }

                    log.InfoFormat("Wrote and installed {0} elevation tiles for {1} into {2}", written.Count, afs2GridSquare.Name, installDirectory);
                }

                this.mainForm.UpdateChildTaskLabel("Elevation conversion and install completed");
            }
            catch (Exception ex)
            {
                this.mainForm.UpdateChildTaskLabel("Error while converting Elevation Data (refer to Log)");
                log.Error("Built-in elevation conversion failed for " + afs2GridSquare.Name, ex);
            }
        }

        private async Task InstallSceneryAsync()
        {
            this.mainForm.UpdateChildTaskLabel("Installing Scenery");
            log.Info("Installing Scenery");

            int i = 0;

            foreach (AFS2GridSquare afs2GridSquare in this.mainForm.SelectedAFS2GridSquares.Values.Select(x => x.AFS2GridSquare))
            {
                if (this.mainForm.ActionsRunning)
                {
                    var currentGrideSquareMessage = String.Format("Working on AFS Grid Square {0} of {1}", i + 1, this.mainForm.SelectedAFS2GridSquares.Count());
                    this.mainForm.UpdateParentTaskLabel(currentGrideSquareMessage);
                    log.Info(currentGrideSquareMessage);

                    await this.mainForm.InstallSceneryForGridSquareAsync(afs2GridSquare, false);

                    i++;
                }
            }
        }

        private async Task CopySceneryToFsgWorkingFolderAsync()
        {
            this.mainForm.UpdateChildTaskLabel("Copying scenery to FSG Working Folder");
            log.Info("Copying scenery to FSG Working Folder");

            int i = 0;
            foreach (AFS2GridSquare afs2GridSquare in this.mainForm.SelectedAFS2GridSquares.Values.Select(x => x.AFS2GridSquare))
            {
                if (this.mainForm.ActionsRunning)
                {
                    var currentGrideSquareMessage = String.Format("Working on AFS Grid Square {0} of {1}", i + 1, this.mainForm.SelectedAFS2GridSquares.Count());
                    this.mainForm.UpdateParentTaskLabel(currentGrideSquareMessage);
                    log.Info(currentGrideSquareMessage);
                    await this.mainForm.CopySceneryToFsgForGridSquareAsync(afs2GridSquare, false);
                    i++;
                }
            }
        }

        private void ResetGridSquare(string gridSquareName)
        {
            var existingGridSquare = this.dataRepository.FindGridSquare(gridSquareName);

            if (existingGridSquare != null)
            {
                this.dataRepository.DeleteGridSquare(gridSquareName);
            }
        }


        private void ResetDownloadThreadProgressTotals()
        {
            Array.Clear(this.downloadThreadFilesDownloaded, 0, this.downloadThreadFilesDownloaded.Length);
            Array.Clear(this.downloadThreadFilesTotal, 0, this.downloadThreadFilesTotal.Length);
        }

        private void DownloadThreadProgress_ProgressChanged(object sender, DownloadThreadProgress progress)
        {
            if (this.mainForm.ActionsRunning)
            {
                var progressControl = this.mainForm.GetDownloadThreadProgressControl(progress.DownloadThreadNumber);
                if (progressControl == null || progress.TotalFiles <= 0)
                {
                    return;
                }

                var percentageProgress = (int)Math.Floor(((double)progress.FilesDownloaded / (double)progress.TotalFiles) * 100);
                if (percentageProgress > 100)
                {
                    percentageProgress = 100;
                }

                progressControl.SetProgressPercentage(percentageProgress);
                progressControl.SetImageTileCount(progress.FilesDownloaded, progress.TotalFiles);

                if (progress.DownloadThreadNumber >= 0 && progress.DownloadThreadNumber < DownloadManager.MaxSimultaneousDownloads)
                {
                    this.downloadThreadFilesDownloaded[progress.DownloadThreadNumber] = progress.FilesDownloaded;
                    this.downloadThreadFilesTotal[progress.DownloadThreadNumber] = progress.TotalFiles;
                }

                int filesDownloaded = 0;
                int filesTotal = 0;
                for (int i = 0; i < DownloadManager.MaxSimultaneousDownloads; i++)
                {
                    filesDownloaded += this.downloadThreadFilesDownloaded[i];
                    filesTotal += this.downloadThreadFilesTotal[i];
                }

                if (filesTotal > 0)
                {
                    var overallPercentage = (int)Math.Floor(((double)filesDownloaded / (double)filesTotal) * 100);
                    if (overallPercentage > 100)
                    {
                        overallPercentage = 100;
                    }

                    this.mainForm.CurrentActionProgressPercentage = overallPercentage;
                }
            }

        }


        private void TileStitcherProgress_ProgressChanged(object sender, TileStitcherProgress progress)
        {
            if (this.mainForm.ActionsRunning)
            {

                var currentStitchedImagePercentage = ((double)progress.CurrentStitchedImage / (double)progress.TotalStitchedImages);
                var nextStitchedImagePercentage = ((double)(progress.CurrentStitchedImage + 1) / (double)progress.TotalStitchedImages);

                var tilesPercentage = ((double)(progress.CurrentTilesRenderedForCurrentStitchedImage) / (double)progress.TotalImageTilesForCurrentStitchedImage);

                var percentageIncreaseBetweenThisStitchedImageAndNext = nextStitchedImagePercentage - currentStitchedImagePercentage;

                var finalPercentageDbl = (currentStitchedImagePercentage + (percentageIncreaseBetweenThisStitchedImageAndNext * tilesPercentage)) * 100;
                //Debug.WriteLine(finalPercentageDbl);

                var finalPercentage = (int)Math.Floor(finalPercentageDbl);

                if (finalPercentage > 100)
                {
                    finalPercentage = 100;
                }

                this.mainForm.CurrentActionProgressPercentage = finalPercentage;

            }

        }

        private void AFSFileGeneratorProgress_ProgressChanged(object sender, AFSFileGeneratorProgress progress)
        {
            if (this.mainForm.ActionsRunning)
            {
                var precentDone = ((double)progress.FilesCreated / (double)progress.TotalFiles) * 100;

                this.mainForm.CurrentActionProgressPercentage = (int)precentDone;

            }
        }

        public void SaveSettings()
        {
            this.settingsService.SaveSettings(this.settings);
        }
        
        public string ApplicationPath
        {
            get
            {
                //Solution doesn't work when debugging in Visual Studio; but works when running as an executable --> fixed
                //var applicationUri = System.Reflection.Assembly.GetExecutingAssembly().CodeBase;
                //var applicationLocalPath = new Uri(Path.GetDirectoryName(applicationUri)).LocalPath;
                string applicationLocalPath = AppContext.BaseDirectory;

                return applicationLocalPath;

            }
        }


    }
}
