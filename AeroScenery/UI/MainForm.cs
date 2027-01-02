using AeroScenery.AFS2;
using AeroScenery.Common;
using AeroScenery.Controls;
using AeroScenery.Data;
using AeroScenery.Data.Mappers;
using AeroScenery.Data.Models;
using AeroScenery.Download;
using AeroScenery.FileManagement;
using AeroScenery.FSCloudPort;
using AeroScenery.OrthoPhotoSources;
using AeroScenery.Resources;
using AeroScenery.UI;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using log4net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Sockets;
using GMap.NET.WindowsForms.Markers;
using System.Net.NetworkInformation;
using AeroScenery.Extensions.Services;

using AeroScenery.Extensions.Instruments;
using Brushes = System.Drawing.Brushes;

namespace AeroScenery
{
    public partial class MainForm : Form
    {
        public event EventHandler StartStopClicked;
        public event EventHandler<string> ResetGridSquare;
        public Dictionary<string, GridSquareViewModel> SelectedAFS2GridSquares;
        public Dictionary<string, GridSquareViewModel> DownloadedAFS2GridSquares;
        public AFS2GridSquare SelectedAFS2GridSquare;

        //private bool mouseDownOnMap;
        private AFS2Grid afs2Grid;
        private List<DownloadThreadProgressControl> downloadThreadProgressControls;
        private AeroScenery.Common.Point mapMouseDownLocation;
        private IDataRepository dataRepository;
        private GridSquareMapper gridSquareMapper;
        private GMapOverlay activeGridSquareOverlay;
        private GMapOverlay streamedCoverageOverlay;
        private bool streamedCoverageVisible;
        private bool actionsRunning;
        private readonly ILog log = LogManager.GetLogger("AeroScenery");
        private GMapControlManager gMapControlManager;

        // Airport related
        private FSCloudPortService fsCloudPortService;
        private FSCloudPortMarkerManager fsCloudPortMarkerManager;
        private PoiMarkerManager poiMarkerManager;
        private bool poiGroupsVisible;
        private Fs4AirportMarkerManager fs4AirportMarkerManager;
        private bool fs4AirportsVisible;

        private SceneryInstaller sceneryInstaller;
        private FileManager fileManager;

        // Whether we have finished initially updating the UI with settings
        // We can therefore ignore control events until this is true
        private bool uiSetFromSettings;

        private MainFormSideTab currentMainFormSideTab;

        public int afsGridSquareSelectionSize;

        // Whether the user should be shown a dialog about how changing the selection size
        // removes any current selections.
        private bool shownSelectionSizeChangeInfo;

        private List<AFSLevel> afsLevels;

        private bool processCheckBoxListEvents;

        private List<ImageComboItem> orthophotoSourceItems;
        private ImageList orthophotoSourceImages;

        // A run can take hours with nothing on screen changing, so we time the run as a whole and the
        // step being worked on now. Without this there is no way to tell a slow step from a stuck one
        private readonly Stopwatch runStopwatch = new Stopwatch();
        private readonly Stopwatch stepStopwatch = new Stopwatch();
        private System.Windows.Forms.Timer elapsedTimer;
        private string currentStepName;

        private CancellationTokenSource _listeningCancellationTokenSource;
        private CancellationTokenSource _refreshPositionCancellationTokenSource;
        private int _port = 49002;

        private double movingMapTimeStamp = 0;
        private double movingMapLongitude = 0;
        private double movingMapLatitude = 0;
        private double movingMapAltitude = 0;
        private double movingMapHeading = 0;
        private double movingMapSpeed = 0;
        private double movingMapPitch = 0;
        private double movingMapRoll = 0;
        private double movingMapVerticalSpeed = 0;
        private double movingMapElevation = -100; //Value -100 if elevation data is not available
        private double movingMapXpdr = 0;
        private string movingMapAircraftName = "";

        private double movingMapTimeStampLast = 0;
        private double movingMapLongitudeLast = 0;
        private double movingMapLatitudeLast = 0;
        private double movingMapAltitudeLast = 0;
        private double movingMapVerticalSpeedLast = 0;

        private double movingMapTimeStampAverage = 0;
        private double movingMapLongitudeAverage = 0;
        private double movingMapLatitudeAverage = 0;
        private double movingMapTimeStampAverageLast = 0;
        private double movingMapLongitudeAverageLast = 0;
        private double movingMapLatitudeAverageLast = 0;

        private int traceRouteCount = 0;

        private GMapOverlay airplaneMarkers;
        private GMarkerGoogle airplaneMarker;

        private GMapOverlay traceOverlay;
        private GMapRoute traceRoute;

        private bool useUdp = true; // UDP = true, Shared Memory = false
        private GMarkerGoogle airplaneLabelMarker;

        private CancellationTokenSource hudTaskTokenSource;
        private Task hudUpdateTask;

        private HudOverlayControl hudOverlay;


        public MainForm()
        {
            InitializeComponent();

            var mapTypeMenu = this.mapTypeToolStripDropDown.DropDown as ToolStripDropDownMenu;
            if (mapTypeMenu != null)
            {
                mapTypeMenu.ShowCheckMargin = true;
                mapTypeMenu.ShowImageMargin = false;
            }
            this.mapTypeToolStripDropDown.DropDownOpening += (s, e) => this.UpdateMapTypeMenuChecks();

            //NEW_k
            this.elapsedTimer = new System.Windows.Forms.Timer(this.components);
            this.elapsedTimer.Interval = 1000;
            this.elapsedTimer.Tick += ElapsedTimer_Tick;

            this.afs2Grid = new AFS2Grid();
            this.gridSquareMapper = new GridSquareMapper();
            this.gMapControlManager = new GMapControlManager();
            this.fsCloudPortMarkerManager = new FSCloudPortMarkerManager();
            this.poiMarkerManager = new PoiMarkerManager();
            this.fs4AirportMarkerManager = new Fs4AirportMarkerManager();
            this.fsCloudPortService = new FSCloudPortService();
            this.sceneryInstaller = new SceneryInstaller();
            this.fileManager = new FileManager();

            this.actionsRunning = false;

            mainMap.MinZoom = 2;
            mainMap.MaxZoom = 23;
            mainMap.DragButton = MouseButtons.Left;
            mainMap.IgnoreMarkerOnMouseWheel = true;

            SelectedAFS2GridSquares = new Dictionary<string, GridSquareViewModel>();
            DownloadedAFS2GridSquares = new Dictionary<string, GridSquareViewModel>();

            this.downloadThreadProgressControls = new List<DownloadThreadProgressControl>();
            this.uiSetFromSettings = false;

            this.afsGridSquareSelectionSize = 9;
            this.gridSquareSelectionSizeToolstripCombo.SelectedIndex = 0;

            // Initially 4 thread processes implemented for simultaneous download 
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress1);
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress2);
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress3);
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress4);
            //Number of thread processes increased from 4 to 8
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress5);
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress6);
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress7);
            this.downloadThreadProgressControls.Add(this.downloadThreadProgress8);

            this.downloadThreadProgress1.SetDownloadThreadNumber(1);
            this.downloadThreadProgress2.SetDownloadThreadNumber(2);
            this.downloadThreadProgress3.SetDownloadThreadNumber(3);
            this.downloadThreadProgress4.SetDownloadThreadNumber(4);
            this.downloadThreadProgress5.SetDownloadThreadNumber(5);
            this.downloadThreadProgress6.SetDownloadThreadNumber(6);
            this.downloadThreadProgress7.SetDownloadThreadNumber(7);
            this.downloadThreadProgress8.SetDownloadThreadNumber(8);

            // Bars 9-16 match Settings Simultaneous Downloads up to 16. The Downloaders
            // group scrolls when more bars are visible than fit on screen.
            this.downloadersScrollPanel.AutoScroll = true;
            this.downloadersScrollPanel.WrapContents = false;
            this.downloadersScrollPanel.FlowDirection = FlowDirection.TopDown;
            this.downloadersScrollPanel.SizeChanged += DownloadersScrollPanel_SizeChanged;
            for (int n = 9; n <= DownloadManager.MaxSimultaneousDownloads; n++)
            {
                var bar = new DownloadThreadProgressControl();
                bar.Anchor = AnchorStyles.None;
                bar.AutoSize = false;
                bar.AutoSizeMode = AutoSizeMode.GrowOnly;
                bar.BackColor = System.Drawing.SystemColors.ControlLightLight;
                bar.Margin = new Padding(3, 4, 3, 4);
                bar.Name = "downloadThreadProgress" + n;
                bar.Size = new System.Drawing.Size(995, 48);
                bar.TabIndex = n - 1;
                this.downloadersScrollPanel.Controls.Add(bar);
                this.downloadThreadProgressControls.Add(bar);
                bar.SetDownloadThreadNumber(n);
            }
            this.UpdateDownloadProgressBarsFromSettings();

            this.gridSquareLabel.Text = "";
            this.gridSquareBoundaryBox.Text = "";

            this.currentMainFormSideTab = MainFormSideTab.Images;

            this.gMapControlManager.GMapControl = this.mainMap;
            this.fsCloudPortMarkerManager.GMapControl = this.mainMap;
            this.poiMarkerManager.GMapControl = this.mainMap;
            this.fs4AirportMarkerManager.GMapControl = this.mainMap;

            this.shownSelectionSizeChangeInfo = true;

        }

        public void Initialize()
        {
            System.Windows.Forms.ToolTip toolTip1 = new System.Windows.Forms.ToolTip();
            toolTip1.IsBalloon = true;
            toolTip1.InitialDelay = 500;
            toolTip1.SetToolTip(this.generateAFS2LevelsHelpImage, "First set the image resolution with the 'Image Detail (Zoom Level)' slider, then press [Choose for me].\nAeroScenery selects the Aerofly levels that GeoConvert should compile.\nLevel 16 (~2.389 m) is a good default for a full Size 9 square. Use a higher zoom level to make smaller tiles at a higher resolution.");

            System.Windows.Forms.ToolTip toolTip2 = new System.Windows.Forms.ToolTip();
            toolTip2.IsBalloon = true;
            toolTip2.InitialDelay = 500;
            toolTip2.SetToolTip(this.chooseActionsToRunHelpImage, "Use 'Run Default actions' to run the required steps in order.\nIf 'Install Scenery for FS4' is selected, all selected tiles are installed automatically into the Aerofly working user folder set in Settings after conversion finishes.\nUse 'Choose actions to run' to run or repeat single steps (for example convert again after manually editing the stitched images).\nThe toolbar 'Install FS4 Tile' button installs only the currently selected square.");

            System.Windows.Forms.ToolTip toolTip3 = new System.Windows.Forms.ToolTip();
            toolTip3.IsBalloon = true;
            toolTip3.InitialDelay = 500;
            toolTip3.SetToolTip(this.movingMapHelpImage, "Moving map (Aerofly FS2/FS4): turn on 'Broadcast flight info to IP address' under Settings > Miscellaneous settings.\nClick the (?) help icon for the broadcast IP (for example xxx.xxx.xxx.255). Broadcast port is 49002.\nFor FS4 shared-memory tracking, install aeroflybridge.dll from this package into your Aerofly 'external_dll' folder.\nAllow AeroScenery through the firewall / antivirus if the map does not move.");

            toolTip1.SetToolTip(this.imageSourceHelpImage, "First choose the Grid Square Size in the main toolbar, then select the Image Source.\nAerofly sceneries should be based on Size 9, or at least Size 10, at a base resolution.\nFor a first test you can start with a smaller tile.");

            var actionsTip = new System.Windows.Forms.ToolTip();
            actionsTip.IsBalloon = true;
            actionsTip.InitialDelay = 500;
            actionsTip.SetToolTip(this.downloadOsmDataCheckBox, "Writes a PowerShell script to download OpenStreetMap Overpass data for the selected squares.\nEnable this in Settings (Elevation/OSM) first. Run the generated script in the working folder if the automatic run is skipped.");
            actionsTip.SetToolTip(this.downloadElevationDataCheckBox, "Downloads elevation GeoTIFFs from OpenTopography for the selected area.\nSet an OpenTopography API key in Settings first. With SDK GeoConvert, run mesh_conv.bat afterwards. With the built-in converter, use Run Built-in converter and Install Data.");
            actionsTip.SetToolTip(this.runBuiltInElevationConverterCheckBox, "Built-in converter only. Loads the saved GeoTIFF, writes .tth files to geoconvert-tth, and copies them into the elevation folder of the selected convert target.\nAerofly FS4 installs into the FS4 scenery folder. FSG Android installs into fsg_scenery_<name>\\fsg_scenery_<name>_fsg\\scenery\\elevation\\<source>\\. FS4 and FSG (Android) installs both.\nAvailable for Grid Square Size 7 to 11. Independent of Download Elevation Data, so a GeoTIFF edited in QGIS can be converted again.");
            actionsTip.SetToolTip(this.waterMaskingCheckBox, "Applies extra coastline/water masking from Carto Basemaps (OpenStreetMap).\nTurn this on in Settings (Carto API key + enhanced water masking) before it appears here.");
            actionsTip.SetToolTip(this.allowShiftCorrectionCheckBox, "Optional north-south pixel shift applied when GeoConvert runs, for stitched images that sit slightly off the grid.\nEnable the feature in Settings (GeoConvert tab), then set the offset here if a tile is misaligned.");
            actionsTip.SetToolTip(this.shiftCorrectionLevel, "North-south shift in GeoConvert levels (negative = south, positive = north).\nOnly used when Shift Correction is enabled.");
            actionsTip.SetToolTip(this.installSceneryIntoAFSCheckBox, "After conversion finishes, copy FS4 (DXT1) tiles into the FS4 Install Folder from Settings.\nThe toolbar Install FS4 Tile button still installs only the current square.");
            actionsTip.SetToolTip(this.copySceneryToFsgCheckBox, "After conversion finishes, copy FSG Android (ETC2) tiles from *-geoconvert-ttc-mobile into the FSG Scenery Working Folder.\nLayout: fsg_scenery_<name>\\fsg_scenery_<name>_images\\scenery\\images\\<level-9 map>\\*.ttc\nZip the _images folder yourself, rename the zip to .tme, then copy it to the device.");
            actionsTip.SetToolTip(this.convertTargetComboBox, "Built-in converter only. Aerofly FS4 writes DXT1 tiles as now. FSG Android will write ETC2 tiles into ##-geoconvert-ttc-mobile under the AFS Working Scenery Folder.\nHidden when SDK GeoConvert is selected.");
            actionsTip.SetToolTip(this.fixMissingTilesCheckBox, "Generates a PowerShell script that re-downloads only missing or empty image tiles instead of the whole square.");
            actionsTip.SetToolTip(this.shutdownCheckbox, "When sequential GeoConvert is enabled, shut down Windows after every selected action (including Install Scenery) has finished.\nDisabled for parallel GeoConvert because jobs may still be running.");

            var movingMapTip = new System.Windows.Forms.ToolTip();
            movingMapTip.IsBalloon = true;
            movingMapTip.InitialDelay = 500;
            movingMapTip.SetToolTip(this.panel3DRadioButtonUDP, "HUD and aircraft position from Aerofly UDP broadcast (port 49002).\nWorks with FS2 and FS4 when 'Broadcast flight info' is on.");
            movingMapTip.SetToolTip(this.panel3DRadioButtonDLL, "HUD and aircraft position from aeroflybridge.dll shared memory (Aerofly FS4).\nCopy the DLL from Resources\\external_dll into your Aerofly FS4 external_dll folder.");
            movingMapTip.SetToolTip(this.movingMapFixCheckBox, "Keep the map centred; the aircraft symbol moves. Uncheck to pan the map with the aircraft.");
            movingMapTip.SetToolTip(this.movingMapTraceFlightCheckBox, "Draw the flown route on the map.");
            movingMapTip.SetToolTip(this.movingMapHideTilesCheckBox, "Hide working-grid overlays while the moving map is running so the view stays clearer.");

            // Initialize the AFS Levels CheckBoxLists
            afsLevels = new List<AFSLevel>();
            afsLevels.Add(new AFSLevel("Level 9", 9));
            afsLevels.Add(new AFSLevel("Level 10", 10));
            afsLevels.Add(new AFSLevel("Level 11", 11));
            afsLevels.Add(new AFSLevel("Level 12", 12));
            afsLevels.Add(new AFSLevel("Level 13", 13));
            afsLevels.Add(new AFSLevel("Level 14", 14));
            afsLevels.Add(new AFSLevel("Level 15", 15));

            afsLevels.Add(new AFSLevel("Level 7", 7));
            afsLevels.Add(new AFSLevel("Level 8", 8));

            // CheckedListBox inherits DataSource from ListBox but does not support it.
            // Binding here throws NullReferenceException under the debugger (Continue still shows the form).
            this.afsLevelsCheckBoxList.DisplayMember = "Name";
            this.afsLevelsCheckBoxList.ValueMember = "Level";
            this.afsLevelsCheckBoxList.Items.AddRange(afsLevels.ToArray());
            this.afsLevelsCheckBoxList.ClearSelected();

            this.elevationAfsLevelCheckBoxList.DisplayMember = "Name";
            this.elevationAfsLevelCheckBoxList.ValueMember = "Level";
            this.elevationAfsLevelCheckBoxList.Items.AddRange(afsLevels.ToArray());
            this.elevationAfsLevelCheckBoxList.ClearSelected();

            imageSourceComboBox.DisplayMember = "Text";
            imageSourceComboBox.ValueMember = "Value";

            this.orthophotoSourceImages = new ImageList();
            this.orthophotoSourceImages.TransparentColor = System.Drawing.Color.Transparent;
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.world_icon); //0
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.ch_flag); //1
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.es_flag); //2
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.jp_flag); //3
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.no_flag); //4
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.nz_flag); //5
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.se_flag); //6
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.us_flag); //7
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.world_map); //8
            this.orthophotoSourceImages.Images.Add(AeroSceneryImages.cn_flag); //9

            orthophotoSourceItems = new List<ImageComboItem>() {
                new ImageComboItem() { Text = "Bing", Value = OrthophotoSource.Bing, ImageIndex = 0 },
                new ImageComboItem() { Text = "Google", Value = OrthophotoSource.Google, ImageIndex = 0  },
                new ImageComboItem() { Text = "ArcGIS", Value = OrthophotoSource.ArcGIS, ImageIndex = 0  },
                new ImageComboItem() { Text = "ArcGIS (Clarity)", Value = OrthophotoSource.EsriClarity, ImageIndex = 0  },
                new ImageComboItem() { Text = "Here WeGo", Value = OrthophotoSource.HereWeGo, ImageIndex = 0  },
                new ImageComboItem() { Text = "Mapbox", Value = OrthophotoSource.Mapbox, ImageIndex = 0  },

                new ImageComboItem() { Text = "Geoportal (Switzerland)", Value = OrthophotoSource.CH_Geoportal, ImageIndex = 1  },
                new ImageComboItem() { Text = "GSI (Japan)", Value = OrthophotoSource.JP_GSI, ImageIndex = 3  },
                new ImageComboItem() { Text = "Gule Sider (Norway)", Value = OrthophotoSource.NO_GuleSider, ImageIndex = 4  },
                new ImageComboItem() { Text = "Hitta (Sweden)", Value = OrthophotoSource.SE_Hitta, ImageIndex = 6  },
                new ImageComboItem() { Text = "IDEIB (Balearics)", Value = OrthophotoSource.ES_IDEIB, ImageIndex = 2  },
                new ImageComboItem() { Text = "IGN (Spain)", Value = OrthophotoSource.ES_IGN, ImageIndex = 2  },
                new ImageComboItem() { Text = "Lantmateriet (Sweden)", Value = OrthophotoSource.SE_Lantmateriet, ImageIndex = 6  },
                new ImageComboItem() { Text = "Linz (New Zealand)", Value = OrthophotoSource.NZ_Linz, ImageIndex = 5  },
                new ImageComboItem() { Text = "Norge i Bilder (Norway)", Value = OrthophotoSource.NO_NorgeBilder, ImageIndex = 4  },
                new ImageComboItem() { Text = "USGS (US)", Value = OrthophotoSource.US_USGS, ImageIndex = 7  },
                new ImageComboItem() { Text = "Amap Satellite (China)", Value = OrthophotoSource.Amap, ImageIndex = 9  },
                new ImageComboItem() { Text = "Tencent Satellite (China)", Value = OrthophotoSource.Tencent, ImageIndex = 9  },

                //Currently no use of the additional maps 
                //new ImageComboItem() { Text = "Google Maps (just for masking)", Value = OrthophotoSource.GoogleMaps, ImageIndex = 8  },
                //new ImageComboItem() { Text = "Google Roads (just for masking)", Value = OrthophotoSource.GoogleRoads, ImageIndex = 8  },
                //new ImageComboItem() { Text = "Google Road Map (just for masking)", Value = OrthophotoSource.GoogleRoads, ImageIndex = 8  },
                //new ImageComboItem() { Text = "OSM Maps (just for masking)", Value = OrthophotoSource.OSMMaps, ImageIndex = 8  },

                // Carto DB Light is downloaded from Actions (water masking), not as an image source.
                //new ImageComboItem() { Text = "Carto DB Light (just for masking)", Value = OrthophotoSource.CartoDBLight, ImageIndex = 8  }

            };

            imageSourceComboBox.ImageList = this.orthophotoSourceImages;
            imageSourceComboBox.DataSource = orthophotoSourceItems;

            var settings = AeroSceneryManager.Instance.Settings;
            // Hide the box resp. option for running Download Elevation if no API-Key is set in the Settings
            if (settings.OpenTopographyApiKey == "")
            {
                downloadElevationDataCheckBox.Visible = false;
                downloadElevationDataCheckBox.Checked = false;
            }
            else
            {
                downloadElevationDataCheckBox.Visible = true;
            }
            this.UpdateBuiltInElevationUi();

            // Hide the box resp. option for enabling Download OSM Data if Option is Set under Settings
            if (settings.DownloadOSMDataEnable == false)
            {
                downloadOsmDataCheckBox.Visible = false;
                downloadOsmDataCheckBox.Checked = false;
            }
            else
            {
                downloadOsmDataCheckBox.Visible = true;
            }

            if (settings.FixMissingTilesEnable == false)
            {
                fixMissingTilesCheckBox.Visible = false;
                fixMissingTilesCheckBox.Checked = false;
            }
            else
            {
                fixMissingTilesCheckBox.Visible = true;
            }

            if (settings.WaterMaskingEnable == false)
            {
                waterMaskingCheckBox.Visible = false;
                waterMaskingCheckBox.Checked = false;
            }
            else
            {
                waterMaskingCheckBox.Visible = true;
            }

            if (settings.AllowShiftCorrectionEnable == false) 
            {
                allowShiftCorrectionCheckBox.Visible = false;
                allowShiftCorrectionCheckBox.Checked = false;
                shiftCorrectionLevel.Visible = false;
            }
            else
            {
                allowShiftCorrectionCheckBox.Visible = true;
                shiftCorrectionLevel.Visible = true;
                shiftCorrectionLevel.Value = settings.AllowShiftCorrectionLevel.Value;
            }

            this.UpdateUIFromSettings();

            this.dataRepository = new SqlLiteDataRepository();
            this.dataRepository.Settings = AeroSceneryManager.Instance.Settings;
            this.fsCloudPortMarkerManager.LoadAirportsInView = this.LoadOurAirportsForMap;
            this.fsCloudPortMarkerManager.LoadRunwaysForAirport = this.LoadOurRunwaysForAirport;
            this.UpdateShowAirportsToolbar();
            this.HideStreamedCoverage();
            this.HidePoiGroups();
            this.HideFs4Airports();

            this.LoadDownloadedGridSquares();

            versionToolStripLabel.Text = "v" + AeroSceneryManager.Instance.Version;

            this.processCheckBoxListEvents = true;

        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            TextBoxAppender.ConfigureTextBoxAppender(this.logTextBox);

            log.Info(String.Format("AeroScenery v{0} Started", AeroSceneryManager.Instance.Version));

            // Show Airports uses an optional OurAirports import. Do not contact fscloudport.com.
            this.UpdateShowAirportsToolbar();
            this.UpdateBuiltInElevationUi();
            if (AeroSceneryManager.Instance.Settings.ShowAirports.GetValueOrDefault())
            {
                this.fsCloudPortMarkerManager.UpdateFSCloudPortMarkers();
            }

        }


        public void UpdateUIFromSettings()
        {
            log.Info("Updating UI from settings");
            var settings = AeroSceneryManager.Instance.Settings;

            // Orthophoto Source
            if (settings.OrthophotoSource == OrthophotoSource.USGS)
            {
                settings.OrthophotoSource = OrthophotoSource.US_USGS;
            }

            this.imageSourceComboBox.SelectedValue = settings.OrthophotoSource;

            // Zoom Level
            this.zoomLevelTrackBar.Value = settings.ZoomLevel.Value;
            this.setZoomLevelLabelText();


            // AFS Levels To Generate
            for (int i = 0; i < afsLevelsCheckBoxList.Items.Count; i++)
            {
                AFSLevel level = (AFSLevel)afsLevelsCheckBoxList.Items[i];

                //if (settings.AFSLevelsToGenerate.Contains(level.Level))
                if ((settings.AFSLevelsToGenerate.Contains(level.Level)) && level.Level >= 9)
                {
                    level.IsChecked = true;
                    afsLevelsCheckBoxList.SetItemChecked(i, level.IsChecked);
                }

            }

            // Action set
            switch (settings.ActionSet)
            {
                case Common.ActionSet.Custom:
                    this.actionSetComboBox.SelectedIndex = 1;
                    this.SetCustomActions();
                    break;
                case Common.ActionSet.Default:
                    this.actionSetComboBox.SelectedIndex = 0;
                    this.SetDefaultActions();
                    break;
            }

            // Map stuff
            mainMap.MapProvider = GMapProviderHelper.GetGMapProvider(settings.MapControlLastMapType);
            this.UpdateMapTypeMenuChecks();
            if (settings.MapControlLastZoomLevel.HasValue && settings.MapControlLastZoomLevel > 1)
            {
                mainMap.Zoom = settings.MapControlLastZoomLevel.Value;
            }
            else
            {
                mainMap.Zoom = 5;
            }

            if (settings.MapControlLastX.HasValue && settings.MapControlLastY.HasValue)
            {
                mainMap.Position = new PointLatLng(settings.MapControlLastX.Value, settings.MapControlLastY.Value);
            }


            if (AeroSceneryManager.Instance.Settings.ShowAirports.GetValueOrDefault())
            {
                this.showAirportsToolstripButton.Text = "Hide Airports";
            }
            else
            {
                this.showAirportsToolstripButton.Text = "Show Airports";
            }

            this.showStreamedCoverageToolstripButton.Text = this.streamedCoverageVisible
                ? "Hide Global Data"
                : "Show Global Data";

            this.UpdateDownloadProgressBarsFromSettings();

            this.UpdateConverterActionLabel();
            this.UpdateStatusStrip();

            this.uiSetFromSettings = true;

        }

        private void SetDefaultActions()
        {
            this.downloadImageTileCheckBox.Checked = true;
            this.stitchImageTilesCheckBox.Checked = true;
            this.generateAFSFilesCheckBox.Checked = true;
            this.runGeoConvertCheckBox.Checked = true;

            this.fixMissingTilesCheckBox.Checked = false;
            this.downloadOsmDataCheckBox.Checked = false;
            this.downloadElevationDataCheckBox.Checked = false;
            this.runBuiltInElevationConverterCheckBox.Checked = false;

            this.downloadImageTileCheckBox.Enabled = false;
            this.stitchImageTilesCheckBox.Enabled = false;
            this.generateAFSFilesCheckBox.Enabled = false;
            this.runGeoConvertCheckBox.Enabled = false;
            this.installSceneryIntoAFSCheckBox.Enabled = false;
            this.copySceneryToFsgCheckBox.Enabled = false;

            this.fixMissingTilesCheckBox.Enabled = false;
            this.downloadOsmDataCheckBox.Enabled = false;
            this.downloadElevationDataCheckBox.Enabled = false;
            this.runBuiltInElevationConverterCheckBox.Enabled = false;

            this.waterMaskingCheckBox.Checked = false;
            this.allowShiftCorrectionCheckBox.Checked = false;
            this.shiftCorrectionLevel.Value = 0;

            this.waterMaskingCheckBox.Enabled = false;
            this.allowShiftCorrectionCheckBox.Enabled = false;
            this.shiftCorrectionLevel.Enabled = false;
            this.UpdateBuiltInConvertTargetUi();
            this.ApplyDefaultInstallAndCopyActions();

        }

        private void SetCustomActions()
        {
            var settings = AeroSceneryManager.Instance.Settings;
            // Actions
            this.downloadImageTileCheckBox.Checked = settings.DownloadImageTiles.Value;
            this.stitchImageTilesCheckBox.Checked = settings.StitchImageTiles.Value;
            this.generateAFSFilesCheckBox.Checked = settings.GenerateAIDAndTMCFiles.Value;
            this.runGeoConvertCheckBox.Checked = settings.RunGeoConvert.Value;
            //@MOD_k
            this.installSceneryIntoAFSCheckBox.Checked = settings.InstallScenery.Value;
            this.copySceneryToFsgCheckBox.Checked = settings.CopySceneryToFsgWorkingFolder.GetValueOrDefault(false);

            this.fixMissingTilesCheckBox.Checked = settings.FixMissingTilesProcessing.Value;
            this.waterMaskingCheckBox.Checked = settings.WaterMaskingProcessing.Value;
            this.allowShiftCorrectionCheckBox.Checked = settings.AllowShiftCorrectionProcessing.Value;
            this.downloadOsmDataCheckBox.Checked = settings.DownloadOsmData.Value;
            this.downloadElevationDataCheckBox.Checked = settings.DownloadElevationData.Value;
            this.runBuiltInElevationConverterCheckBox.Checked = settings.RunBuiltInElevationConverter.GetValueOrDefault(false);

            this.downloadImageTileCheckBox.Enabled = true;
            this.stitchImageTilesCheckBox.Enabled = true;
            this.generateAFSFilesCheckBox.Enabled = true;
            this.runGeoConvertCheckBox.Enabled = true;
            this.installSceneryIntoAFSCheckBox.Enabled = this.InstallSceneryForFs4IsApplicable();
            this.copySceneryToFsgCheckBox.Enabled = this.CopySceneryToFsgIsApplicable();

            this.fixMissingTilesCheckBox.Enabled = true;
            this.downloadOsmDataCheckBox.Enabled = true;
            this.downloadElevationDataCheckBox.Enabled = true;
            this.UpdateBuiltInElevationUi();

            this.waterMaskingCheckBox.Enabled = true;
            this.allowShiftCorrectionCheckBox.Enabled = true;
            this.shiftCorrectionLevel.Enabled = true;
            this.UpdateBuiltInConvertTargetUi();   


        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            mainMap.Manager.CancelTileCaching();
            mainMap.Dispose();

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            //
            switch (this.currentMainFormSideTab)
            {
                case MainFormSideTab.Images:

                    // Are we currently running actions
                    if (this.ActionsRunning)
                    {
                        // Stop
                        this.mainTabControl.SelectedIndex = 0;
                        this.ActionsRunning = false;
                        this.ResetProgress();
                        this.UnlockUI();
                    }
                    else
                    {
                        if (SceneryGenerationProcessCanStart())
                        {
                            // Start
                            this.mainTabControl.SelectedIndex = 1;
                            this.ActionsRunning = true;
                            this.LockUI();
                            this.ResetProgress();
                        }

                    }

                    StartStopClicked(this, e);
                    break;
                case MainFormSideTab.Elevation:

                    movingMapStartStopButton_Click(this, e);
                    break;
            }

        }

        private void LockUI()
        {
            this.imageSourceComboBox.Enabled = false;
            this.zoomLevelTrackBar.Enabled = false;
            this.autoSelectAFSLevelsButton.Enabled = false;
            this.afsLevelsCheckBoxList.Enabled = false;
            this.actionSetComboBox.Enabled = false;
            this.shutdownCheckbox.Enabled = false;

            this.downloadImageTileCheckBox.Enabled = false;
            this.stitchImageTilesCheckBox.Enabled = false;
            this.generateAFSFilesCheckBox.Enabled = false;
            this.runGeoConvertCheckBox.Enabled = false;
            this.fixMissingTilesCheckBox.Enabled = false;
            this.downloadOsmDataCheckBox.Enabled = false;
            this.downloadElevationDataCheckBox.Enabled = false;
            this.runBuiltInElevationConverterCheckBox.Enabled = false;
            this.installSceneryIntoAFSCheckBox.Enabled = false;
            this.copySceneryToFsgCheckBox.Enabled = false;
            this.waterMaskingCheckBox.Enabled = false;
            this.allowShiftCorrectionCheckBox.Enabled = false;
            this.shiftCorrectionLevel.Enabled = false;
            this.convertTargetComboBox.Enabled = false;

        }

        private void UnlockUI()
        {
            this.imageSourceComboBox.Enabled = true;
            this.zoomLevelTrackBar.Enabled = true;
            this.autoSelectAFSLevelsButton.Enabled = true;
            this.afsLevelsCheckBoxList.Enabled = true;
            this.actionSetComboBox.Enabled = true;
            //this.shutdownCheckbox.Enabled = true;

            // Only re-enable these if run custom actions is selected
            if (AeroSceneryManager.Instance.Settings.ActionSet == ActionSet.Custom)
            {
                this.downloadImageTileCheckBox.Enabled = true;
                this.stitchImageTilesCheckBox.Enabled = true;
                this.generateAFSFilesCheckBox.Enabled = true;
                this.runGeoConvertCheckBox.Enabled = true;
                this.fixMissingTilesCheckBox.Enabled = true;
                this.downloadOsmDataCheckBox.Enabled = true;
                this.downloadElevationDataCheckBox.Enabled = true;
                this.UpdateBuiltInElevationUi();
                this.installSceneryIntoAFSCheckBox.Enabled = this.InstallSceneryForFs4IsApplicable();
                this.copySceneryToFsgCheckBox.Enabled = this.CopySceneryToFsgIsApplicable();
                this.waterMaskingCheckBox.Enabled = true;
                this.allowShiftCorrectionCheckBox.Enabled = true;
                this.shiftCorrectionLevel.Enabled = true;

            }

            this.UpdateBuiltInConvertTargetUi();
        }

        private void ResetProgress()
        {
            foreach (var progressControl in this.downloadThreadProgressControls)
            {
                progressControl.Reset();
            }

            this.currentActionProgressBar.Value = 0;
            this.parentTaskLabel.Text = "Working On AFS Grid Square - of -";
            this.childTaskLabel.Text = "";
        }

        public DownloadThreadProgressControl GetDownloadThreadProgressControl(int downloadThread)
        {
            if (downloadThread < this.downloadThreadProgressControls.Count)
            {
                return this.downloadThreadProgressControls[downloadThread];
            }

            return null;
        }

        private bool SceneryGenerationProcessCanStart()
        {
            switch (AeroSceneryManager.Instance.Settings.OrthophotoSource)
            {
                case OrthophotoSource.US_USGS:

                    if (AeroSceneryManager.Instance.Settings.ZoomLevel.HasValue && AeroSceneryManager.Instance.Settings.ZoomLevel > 16)
                    {
                        var messageBox = new CustomMessageBox("USGS only provides image tile services up to zoom level 16.\nHigher resolution images are available by manual download.\n" +
                            "A way to automate the processing of these manual downloads is being researched for AeroScenery.",
                            "AeroScenery",
                            MessageBoxIcon.Information);

                        messageBox.ShowDialog();
                        return false;
                    }

                    break;
                case OrthophotoSource.NZ_Linz:

                    if (String.IsNullOrEmpty(AeroSceneryManager.Instance.Settings.LinzApiKey))
                    {
                        var messageBox = new CustomMessageBox("A Linz API key must be set before using the Linz image source.\nThis can be set in Settings > Image Source Accounts",
                            "AeroScenery",
                            MessageBoxIcon.Information);

                        messageBox.ShowDialog();
                        return false;
                    }

                    break;
                case OrthophotoSource.Amap:
                case OrthophotoSource.Tencent:

                    if (AeroSceneryManager.Instance.Settings.ZoomLevel.HasValue && AeroSceneryManager.Instance.Settings.ZoomLevel > 18)
                    {
                        var messageBox = new CustomMessageBox("Amap and Tencent satellite tiles are only served up to zoom level 18.",
                            "AeroScenery",
                            MessageBoxIcon.Information);

                        messageBox.ShowDialog();
                        return false;
                    }

                    break;
                case OrthophotoSource.EsriClarity:

                    if (AeroSceneryManager.Instance.Settings.ZoomLevel.HasValue && AeroSceneryManager.Instance.Settings.ZoomLevel > 19)
                    {
                        var messageBox = new CustomMessageBox("ArcGIS (Clarity) tiles are only served up to zoom level 19.",
                            "AeroScenery",
                            MessageBoxIcon.Information);

                        messageBox.ShowDialog();
                        return false;
                    }

                    break;
                case OrthophotoSource.Mapbox:

                    if (String.IsNullOrEmpty(AeroSceneryManager.Instance.Settings.MapboxApiKey))
                    {
                        var messageBox = new CustomMessageBox("Mapbox Access token must be set before using the Mapbox image source.\nThis can be set in Settings > Image Source Accounts",
                            "AeroScenery",
                            MessageBoxIcon.Information);

                        messageBox.ShowDialog();
                        return false;
                    }

                    break;

            }

            return true;
        }

        private void SelectAFSGridSquare(int x, int y)
        {
            double lat = mainMap.FromLocalToLatLng(x, y).Lat;
            double lon = mainMap.FromLocalToLatLng(x, y).Lng;

            // Get the grid square for this lat and lon
            var gridSquare = afs2Grid.GetGridSquareAtLatLon(lat, lon, this.afsGridSquareSelectionSize);

            gridSquareLabel.Text = gridSquare.Name;

            // Create a boundary box using "NWlng, NWlat, SElng, SElat" for use in AFS2 Editor from Nabeelamjad 
            gridSquareBoundaryBox.Text = gridSquare.WestLongitude.ToString("#.#######", CultureInfo.InvariantCulture) + "," + gridSquare.NorthLatitude.ToString("#.#######", CultureInfo.InvariantCulture) + ",";
            gridSquareBoundaryBox.Text = gridSquareBoundaryBox.Text + gridSquare.EastLongitude.ToString("#.#######", CultureInfo.InvariantCulture) + "," + gridSquare.SouthLatitude.ToString("#.#######", CultureInfo.InvariantCulture);

            // Set the map overlay of any previously selected grid square to visisble
            if (this.SelectedAFS2GridSquare != null)
            {
                if (this.SelectedAFS2GridSquares.ContainsKey(this.SelectedAFS2GridSquare.Name))
                {
                    var previouslySelectedGridSquare = this.SelectedAFS2GridSquares[this.SelectedAFS2GridSquare.Name];
                    previouslySelectedGridSquare.GMapOverlay.IsVisibile = true;
                }

            }

            // Clear the previous active overlay
            if (this.activeGridSquareOverlay != null)
            {
                this.activeGridSquareOverlay.Clear();
                this.activeGridSquareOverlay.Dispose();
                this.activeGridSquareOverlay = null;
            }


            // Is this a grid square that is already selected
            if (!this.SelectedAFS2GridSquares.ContainsKey(gridSquare.Name))
            {
                // Add the selected map overlay but make it invislbe for now
                var selectedGridSquare = this.gMapControlManager.DrawGridSquare(gridSquare, GridSquareDisplayType.Selected);
                selectedGridSquare.IsVisibile = false;

                // Add the AFS2 Grid Squrea and the GMapOverlay to the selected grid squares dictionary
                var gridSquareViewModel = new GridSquareViewModel();
                gridSquareViewModel.GMapOverlay = selectedGridSquare;
                gridSquareViewModel.AFS2GridSquare = gridSquare;

                this.SelectedAFS2GridSquares.Add(gridSquare.Name, gridSquareViewModel);

                // Create the active grid square map overlay, let it be visible
                this.activeGridSquareOverlay = this.gMapControlManager.DrawGridSquare(gridSquare, GridSquareDisplayType.Active);
            }
            else
            {
                // Create the active grid square map overlay, let it be visible
                this.activeGridSquareOverlay = this.gMapControlManager.DrawGridSquare(gridSquare, GridSquareDisplayType.Active);
            }

            this.SelectedAFS2GridSquare = gridSquare;
            this.UpdateStatusStrip();
            this.UpdateToolStrip();
            this.KeepStreamedCoverageOnTop();

            log.InfoFormat("Grid square {0} selected", gridSquare.Name);
        }

        private void DeselectAFSGridSquare(int x, int y)
        {
            double lat = mainMap.FromLocalToLatLng(x, y).Lat;
            double lon = mainMap.FromLocalToLatLng(x, y).Lng;

            // Get the grid square for this lat and lon
            var gridSquare = afs2Grid.GetGridSquareAtLatLon(lat, lon, this.afsGridSquareSelectionSize);

            if (gridSquare != null)
            {
                // If this grid square is already selected, deselect it
                if (this.SelectedAFS2GridSquares.ContainsKey(gridSquare.Name))
                {
                    var squareAndOverlay = this.SelectedAFS2GridSquares[gridSquare.Name];

                    mainMap.Overlays.Remove(squareAndOverlay.GMapOverlay);
                    this.SelectedAFS2GridSquares.Remove(gridSquare.Name);
                    this.SelectedAFS2GridSquare = null;
                }

                this.SelectedAFS2GridSquare = null;
                gridSquareLabel.Text = "";
                gridSquareBoundaryBox.Text = "";

                this.activeGridSquareOverlay.Clear();
                this.activeGridSquareOverlay.Dispose();
                this.activeGridSquareOverlay = null;

                this.UpdateStatusStrip();
                this.UpdateToolStrip();
            }

        }

        /// <summary>
        /// Clears any currently selected AFSGridSquares
        /// </summary>
        private void ClearAllSelectedAFSGridSquares()
        {
            foreach (var gridSquare in this.SelectedAFS2GridSquares.Values)
            {
                mainMap.Overlays.Remove(gridSquare.GMapOverlay);
            }


            if (this.activeGridSquareOverlay != null)
            {
                this.activeGridSquareOverlay.Clear();
                this.activeGridSquareOverlay.Dispose();
                this.activeGridSquareOverlay = null;
            }

            mainMap.Refresh();

            this.SelectedAFS2GridSquares.Clear();
            this.SelectedAFS2GridSquare = null;

            this.UpdateStatusStrip();
        }

        private void UpdateStatusStrip()
        {
            this.UpdateWorkingSceneryStatus();
            this.UpdateImageProcessingStatus();

            if (this.statusStripSceneryLabel != null)
            {
                if (this.SelectedAFS2GridSquares.Count == 1)
                {
                    this.statusStripSceneryLabel.Text = "/ 1 Grid Square Selected";
                }
                else
                {
                    this.statusStripSceneryLabel.Text = String.Format("/ {0} Grid Squares Selected",
                        this.SelectedAFS2GridSquares.Count);
                }
            }

            if (this.SelectedAFS2GridSquares.Count > 0)
            {
                this.startStopButton.Enabled = true;
            }
            else
            {
                this.startStopButton.Enabled = false;
            }

            this.UpdateBuiltInElevationUi();
        }

        private void UpdateWorkingSceneryStatus()
        {
            if (this.statusStripLabel1 == null)
            {
                return;
            }

            var settings = AeroSceneryManager.Instance.Settings;
            this.statusStripLabel1.Text = String.Format("Working scenery: {0}",
                DirectoryHelper.GetWorkingSceneryName(settings));
        }

        private void UpdateImageProcessingStatus()
        {
            if (this.statusStripImageProcessingLabel == null)
            {
                return;
            }

            var settings = AeroSceneryManager.Instance.Settings;
            if (settings == null || !settings.EnableImageProcessing.GetValueOrDefault(false))
            {
                this.statusStripImageProcessingLabel.Visible = false;
                this.statusStripImageProcessingLabel.Text = "";
                this.statusStripImageProcessingLabel.ToolTipText = "";
                return;
            }

            string text = FormatAdjustedStitchedImageStatus(settings);
            this.statusStripImageProcessingLabel.Text = text;
            this.statusStripImageProcessingLabel.ToolTipText = text;
            this.statusStripImageProcessingLabel.Visible = true;
        }

        private static string FormatAdjustedStitchedImageStatus(AeroScenery.Common.Settings settings)
        {
            var changed = new List<string>();
            AddChangedInteger(changed, "Brightness", settings.BrightnessAdjustment.GetValueOrDefault(0));
            AddChangedInteger(changed, "Contrast", settings.ContrastAdjustment.GetValueOrDefault(0));
            AddChangedInteger(changed, "Saturation", settings.SaturationAdjustment.GetValueOrDefault(0));
            AddChangedInteger(changed, "Sharpness", settings.SharpnessAdjustment.GetValueOrDefault(0));
            AddChangedInteger(changed, "Red", settings.RedAdjustment.GetValueOrDefault(0));
            AddChangedInteger(changed, "Green", settings.GreenAdjustment.GetValueOrDefault(0));
            AddChangedInteger(changed, "Blue", settings.BlueAdjustment.GetValueOrDefault(0));
            AddChangedTenths(changed, "Gamma", settings.GammaAdjustment.GetValueOrDefault(1.0), 1.0);
            AddChangedTenths(changed, "Bleach", settings.BleachAdjustment.GetValueOrDefault(0.0), 0.0);
            AddChangedTenths(changed, "Vibrance", settings.VibranceAdjustment.GetValueOrDefault(0.0), 0.0);
            AddChangedTenths(changed, "Snow", settings.SnowGroundCover.GetValueOrDefault(0.0), 0.0);

            if (settings.RemoveAlphaChannelAdjustment.GetValueOrDefault(false))
            {
                changed.Add("Replace alpha");
            }

            if (changed.Count == 0)
            {
                return "Adjust Stitched Images: on";
            }

            return "Adjust Stitched Images: " + String.Join(", ", changed);
        }

        private static void AddChangedInteger(List<string> changed, string name, int value)
        {
            if (value == 0)
            {
                return;
            }

            changed.Add(String.Format(CultureInfo.InvariantCulture, "{0} {1:+#;-#;0}", name, value));
        }

        private static void AddChangedTenths(List<string> changed, string name, double value, double neutral)
        {
            if (Math.Abs(value - neutral) <= 0.0001)
            {
                return;
            }

            changed.Add(String.Format(CultureInfo.InvariantCulture, "{0} {1:0.0}", name, value));
        }

        private void UpdateToolStrip()
        {
            if (this.SelectedAFS2GridSquare != null)
            {
                if (!this.DownloadedAFS2GridSquares.ContainsKey(this.SelectedAFS2GridSquare.Name))
                {
                    this.toolStripDownloadedLabel.Text = "Not Downloaded";
                    toolStripDownloadedLabel.Image = imageList1.Images[0];
                    resetSquareToolStripButton.Enabled = false;
                }
                else
                {
                    this.toolStripDownloadedLabel.Text = "Downloaded";
                    toolStripDownloadedLabel.Image = imageList1.Images[1];
                    resetSquareToolStripButton.Enabled = true;
                }
            }

            if (this.SelectedAFS2GridSquare != null)
            {
                this.openImageFolderToolstripButton.Enabled = true;
                this.deleteImagesToolStripButton.Enabled = true;
                this.openMapToolStripDropDownButton.Enabled = true;
                this.installSceneryToolStripButton.Enabled = true;
                this.copyToClipboardToolStripButton.Enabled = true;
            }
            else
            {
                this.openImageFolderToolstripButton.Enabled = false;
                this.deleteImagesToolStripButton.Enabled = false;
                this.openMapToolStripDropDownButton.Enabled = false;
                this.installSceneryToolStripButton.Enabled = false;
                this.copyToClipboardToolStripButton.Enabled = false;
            }

        }

        public void LoadDownloadedGridSquares()
        {
            var gridSquares = this.dataRepository.GetAllGridSquares();

            foreach (GridSquare gridSquare in gridSquares)
            {
                var afs2GridSqure = this.gridSquareMapper.ToAFS2GridSquare(gridSquare);
                var displayType = IsElevationOnlyGridSquare(gridSquare)
                    ? GridSquareDisplayType.Data
                    : GridSquareDisplayType.Downloaded;
                var polygonOverlay = this.gMapControlManager.DrawGridSquare(afs2GridSqure, displayType);

                var gridSquareViewModel = new GridSquareViewModel();
                gridSquareViewModel.GMapOverlay = polygonOverlay;
                gridSquareViewModel.AFS2GridSquare = afs2GridSqure;

                this.DownloadedAFS2GridSquares[afs2GridSqure.Name] = gridSquareViewModel;

            }

            this.KeepStreamedCoverageOnTop();
        }

        public void AddDownloadedGridSquare(AFS2GridSquare afs2GridSqure)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => this.AddDownloadedGridSquare(afs2GridSqure)));
                return;
            }

            var polygonOverlay = this.gMapControlManager.DrawGridSquare(afs2GridSqure, GridSquareDisplayType.Downloaded);

            var gridSquareViewModel = new GridSquareViewModel();
            gridSquareViewModel.GMapOverlay = polygonOverlay;
            gridSquareViewModel.AFS2GridSquare = afs2GridSqure;

            this.DownloadedAFS2GridSquares[afs2GridSqure.Name] = gridSquareViewModel;
            this.KeepStreamedCoverageOnTop();

        }
        public void AddDataGridSquare(AFS2GridSquare afs2GridSqure)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => this.AddDataGridSquare(afs2GridSqure)));
                return;
            }

            var polygonOverlay = this.gMapControlManager.DrawGridSquare(afs2GridSqure, GridSquareDisplayType.Data);

            var gridSquareViewModel = new GridSquareViewModel();
            gridSquareViewModel.GMapOverlay = polygonOverlay;
            gridSquareViewModel.AFS2GridSquare = afs2GridSqure;

            this.DownloadedAFS2GridSquares[afs2GridSqure.Name] = gridSquareViewModel;
            this.KeepStreamedCoverageOnTop();
        }

        public void PromoteElevationOnlySquareToDownloaded(AFS2GridSquare afs2GridSquare)
        {
            GridSquareViewModel existing;
            if (this.DownloadedAFS2GridSquares.TryGetValue(afs2GridSquare.Name, out existing)
                && existing.GMapOverlay != null)
            {
                this.RemoveMapOverlay(existing.GMapOverlay);
            }

            this.AddDownloadedGridSquare(afs2GridSquare);
        }

        private void RemoveMapOverlay(GMapOverlay overlay)
        {
            if (overlay == null)
            {
                return;
            }

            this.mainMap.Overlays.Remove(overlay);
            overlay.Clear();
            overlay.Dispose();
        }

        private static bool IsElevationOnlyGridSquare(GridSquare gridSquare)
        {
            return gridSquare != null && gridSquare.ElevationDownloaded == 1 && gridSquare.Fixed == 0;
        }

        private void settingsButton_Click(object sender, EventArgs e)
        {
            var settingsForm = new SettingsForm();

            settingsForm.FormClosed += (s, args) =>
            {
                this.UpdateFromSettings();
            };

            settingsForm.Show();
            if (settingsForm.StartPosition == FormStartPosition.CenterParent)
            {
                var x = Location.X + (Width - settingsForm.Width) / 2;
                var y = Location.Y + (Height - settingsForm.Height) / 2;
                settingsForm.Location = new System.Drawing.Point(Math.Max(x, 0), Math.Max(y, 0));
            }

        }

        private void UpdateFromSettings()
        {
            var settings = AeroSceneryManager.Instance.Settings;

            this.fixMissingTilesCheckBox.Visible =
                settings.FixMissingTilesEnable.Value;
            if (settings.FixMissingTilesEnable.Value == false)
            {
                this.fixMissingTilesCheckBox.Checked = false;
            }   
            fixMissingTiles_CheckedChanged(this.fixMissingTilesCheckBox, EventArgs.Empty);

            this.waterMaskingCheckBox.Visible =
                settings.WaterMaskingEnable.Value;
            if (settings.WaterMaskingEnable.Value == false)
            {
                this.waterMaskingCheckBox.Checked = false;
            }
            waterMaskingCheckBox_CheckedChanged(this.waterMaskingCheckBox, EventArgs.Empty);

            this.allowShiftCorrectionCheckBox.Visible =
                settings.AllowShiftCorrectionEnable.Value;

            if (settings.AllowShiftCorrectionEnable.Value == false)
            {
                this.allowShiftCorrectionCheckBox.Checked = false;
            }
            allowShiftCorrectionCheckBox_CheckedChanged(this.fixMissingTilesCheckBox, EventArgs.Empty);

            this.shiftCorrectionLevel.Visible =
                settings.AllowShiftCorrectionEnable.Value;
            if (settings.AllowShiftCorrectionEnable.Value == false)
            {
                this.shiftCorrectionLevel.Value = 0;
            }
            shiftCorrectionLevel_ValueChanged(this.shiftCorrectionLevel, EventArgs.Empty);

            this.downloadOsmDataCheckBox.Visible =
                settings.DownloadOSMDataEnable.Value;
            if (settings.DownloadOSMDataEnable.Value == false)
            {
                this.downloadOsmDataCheckBox.Checked = false;
            }
            downloadOsmDataCheckBox_CheckedChanged(this.downloadOsmDataCheckBox, EventArgs.Empty);

            if (settings.OpenTopographyApiKey == "")
            {
                this.downloadElevationDataCheckBox.Visible = false;
                this.downloadElevationDataCheckBox.Checked = false;
                this.runBuiltInElevationConverterCheckBox.Checked = false;
            }
            else
            {
                this.downloadElevationDataCheckBox.Visible = true;
            }
            downloadElevationDataCheckBox_CheckedChanged(this.downloadElevationDataCheckBox, EventArgs.Empty);
            this.UpdateBuiltInElevationUi();

            this.UpdateDownloadProgressBarsFromSettings();
            this.UpdateShowAirportsToolbar();
            this.UpdateConverterActionLabel();
            this.UpdateStatusStrip();
        }

        private void UpdateConverterActionLabel()
        {
            bool builtIn = AeroSceneryManager.Instance.Settings.UseBuiltInTtcConverter.GetValueOrDefault(true);
            this.runGeoConvertCheckBox.Text = builtIn ? "Run Built-in converter" : "Run GeoConvert";
            this.UpdateBuiltInConvertTargetUi();
        }

        private void UpdateBuiltInConvertTargetUi()
        {
            if (this.convertTargetComboBox == null)
            {
                return;
            }

            var settings = AeroSceneryManager.Instance.Settings;
            bool builtIn = settings.UseBuiltInTtcConverter.GetValueOrDefault(true);
            this.convertTargetComboBox.Visible = builtIn;
            this.convertTargetComboBox.Enabled = builtIn && !this.ActionsRunning;
            this.runGeoConvertCheckBox.AutoSize = !builtIn;
            if (builtIn)
            {
                this.runGeoConvertCheckBox.Width = 168;
            }

            int target = settings.BuiltInConvertTarget.GetValueOrDefault(0);
            if (target < 0 || target > 2)
            {
                target = 0;
            }

            if (this.convertTargetComboBox.SelectedIndex != target)
            {
                this.convertTargetComboBox.SelectedIndex = target;
            }

            this.UpdateCopySceneryToFsgVisibility();
            this.UpdateInstallSceneryForFs4Visibility();
            this.UpdateBuiltInElevationUi();
        }

        private void UpdateBuiltInElevationUi()
        {
            if (this.runBuiltInElevationConverterCheckBox == null)
            {
                return;
            }

            var settings = AeroSceneryManager.Instance.Settings;
            // Do not read downloadElevationDataCheckBox.Visible here. During startup the form
            // is not shown yet, and WinForms then reports every child control as invisible.
            bool downloadAvailable = !String.IsNullOrEmpty(settings.OpenTopographyApiKey);
            bool builtIn = settings.UseBuiltInTtcConverter.GetValueOrDefault(true);
            bool show = downloadAvailable && builtIn;
            this.runBuiltInElevationConverterCheckBox.Visible = show;

            bool customActions = settings.ActionSet == ActionSet.Custom && !this.ActionsRunning;
            bool supportedSize = DirectTthWriter.SupportsGridSquareLevel(this.afsGridSquareSelectionSize);
            bool supportedSelection = supportedSize && this.SelectedElevationSquaresSupportBuiltInConverter();
            this.runBuiltInElevationConverterCheckBox.Enabled = show && customActions && supportedSelection;

            bool settingsChanged = false;

            // Without an OpenTopography key both elevation options stay off in settings.xml.
            // After the key is entered again, the checkboxes must be set manually.
            if (!downloadAvailable)
            {
                if (this.downloadElevationDataCheckBox.Checked)
                {
                    this.downloadElevationDataCheckBox.Checked = false;
                }
                if (settings.DownloadElevationData.GetValueOrDefault(false))
                {
                    settings.DownloadElevationData = false;
                    settingsChanged = true;
                }
                if (this.runBuiltInElevationConverterCheckBox.Checked
                    || settings.RunBuiltInElevationConverter.GetValueOrDefault(false))
                {
                    this.runBuiltInElevationConverterCheckBox.Checked = false;
                    settings.RunBuiltInElevationConverter = false;
                    settingsChanged = true;
                }
            }

            // A size above 11, or SDK GeoConvert, clears the option so settings.xml matches the UI.
            if ((!builtIn || this.afsGridSquareSelectionSize > 11)
                && (this.runBuiltInElevationConverterCheckBox.Checked
                    || settings.RunBuiltInElevationConverter.GetValueOrDefault(false)))
            {
                this.runBuiltInElevationConverterCheckBox.Checked = false;
                settings.RunBuiltInElevationConverter = false;
                settingsChanged = true;
            }

            if (settingsChanged)
            {
                AeroSceneryManager.Instance.SaveSettings();
            }
        }

        private bool SelectedElevationSquaresSupportBuiltInConverter()
        {
            if (this.SelectedAFS2GridSquares == null || this.SelectedAFS2GridSquares.Count == 0)
            {
                return false;
            }

            foreach (var square in this.SelectedAFS2GridSquares.Values)
            {
                string[] parts = square.AFS2GridSquare.Name.Split('_');
                int level;
                if (parts.Length < 2 || !int.TryParse(parts[1], out level) || !DirectTthWriter.SupportsGridSquareLevel(level))
                {
                    return false;
                }
            }

            return true;
        }

        public bool CopySceneryToFsgIsApplicable()
        {
            var settings = AeroSceneryManager.Instance.Settings;
            if (!settings.UseBuiltInTtcConverter.GetValueOrDefault(true))
            {
                return false;
            }

            int target = settings.BuiltInConvertTarget.GetValueOrDefault(0);
            return target == 1 || target == 2;
        }

        private void UpdateCopySceneryToFsgVisibility()
        {
            if (this.copySceneryToFsgCheckBox == null)
            {
                return;
            }

            bool show = this.CopySceneryToFsgIsApplicable();
            this.copySceneryToFsgCheckBox.Visible = show;
            if (!show)
            {
                return;
            }

            if (!this.ActionsRunning
                && AeroSceneryManager.Instance.Settings.ActionSet == ActionSet.Custom)
            {
                this.copySceneryToFsgCheckBox.Enabled = true;
            }
        }

        public bool InstallSceneryForFs4IsApplicable()
        {
            var settings = AeroSceneryManager.Instance.Settings;
            if (!settings.UseBuiltInTtcConverter.GetValueOrDefault(true))
            {
                return true;
            }

            int target = settings.BuiltInConvertTarget.GetValueOrDefault(0);
            return target != 1;
        }

        private void UpdateInstallSceneryForFs4Visibility()
        {
            if (this.installSceneryIntoAFSCheckBox == null)
            {
                return;
            }

            bool show = this.InstallSceneryForFs4IsApplicable();
            this.installSceneryIntoAFSCheckBox.Visible = show;
            this.UpdateShutdownComputerWhenDoneState();
            if (!show)
            {
                return;
            }

            if (!this.ActionsRunning
                && AeroSceneryManager.Instance.Settings.ActionSet == ActionSet.Custom)
            {
                this.installSceneryIntoAFSCheckBox.Enabled = true;
            }
        }

        private void convertTargetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!this.uiSetFromSettings)
            {
                return;
            }

            int index = this.convertTargetComboBox.SelectedIndex;
            if (index < 0)
            {
                index = 0;
            }

            AeroSceneryManager.Instance.Settings.BuiltInConvertTarget = index;
            AeroSceneryManager.Instance.SaveSettings();
            this.UpdateCopySceneryToFsgVisibility();
            this.UpdateInstallSceneryForFs4Visibility();
            this.ApplyDefaultInstallAndCopyActions();
        }

        /// <summary>
        /// Default Actions checks FS4 install and/or FSG copy from the convert-target dropdown.
        /// </summary>
        private void ApplyDefaultInstallAndCopyActions()
        {
            if (AeroSceneryManager.Instance.Settings.ActionSet != Common.ActionSet.Default)
            {
                return;
            }

            this.installSceneryIntoAFSCheckBox.Checked = this.InstallSceneryForFs4IsApplicable();
            this.copySceneryToFsgCheckBox.Checked = this.CopySceneryToFsgIsApplicable();
            this.installSceneryIntoAFSCheckBox.Enabled = false;
            this.copySceneryToFsgCheckBox.Enabled = false;
        }

        private void DownloadersScrollPanel_SizeChanged(object sender, EventArgs e)
        {
            this.SizeDownloadProgressBars();
        }

        private int GetConfiguredSimultaneousDownloads()
        {
            var settings = AeroSceneryManager.Instance.Settings;
            int simultaneous = (settings.SimultaneousDownloads.HasValue) ? settings.SimultaneousDownloads.Value : 8;
            if (simultaneous < 1)
            {
                simultaneous = 1;
            }
            if (simultaneous > DownloadManager.MaxSimultaneousDownloads)
            {
                simultaneous = DownloadManager.MaxSimultaneousDownloads;
            }
            return simultaneous;
        }

        private void UpdateDownloadProgressBarsFromSettings()
        {
            if (this.downloadThreadProgressControls == null || this.downloadThreadProgressControls.Count == 0)
            {
                return;
            }

            int simultaneous = this.GetConfiguredSimultaneousDownloads();
            for (int i = 0; i < this.downloadThreadProgressControls.Count; i++)
            {
                this.downloadThreadProgressControls[i].Visible = i < simultaneous;
            }

            this.SizeDownloadProgressBars();
            this.downloadersScrollPanel.PerformLayout();
        }

        private void SizeDownloadProgressBars()
        {
            if (this.downloadersScrollPanel == null || this.downloadThreadProgressControls == null)
            {
                return;
            }

            int actionWidth = this.currentActionProgressBar != null
                ? this.currentActionProgressBar.Width
                : this.downloadersScrollPanel.ClientSize.Width - 10;

            int leftInTab = this.groupBox1.Left + this.downloadersScrollPanel.Left;
            int actionLeft = this.currentActionProgressBar != null ? this.currentActionProgressBar.Left : leftInTab;
            int leftMargin = Math.Max(0, actionLeft - leftInTab);

            int available = this.downloadersScrollPanel.ClientSize.Width - leftMargin - 8;
            int width = Math.Min(actionWidth, available);
            if (width < 200)
            {
                width = 200;
            }

            foreach (var bar in this.downloadThreadProgressControls)
            {
                bar.Anchor = AnchorStyles.None;
                bar.AutoSize = false;
                bar.Margin = new Padding(leftMargin, 4, 3, 4);
                bar.Height = 48;
                bar.FitToWidth(width);
            }
        }

        private void UpdateShowAirportsToolbar()
        {
            var repo = this.dataRepository as SqlLiteDataRepository;
            int count = 0;
            if (repo != null)
            {
                count = repo.GetOurAirportCount();
            }

            bool hasData = count > 0;
            this.showAirportsToolstripButton.Visible = hasData;
            this.showAirportsToolstripButton.Enabled = hasData;

            if (!hasData)
            {
                AeroSceneryManager.Instance.Settings.ShowAirports = false;
                this.fsCloudPortMarkerManager.RemoveAllFSCloudPortMarkers();
            }

            if (AeroSceneryManager.Instance.Settings.ShowAirports.GetValueOrDefault())
            {
                this.showAirportsToolstripButton.Text = "Hide Airports";
            }
            else
            {
                this.showAirportsToolstripButton.Text = "Show Airports";
            }

            if (this.streamedCoverageVisible)
            {
                this.ShowFs4Airports();
                this.KeepStreamedCoverageOnTop();
            }
        }

        private IList<FSCloudPortAirport> LoadOurAirportsForMap(RectLatLng bounds, double zoom)
        {
            var repo = this.dataRepository as SqlLiteDataRepository;
            if (repo == null)
            {
                return new List<FSCloudPortAirport>();
            }

            var types = OurAirportsImporter.TypesForZoom(zoom);
            double west = Math.Min(bounds.Left, bounds.Right);
            double east = Math.Max(bounds.Left, bounds.Right);
            double south = Math.Min(bounds.Bottom, bounds.Top);
            double north = Math.Max(bounds.Bottom, bounds.Top);

            var rows = repo.GetOurAirportsInBounds(west, east, south, north, types, 400);
            var result = new List<FSCloudPortAirport>();
            foreach (var row in rows)
            {
                result.Add(new FSCloudPortAirport
                {
                    ICAO = row.Ident,
                    Name = row.Name,
                    Latitude = row.Latitude,
                    Longitude = row.Longitude,
                    Type = row.Type,
                    ElevationFt = row.ElevationFt,
                    Url = row.Url
                });
            }

            return result;
        }

        private IList<OurRunway> LoadOurRunwaysForAirport(string ident)
        {
            var repo = this.dataRepository as SqlLiteDataRepository;
            if (repo == null)
            {
                return new List<OurRunway>();
            }

            return repo.GetOurRunwaysForAirport(ident);
        }

        private void MainMap_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                this.mapMouseDownLocation = new AeroScenery.Common.Point(e.X, e.Y);
            }
        }

        private void MainMap_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                this.OpenGridSquareFolderAtMapPoint(e.X, e.Y);
                return;
            }

            if (this.mapMouseDownLocation != null)
            {
                // Are we showing an airport popup
                if (this.fsCloudPortMarkerManager.PopupShown)
                {
                    // The first click is a click to open it.
                    // We therefore need to count clicks and close after the second click
                    if (this.fsCloudPortMarkerManager.ClickCount > 0)
                    {
                        this.fsCloudPortMarkerManager.CloseAirportPopup();
                    }

                    this.fsCloudPortMarkerManager.ClickCount++;

                }
                else
                {
                    if (e.Button == System.Windows.Forms.MouseButtons.Left)
                    {
                        var mouseUpLocation = new System.Drawing.Point(e.X, e.Y);

                        var dx = Math.Abs(mouseUpLocation.X - this.mapMouseDownLocation.X);
                        var dy = Math.Abs(mouseUpLocation.Y - this.mapMouseDownLocation.Y);

                        // If there was little movement it was probably meant as a click
                        // rather than a drag
                        if (dx < 10 && dy < 10)
                        {
                            if (!this.mainMap.IsMouseOverMarker)
                            {
                                switch (this.currentMainFormSideTab)
                                {
                                    case MainFormSideTab.Images:
                                        this.SelectAFSGridSquare(e.X, e.Y);
                                        break;
                                    case MainFormSideTab.Elevation:
                                        // Just to try out
                                        //this.SelectAFSGridSquare(e.X, e.Y);
                                        break;
                                }
                            }
                        }
                        else
                        {
                            if (AeroSceneryManager.Instance.Settings.ShowAirports.GetValueOrDefault())
                            {
                                this.fsCloudPortMarkerManager.UpdateFSCloudPortMarkers();
                            }
                        }
                    }
                }

            }

        }

        private void OpenGridSquareFolderAtMapPoint(int x, int y)
        {
            double lat = this.mainMap.FromLocalToLatLng(x, y).Lat;
            double lon = this.mainMap.FromLocalToLatLng(x, y).Lng;
            var gridSquare = this.afs2Grid.GetGridSquareAtLatLon(lat, lon, this.afsGridSquareSelectionSize);
            if (gridSquare == null || String.IsNullOrEmpty(gridSquare.Name))
            {
                return;
            }

            this.OpenGridSquareFolder(gridSquare);
        }

        private void ShowGridSquareInfo(AFS2GridSquare gridSquare)
        {
            if (gridSquare == null || String.IsNullOrEmpty(gridSquare.Name))
            {
                return;
            }

            var record = this.dataRepository.FindGridSquare(gridSquare.Name);
            using (var form = new GridSquareInfoForm(gridSquare.Name, record))
            {
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void mainMap_DoubleClick(object sender, EventArgs e)
        {
            var evt = (MouseEventArgs)e;
            this.mapMouseDownLocation = null;

            double lat = mainMap.FromLocalToLatLng(evt.X, evt.Y).Lat;
            double lon = mainMap.FromLocalToLatLng(evt.X, evt.Y).Lng;

            // Get the grid square for this lat and lon
            var gridSquare = afs2Grid.GetGridSquareAtLatLon(lat, lon, this.afsGridSquareSelectionSize);

            if (this.SelectedAFS2GridSquares.ContainsKey(gridSquare.Name))
            {
                switch (this.currentMainFormSideTab)
                {
                    case MainFormSideTab.Images:
                        this.DeselectAFSGridSquare(evt.X, evt.Y);
                        break;
                    case MainFormSideTab.Elevation:
                        // Just to try out
                        //this.DeselectAFSGridSquare(evt.X, evt.Y);
                        break;
                }
            }
        }

        private void openInGoogleMapsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.SelectedAFS2GridSquare != null)
            {
                var selectedGridSquare = this.SelectedAFS2GridSquare;
                var googleMapsUrl = "https://www.google.com/maps/@{0},{1},60000m/data=!3m1!1e3";

                string latStr = selectedGridSquare.GetCenter().Lat.ToString("#.####################", CultureInfo.InvariantCulture);
                string lngStr = selectedGridSquare.GetCenter().Lng.ToString("#.####################", CultureInfo.InvariantCulture);

                System.Diagnostics.Process.Start(String.Format(googleMapsUrl, latStr, lngStr));

                // Additionally copy the center coordinates to the clipoard as "<lon> <lat>" for use in TSC-Files of Aerofly
                var centerCoodinateStr = selectedGridSquare.GetCenter().Lng.ToString("#.########", CultureInfo.InvariantCulture) + " " + selectedGridSquare.GetCenter().Lat.ToString("#.########", CultureInfo.InvariantCulture);
                Clipboard.SetData(DataFormats.Text, (Object)centerCoodinateStr);
            }
        }

        private void openInBingMApsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.SelectedAFS2GridSquare != null)
            {
                var selectedGridSquare = this.SelectedAFS2GridSquare;
                var bingMapsUrl = "https://www.bing.com/maps/default.aspx?cp={0}~{1}&lvl=10&style=h";

                string latStr = selectedGridSquare.GetCenter().Lat.ToString("#.####################", CultureInfo.InvariantCulture);
                string lngStr = selectedGridSquare.GetCenter().Lng.ToString("#.####################", CultureInfo.InvariantCulture);

                System.Diagnostics.Process.Start(String.Format(bingMapsUrl, latStr, lngStr));

                // Additionally copy the center coordinates to the clipoard as "<lon> <lat>" for use in TSC-Files of Aerofly
                var centerCoodinateStr = selectedGridSquare.GetCenter().Lng.ToString("#.########", CultureInfo.InvariantCulture) + " " + selectedGridSquare.GetCenter().Lat.ToString("#.########", CultureInfo.InvariantCulture);
                Clipboard.SetData(DataFormats.Text, (Object)centerCoodinateStr);
            }
        }
        // Additional "Open in Map" type for Google Earth (Web-version only)
        private void openInGoogleEarthToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.SelectedAFS2GridSquare != null)
            {
                var selectedGridSquare = this.SelectedAFS2GridSquare;
                var googleEarthUrl = "https://earth.google.com/web/@{0},{1},2000a,40000d,40y,0h,80t,0r";

                string latStr = selectedGridSquare.GetCenter().Lat.ToString("#.####################", CultureInfo.InvariantCulture);
                string lngStr = selectedGridSquare.GetCenter().Lng.ToString("#.####################", CultureInfo.InvariantCulture);

                System.Diagnostics.Process.Start(String.Format(googleEarthUrl, latStr, lngStr));

                // Additionally copy the center coordinates to the clipoard as "<lon> <lat>" for use in TSC-Files of Aerofly
                var centerCoodinateStr = selectedGridSquare.GetCenter().Lng.ToString("#.########", CultureInfo.InvariantCulture) + " " + selectedGridSquare.GetCenter().Lat.ToString("#.########", CultureInfo.InvariantCulture);
                Clipboard.SetData(DataFormats.Text, (Object)centerCoodinateStr);
            }
        }


        private void openImageFolderToolstripButton_Click(object sender, EventArgs e)
        {
            this.ShowGridSquareInfo(this.SelectedAFS2GridSquare);
        }

        private void OpenGridSquareFolder(AFS2GridSquare gridSquare)
        {
            if (gridSquare == null)
            {
                return;
            }

            var gridSquareDirectory = AeroSceneryManager.Instance.Settings.WorkingDirectory + gridSquare.Name;

            Clipboard.SetData(DataFormats.Text, (Object)gridSquare.Name);

            if (Directory.Exists(gridSquareDirectory))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = gridSquareDirectory,
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            else
            {
                var messageBox = new CustomMessageBox(String.Format("There is no image folder yet for grid square {0}", gridSquare.Name),
                    "AeroScenery",
                    MessageBoxIcon.Information);

                messageBox.ShowDialog();
            }
        }

        private async void deleteImagesToolStripButton_ClickAsync(object sender, EventArgs e)
        {
            if (this.SelectedAFS2GridSquare != null)
            {
                var gridSquareDirectory = AeroSceneryManager.Instance.Settings.WorkingDirectory + this.SelectedAFS2GridSquare.Name;

                if (Directory.Exists(gridSquareDirectory))
                {
                    using (var deleteSquareOptionsForm = new DeleteSquareOptionsForm())
                    {
                        var result = deleteSquareOptionsForm.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            var deleteTask = this.fileManager.DeleteGridSquareFilesAsync(gridSquareDirectory, deleteSquareOptionsForm.DeleteMapImageTiles, deleteSquareOptionsForm.DeleteStitchedImages,
                                deleteSquareOptionsForm.DeleteGeoconvertRawImages, deleteSquareOptionsForm.DeleteTTCFiles);

                            var fileOperationProgressForm = new FileOperationProgressForm();
                            fileOperationProgressForm.MessageText = "Deleting Files";
                            fileOperationProgressForm.Title = "Deleting Files";

                            fileOperationProgressForm.FileOperationTask = deleteTask;
                            await fileOperationProgressForm.DoTaskAsync();
                            fileOperationProgressForm = null;

                            // Additionally delete the OSM folder in the root folder of the tile (seperate treatment needed) & also the new trees folder should be added as option!
                            if (deleteSquareOptionsForm.DeleteOSMFolder == true)
                            {
                                // ...
                            }
                        }
                    }

                }
                else
                {
                    var messageBox = new CustomMessageBox(String.Format("There is no image folder yet for grid square {0}", this.SelectedAFS2GridSquare.Name),
                        "AeroScenery",
                        MessageBoxIcon.Information);

                    messageBox.ShowDialog();
                }
            }
        }

        private void imageSourceComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.uiSetFromSettings)
            {
                var settings = AeroSceneryManager.Instance.Settings;
                settings.OrthophotoSource = (OrthophotoSource)this.imageSourceComboBox.SelectedValue;

                AeroSceneryManager.Instance.SaveSettings();
            }

        }

        private void actionSetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.uiSetFromSettings)
            {
                switch (this.actionSetComboBox.SelectedIndex)
                {
                    // Default
                    case 0:
                        AeroSceneryManager.Instance.Settings.ActionSet = Common.ActionSet.Default;
                        this.SetDefaultActions();
                        break;
                    // Custom
                    case 1:
                        AeroSceneryManager.Instance.Settings.ActionSet = Common.ActionSet.Custom;
                        this.SetCustomActions();
                        break;
                }

                AeroSceneryManager.Instance.SaveSettings();
            }

        }

        private void setZoomLevelLabelText()
        {
            double metersPerPixel = 0;

            switch (this.zoomLevelTrackBar.Value)
            {
                case 12:
                    metersPerPixel = 38.2185;
                    break;
                case 13:
                    metersPerPixel = 19.1093;
                    break;
                case 14:
                    metersPerPixel = 9.5546;
                    break;
                case 15:
                    metersPerPixel = 4.7773;
                    break;
                case 16:
                    metersPerPixel = 2.3887;
                    break;
                case 17:
                    metersPerPixel = 1.1943;
                    break;
                case 18:
                    metersPerPixel = 0.5972;
                    break;
                case 19:
                    metersPerPixel = 0.2986;
                    break;
                case 20:
                    metersPerPixel = 0.1493;
                    break;
            }

            this.zoomLevelLabel.Text = String.Format("{0} - {1} meters/pixel", this.zoomLevelTrackBar.Value, metersPerPixel.ToString("0.000"));
        }

        private void zoomLevelTrackBar_Scroll(object sender, EventArgs e)
        {
            this.setZoomLevelLabelText();
            AeroSceneryManager.Instance.Settings.ZoomLevel = this.zoomLevelTrackBar.Value;
            AeroSceneryManager.Instance.SaveSettings();
        }

        private void gridSquareLevelsCheckBoxList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (uiSetFromSettings && processCheckBoxListEvents)
            {
                var settings = AeroSceneryManager.Instance.Settings;

                //var checkedLevel = e.Index + 9;
                var afsLevel = (AFSLevel)this.afsLevelsCheckBoxList.Items[e.Index];
                var checkedLevel = afsLevel.Level;

                if (e.NewValue == CheckState.Checked)
                {
                    afsLevel.IsChecked = true;
                }
                else
                {
                    afsLevel.IsChecked = false;
                }

                // Don't let anyone select levels that are smaller than the grid square selection size
                if (checkedLevel < this.afsGridSquareSelectionSize)
                {
                    e.NewValue = e.CurrentValue;

                    CustomMessageBox message = new CustomMessageBox("You cannnot selected an AFS Level bigger than the grid square selection size.",
                        "AeroScenery", MessageBoxIcon.Information);

                    message.ShowDialog();
                }
                else
                {
                    if (settings.AFSLevelsToGenerate.Contains(checkedLevel))
                    {
                        settings.AFSLevelsToGenerate.Remove(checkedLevel);
                    }
                    else
                    {
                        settings.AFSLevelsToGenerate.Add(checkedLevel);
                    }
                }

                AeroSceneryManager.Instance.SaveSettings();
            }

        }

        private void downloadImageTileCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (downloadImageTileCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.DownloadImageTiles = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.DownloadImageTiles = false;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void fixMissingTiles_CheckedChanged(object sender, EventArgs e)
        {
            if (fixMissingTilesCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.FixMissingTilesProcessing = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.FixMissingTilesProcessing = false;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void stitchImageTilesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (stitchImageTilesCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.StitchImageTiles = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.StitchImageTiles = false;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void waterMaskingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (waterMaskingCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.WaterMaskingProcessing = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.WaterMaskingProcessing = false;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void allowShiftCorrectionCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (allowShiftCorrectionCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.AllowShiftCorrectionProcessing = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.AllowShiftCorrectionProcessing = false;
                this.shiftCorrectionLevel.Value = 0;
                AeroSceneryManager.Instance.Settings.AllowShiftCorrectionLevel = 0;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void shiftCorrectionLevel_ValueChanged(object sender, EventArgs e)
        {
            AeroSceneryManager.Instance.Settings.AllowShiftCorrectionLevel = (int)shiftCorrectionLevel.Value;

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void generateAFSFilesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (generateAFSFilesCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.GenerateAIDAndTMCFiles = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.GenerateAIDAndTMCFiles = false;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void copySceneryToFsgCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            AeroSceneryManager.Instance.Settings.CopySceneryToFsgWorkingFolder = this.copySceneryToFsgCheckBox.Checked;
            AeroSceneryManager.Instance.SaveSettings();
        }

        private void runGeoConvertCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (runGeoConvertCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.RunGeoConvert = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.RunGeoConvert = false;
            }
            
            UpdateShutdownComputerWhenDoneState();

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void installSceneryIntoAFSCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (installSceneryIntoAFSCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.InstallScenery = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.InstallScenery = false;
            }

            UpdateShutdownComputerWhenDoneState();

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void UpdateShutdownComputerWhenDoneState()
        {
            bool allowed =
                this.runGeoConvertCheckBox.Checked &&
                this.InstallSceneryForFs4IsApplicable() &&
                this.installSceneryIntoAFSCheckBox.Checked;

            this.shutdownCheckbox.Enabled = allowed;

            if (!allowed)
            {
                this.shutdownCheckbox.Checked = false;
            }
        }

        private void downloadOsmDataCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (downloadOsmDataCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.DownloadOsmData = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.DownloadOsmData = false;
            }
            AeroSceneryManager.Instance.SaveSettings();
        }

        private void downloadElevationDataCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (downloadElevationDataCheckBox.Checked)
            {
                AeroSceneryManager.Instance.Settings.DownloadElevationData = true;
            }
            else
            {
                AeroSceneryManager.Instance.Settings.DownloadElevationData = false;
            }

            AeroSceneryManager.Instance.SaveSettings();
        }

        private void runBuiltInElevationConverterCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            AeroSceneryManager.Instance.Settings.RunBuiltInElevationConverter = this.runBuiltInElevationConverterCheckBox.Checked;
            AeroSceneryManager.Instance.SaveSettings();
        }

        private void helpToolStripButton_Click(object sender, EventArgs e)
        {
            var url = "https://github.com/chrispriv/aeroscenery-mod";
            System.Diagnostics.Process.Start(url);
        }

        public void UpdateParentTaskLabel(string parentTask)
        {
            this.parentTaskLabel.Text = parentTask;
        }

        public void UpdateChildTaskLabel(string childTask)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => this.UpdateChildTaskLabel(childTask)));
                return;
            }

            this.childTaskLabel.Text = childTask;
            this.StartTimingStep(childTask);
        }

        public void UpdateChildTaskProgress(string childTask)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => this.UpdateChildTaskProgress(childTask)));
                return;
            }

            this.childTaskLabel.Text = childTask;
            // The WinForms timer is WM_TIMER, which is starved while tile progress is posted.
            // Refresh the clocks here so they keep moving during the in-process converter.
            this.UpdateElapsedLabels();
        }


        public void UpdateTaskLabels(string parentTask, string childTask)
        {
            this.parentTaskLabel.Text = parentTask;
            this.childTaskLabel.Text = childTask;
        }


        /// <summary>
        /// Starts the clocks for a new run. Both the run and its current step are timed, and the
        /// labels are refreshed once a second so that a long step still looks alive.
        /// </summary>
        public void StartElapsedClock()
        {
            this.currentStepName = null;
            this.runStopwatch.Restart();
            this.stepStopwatch.Restart();
            this.elapsedTimer.Start();

            this.UpdateElapsedLabels();
        }

        /// <summary>
        /// Stops the clocks and leaves the totals on screen. The log keeps them too, since that is
        /// the only record left once the window is closed.
        /// </summary>
        private void StopElapsedClock(bool finished)
        {
            if (!this.runStopwatch.IsRunning)
            {
                return;
            }

            this.elapsedTimer.Stop();
            this.runStopwatch.Stop();
            this.stepStopwatch.Stop();

            if (this.currentStepName != null)
            {
                log.Info(String.Format("{0} took {1}", this.currentStepName, FormatElapsed(this.stepStopwatch.Elapsed)));
                this.currentStepName = null;
            }

            log.Info(String.Format("Run {0} after {1}", finished ? "finished" : "stopped", FormatElapsed(this.runStopwatch.Elapsed)));

            this.UpdateElapsedLabels();

            this.statusStripElapsedLabel.Text = String.Format("{0} {1}",
                finished ? "Finished in" : "Stopped after",
                FormatElapsed(this.runStopwatch.Elapsed));
        }

        /// <summary>
        /// Times the step that is starting, and logs how long the one it replaces took. Every step
        /// change goes through the child task label, which is why the timing hangs off it.
        /// </summary>
        private void StartTimingStep(string stepName)
        {
            // Label updates outside a run - "Finished", "Stopped" - are not steps and must not
            // restart a clock that has already been stopped
            if (!this.runStopwatch.IsRunning || stepName == this.currentStepName)
            {
                return;
            }

            if (this.currentStepName != null)
            {
                log.Info(String.Format("{0} took {1}", this.currentStepName, FormatElapsed(this.stepStopwatch.Elapsed)));
            }

            this.currentStepName = stepName;
            this.stepStopwatch.Restart();

            this.UpdateElapsedLabels();
        }

        private void ElapsedTimer_Tick(object sender, EventArgs e)
        {
            this.UpdateElapsedLabels();
        }

        private void UpdateElapsedLabels()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(this.UpdateElapsedLabels));
                return;
            }

            this.runElapsedLabel.Text = String.Format("Elapsed {0}", FormatElapsed(this.runStopwatch.Elapsed));

            this.stepElapsedLabel.Text = this.currentStepName != null
                ? String.Format("this step {0}", FormatElapsed(this.stepStopwatch.Elapsed))
                : "";

            // Once the run is over the status strip says how it ended, so only touch it while running
            if (this.runStopwatch.IsRunning)
            {
                this.statusStripElapsedLabel.Text = String.Format("Running {0}", FormatElapsed(this.runStopwatch.Elapsed));
            }
        }

        /// <summary>
        /// Hours, minutes and seconds. TimeSpan's own "hh" wraps at a day and these runs can pass it.
        /// </summary>
        private static string FormatElapsed(TimeSpan elapsed)
        {
            return String.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}",
                (int)elapsed.TotalHours,
                elapsed.Minutes,
                elapsed.Seconds);
        }


        public bool ActionsRunning
        {
            get
            {
                return this.actionsRunning;
            }
            set
            {
                this.actionsRunning = value;

                if (this.actionsRunning)
                {
                    this.startStopButton.Text = "Stop";
                }
                else
                {
                    this.startStopButton.Text = "Start";
                }
            }
        }

        private void resetSquareToolStripButton_Click(object sender, EventArgs e)
        {
            var messageBox = new CustomMessageBox("Are you sure you want to reset the downloaded status of this grid square? (No files will be deleted).",
                "AeroScenery",
                MessageBoxIcon.Question);

            messageBox.SetButtons(
                new string[] { "Yes", "No" },
                new DialogResult[] { DialogResult.Yes, DialogResult.No });

            DialogResult result = messageBox.ShowDialog();

            if (result == DialogResult.Yes)
            {
                if (this.SelectedAFS2GridSquare != null)
                {
                    if (this.DownloadedAFS2GridSquares.ContainsKey(this.SelectedAFS2GridSquare.Name))
                    {
                        ResetGridSquare(this, this.SelectedAFS2GridSquare.Name);

                        var squareName = this.SelectedAFS2GridSquare.Name;
                        var downloadedGridSquare = this.DownloadedAFS2GridSquares[squareName];
                        this.RemoveMapOverlay(downloadedGridSquare.GMapOverlay);
                        this.DownloadedAFS2GridSquares.Remove(squareName);

                        GridSquareViewModel selectedGridSquare;
                        if (this.SelectedAFS2GridSquares.TryGetValue(squareName, out selectedGridSquare)
                            && selectedGridSquare != null)
                        {
                            this.RemoveMapOverlay(selectedGridSquare.GMapOverlay);
                            selectedGridSquare.GMapOverlay = null;
                            this.SelectedAFS2GridSquares.Remove(squareName);
                        }

                        this.SelectedAFS2GridSquare = null;
                        gridSquareLabel.Text = "";
                        gridSquareBoundaryBox.Text = "";

                        this.RemoveMapOverlay(this.activeGridSquareOverlay);
                        this.activeGridSquareOverlay = null;

                        this.mainMap.Refresh();
                        this.UpdateStatusStrip();
                        this.UpdateToolStrip();

                    }
                }
            }
        }

        public int CurrentActionProgressPercentage
        {
            get
            {
                return this.currentActionProgressBar.Value;
            }
            set
            {
                this.currentActionProgressBar.Value = value;
            }
        }

        public void ActionsComplete()
        {
            this.mainTabControl.SelectedIndex = 0;

            var finished = this.actionsRunning;
            this.StopElapsedClock(finished);
            
            this.ActionsRunning = false;
            this.ResetProgress();
            this.UnlockUI();
        }

        private void gridSquareSelectionSizeToolstripCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;

            // If any grid squares are selected and the message hasn't been show before,
            // show a message to say that the selection will be lost when changing size
            if (this.SelectedAFS2GridSquares.Count() > 0 && this.shownSelectionSizeChangeInfo)
            {
                var messageBox = new CustomMessageBox("Changing the grid square selection size removes any current selections.\nAeroScenery can only process one size of grid square per run.",
                    "AeroScenery", MessageBoxIcon.Information);

                messageBox.ShowDialog();

                this.shownSelectionSizeChangeInfo = false;
            }

            int? minAFSLevel = null;

            switch (this.gridSquareSelectionSizeToolstripCombo.SelectedIndex)
            {
                // 9
                case 0:
                    this.afsGridSquareSelectionSize = 9;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 9;
                    break;

                // 10
                case 1:
                    this.afsGridSquareSelectionSize = 10;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 10;
                    break;

                // 11
                case 2:
                    this.afsGridSquareSelectionSize = 11;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 11;
                    break;

                // 12
                case 3:
                    this.afsGridSquareSelectionSize = 12;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 12;
                    break;

                // 13
                case 4:
                    this.afsGridSquareSelectionSize = 13;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 13;
                    break;

                // 14
                case 5:
                    this.afsGridSquareSelectionSize = 14;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 14;
                    break;

                // 7
                case 6:
                    this.afsGridSquareSelectionSize = 7;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 7;
                    break;

                // 8
                case 7:
                    this.afsGridSquareSelectionSize = 8;
                    this.ClearAllSelectedAFSGridSquares();
                    minAFSLevel = 8;
                    break;
            }

            if (minAFSLevel.HasValue)
            {
                this.processCheckBoxListEvents = false;

                for (int index = 0; index < this.afsLevelsCheckBoxList.Items.Count; ++index)
                {
                    var afsLevel = (AFSLevel)this.afsLevelsCheckBoxList.Items[index];

                    if (afsLevel.Level < minAFSLevel.Value)
                    {
                        this.afsLevelsCheckBoxList.SetItemChecked(index, false);
                        afsLevel.IsChecked = false;
                        settings.AFSLevelsToGenerate.Remove(afsLevel.Level);
                    }
                }

                AeroSceneryManager.Instance.SaveSettings();

                this.processCheckBoxListEvents = true;
            }

            this.UpdateBuiltInElevationUi();
        }

        private void sideTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (this.sideTabControl.SelectedIndex)
            {
                case 0:
                    this.currentMainFormSideTab = MainFormSideTab.Images;
                    this.startStopButton.Enabled = false;
                    break;
                case 1:
                    this.currentMainFormSideTab = MainFormSideTab.Elevation;
                    this.ClearAllSelectedAFSGridSquares();
                    this.startStopButton.Enabled = true;
                    break;
            }

        }

        private void CultivationEditorForm_CultivationEditorFormClosed(object sender, EventArgs e)
        {
            this.mainMap.DisableFocusOnMouseEnter = false;
        }

        private void AutoSelectAFSLevelsButton_Click(object sender, EventArgs e)
        {
            var zoomLevel = AeroSceneryManager.Instance.Settings.ZoomLevel;

            List<int> afsLevels = new List<int>();

            switch (this.afsGridSquareSelectionSize)
            {
                case 7:
                    afsLevels.Add(7);

                    break;
                case 8:
                    afsLevels.Add(8);

                    break;

                case 9:

                    afsLevels.Add(9);
                    //afsLevels.Add(10);
                    //afsLevels.Add(11);
                    //afsLevels.Add(12);
                    if (zoomLevel > 12)
                    {
                        afsLevels.Add(10);
                    }
                    if (zoomLevel > 13)
                    {
                        afsLevels.Add(11);
                    }
                    if (zoomLevel > 14)
                    {
                        afsLevels.Add(12);
                    }

                    if (zoomLevel > 15)
                    {
                        afsLevels.Add(13);
                    }

                    if (zoomLevel > 16)
                    {
                        afsLevels.Add(14);
                    }

                    if (zoomLevel > 17)
                    {
                        afsLevels.Add(15);
                    }

                    break;


                case 10:

                    afsLevels.Add(10);
                    //afsLevels.Add(11);
                    //afsLevels.Add(12);
                    if (zoomLevel > 13)
                    {
                        afsLevels.Add(11);
                    }
                    if (zoomLevel > 14)
                    {
                        afsLevels.Add(12);
                    }
                    if (zoomLevel > 15)
                    {
                        afsLevels.Add(13);
                    }

                    if (zoomLevel > 16)
                    {
                        afsLevels.Add(14);
                    }

                    if (zoomLevel > 17)
                    {
                        afsLevels.Add(15);
                    }

                    break;

                case 11:

                    afsLevels.Add(11);
                    //afsLevels.Add(12);
                    //afsLevels.Add(13);
                    if (zoomLevel > 14)
                    {
                        afsLevels.Add(12);
                    }

                    if (zoomLevel > 15)
                    {
                        afsLevels.Add(13);
                    }

                    if (zoomLevel > 16)
                    {
                        afsLevels.Add(14);
                    }

                    if (zoomLevel > 17)
                    {
                        afsLevels.Add(15);
                    }

                    break;

                case 12:

                    afsLevels.Add(12);
                    //afsLevels.Add(13);
                    if (zoomLevel > 15)
                    {
                        afsLevels.Add(13);
                    }

                    if (zoomLevel > 16)
                    {
                        afsLevels.Add(14);
                    }

                    if (zoomLevel > 17)
                    {
                        afsLevels.Add(15);
                    }

                    break;
                case 13:

                    afsLevels.Add(13);
                    //afsLevels.Add(14);
                    if (zoomLevel > 16)
                    {
                        afsLevels.Add(14);
                    }

                    if (zoomLevel > 17)
                    {
                        afsLevels.Add(15);
                    }

                    break;
                case 14:
                    afsLevels.Add(14);

                    if (zoomLevel > 17)
                    {
                        afsLevels.Add(15);
                    }

                    break;
            }

            this.SetAFSLevels(afsLevels);
        }

        private void SetAFSLevels(List<int> afsLevels)
        {
            // Uncheck everything first
            for (int i = 0; i < afsLevelsCheckBoxList.Items.Count; i++)
            {
                AFSLevel level = (AFSLevel)afsLevelsCheckBoxList.Items[i];
                level.IsChecked = false;
                afsLevelsCheckBoxList.SetItemChecked(i, false);
            }

            // Check what needs to be checked
            for (int i = 0; i < afsLevelsCheckBoxList.Items.Count; i++)
            {
                AFSLevel level = (AFSLevel)afsLevelsCheckBoxList.Items[i];

                if (afsLevels.Contains(level.Level))
                {
                    level.IsChecked = true;
                    afsLevelsCheckBoxList.SetItemChecked(i, level.IsChecked);
                }

            }

            AeroSceneryManager.Instance.Settings.AFSLevelsToGenerate = afsLevels;
        }


        private void MainMap_OnMapZoomChanged()
        {
            AeroSceneryManager.Instance.Settings.MapControlLastZoomLevel = Convert.ToInt32(this.mainMap.Zoom);

            if (AeroSceneryManager.Instance.Settings.ShowAirports.GetValueOrDefault())
            {
                this.fsCloudPortMarkerManager.UpdateFSCloudPortMarkers();
            }

            if (this.poiGroupsVisible)
            {
                this.poiMarkerManager.UpdateForZoom(this.mainMap.Zoom);
            }

            if (this.fs4AirportsVisible)
            {
                this.fs4AirportMarkerManager.UpdateForZoom(this.mainMap.Zoom);
            }
        }

        private void MainMap_OnMapDrag()
        {
            AeroSceneryManager.Instance.Settings.MapControlLastX = this.mainMap.Position.Lat;
            AeroSceneryManager.Instance.Settings.MapControlLastY = this.mainMap.Position.Lng;
        }

        private void MainMap_OnMarkerClick(GMap.NET.WindowsForms.GMapMarker item, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (item.Tag != null)
                {
                    var icao = item.Tag.ToString();
                    this.fsCloudPortMarkerManager.ShowAirportPopup(icao, this, e.Location);
                }
            }
        }

        private void showAirportsToolstripButton_Click(object sender, EventArgs e)
        {
            // We need to hide airports
            if (AeroSceneryManager.Instance.Settings.ShowAirports.GetValueOrDefault())
            {
                AeroSceneryManager.Instance.Settings.ShowAirports = false;
                this.showAirportsToolstripButton.Text = "Show Airports";
                this.fsCloudPortMarkerManager.RemoveAllFSCloudPortMarkers();

            }
            // We need to show airports
            else
            {
                AeroSceneryManager.Instance.Settings.ShowAirports = true;
                this.showAirportsToolstripButton.Text = "Hide Airports";
                this.fsCloudPortMarkerManager.UpdateFSCloudPortMarkers();
            }
        }

        private void showStreamedCoverageToolstripButton_Click(object sender, EventArgs e)
        {
            if (this.streamedCoverageVisible)
            {
                this.HideStreamedCoverage();
            }
            else
            {
                this.ShowStreamedCoverage();
            }
        }

        private void ShowStreamedCoverage()
        {
            string streamedDirectory = DirectoryHelper.FindFs4StreamedImagesDirectory(AeroSceneryManager.Instance.Settings);
            string installDirectory = DirectoryHelper.FindFs4InstallImagesDirectory();
            bool streamedExists = !String.IsNullOrEmpty(streamedDirectory) && Directory.Exists(streamedDirectory);
            bool installExists = !String.IsNullOrEmpty(installDirectory) && Directory.Exists(installDirectory);

            if (!streamedExists && !installExists)
            {
                string message = "The global scenery folder was not found:\n" + streamedDirectory;
                if (String.IsNullOrEmpty(installDirectory))
                {
                    message += "\n\nThe Aerofly FS 4 install folder was not found in the registry.";
                }
                else
                {
                    message += "\n\nThe install image folder was not found:\n" + installDirectory;
                }

                MessageBox.Show(
                    message,
                    "AeroScenery",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.HideStreamedCoverage();
                return;
            }

            List<StreamedTtcTile> streamedTiles;
            List<StreamedTtcTile> installTiles;
            try
            {
                streamedTiles = streamedExists
                    ? StreamedTtcCoverage.Scan(streamedDirectory)
                    : new List<StreamedTtcTile>();
                // Install tiles live in subfolders such as us. World tiles stay below level 9.
                installTiles = installExists
                    ? StreamedTtcCoverage.Scan(installDirectory, true)
                    : new List<StreamedTtcTile>();
            }
            catch (Exception ex)
            {
                log.Error("Failed to scan global scenery image tiles", ex);
                MessageBox.Show(
                    "The global scenery folders could not be scanned.",
                    "AeroScenery",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.HideStreamedCoverage();
                return;
            }

            List<StreamedTtcTile> tiles = StreamedTtcCoverage.Merge(streamedTiles, installTiles);
            if (tiles.Count == 0)
            {
                string scanned = streamedExists ? streamedDirectory : installDirectory;
                MessageBox.Show(
                    "No global scenery image tiles of levels 9 to 14 were found in:\n" + scanned,
                    "AeroScenery",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.HideStreamedCoverage();
                return;
            }

            this.HideStreamedCoverage();
            this.streamedCoverageOverlay = this.gMapControlManager.DrawStreamedCoverage(tiles);
            this.streamedCoverageVisible = true;
            this.showStreamedCoverageToolstripButton.Text = "Hide Global Data";
            this.ShowPoiGroups();
            this.ShowFs4Airports();
            this.KeepStreamedCoverageOnTop();

            log.InfoFormat(
                "Global data: {0} tiles ({1} streamed from {2}, {3} install from {4})",
                tiles.Count,
                streamedTiles.Count,
                streamedExists ? streamedDirectory : "none",
                installTiles.Count,
                installExists ? installDirectory : "none");
        }

        private void HideStreamedCoverage()
        {
            this.RemoveMapOverlay(this.streamedCoverageOverlay);
            this.streamedCoverageOverlay = null;
            this.streamedCoverageVisible = false;
            this.HidePoiGroups();
            this.HideFs4Airports();
            if (this.showStreamedCoverageToolstripButton != null)
            {
                this.showStreamedCoverageToolstripButton.Text = "Show Global Data";
            }
        }

        private void ShowPoiGroups()
        {
            string poiDirectory = DirectoryHelper.FindFs4InstallPoiDirectory();
            if (String.IsNullOrEmpty(poiDirectory) || !Directory.Exists(poiDirectory))
            {
                this.HidePoiGroups();
                return;
            }

            List<Fs4PoiGroup> groups;
            try
            {
                groups = Fs4PoiGroups.Scan(poiDirectory);
            }
            catch (Exception ex)
            {
                log.Error("Failed to scan POI groups", ex);
                this.HidePoiGroups();
                return;
            }

            if (groups.Count == 0)
            {
                this.HidePoiGroups();
                return;
            }

            this.poiMarkerManager.Show(groups, this.mainMap.Zoom);
            this.poiGroupsVisible = true;
            log.InfoFormat("POI groups: {0} from {1}", groups.Count, poiDirectory);
        }

        private void HidePoiGroups()
        {
            if (this.poiMarkerManager != null)
            {
                this.poiMarkerManager.Hide();
            }

            this.poiGroupsVisible = false;
        }

        private void ShowFs4Airports()
        {
            var repo = this.dataRepository as SqlLiteDataRepository;
            if (repo == null || repo.GetOurAirportCount() <= 0)
            {
                this.HideFs4Airports();
                return;
            }

            string streamedDirectory = DirectoryHelper.FindFs4StreamedAirportsDirectory(AeroSceneryManager.Instance.Settings);
            string installDirectory = DirectoryHelper.FindFs4InstallAirportsDirectory();

            Dictionary<string, long> airportSizes;
            try
            {
                airportSizes = Fs4IncludedAirports.Scan(streamedDirectory, installDirectory);
            }
            catch (Exception ex)
            {
                log.Error("Failed to scan FS4 airports", ex);
                this.HideFs4Airports();
                return;
            }

            Dictionary<string, OurAirport> lookup = repo.GetOurAirportLookup();
            var airports = new List<Fs4AirportMarker>();
            foreach (KeyValuePair<string, long> entry in airportSizes)
            {
                string code = entry.Key;
                OurAirport airport;
                if (!lookup.TryGetValue(code, out airport) || airport == null)
                {
                    continue;
                }

                airports.Add(new Fs4AirportMarker
                {
                    Code = code,
                    Name = String.IsNullOrEmpty(airport.Name) || airport.Name.Equals(code, StringComparison.OrdinalIgnoreCase)
                        ? code
                        : airport.Name + " (" + code + ")",
                    Type = airport.Type,
                    SizeBytes = entry.Value,
                    Latitude = airport.Latitude,
                    Longitude = airport.Longitude
                });
            }

            if (airports.Count == 0)
            {
                this.HideFs4Airports();
                return;
            }

            this.fs4AirportMarkerManager.Show(airports, this.mainMap.Zoom);
            this.fs4AirportsVisible = true;
            log.InfoFormat("FS4 airports: {0} shown from {1} codes", airports.Count, airportSizes.Count);
        }

        private void HideFs4Airports()
        {
            if (this.fs4AirportMarkerManager != null)
            {
                this.fs4AirportMarkerManager.Hide();
            }

            this.fs4AirportsVisible = false;
        }

        /// <summary>
        /// New tile overlays are appended and would otherwise cover the streamed coverage.
        /// POI, airport, aircraft and trace overlays stay above the coverage.
        /// </summary>
        private void KeepStreamedCoverageOnTop()
        {
            if (this.streamedCoverageVisible && this.streamedCoverageOverlay != null)
            {
                this.BringOverlayToFront(this.streamedCoverageOverlay);
            }

            if (this.poiMarkerManager != null)
            {
                this.poiMarkerManager.BringToFront();
            }

            if (this.fs4AirportMarkerManager != null)
            {
                this.fs4AirportMarkerManager.BringToFront();
            }

            this.fsCloudPortMarkerManager.BringAirportMarkersToFront();
            this.BringOverlayToFront(this.airplaneMarkers);
            this.BringOverlayToFront(this.traceOverlay);
            this.mainMap.Refresh();
        }

        private void BringOverlayToFront(GMapOverlay overlay)
        {
            if (overlay == null || !this.mainMap.Overlays.Contains(overlay))
            {
                return;
            }

            this.mainMap.Overlays.Remove(overlay);
            this.mainMap.Overlays.Add(overlay);
        }

        private void mapTypeToolStripDropDown_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (e.ClickedItem.Tag)
            {
                case "GoogleHybrid":
                    this.mainMap.MapProvider = GMapProviders.GoogleHybridMap;
                    break;
                case "GoogleSatellite":
                    this.mainMap.MapProvider = GMapProviders.GoogleSatelliteMap;
                    break;
                case "GoogleStandard":
                    this.mainMap.MapProvider = GMapProviders.GoogleMap;
                    break;
                case "BingHybrid":
                    this.mainMap.MapProvider = GMapProviders.BingHybridMap;
                    break;
                case "BingSatellite":
                    this.mainMap.MapProvider = GMapProviders.BingSatelliteMap;
                    break;
                case "BingStandard":
                    this.mainMap.MapProvider = GMapProviders.BingMap;
                    break;
                case "OpenStreetMap":
                    this.mainMap.MapProvider = GMapProviders.OpenCycleMap;
                    break;
                case "GoogleTerrain":
                    this.mainMap.MapProvider = GMapProviders.GoogleTerrainMap;
                    break;
            }

            var mapProviderName = this.mainMap.MapProvider.GetType();
            AeroSceneryManager.Instance.Settings.MapControlLastMapType = mapProviderName.Name.Replace("Provider", "");
            this.UpdateMapTypeMenuChecks();
        }

        private void UpdateMapTypeMenuChecks()
        {
            string tag = this.GetCurrentMapTypeTag();
            foreach (ToolStripItem item in this.mapTypeToolStripDropDown.DropDownItems)
            {
                var menuItem = item as ToolStripMenuItem;
                if (menuItem != null)
                {
                    menuItem.Checked = menuItem.Tag != null
                        && string.Equals(menuItem.Tag.ToString(), tag, StringComparison.Ordinal);
                }
            }
        }

        private string GetCurrentMapTypeTag()
        {
            var provider = this.mainMap.MapProvider;
            if (provider == GMapProviders.GoogleHybridMap) return "GoogleHybrid";
            if (provider == GMapProviders.GoogleSatelliteMap) return "GoogleSatellite";
            if (provider == GMapProviders.GoogleMap) return "GoogleStandard";
            if (provider == GMapProviders.GoogleTerrainMap) return "GoogleTerrain";
            if (provider == GMapProviders.BingHybridMap) return "BingHybrid";
            if (provider == GMapProviders.BingSatelliteMap) return "BingSatellite";
            if (provider == GMapProviders.BingMap) return "BingStandard";
            if (provider == GMapProviders.OpenCycleMap) return "OpenStreetMap";
            return "";
        }

        private void MainTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // Prevent users returning to the map page if actions are running
            if (actionsRunning && e.TabPageIndex == 0)
            {
                e.Cancel = true;
            }
        }

        private void afsLevelsCheckBoxList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void afsLevelsCheckBoxList_Leave(object sender, EventArgs e)
        {
            this.afsLevelsCheckBoxList.ClearSelected();
        }

        private void sideTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // Prevent users returning to the map page if actions are running
            if (actionsRunning)
            {
                e.Cancel = true;
            }
        }

        private async void InstallSceneryToolStripButton_ClickAsync(object sender, EventArgs e)
        {
            if (this.SelectedAFS2GridSquare != null)
            {
                await this.InstallSceneryForGridSquareAsync(this.SelectedAFS2GridSquare, true);
            }

        }
        /// <summary>
        /// Installs the ttc files of a grid square into the Aerofly scenery folder.
        /// Shared by the toolbar button and the Install Scenery action, which differ only in whether
        /// the user is asked to confirm first.
        /// </summary>
        public async Task InstallSceneryForGridSquareAsync(AFS2GridSquare afs2GridSquare, bool confirmWithUser)
        {
            var gridSquareDirectory = AeroSceneryManager.Instance.Settings.WorkingDirectory + afs2GridSquare.Name;

            if (Directory.Exists(gridSquareDirectory))
            {
                var result = this.sceneryInstaller.ConfirmSceneryInstallation(afs2GridSquare, confirmWithUser);

                if (result == DialogResult.Yes)
                {
                    var ttcFiles = new List<string>();

                    var duplicateResult = this.sceneryInstaller.CheckForDuplicateTTCFiles(afs2GridSquare, confirmWithUser, out ttcFiles);

                    if (duplicateResult == null || duplicateResult == DialogResult.OK)
                    {
                        if (ttcFiles.Count == 0)
                        {
                            log.WarnFormat("No ttc files to install for grid square {0} and the current image source.", afs2GridSquare.Name);

                            if (confirmWithUser)
                            {
                                var noFilesMessageBox = new CustomMessageBox(
                                    String.Format("No ttc files were found for grid square {0} and the current image source.", afs2GridSquare.Name),
                                    "AeroScenery",
                                    MessageBoxIcon.Information);

                                noFilesMessageBox.ShowDialog();
                            }
                        }
                        else
                        {
                            var installTask = this.sceneryInstaller.InstallSceneryAsync(afs2GridSquare, ttcFiles);

                            var fileOperationProgressForm = new FileOperationProgressForm();
                            fileOperationProgressForm.MessageText = "Installing Scenery";
                            fileOperationProgressForm.Title = "Installing Scenery";

                            fileOperationProgressForm.FileOperationTask = installTask;
                            await fileOperationProgressForm.DoTaskAsync();
                            fileOperationProgressForm = null;
                        }
                    }
                }

            }
            else
            {
                log.WarnFormat("There is no image folder yet for grid square {0}", afs2GridSquare.Name);

                if (confirmWithUser)
                {
                    var messageBox = new CustomMessageBox(String.Format("There is no image folder yet for grid square {0}", afs2GridSquare.Name),
                        "AeroScenery",
                        MessageBoxIcon.Information);

                    messageBox.ShowDialog();
                }
            }

        }

        /// <summary>
        /// Copies ETC2 ttc files from *-geoconvert-ttc-mobile into the FSG Scenery Working Folder.
        /// Mask tiles are skipped. Zip/rename to .tme is left to the user.
        /// </summary>
        public async Task CopySceneryToFsgForGridSquareAsync(AFS2GridSquare afs2GridSquare, bool confirmWithUser)
        {
            var gridSquareDirectory = AeroSceneryManager.Instance.Settings.WorkingDirectory + afs2GridSquare.Name;

            if (Directory.Exists(gridSquareDirectory))
            {
                var result = this.sceneryInstaller.ConfirmFsgSceneryCopy(afs2GridSquare, confirmWithUser);

                if (result == DialogResult.Yes)
                {
                    var ttcFiles = new List<string>();
                    var duplicateResult = this.sceneryInstaller.CheckForDuplicateMobileTtcFiles(afs2GridSquare, confirmWithUser, out ttcFiles);

                    if (duplicateResult == null || duplicateResult == DialogResult.OK)
                    {
                        if (ttcFiles.Count == 0)
                        {
                            log.WarnFormat("No mobile ttc files to copy for grid square {0} and the current image source.", afs2GridSquare.Name);

                            if (confirmWithUser)
                            {
                                var noFilesMessageBox = new CustomMessageBox(
                                    String.Format("No FSG (ETC2) ttc files were found for grid square {0} and the current image source.", afs2GridSquare.Name),
                                    "AeroScenery",
                                    MessageBoxIcon.Information);
                                noFilesMessageBox.ShowDialog();
                            }
                        }
                        else
                        {
                            var copyTask = this.sceneryInstaller.CopySceneryToFsgWorkingFolderAsync(afs2GridSquare, ttcFiles);
                            var fileOperationProgressForm = new FileOperationProgressForm();
                            fileOperationProgressForm.MessageText = "Copying scenery to FSG Working Folder";
                            fileOperationProgressForm.Title = "Copying scenery to FSG Working Folder";
                            fileOperationProgressForm.FileOperationTask = copyTask;
                            await fileOperationProgressForm.DoTaskAsync();
                            fileOperationProgressForm = null;
                        }
                    }
                }
            }
            else
            {
                log.WarnFormat("There is no image folder yet for grid square {0}", afs2GridSquare.Name);

                if (confirmWithUser)
                {
                    var messageBox = new CustomMessageBox(String.Format("There is no image folder yet for grid square {0}", afs2GridSquare.Name),
                        "AeroScenery",
                        MessageBoxIcon.Information);
                    messageBox.ShowDialog();
                }
            }
        }

        private void openMapToolStripDropDownButton_Click(object sender, EventArgs e)
        {

        }
        private void copyToClipboardToolStripButton_Click(object sender, EventArgs e)
        {
            Clipboard.SetData(DataFormats.Text, (Object)gridSquareBoundaryBox.Text);

        }

        private void versionToolStripLabel_Click(object sender, EventArgs e)
        {

        }

        private void openUserFolderToolstripButton_Click(object sender, EventArgs e)
        {
            if (AeroSceneryManager.Instance.Settings.AFS2UserDirectory != null)
            {
                if (Directory.Exists(AeroSceneryManager.Instance.Settings.AFS2UserDirectory))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = AeroSceneryManager.Instance.Settings.AFS2UserDirectory,
                        UseShellExecute = true,
                        Verb = "open"
                    });
                }
                else
                {
                    var messageBox = new CustomMessageBox("No AFS2 user folder found",
                    "AeroScenery",
                        MessageBoxIcon.Information);

                    messageBox.ShowDialog();
                }
            }
        }

        private void toolStripSearchTileButton_Click(object sender, EventArgs e)
        {
            string inputBoxText = "";
            if (CustomeInputBox.InputBox("Tile/ Location Search", "Tile or Location (e.g. '8500_a500' or 'Paris, France'):", ref inputBoxText) == DialogResult.OK)
            {
                AFS2GridSquare aFS2GridSquareSearch = new AFS2GridSquare();
                AFS2Grid aFS2Grid = new AFS2Grid();
                string squareName = inputBoxText;
                //
                if (squareName.Length > 9)
                {
                    squareName = inputBoxText.Substring(inputBoxText.Length - 9, 9);
                }
                aFS2GridSquareSearch = aFS2Grid.GetGridSquareName(squareName, this.afsGridSquareSelectionSize);

                if (aFS2GridSquareSearch != null)
                {
                    this.ClearAllSelectedAFSGridSquares();

                    this.mainMap.Position = new PointLatLng((aFS2GridSquareSearch.NorthLatitude + aFS2GridSquareSearch.SouthLatitude) / 2, (aFS2GridSquareSearch.WestLongitude + aFS2GridSquareSearch.EastLongitude) / 2);
                    this.mainMap.Zoom = 10;
                    this.activeGridSquareOverlay = this.gMapControlManager.DrawGridSquare(aFS2GridSquareSearch, GridSquareDisplayType.Show);
                    this.KeepStreamedCoverageOnTop();
                }
                else
                {
                    this.JumpToLocationSearch(inputBoxText);
                }
            }
        }

        /// <summary>
        /// Geocodes a place name. One hit jumps immediately. Several hits ask the user to choose.
        /// </summary>
        private void JumpToLocationSearch(string query)
        {
            List<NominatimSearchResult> results;
            try
            {
                results = NominatimLocationSearch.Search(query);
            }
            catch (Exception ex)
            {
                log.Info("Location search failed for '" + query + "': " + ex.Message);
                var failedBox = new CustomMessageBox(String.Format("Location search for '{0}' failed", query),
                    "AeroScenery",
                    MessageBoxIcon.Information);
                failedBox.ShowDialog();
                return;
            }

            if (results == null || results.Count == 0)
            {
                var messageBox = new CustomMessageBox(String.Format("Map Tile/ Location '{0}' not found", query),
                    "AeroScenery",
                    MessageBoxIcon.Information);
                messageBox.ShowDialog();
                return;
            }

            NominatimSearchResult selected = results[0];
            if (results.Count > 1)
            {
                var labels = new List<string>();
                foreach (var result in results)
                {
                    labels.Add(result.ListLabel);
                }

                using (var dialog = new LocationSearchResultsDialog(query, labels))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedIndex < 0 || dialog.SelectedIndex >= results.Count)
                    {
                        return;
                    }

                    selected = results[dialog.SelectedIndex];
                }
            }

            this.mainMap.Position = new PointLatLng(selected.Latitude, selected.Longitude);
            this.mainMap.Zoom = 12;
        }

        private void mainMap_Load(object sender, EventArgs e)
        {

        }

        //------------------------------------------------------------------------------------------------------------
        // Adding a moving map to AeroScenery reading UDP data port with data streaming 'on' in Aerofly FS2/4 Settings
        //------------------------------------------------------------------------------------------------------------
        private void ListenForUdpData(CancellationToken cancellationToken)
        {
            using (UdpClient udpClient = new UdpClient())
            {
                // Establishing a connection
                udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, _port));

                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, _port);

                log.InfoFormat(String.Format("Listening for UDP data on port {0}", _port));
                UpdateTxtMovingMapData($"Listening for UDP data on port {_port} ...");

                bool receivingData = false;
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // Wait for data and read them out
                        if (udpClient.Available > 0)
                        {
                            byte[] receivedBytes = udpClient.Receive(ref remoteEndPoint);
                            string receivedText = Encoding.UTF8.GetString(receivedBytes);

                            // Splitting and processing the data
                            ProcessReceivedData(receivedText);
                        }
                        if (!receivingData)
                        {
                            log.InfoFormat(String.Format("Receiving UDP data on port {0}", _port));
                            receivingData = true;
                        }


                        // Wait 10ms before the next check (reduces the CPU load significant)
                        Thread.Sleep(10);
                    }
                    catch (Exception ex)
                    {
                        log.InfoFormat(String.Format("Error: {0}", ex.Message));
                        UpdateTxtMovingMapData("Error");
                    }
                }
            }
        }

        private void ProcessReceivedData(string data)
        {
            // Processing of the data string with differentiation between “XGPS” position data and “”XATT” position data
            if (data.StartsWith("XGPS"))
            {
                string[] gpsData = data.Split(',');
                if (gpsData.Length >= 6)
                {
                    // Save last position with timestamp in ms before overwriting values (used for extrapolation of flight path)
                    this.movingMapTimeStampLast = this.movingMapTimeStamp;
                    this.movingMapLongitudeLast = this.movingMapLongitude;
                    this.movingMapLatitudeLast = this.movingMapLatitude;
                    this.movingMapAltitudeLast = this.movingMapAltitude;
                    this.movingMapVerticalSpeedLast = this.movingMapVerticalSpeed;

                    // Save new data with timestamp in ms
                    this.movingMapTimeStamp = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                    this.movingMapLongitude = double.Parse(gpsData[1]);
                    this.movingMapLatitude = double.Parse(gpsData[2]);
                    this.movingMapAltitude = double.Parse(gpsData[3]);
                    this.movingMapHeading = double.Parse(gpsData[4]);
                    this.movingMapSpeed = double.Parse(gpsData[5]);

                    // Save the last position (based on average) before overwriting
                    this.movingMapTimeStampAverageLast = this.movingMapTimeStampAverage;
                    this.movingMapLongitudeAverageLast = this.movingMapLongitudeAverage;
                    this.movingMapLatitudeAverageLast = this.movingMapLatitudeAverage;

                    // Determine new position (based on average)
                    this.movingMapTimeStampAverage = (this.movingMapTimeStamp + this.movingMapTimeStampLast) / 2;
                    this.movingMapLongitudeAverage = (this.movingMapLongitude + this.movingMapLongitudeLast) / 2;
                    this.movingMapLatitudeAverage = (this.movingMapLatitude + this.movingMapLatitudeLast) / 2;

                    // Determine vertical speed of airplane (value not broadcasted)
                    if (this.movingMapAltitude != this.movingMapAltitudeLast)
                    {
                        this.movingMapVerticalSpeed = (this.movingMapAltitude - this.movingMapAltitudeLast) / (this.movingMapTimeStamp - this.movingMapTimeStampLast) * 1000;
                    }

                    // Only for testing purposes: Due to the circumstance that the data is only updated approximately every second, the map position is updated using a separate process with higher refresh rate 
                    //UpdateMovingMapPosition(movingMapLatitude, movingMapLongitude, movingMapHeading);

                    UpdateTraceRoute();

                }
            }
            else if (data.StartsWith("XATT"))
            {
                string[] attData = data.Split(',');
                if (attData.Length >= 4)
                {
                    //Save new position with timestamp in ms
                    this.movingMapHeading = double.Parse(attData[1]);
                    this.movingMapPitch = double.Parse(attData[2]);
                    this.movingMapRoll = double.Parse(attData[3]);
                }
            }
            else if (data.StartsWith("XTRAFFIC"))
            {
                // Actually no broadcast of traffic data from Aerofly FS2/4  (UDP Protocol Specifications: https://support.foreflight.com/hc/en-us/articles/204115005-Flight-Simulator-GPS-Integration-UDP-Protocol)
                string[] attData = data.Split(',');
                if (attData.Length >= 10)
                {
                }
            }
            
            UpdateFlightInfoDisplay();

        }


        private void ListenForSharedMemoryData(CancellationToken cancellationToken)
        {
            AeroflyConnector connector = null;

            log.Info("Waiting for AeroflyBridge shared memory...");
            UpdateTxtMovingMapData("Waiting for AeroflyBridge.dll shared memory...");

            while (!cancellationToken.IsCancellationRequested)
            {
                connector = AeroflyConnector.TryCreate();
                if (connector != null)
                    break;

                Thread.Sleep(500); // 0.5s warten, wenn noch nicht verfügbar
            }

            log.Info("AeroflyBridge shared memory connected.");
            UpdateTxtMovingMapData("AeroflyBridge.dll shared memory connected.");

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    uint isValid = connector.ReadUInt32(8);
                    if (isValid == 1)
                    {
                        double lat = connector.ReadDouble("Aircraft.Latitude") * 57.2958;
                        double lon = connector.ReadDouble("Aircraft.Longitude") * 57.2958;
                        double alt = connector.ReadDouble("Aircraft.Altitude");
                        double trueHeading = connector.ReadDouble("Aircraft.TrueHeading");
                        double magneticHeading = connector.ReadDouble("Aircraft.MagneticHeading"); // to be used (same as UDP)
                        double pitch = connector.ReadDouble("Aircraft.Pitch") * 57.2958;
                        double roll = connector.ReadDouble("Aircraft.Bank") * 57.2958;
                        double groundSpeed = connector.ReadDouble("Aircraft.GroundSpeed");  // to be used(same as UDP)
                        double airSpeed = connector.ReadDouble("Aircraft.IndicatedAirspeed");
                        double verticalSpeed = connector.ReadDouble("Aircraft.VerticalSpeed");

                        double xpdr = connector.ReadDouble("Communication.TransponderCode");
                        string aircraftName = connector.ReadString("Aircraft.Name");

                        this.movingMapTimeStamp = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                        this.movingMapLatitude = lat;
                        this.movingMapLongitude = lon;
                        this.movingMapAltitude = alt;
                        this.movingMapHeading = connector.ConvertAeroflyHeading(magneticHeading);
                        this.movingMapPitch = pitch;
                        this.movingMapRoll = roll;
                        this.movingMapSpeed = groundSpeed;
                        this.movingMapVerticalSpeed = verticalSpeed;

                        this.movingMapXpdr = xpdr;
                        this.movingMapAircraftName = aircraftName;  

                        UpdateTraceRoute();
                        UpdateFlightInfoDisplay();
                    }

                    Thread.Sleep(50); // 20 Hz
                }
            }
            catch (Exception ex)
            {
                log.InfoFormat("Fehler bei Shared-Memory-Zugriff: " + ex.Message);
                UpdateTxtMovingMapData("Fehler: AeroflyBridge.dll nicht mehr erreichbar.");
            }
            finally
            {
                connector?.Dispose();
            }
        }
        private void UpdateTraceRoute()
        {
            //Trace route mode
            if ((this.movingMapTraceFlightCheckBox.Checked) && (this.movingMapLatitude != 0) && (this.movingMapLongitude != 0))
            {
                // Add new point and update route 
                Invoke(new Action(() =>
                {
                    // Add new Point to tracing route using an average again (positions are allready 
                    // Use the average position for a better result                    
                    //newPoint = new PointLatLng((this.movingMapLatitudeAverage + this.movingMapLatitudeAverageLast) / 2, (this.movingMapLongitudeAverage + this.movingMapLongitudeAverageLast) / 2);
                    var newPoint = new PointLatLng(this.movingMapLatitude, this.movingMapLongitude);
                    if (useUdp)
                    {
                        // Use the average position for a better result
                        newPoint = new PointLatLng((this.movingMapLatitudeAverage + this.movingMapLatitudeAverageLast) / 2, (this.movingMapLongitudeAverage + this.movingMapLongitudeAverageLast) / 2);
                    }

                    if (traceRoute != null)
                    {
                        traceRoute.Points.Add(newPoint); // Neuen Punkt hinzufügen
                        traceRouteCount++;

                        int step = useUdp ? 5 : 20; // Bei UDP enger filtern, Shared Memory = seltener

                        // Optional: nur jeden x-ten Punkt behalten
                        if ((traceRouteCount % step != 0) && (traceRouteCount > 2))
                        {
                            traceRoute.Points.RemoveAt(traceRoute.Points.Count - 2);
                        }

                        // Begrenzung der maximalen Punkteanzahl (älteste Punkte löschen)
                        int maxPoints = 100000;
                        while (traceRoute.Points.Count > maxPoints)
                        {
                            traceRoute.Points.RemoveAt(0); // Entferne ältesten Punkt
                        }

                        mainMap.Refresh(); // Karte aktualisieren
                    }

                }));
            }
        }

        private void UpdateFlightInfoDisplay()
        {
            // Berechnung aller Einheiten + Anzeige-Logik wie in ProcessReceivedData()

            Double movingMapAltitudeFt = movingMapAltitude * 3.2808399;
            Double movingMapSpeedKmh = movingMapSpeed * 3.6 / 1.15078;
            Double movingMapSpeedKnots = movingMapSpeedKmh / 1.852;
            String movingMapLongitudeDirection;
            String movingMapLatitudeDirection;
            Double movingMapVerticalSpeedMS = movingMapVerticalSpeed;
            if (useUdp) 
            {
                movingMapVerticalSpeedMS = (movingMapVerticalSpeed + movingMapVerticalSpeedLast) / 2;
            } 

            Double movingMapVerticalSpeed100FM = movingMapVerticalSpeedMS * 3.2808399 / 100 * 60;

            //Update the flight data
            string altitudeAGLText = "";
            if (this.movingMapRadioButtonMetric.Checked)
            {
                if (movingMapElevation > -100)
                {
                    altitudeAGLText = $" / {Math.Round(movingMapAltitude - movingMapElevation):#,0} m (AGL)";
                }

                UpdateTxtMovingMapFlight($"Heading:\t{this.movingMapHeading.ToString("##0.0")} °\r\nAltitude:\t{Math.Round(this.movingMapAltitude, 0).ToString("#,0")} m{altitudeAGLText}\r\nSpeed:\t{Math.Round(movingMapSpeedKmh, 0).ToString("#,0")} kmh\r\nVS:\t{Math.Round(movingMapVerticalSpeedMS, 0).ToString("#,0")} m/s");
            }
            else
            {
                if (movingMapElevation > -100)
                {
                    altitudeAGLText = $" / {Math.Round(movingMapAltitudeFt - movingMapElevation * 3.2808399).ToString("#,0")} ft (AGL)";
                }
                UpdateTxtMovingMapFlight($"Heading:\t{this.movingMapHeading.ToString("##0.0")} °\r\nAltitude:\t{Math.Round(movingMapAltitudeFt, 0).ToString("#,0")} ft{altitudeAGLText}\r\nSpeed:\t{Math.Round(movingMapSpeedKnots, 0).ToString("#,0")} kt\r\nVS:\t{Math.Round(movingMapVerticalSpeed100FM, 0).ToString("#,0")} ft/min");
            }

            //Update the position data 
            if (movingMapLongitude >= 0) { movingMapLongitudeDirection = "E"; } else { movingMapLongitudeDirection = "W"; }
            ;
            if (movingMapLatitude >= 0) { movingMapLatitudeDirection = "N"; } else { movingMapLatitudeDirection = "S"; }
            ;
            UpdateTxtMovingMapData($"Latitude / Longitude:   {this.movingMapLatitude.ToString("##0.0000")} / {this.movingMapLongitude.ToString("##0.0000")} ({movingMapLatitudeDirection}{movingMapLongitudeDirection})\r\nPitsch:\t{this.movingMapPitch.ToString("##0.0")} °\r\nRoll:\t{this.movingMapRoll.ToString("##0.0")} °");
        }


        private async void StartListening()
        {
            _listeningCancellationTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = _listeningCancellationTokenSource.Token;

            if (useUdp) 
            {
                await Task.Run(() => ListenForUdpData(cancellationToken), cancellationToken);
            } 
            else 
            {
                await Task.Run(() => ListenForSharedMemoryData(cancellationToken), cancellationToken);
            }

        }

        private void StopListening()
        {
            _listeningCancellationTokenSource?.Cancel();
        }

        private void UpdateTxtMovingMapFlight(string output)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateTxtMovingMapFlight(output)));
            }
            else
            {
                movingMapOutputFlightData.Text = output;
            }
        }

        private void UpdateTxtMovingMapData(string output)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateTxtMovingMapData(output)));
            }
            else
            {
                MovingMapOutputPositionData.Text = output;
            }
        }

        private void UpdateMovingMapPosition(double posLat, double posLon)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateMovingMapPosition(posLat, posLon)));
            }
            else
            {
                mainMap.Position = new PointLatLng(posLat, posLon);
                mainMap.Refresh();
            }
        }

        private void UpdateAirplaneMarkerPosition(double posLat, double posLon, double heading)
        {
            Bitmap RotateBitmap(Bitmap bitmap, float angle)
            {
                Bitmap rotatedBitmap = new Bitmap(bitmap.Width, bitmap.Height);
                using (Graphics g = Graphics.FromImage(rotatedBitmap))
                {
                    g.TranslateTransform(bitmap.Width / 2, bitmap.Height / 2); // Set the center of the image as the rotation point
                    g.RotateTransform(angle);
                    g.TranslateTransform(-bitmap.Width / 2, -bitmap.Height / 2); // Reverse transformation
                    g.DrawImage(bitmap, 0, 0);
                }
                return rotatedBitmap;
            }

            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateAirplaneMarkerPosition(posLat, posLon, heading)));
            }
            else
            {
                // Set new position and rotated symbol marker
                airplaneMarker.IsVisible = false;
                airplaneMarker.Position = new PointLatLng(posLat, posLon);

                // Create a rotated bitmap based on the heading value
                Bitmap rotatedIcon = RotateBitmap(new Bitmap(Properties.Resources.airplane_icon), (float)heading);
                airplaneMarker.Bitmap = rotatedIcon;
                airplaneMarker.IsVisible = true;

                // Label auf gleiche Geo-Position setzen
                if (airplaneLabelMarker != null)
                {
                    airplaneLabelMarker.Position = new PointLatLng(posLat, posLon);

                    // Tooltip-Position leicht nach oben verschieben
                    // (funktioniert unabhängig vom Zoom)
                    airplaneLabelMarker.ToolTipText = $"{movingMapAircraftName.ToUpper()}: FL{movingMapAltitude * 3.2808399 / 1000:000}\nXPDR: {movingMapXpdr}";
                    //airplaneLabelMarker.ToolTip.Offset = new System.Drawing.Point(airplaneMarker.Bitmap.Height / 2 - 5, -airplaneMarker.Bitmap.Height / 2 + 5);
                }

                mainMap.Refresh();
            }
        }

        private void RefreshMovingMapPosition(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                double posLat = this.movingMapLatitude;
                double posLon = this.movingMapLongitude;

                if (useUdp) 
                {
                    // Determine new position smoothed using average (needed for UDP only)
                    posLat = this.movingMapLatitudeAverageLast;
                    posLon = this.movingMapLongitudeAverageLast;

                    double elapsedTimeSinceUpdate = Convert.ToDouble((DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond) - this.movingMapTimeStamp);
                    double deltaTimeStamp = this.movingMapTimeStampAverage - this.movingMapTimeStampAverageLast;
                    double deltaPosLat = this.movingMapLatitudeAverage - this.movingMapLatitudeAverageLast;
                    double deltaPosLon = this.movingMapLongitudeAverage - this.movingMapLongitudeAverageLast;

                    if (deltaTimeStamp != 0)
                    {
                        posLat = posLat + elapsedTimeSinceUpdate / deltaTimeStamp * deltaPosLat;
                        posLon = posLon + elapsedTimeSinceUpdate / deltaTimeStamp * deltaPosLon;
                    }
                } 

                // UpdateMovingMapPosition(posLat, posLon, movingMapHeading);
                if (this.movingMapFixCheckBox.Checked)
                {
                    // Map fixed mode: airplane moves over the map (with AutoScroll off) 
                    mainMap.AutoScroll = false;

                    // Calculate the map in the field of view (viewport) in longitude and latitude
                    var mapRect = mainMap.ViewArea;
                    double latitudeRange = mapRect.Top - mapRect.Bottom;
                    double longitudeRange = mapRect.Right - mapRect.Left;

                    // Border zones (10% away from the edge)
                    double latMargin = latitudeRange * 0.10;
                    double lonMargin = longitudeRange * 0.10;

                    bool nearEdge = posLat > (mapRect.Top - latMargin) ||
                                    posLat < (mapRect.Bottom + latMargin) ||
                                    posLon > (mapRect.Right - lonMargin) ||
                                    posLon < (mapRect.Left + lonMargin);

                    if (nearEdge)
                    {
                        // Move the map and airplane when the airplane is reaching the boarder area of the map
                        double newMapLat = mainMap.Position.Lat;
                        double newMapLon = mainMap.Position.Lng;

                        if (posLat > (mapRect.Top - latMargin)) newMapLat -= latitudeRange / 2;
                        if (posLat < (mapRect.Bottom + latMargin)) newMapLat += latitudeRange / 2;
                        if (posLon > (mapRect.Right - lonMargin)) newMapLon -= longitudeRange / 2;
                        if (posLon < (mapRect.Left + lonMargin)) newMapLon += longitudeRange / 2;

                        UpdateMovingMapPosition(posLat, posLon);
                    }

                    // Update the position of the airplane marker
                    UpdateAirplaneMarkerPosition(posLat, posLon, movingMapHeading);
                    // Additionally updating the position of the map in trace mode (otherwise the refresh of the line is no longer displayed after a certain time) 
                    if (this.movingMapTraceFlightCheckBox.Checked)
                    {
                        var mapPos = mainMap.Position;
                        UpdateMovingMapPosition(mapPos.Lat, mapPos.Lng);
                    }
                }
                else
                {
                    // Map move mode: map moves with the airplane (with AutoScroll on)
                    mainMap.AutoScroll = true;

                    UpdateMovingMapPosition(posLat, posLon);
                    UpdateAirplaneMarkerPosition(posLat, posLon, movingMapHeading);
                }

                //Refresh-rate every 10ms resp. 0.01s
                Thread.Sleep(10);
            }
        }

        private async void StartRefreshPositionMovingMap()
        {
            _refreshPositionCancellationTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = _refreshPositionCancellationTokenSource.Token;

            await Task.Run(() => RefreshMovingMapPosition(cancellationToken), cancellationToken);
        }

        private void StopRefreshPositionMovingMap()
        {
            _refreshPositionCancellationTokenSource?.Cancel();
        }


        private void movingMapStartStopButton_Click(object sender, EventArgs e)
        {
            if (this.ActionsRunning == false) //Start
            {
                log.InfoFormat("Moving Map Started");

                this.panel3DRadioButtonUDP.Enabled = false;
                this.panel3DRadioButtonDLL.Enabled = false;

                //
                if (this.mainTabControl.SelectedIndex > 0)
                {
                    this.mainTabControl.SelectedIndex = 0;
                }

                this.ActionsRunning = true;
                this.movingMapStartStopButton.Text = "Stop";

                this.movingMapLatitude = mainMap.Position.Lat;
                this.movingMapLongitude = mainMap.Position.Lng;
                this.movingMapLatitudeLast = this.movingMapLatitude;
                this.movingMapLongitudeLast = this.movingMapLongitude;
                StartListening();
                StartRefreshPositionMovingMap();

                airplaneMarkers = new GMapOverlay("airplaneMarkers");
                mainMap.Overlays.Add(airplaneMarkers);
                this.KeepStreamedCoverageOnTop();
                mainMap.AutoScroll = false;
                mainMap.ShowCenter = false;

                airplaneMarker = new GMarkerGoogle(mainMap.Position, new Bitmap(Properties.Resources.airplane_icon));

                int markerWidth = airplaneMarker.Bitmap.Width;
                int markerHeight = airplaneMarker.Bitmap.Height;
                airplaneMarker.Offset = new System.Drawing.Point(-markerWidth / 2, -markerHeight / 2);

                //airplaneMarker.Size = new Size(48, 48); // would adjust icon size (not used)
                airplaneMarkers.Markers.Add(airplaneMarker);


                // Add a label marker for the airplane with tooltip information (only for Shared Memory mode)
                if (!useUdp) 
                {
                    airplaneLabelMarker = new GMarkerGoogle(mainMap.Position, new Bitmap(1, 1));
                    airplaneLabelMarker.ToolTipMode = MarkerTooltipMode.Always;
                    airplaneLabelMarker.ToolTipText = $" ";
                    airplaneLabelMarker.ToolTip.Fill = Brushes.White;
                    airplaneLabelMarker.ToolTip.Foreground = Brushes.Black;
                    airplaneLabelMarker.ToolTip.Stroke = Pens.Transparent;
                    airplaneLabelMarker.ToolTip.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                    airplaneLabelMarker.ToolTip.Offset = new System.Drawing.Point(airplaneMarker.Bitmap.Height / 2 - 5, -airplaneMarker.Bitmap.Height / 2 + 5);

                    // Overlay hinzufügen
                    airplaneMarkers.Markers.Add(airplaneLabelMarker);

                }

                // Start HUD task 
                StartHudTask();


            }
            else // Stop
            {
                this.movingMapStartStopButton.Text = "Start";

                this.panel3DRadioButtonUDP.Enabled = true;
                this.panel3DRadioButtonDLL.Enabled = true;

                if (this.MovingMapOutputPositionData.Text.Contains("Listening"))
                {
                    this.MovingMapOutputPositionData.Text = "";
                }
                StopListening();
                StopRefreshPositionMovingMap();

                airplaneMarkers.Markers.Remove(airplaneMarker);
                if (airplaneLabelMarker != null)
                {
                    airplaneMarkers.Markers.Remove(airplaneLabelMarker);
                    airplaneLabelMarker = null;
                }
                mainMap.ShowCenter = true;

                // ✅ HUD-Task stoppen
                StopHudTask();

                this.ActionsRunning = false;

                log.InfoFormat("Moving Map Stopped");

            }
        }

        private void movingMapTraceFlightCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (movingMapTraceFlightCheckBox.Checked)
            {

                // Activate trace mode: Create new overlay and route
                traceOverlay = new GMapOverlay("traceOverlay");
                traceRoute = new GMapRoute(new List<PointLatLng>(), "TraceRoute")
                {
                    Stroke = new System.Drawing.Pen(System.Drawing.Color.White, 3) // Set the color and thickness of the tracing line
                };

                // Route zum Overlay hinzufügen und Overlay zur Karte hinzufügen
                traceOverlay.Routes.Add(traceRoute);
                mainMap.Overlays.Add(traceOverlay);
                this.KeepStreamedCoverageOnTop();
            }
            else
            {
                // Deactivate trace mode: Remove overlay and route
                if (traceOverlay != null)
                {
                    mainMap.Overlays.Remove(traceOverlay);
                    traceOverlay.Clear(); // Remove all markers and routes from the overlay
                    traceOverlay = null;
                    traceRoute = null;
                }

                // Refresh map to display the changes
                mainMap.Refresh();
            }
        }

        private static readonly FieldInfo OverlayVisibleField =
            typeof(GMapOverlay).GetField("_isVisibile", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>
        /// Hides or shows the existing working-tile overlays and refreshes the map once.
        /// GMap refreshes the whole map whenever an overlay becomes visible.
        /// </summary>
        private void SetDownloadedGridSquaresVisible(bool visible)
        {
            this.mainMap.HoldInvalidation = true;
            try
            {
                foreach (GridSquareViewModel gridSquare in this.DownloadedAFS2GridSquares.Values)
                {
                    GMapOverlay overlay = gridSquare.GMapOverlay;
                    if (overlay == null || overlay.IsVisibile == visible)
                    {
                        continue;
                    }

                    if (OverlayVisibleField != null)
                    {
                        OverlayVisibleField.SetValue(overlay, visible);
                        if (visible)
                        {
                            foreach (GMapPolygon polygon in overlay.Polygons)
                            {
                                this.mainMap.UpdatePolygonLocalPosition(polygon);
                            }
                        }
                    }
                    else
                    {
                        overlay.IsVisibile = visible;
                    }
                }
            }
            finally
            {
                this.mainMap.HoldInvalidation = false;
                this.mainMap.Refresh();
            }
        }

        private void movingMapHideTilesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (movingMapHideTilesCheckBox.Checked)
            {
                this.SetDownloadedGridSquaresVisible(false);
                movingMapHideTilesCheckBox.Text = "Show working Tiles";
            }
            else
            {
                this.SetDownloadedGridSquaresVisible(true);
                movingMapHideTilesCheckBox.Text = "Hide working Tiles";
            }
        }


        private void movingMapHelpImage_Click(object sender, EventArgs e)
        {
            string GetLocalIPAddress()
            {
                string localIP = string.Empty;

                foreach (NetworkInterface netInterface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    // Check if the connection is active
                    if (netInterface.OperationalStatus == OperationalStatus.Up)
                    {
                        foreach (UnicastIPAddressInformation ipInfo in netInterface.GetIPProperties().UnicastAddresses)
                        {
                            // Search for an IPv4 address
                            if (ipInfo.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                            {
                                localIP = ipInfo.Address.ToString();
                                break;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(localIP))
                        break;
                }

                return localIP;
            }

            string yourIPAdress = GetLocalIPAddress();

            var messageBox = new CustomMessageBox(String.Format("Your detected IP address is: {0}", yourIPAdress),
            "AeroScenery",
            MessageBoxIcon.Information);

            messageBox.ShowDialog();
        }


        //
        private void StartHudTask()
        {
            hudTaskTokenSource = new CancellationTokenSource();
            var token = hudTaskTokenSource.Token;
           
            if (hudOverlay == null || !panel3DPreview.Controls.Contains(hudOverlay))
            {
                hudOverlay = new HudOverlayControl
                {
                    Parent = panel3DPreview,
                    Location = new System.Drawing.Point(0, 0),
                    Size = panel3DPreview.Size,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                };
                panel3DPreview.Controls.Add(hudOverlay);
            }

            hudOverlay.Visible = true;
            hudOverlay.BringToFront();
            

            hudUpdateTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    // UI-Aufruf im Main Thread
                    Invoke((MethodInvoker)(() =>
                    {
                        if (hudOverlay != null)
                        {
                            hudOverlay.Pitch = movingMapPitch;
                            hudOverlay.Roll = movingMapRoll;

                            hudOverlay.SpeedKt = movingMapSpeed * 60 * 60 / 1000 / 1.15078 / 1.852;
                            hudOverlay.AltitudeFt = movingMapAltitude * 3.2808399;
                            hudOverlay.HeadingDeg = movingMapHeading;
                            if (useUdp) 
                            {
                                hudOverlay.VerticalSpeedFtM = (movingMapVerticalSpeed + movingMapVerticalSpeedLast) / 2 * 3.2808399 / 100 * 60;
                            }
                            else 
                            {
                                hudOverlay.VerticalSpeedFtM = movingMapVerticalSpeed * 3.2808399 / 100 * 60;
                            }
                            hudOverlay.ElevationFt = movingMapElevation * 3.2808399;

                            hudOverlay.Invalidate();
                        }
                    }));

                    await Task.Delay(50); // ca. 20 FPS
                }
            }, token);
        }

        private void StopHudTask()
        {
            if (hudTaskTokenSource != null)
            {
                try
                {
                    hudTaskTokenSource.Cancel();
                }
                catch (Exception ex)
                {
                    log.Warn("Fehler beim Abbrechen der HUD-Task", ex);
                }
                finally
                {
                    hudTaskTokenSource.Dispose();
                    hudTaskTokenSource = null;
                    hudUpdateTask = null; // Task ist durch Token-Abbruch zum Stop gezwungen
                }
            }
        }

        private void panel3DRadioButtonHUD_CheckedChanged(object sender, EventArgs e)
        {
            if (panel3DRadioButtonUDP.Checked)
            { 
                useUdp = true;
            }
            else 
            { 
                useUdp = false;
            }

        }

        public bool ShutdownComputerWhenDone
        {
            get { return this.shutdownCheckbox.Checked; }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

    }
}
