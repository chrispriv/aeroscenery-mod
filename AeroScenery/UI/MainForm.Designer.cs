using AeroScenery.UI;

namespace AeroScenery
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMap = new GMap.NET.WindowsForms.GMapControl();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusStripLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStripSceneryLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStripImageProcessingLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStripElapsedLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.settingsButton = new System.Windows.Forms.ToolStripButton();
            this.helpToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.openUserFolderToolstripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.showAirportsToolstripButton = new System.Windows.Forms.ToolStripButton();
            this.showStreamedCoverageToolstripButton = new System.Windows.Forms.ToolStripButton();
            this.mapTypeToolStripDropDown = new System.Windows.Forms.ToolStripDropDownButton();
            this.hybridToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.satelliteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.googleTerrainMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bingHybridMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bingSatelliteMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.binStandardMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openStreetMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.versionToolStripLabel = new System.Windows.Forms.ToolStripLabel();
            this.gridSquareSelectionSizeToolstripCombo = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.mainTabControl = new System.Windows.Forms.TabControl();
            this.mapTabPage = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSearchTileButton = new System.Windows.Forms.ToolStripButton();
            this.gridSquareLabel = new System.Windows.Forms.ToolStripLabel();
            this.toolStripDownloadedLabel = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.openImageFolderToolstripButton = new System.Windows.Forms.ToolStripButton();
            this.installSceneryToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.deleteImagesToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.resetSquareToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.openMapToolStripDropDownButton = new System.Windows.Forms.ToolStripDropDownButton();
            this.openInGoogleMapsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openInBingMApsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openInGoogleEarthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToClipboardToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.gridSquareBoundaryBox = new System.Windows.Forms.ToolStripLabel();
            this.progressTabPage = new System.Windows.Forms.TabPage();
            this.runElapsedLabel = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stepElapsedLabel = new System.Windows.Forms.Label();
            this.childTaskLabel = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.downloadersScrollPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.downloadThreadProgress1 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress2 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress3 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress4 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress5 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress6 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress7 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.downloadThreadProgress8 = new AeroScenery.UI.DownloadThreadProgressControl();
            this.label6 = new System.Windows.Forms.Label();
            this.currentActionProgressBar = new System.Windows.Forms.ProgressBar();
            this.parentTaskLabel = new System.Windows.Forms.Label();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.logTextBox = new System.Windows.Forms.TextBox();
            this.sideTabControl = new System.Windows.Forms.TabControl();
            this.imagesTabPage = new System.Windows.Forms.TabPage();
            this.autoSelectAFSLevelsButton = new System.Windows.Forms.Button();
            this.imageSourceHelpImage = new System.Windows.Forms.Label();
            this.generateAFS2LevelsHelpImage = new System.Windows.Forms.Label();
            this.zoomLevelLabel = new System.Windows.Forms.Label();
            this.zoomLevelTrackBar = new System.Windows.Forms.TrackBar();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.shiftCorrectionLevel = new System.Windows.Forms.NumericUpDown();
            this.allowShiftCorrectionCheckBox = new System.Windows.Forms.CheckBox();
            this.waterMaskingCheckBox = new System.Windows.Forms.CheckBox();
            this.chooseActionsToRunHelpImage = new System.Windows.Forms.Label();
            this.downloadElevationDataCheckBox = new System.Windows.Forms.CheckBox();
            this.runBuiltInElevationConverterCheckBox = new System.Windows.Forms.CheckBox();
            this.fixMissingTilesCheckBox = new System.Windows.Forms.CheckBox();
            this.downloadOsmDataCheckBox = new System.Windows.Forms.CheckBox();
            this.actionSetComboBox = new System.Windows.Forms.ComboBox();
            this.installSceneryIntoAFSCheckBox = new System.Windows.Forms.CheckBox();
            this.copySceneryToFsgCheckBox = new System.Windows.Forms.CheckBox();
            this.convertTargetComboBox = new System.Windows.Forms.ComboBox();
            this.runGeoConvertCheckBox = new System.Windows.Forms.CheckBox();
            this.generateAFSFilesCheckBox = new System.Windows.Forms.CheckBox();
            this.stitchImageTilesCheckBox = new System.Windows.Forms.CheckBox();
            this.downloadImageTileCheckBox = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.afsLevelsCheckBoxList = new System.Windows.Forms.CheckedListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.imageSourceComboBox = new AeroScenery.UI.ImageComboBox();
            this.movingMapTabPage = new System.Windows.Forms.TabPage();
            this.panel3DRadioButtonDLL = new System.Windows.Forms.RadioButton();
            this.panel3DRadioButtonUDP = new System.Windows.Forms.RadioButton();
            this.panel3DPreview = new System.Windows.Forms.Panel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.movingMapHideTilesCheckBox = new System.Windows.Forms.CheckBox();
            this.movingMapTraceFlightCheckBox = new System.Windows.Forms.CheckBox();
            this.movingMapFixCheckBox = new System.Windows.Forms.CheckBox();
            this.panel3DViewButton = new System.Windows.Forms.Button();
            this.movingMapRadioButtonFeet = new System.Windows.Forms.RadioButton();
            this.movingMapRadioButtonMetric = new System.Windows.Forms.RadioButton();
            this.movingMapHelpImage = new System.Windows.Forms.Label();
            this.movingMapStartStopButton = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.MovingMapOutputPositionData = new System.Windows.Forms.TextBox();
            this.movingMapOutputFlightData = new System.Windows.Forms.TextBox();
            this.usgsTestButton = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.elevationAfsLevelCheckBoxList = new System.Windows.Forms.CheckedListBox();
            this.startStopButton = new System.Windows.Forms.Button();
            this.shutdownCheckbox = new System.Windows.Forms.CheckBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.statusStrip.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.mainTabControl.SuspendLayout();
            this.mapTabPage.SuspendLayout();
            this.panel1.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.progressTabPage.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.downloadersScrollPanel.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.sideTabControl.SuspendLayout();
            this.imagesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zoomLevelTrackBar)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.shiftCorrectionLevel)).BeginInit();
            this.movingMapTabPage.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMap
            // 
            this.mainMap.BackColor = System.Drawing.SystemColors.Control;
            this.mainMap.Bearing = 0F;
            this.mainMap.CanDragMap = true;
            this.mainMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainMap.EmptyTileColor = System.Drawing.Color.Navy;
            this.mainMap.GrayScaleMode = false;
            this.mainMap.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.mainMap.LevelsKeepInMemory = 5;
            this.mainMap.Location = new System.Drawing.Point(3, 3);
            this.mainMap.MarkersEnabled = true;
            this.mainMap.MaxZoom = 2;
            this.mainMap.MinZoom = 2;
            this.mainMap.MouseWheelZoomEnabled = true;
            this.mainMap.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionWithoutCenter;
            this.mainMap.Name = "mainMap";
            this.mainMap.NegativeMode = false;
            this.mainMap.PolygonsEnabled = true;
            this.mainMap.RetryLoadTile = 0;
            this.mainMap.RoutesEnabled = true;
            this.mainMap.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.mainMap.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.mainMap.ShowTileGridLines = false;
            this.mainMap.Size = new System.Drawing.Size(1119, 742);
            this.mainMap.TabIndex = 0;
            this.mainMap.Zoom = 0D;
            this.mainMap.OnMarkerClick += new GMap.NET.WindowsForms.MarkerClick(this.MainMap_OnMarkerClick);
            this.mainMap.OnMapDrag += new GMap.NET.MapDrag(this.MainMap_OnMapDrag);
            this.mainMap.OnMapZoomChanged += new GMap.NET.MapZoomChanged(this.MainMap_OnMapZoomChanged);
            this.mainMap.Load += new System.EventHandler(this.mainMap_Load);
            this.mainMap.DoubleClick += new System.EventHandler(this.mainMap_DoubleClick);
            this.mainMap.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MainMap_MouseDown);
            this.mainMap.MouseUp += new System.Windows.Forms.MouseEventHandler(this.MainMap_MouseUp);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusStripLabel1,
            this.statusStripSceneryLabel,
            this.statusStripImageProcessingLabel,
            this.statusStripElapsedLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 839);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1584, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip";
            // 
            // statusStripLabel1
            // 
            this.statusStripLabel1.Name = "statusStripLabel1";
            this.statusStripLabel1.Size = new System.Drawing.Size(0, 17);
            // 
            // statusStripSceneryLabel
            // 
            this.statusStripSceneryLabel.Name = "statusStripSceneryLabel";
            this.statusStripSceneryLabel.Size = new System.Drawing.Size(1569, 17);
            this.statusStripSceneryLabel.Spring = true;
            this.statusStripSceneryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusStripImageProcessingLabel
            // 
            this.statusStripImageProcessingLabel.Name = "statusStripImageProcessingLabel";
            this.statusStripImageProcessingLabel.Size = new System.Drawing.Size(0, 17);
            this.statusStripImageProcessingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.statusStripImageProcessingLabel.Visible = false;
            // 
            // statusStripElapsedLabel
            // 
            this.statusStripElapsedLabel.Name = "statusStripElapsedLabel";
            this.statusStripElapsedLabel.Size = new System.Drawing.Size(0, 17);
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsButton,
            this.helpToolStripButton,
            this.openUserFolderToolstripButton,
            this.toolStripSeparator4,
            this.showAirportsToolstripButton,
            this.showStreamedCoverageToolstripButton,
            this.mapTypeToolStripDropDown,
            this.toolStripSeparator7,
            this.toolStripLabel2,
            this.versionToolStripLabel,
            this.gridSquareSelectionSizeToolstripCombo,
            this.toolStripSeparator5});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(12, 5, 0, 5);
            this.toolStrip1.Size = new System.Drawing.Size(1584, 42);
            this.toolStrip1.TabIndex = 4;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // settingsButton
            // 
            this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.settingsButton.Image = ((System.Drawing.Image)(resources.GetObject("settingsButton.Image")));
            this.settingsButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Size = new System.Drawing.Size(74, 29);
            this.settingsButton.Text = "Settings";
            this.settingsButton.Click += new System.EventHandler(this.settingsButton_Click);
            // 
            // helpToolStripButton
            // 
            this.helpToolStripButton.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.helpToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("helpToolStripButton.Image")));
            this.helpToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.helpToolStripButton.Name = "helpToolStripButton";
            this.helpToolStripButton.Size = new System.Drawing.Size(55, 29);
            this.helpToolStripButton.Text = "Help";
            this.helpToolStripButton.ToolTipText = "Open the AeroScenery Community Mod repository on GitHub";
            this.helpToolStripButton.Click += new System.EventHandler(this.helpToolStripButton_Click);
            // 
            // openUserFolderToolstripButton
            // 
            this.openUserFolderToolstripButton.Image = ((System.Drawing.Image)(resources.GetObject("openUserFolderToolstripButton.Image")));
            this.openUserFolderToolstripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openUserFolderToolstripButton.Name = "openUserFolderToolstripButton";
            this.openUserFolderToolstripButton.Size = new System.Drawing.Size(118, 29);
            this.openUserFolderToolstripButton.Text = "Open User Folder";
            this.openUserFolderToolstripButton.ToolTipText = "Open the Aerofly user scenery folder set in Settings";
            this.openUserFolderToolstripButton.Click += new System.EventHandler(this.openUserFolderToolstripButton_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 32);
            // 
            // showAirportsToolstripButton
            // 
            this.showAirportsToolstripButton.Image = ((System.Drawing.Image)(resources.GetObject("showAirportsToolstripButton.Image")));
            this.showAirportsToolstripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.showAirportsToolstripButton.Name = "showAirportsToolstripButton";
            this.showAirportsToolstripButton.Size = new System.Drawing.Size(101, 29);
            this.showAirportsToolstripButton.Text = "Show Airports";
            this.showAirportsToolstripButton.ToolTipText = "Show airports from an optional OurAirports import on the map";
            this.showAirportsToolstripButton.Visible = false;
            this.showAirportsToolstripButton.Click += new System.EventHandler(this.showAirportsToolstripButton_Click);
            // 
            // showStreamedCoverageToolstripButton
            // 
            this.showStreamedCoverageToolstripButton.Image = global::AeroScenery.Resources.AeroSceneryImages.world_icon;
            this.showStreamedCoverageToolstripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.showStreamedCoverageToolstripButton.Name = "showStreamedCoverageToolstripButton";
            this.showStreamedCoverageToolstripButton.Size = new System.Drawing.Size(128, 29);
            this.showStreamedCoverageToolstripButton.Text = "Show Global Data";
            this.showStreamedCoverageToolstripButton.ToolTipText = "Show streamed and installed Aerofly scenery, POI groups and included airports";
            this.showStreamedCoverageToolstripButton.Click += new System.EventHandler(this.showStreamedCoverageToolstripButton_Click);
            // 
            // mapTypeToolStripDropDown
            // 
            this.mapTypeToolStripDropDown.BackColor = System.Drawing.SystemColors.Control;
            this.mapTypeToolStripDropDown.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hybridToolStripMenuItem,
            this.satelliteToolStripMenuItem,
            this.sToolStripMenuItem,
            this.googleTerrainMapToolStripMenuItem,
            this.bingHybridMapToolStripMenuItem,
            this.bingSatelliteMapToolStripMenuItem,
            this.binStandardMapToolStripMenuItem,
            this.openStreetMapToolStripMenuItem});
            this.mapTypeToolStripDropDown.Image = ((System.Drawing.Image)(resources.GetObject("mapTypeToolStripDropDown.Image")));
            this.mapTypeToolStripDropDown.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mapTypeToolStripDropDown.Name = "mapTypeToolStripDropDown";
            this.mapTypeToolStripDropDown.Size = new System.Drawing.Size(88, 29);
            this.mapTypeToolStripDropDown.Text = "Map Type";
            this.mapTypeToolStripDropDown.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.mapTypeToolStripDropDown_DropDownItemClicked);
            // 
            // hybridToolStripMenuItem
            // 
            this.hybridToolStripMenuItem.Name = "hybridToolStripMenuItem";
            this.hybridToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.hybridToolStripMenuItem.Tag = "GoogleHybrid";
            this.hybridToolStripMenuItem.Text = "Google Hybrid Map";
            // 
            // satelliteToolStripMenuItem
            // 
            this.satelliteToolStripMenuItem.Name = "satelliteToolStripMenuItem";
            this.satelliteToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.satelliteToolStripMenuItem.Tag = "GoogleSatellite";
            this.satelliteToolStripMenuItem.Text = "Google Satellite Map";
            // 
            // sToolStripMenuItem
            // 
            this.sToolStripMenuItem.Name = "sToolStripMenuItem";
            this.sToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.sToolStripMenuItem.Tag = "GoogleStandard";
            this.sToolStripMenuItem.Text = "Google Standard Map";
            // 
            // googleTerrainMapToolStripMenuItem
            // 
            this.googleTerrainMapToolStripMenuItem.Name = "googleTerrainMapToolStripMenuItem";
            this.googleTerrainMapToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.googleTerrainMapToolStripMenuItem.Tag = "GoogleTerrain";
            this.googleTerrainMapToolStripMenuItem.Text = "Google Terrain Map";
            // 
            // bingHybridMapToolStripMenuItem
            // 
            this.bingHybridMapToolStripMenuItem.Name = "bingHybridMapToolStripMenuItem";
            this.bingHybridMapToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.bingHybridMapToolStripMenuItem.Tag = "BingHybrid";
            this.bingHybridMapToolStripMenuItem.Text = "Bing Hybrid Map";
            // 
            // bingSatelliteMapToolStripMenuItem
            // 
            this.bingSatelliteMapToolStripMenuItem.Name = "bingSatelliteMapToolStripMenuItem";
            this.bingSatelliteMapToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.bingSatelliteMapToolStripMenuItem.Tag = "BingSatellite";
            this.bingSatelliteMapToolStripMenuItem.Text = "Bing Satellite Map";
            // 
            // binStandardMapToolStripMenuItem
            // 
            this.binStandardMapToolStripMenuItem.Name = "binStandardMapToolStripMenuItem";
            this.binStandardMapToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.binStandardMapToolStripMenuItem.Tag = "BingStandard";
            this.binStandardMapToolStripMenuItem.Text = "Bing Standard Map";
            // 
            // openStreetMapToolStripMenuItem
            // 
            this.openStreetMapToolStripMenuItem.Name = "openStreetMapToolStripMenuItem";
            this.openStreetMapToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.openStreetMapToolStripMenuItem.Tag = "OpenStreetMap";
            this.openStreetMapToolStripMenuItem.Text = "Open Cycle Map";
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 32);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(161, 29);
            this.toolStripLabel2.Text = "Grid Square Selection Size";
            // 
            // versionToolStripLabel
            // 
            this.versionToolStripLabel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.versionToolStripLabel.Name = "versionToolStripLabel";
            this.versionToolStripLabel.RightToLeftAutoMirrorImage = true;
            this.versionToolStripLabel.Size = new System.Drawing.Size(30, 29);
            this.versionToolStripLabel.Text = "vX.X";
            this.versionToolStripLabel.Click += new System.EventHandler(this.versionToolStripLabel_Click);
            // 
            // gridSquareSelectionSizeToolstripCombo
            // 
            this.gridSquareSelectionSizeToolstripCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.gridSquareSelectionSizeToolstripCombo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.gridSquareSelectionSizeToolstripCombo.Items.AddRange(new object[] {
            "Size 9 (Default)",
            "Size 10",
            "Size 11",
            "Size 12 ",
            "Size 13",
            "Size 14 (Smallest)",
            "#Size 7 (elevation)",
            "#Size 8 (elevation)"});
            this.gridSquareSelectionSizeToolstripCombo.Name = "gridSquareSelectionSizeToolstripCombo";
            this.gridSquareSelectionSizeToolstripCombo.Size = new System.Drawing.Size(121, 32);
            this.gridSquareSelectionSizeToolstripCombo.ToolTipText = "Select Size 9 as default --> You may do smaller tiles with higher resolution late" +
    "r";
            this.gridSquareSelectionSizeToolstripCombo.SelectedIndexChanged += new System.EventHandler(this.gridSquareSelectionSizeToolstripCombo_SelectedIndexChanged);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 32);
            // 
            // mainTabControl
            // 
            this.mainTabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainTabControl.Controls.Add(this.mapTabPage);
            this.mainTabControl.Controls.Add(this.progressTabPage);
            this.mainTabControl.Controls.Add(this.tabPage5);
            this.mainTabControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainTabControl.Location = new System.Drawing.Point(508, 45);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new System.Drawing.Size(1064, 778);
            this.mainTabControl.TabIndex = 6;
            this.mainTabControl.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.MainTabControl_Selecting);
            // 
            // mapTabPage
            // 
            this.mapTabPage.Controls.Add(this.panel1);
            this.mapTabPage.Controls.Add(this.mainMap);
            this.mapTabPage.Location = new System.Drawing.Point(4, 26);
            this.mapTabPage.Name = "mapTabPage";
            this.mapTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.mapTabPage.Size = new System.Drawing.Size(1125, 748);
            this.mapTabPage.TabIndex = 0;
            this.mapTabPage.Text = "Map";
            this.mapTabPage.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.toolStrip2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1119, 30);
            this.panel1.TabIndex = 1;
            // 
            // toolStrip2
            // 
            this.toolStrip2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.toolStripSearchTileButton,
            this.gridSquareLabel,
            this.toolStripDownloadedLabel,
            this.toolStripSeparator3,
            this.openImageFolderToolstripButton,
            this.installSceneryToolStripButton,
            this.deleteImagesToolStripButton,
            this.resetSquareToolStripButton,
            this.toolStripSeparator2,
            this.openMapToolStripDropDownButton,
            this.copyToClipboardToolStripButton,
            this.gridSquareBoundaryBox});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(1119, 25);
            this.toolStrip2.TabIndex = 1;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripLabel1.Margin = new System.Windows.Forms.Padding(0, 1, 5, 2);
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(82, 22);
            this.toolStripLabel1.Text = "Grid Square:";
            // 
            // toolStripSearchTileButton
            // 
            this.toolStripSearchTileButton.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSearchTileButton.Image")));
            this.toolStripSearchTileButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSearchTileButton.Name = "toolStripSearchTileButton";
            this.toolStripSearchTileButton.Size = new System.Drawing.Size(23, 22);
            this.toolStripSearchTileButton.ToolTipText = "Search tile or location (grid name or place, e.g. Paris, France)";
            this.toolStripSearchTileButton.Click += new System.EventHandler(this.toolStripSearchTileButton_Click);
            // 
            // gridSquareLabel
            // 
            this.gridSquareLabel.AutoSize = false;
            this.gridSquareLabel.Margin = new System.Windows.Forms.Padding(0, 1, 8, 2);
            this.gridSquareLabel.Name = "gridSquareLabel";
            this.gridSquareLabel.Size = new System.Drawing.Size(125, 22);
            this.gridSquareLabel.Text = "map_09_xxxx_xxxx";
            // 
            // toolStripDownloadedLabel
            // 
            this.toolStripDownloadedLabel.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.toolStripDownloadedLabel.Name = "toolStripDownloadedLabel";
            this.toolStripDownloadedLabel.Size = new System.Drawing.Size(108, 22);
            this.toolStripDownloadedLabel.Text = "Not Downloaded";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // openImageFolderToolstripButton
            // 
            this.openImageFolderToolstripButton.Enabled = false;
            this.openImageFolderToolstripButton.Image = ((System.Drawing.Image)(resources.GetObject("openImageFolderToolstripButton.Image")));
            this.openImageFolderToolstripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openImageFolderToolstripButton.Name = "openImageFolderToolstripButton";
            this.openImageFolderToolstripButton.Size = new System.Drawing.Size(78, 22);
            this.openImageFolderToolstripButton.Text = "Tile Info";
            this.openImageFolderToolstripButton.ToolTipText = "Show stored details for this grid square";
            this.openImageFolderToolstripButton.Click += new System.EventHandler(this.openImageFolderToolstripButton_Click);
            // 
            // installSceneryToolStripButton
            // 
            this.installSceneryToolStripButton.Enabled = false;
            this.installSceneryToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("installSceneryToolStripButton.Image")));
            this.installSceneryToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.installSceneryToolStripButton.Name = "installSceneryToolStripButton";
            this.installSceneryToolStripButton.Size = new System.Drawing.Size(109, 22);
            this.installSceneryToolStripButton.Text = "Install FS4 Tile";
            this.installSceneryToolStripButton.ToolTipText = "Install this tile into the FS4 Install Folder after conversion. For all selected " +
    "tiles, enable Install Scenery for FS4 under Actions.";
            this.installSceneryToolStripButton.Click += new System.EventHandler(this.InstallSceneryToolStripButton_ClickAsync);
            // 
            // deleteImagesToolStripButton
            // 
            this.deleteImagesToolStripButton.Enabled = false;
            this.deleteImagesToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("deleteImagesToolStripButton.Image")));
            this.deleteImagesToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.deleteImagesToolStripButton.Name = "deleteImagesToolStripButton";
            this.deleteImagesToolStripButton.Size = new System.Drawing.Size(94, 22);
            this.deleteImagesToolStripButton.Text = "Delete Files";
            this.deleteImagesToolStripButton.ToolTipText = "Delete files related to this grid square";
            this.deleteImagesToolStripButton.Click += new System.EventHandler(this.deleteImagesToolStripButton_ClickAsync);
            // 
            // resetSquareToolStripButton
            // 
            this.resetSquareToolStripButton.Enabled = false;
            this.resetSquareToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("resetSquareToolStripButton.Image")));
            this.resetSquareToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.resetSquareToolStripButton.Name = "resetSquareToolStripButton";
            this.resetSquareToolStripButton.Size = new System.Drawing.Size(105, 22);
            this.resetSquareToolStripButton.Text = "Reset Square";
            this.resetSquareToolStripButton.ToolTipText = "Reset the download status of this grid square";
            this.resetSquareToolStripButton.Click += new System.EventHandler(this.resetSquareToolStripButton_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // openMapToolStripDropDownButton
            // 
            this.openMapToolStripDropDownButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openInGoogleMapsToolStripMenuItem,
            this.openInBingMApsToolStripMenuItem,
            this.openInGoogleEarthToolStripMenuItem});
            this.openMapToolStripDropDownButton.Enabled = false;
            this.openMapToolStripDropDownButton.Image = ((System.Drawing.Image)(resources.GetObject("openMapToolStripDropDownButton.Image")));
            this.openMapToolStripDropDownButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openMapToolStripDropDownButton.Name = "openMapToolStripDropDownButton";
            this.openMapToolStripDropDownButton.Size = new System.Drawing.Size(114, 22);
            this.openMapToolStripDropDownButton.Text = "Open In Map";
            this.openMapToolStripDropDownButton.ToolTipText = "Open Square In Map";
            this.openMapToolStripDropDownButton.Click += new System.EventHandler(this.openMapToolStripDropDownButton_Click);
            // 
            // openInGoogleMapsToolStripMenuItem
            // 
            this.openInGoogleMapsToolStripMenuItem.Name = "openInGoogleMapsToolStripMenuItem";
            this.openInGoogleMapsToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.openInGoogleMapsToolStripMenuItem.Text = "Open In Google Maps";
            this.openInGoogleMapsToolStripMenuItem.Click += new System.EventHandler(this.openInGoogleMapsToolStripMenuItem_Click);
            // 
            // openInBingMApsToolStripMenuItem
            // 
            this.openInBingMApsToolStripMenuItem.Name = "openInBingMApsToolStripMenuItem";
            this.openInBingMApsToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.openInBingMApsToolStripMenuItem.Text = "Open In Bing Maps";
            this.openInBingMApsToolStripMenuItem.Click += new System.EventHandler(this.openInBingMApsToolStripMenuItem_Click);
            // 
            // openInGoogleEarthToolStripMenuItem
            // 
            this.openInGoogleEarthToolStripMenuItem.Name = "openInGoogleEarthToolStripMenuItem";
            this.openInGoogleEarthToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.openInGoogleEarthToolStripMenuItem.Text = "Open in Google Earth";
            this.openInGoogleEarthToolStripMenuItem.Click += new System.EventHandler(this.openInGoogleEarthToolStripMenuItem_Click);
            // 
            // copyToClipboardToolStripButton
            // 
            this.copyToClipboardToolStripButton.Enabled = false;
            this.copyToClipboardToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("copyToClipboardToolStripButton.Image")));
            this.copyToClipboardToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.copyToClipboardToolStripButton.Name = "copyToClipboardToolStripButton";
            this.copyToClipboardToolStripButton.Size = new System.Drawing.Size(104, 22);
            this.copyToClipboardToolStripButton.Text = "To Clipboard";
            this.copyToClipboardToolStripButton.ToolTipText = "Copy the grid-square bounding-box coordinates to the clipboard";
            this.copyToClipboardToolStripButton.Click += new System.EventHandler(this.copyToClipboardToolStripButton_Click);
            // 
            // gridSquareBoundaryBox
            // 
            this.gridSquareBoundaryBox.AutoSize = false;
            this.gridSquareBoundaryBox.Margin = new System.Windows.Forms.Padding(0, 1, 8, 2);
            this.gridSquareBoundaryBox.Name = "gridSquareBoundaryBox";
            this.gridSquareBoundaryBox.Size = new System.Drawing.Size(90, 22);
            this.gridSquareBoundaryBox.Text = "BoundaryBox";
            this.gridSquareBoundaryBox.Visible = false;
            // 
            // progressTabPage
            // 
            this.progressTabPage.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.progressTabPage.Controls.Add(this.runElapsedLabel);
            this.progressTabPage.Controls.Add(this.statusStrip1);
            this.progressTabPage.Controls.Add(this.stepElapsedLabel);
            this.progressTabPage.Controls.Add(this.childTaskLabel);
            this.progressTabPage.Controls.Add(this.label7);
            this.progressTabPage.Controls.Add(this.groupBox1);
            this.progressTabPage.Controls.Add(this.label6);
            this.progressTabPage.Controls.Add(this.currentActionProgressBar);
            this.progressTabPage.Controls.Add(this.parentTaskLabel);
            this.progressTabPage.Location = new System.Drawing.Point(4, 26);
            this.progressTabPage.Name = "progressTabPage";
            this.progressTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.progressTabPage.Size = new System.Drawing.Size(1125, 748);
            this.progressTabPage.TabIndex = 1;
            this.progressTabPage.Text = "Progress";
            // 
            // runElapsedLabel
            // 
            this.runElapsedLabel.AutoSize = true;
            this.runElapsedLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.runElapsedLabel.Location = new System.Drawing.Point(940, 17);
            this.runElapsedLabel.Name = "runElapsedLabel";
            this.runElapsedLabel.Size = new System.Drawing.Size(127, 21);
            this.runElapsedLabel.TabIndex = 9;
            this.runElapsedLabel.Text = "Elapsed 00:00:00";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(3, 723);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1119, 22);
            this.statusStrip1.TabIndex = 8;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // stepElapsedLabel
            // 
            this.stepElapsedLabel.AutoSize = true;
            this.stepElapsedLabel.Location = new System.Drawing.Point(955, 55);
            this.stepElapsedLabel.Name = "stepElapsedLabel";
            this.stepElapsedLabel.Size = new System.Drawing.Size(109, 17);
            this.stepElapsedLabel.TabIndex = 7;
            this.stepElapsedLabel.Text = "this step 00:00:00";
            // 
            // childTaskLabel
            // 
            this.childTaskLabel.AutoSize = true;
            this.childTaskLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.childTaskLabel.Location = new System.Drawing.Point(88, 55);
            this.childTaskLabel.Name = "childTaskLabel";
            this.childTaskLabel.Size = new System.Drawing.Size(0, 17);
            this.childTaskLabel.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(13, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 17);
            this.label7.TabIndex = 5;
            this.label7.Text = "Currently:";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.downloadersScrollPanel);
            this.groupBox1.Location = new System.Drawing.Point(9, 154);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1055, 571);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Downloaders";
            // 
            // downloadersScrollPanel
            // 
            this.downloadersScrollPanel.AutoScroll = true;
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress1);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress2);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress3);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress4);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress5);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress6);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress7);
            this.downloadersScrollPanel.Controls.Add(this.downloadThreadProgress8);
            this.downloadersScrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.downloadersScrollPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.downloadersScrollPanel.Location = new System.Drawing.Point(3, 21);
            this.downloadersScrollPanel.Name = "downloadersScrollPanel";
            this.downloadersScrollPanel.Size = new System.Drawing.Size(1049, 547);
            this.downloadersScrollPanel.TabIndex = 0;
            this.downloadersScrollPanel.WrapContents = false;
            // 
            // downloadThreadProgress1
            // 
            this.downloadThreadProgress1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress1.AutoSize = false;
            this.downloadThreadProgress1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress1.Location = new System.Drawing.Point(3, 4);
            this.downloadThreadProgress1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.downloadThreadProgress1.Name = "downloadThreadProgress1";
            this.downloadThreadProgress1.Size = new System.Drawing.Size(995, 48);
            this.downloadThreadProgress1.TabIndex = 0;
            // 
            // downloadThreadProgress2
            // 
            this.downloadThreadProgress2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress2.AutoSize = false;
            this.downloadThreadProgress2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress2.Location = new System.Drawing.Point(3, 61);
            this.downloadThreadProgress2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.downloadThreadProgress2.Name = "downloadThreadProgress2";
            this.downloadThreadProgress2.Size = new System.Drawing.Size(995, 54);
            this.downloadThreadProgress2.TabIndex = 1;
            // 
            // downloadThreadProgress3
            // 
            this.downloadThreadProgress3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress3.AutoSize = false;
            this.downloadThreadProgress3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress3.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress3.Location = new System.Drawing.Point(3, 127);
            this.downloadThreadProgress3.Margin = new System.Windows.Forms.Padding(3, 7, 3, 7);
            this.downloadThreadProgress3.Name = "downloadThreadProgress3";
            this.downloadThreadProgress3.Size = new System.Drawing.Size(995, 59);
            this.downloadThreadProgress3.TabIndex = 2;
            // 
            // downloadThreadProgress4
            // 
            this.downloadThreadProgress4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress4.AutoSize = false;
            this.downloadThreadProgress4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress4.Location = new System.Drawing.Point(3, 200);
            this.downloadThreadProgress4.Margin = new System.Windows.Forms.Padding(3, 7, 3, 7);
            this.downloadThreadProgress4.Name = "downloadThreadProgress4";
            this.downloadThreadProgress4.Size = new System.Drawing.Size(995, 58);
            this.downloadThreadProgress4.TabIndex = 3;
            // 
            // downloadThreadProgress5
            // 
            this.downloadThreadProgress5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress5.AutoSize = false;
            this.downloadThreadProgress5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress5.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress5.Location = new System.Drawing.Point(3, 274);
            this.downloadThreadProgress5.Margin = new System.Windows.Forms.Padding(3, 9, 3, 9);
            this.downloadThreadProgress5.Name = "downloadThreadProgress5";
            this.downloadThreadProgress5.Size = new System.Drawing.Size(995, 58);
            this.downloadThreadProgress5.TabIndex = 4;
            // 
            // downloadThreadProgress6
            // 
            this.downloadThreadProgress6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress6.AutoSize = false;
            this.downloadThreadProgress6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress6.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress6.Location = new System.Drawing.Point(3, 353);
            this.downloadThreadProgress6.Margin = new System.Windows.Forms.Padding(3, 12, 3, 12);
            this.downloadThreadProgress6.Name = "downloadThreadProgress6";
            this.downloadThreadProgress6.Size = new System.Drawing.Size(995, 58);
            this.downloadThreadProgress6.TabIndex = 5;
            // 
            // downloadThreadProgress7
            // 
            this.downloadThreadProgress7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress7.AutoSize = false;
            this.downloadThreadProgress7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress7.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress7.Location = new System.Drawing.Point(3, 439);
            this.downloadThreadProgress7.Margin = new System.Windows.Forms.Padding(3, 16, 3, 16);
            this.downloadThreadProgress7.Name = "downloadThreadProgress7";
            this.downloadThreadProgress7.Size = new System.Drawing.Size(995, 58);
            this.downloadThreadProgress7.TabIndex = 6;
            // 
            // downloadThreadProgress8
            // 
            this.downloadThreadProgress8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.downloadThreadProgress8.AutoSize = false;
            this.downloadThreadProgress8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
            this.downloadThreadProgress8.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.downloadThreadProgress8.Location = new System.Drawing.Point(3, 534);
            this.downloadThreadProgress8.Margin = new System.Windows.Forms.Padding(3, 21, 3, 21);
            this.downloadThreadProgress8.Name = "downloadThreadProgress8";
            this.downloadThreadProgress8.Size = new System.Drawing.Size(995, 58);
            this.downloadThreadProgress8.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 94);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(147, 17);
            this.label6.TabIndex = 3;
            this.label6.Text = "Current Action Progress";
            // 
            // currentActionProgressBar
            // 
            this.currentActionProgressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.currentActionProgressBar.Location = new System.Drawing.Point(16, 120);
            this.currentActionProgressBar.Name = "currentActionProgressBar";
            this.currentActionProgressBar.Size = new System.Drawing.Size(994, 18);
            this.currentActionProgressBar.TabIndex = 2;
            // 
            // parentTaskLabel
            // 
            this.parentTaskLabel.AutoSize = true;
            this.parentTaskLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentTaskLabel.Location = new System.Drawing.Point(12, 17);
            this.parentTaskLabel.Name = "parentTaskLabel";
            this.parentTaskLabel.Size = new System.Drawing.Size(276, 21);
            this.parentTaskLabel.TabIndex = 1;
            this.parentTaskLabel.Text = "Working On AFS2 Grid Square - of -";
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.logTextBox);
            this.tabPage5.Location = new System.Drawing.Point(4, 26);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1125, 748);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "Log";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // logTextBox
            // 
            this.logTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.logTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logTextBox.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logTextBox.Location = new System.Drawing.Point(3, 3);
            this.logTextBox.Multiline = true;
            this.logTextBox.Name = "logTextBox";
            this.logTextBox.ReadOnly = true;
            this.logTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.logTextBox.Size = new System.Drawing.Size(1119, 742);
            this.logTextBox.TabIndex = 0;
            // 
            // sideTabControl
            // 
            this.sideTabControl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.sideTabControl.Controls.Add(this.imagesTabPage);
            this.sideTabControl.Controls.Add(this.movingMapTabPage);
            this.sideTabControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sideTabControl.Location = new System.Drawing.Point(12, 45);
            this.sideTabControl.Name = "sideTabControl";
            this.sideTabControl.SelectedIndex = 0;
            this.sideTabControl.Size = new System.Drawing.Size(488, 685);
            this.sideTabControl.TabIndex = 7;
            this.sideTabControl.SelectedIndexChanged += new System.EventHandler(this.sideTabControl_SelectedIndexChanged);
            this.sideTabControl.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.sideTabControl_Selecting);
            // 
            // imagesTabPage
            // 
            this.imagesTabPage.Controls.Add(this.autoSelectAFSLevelsButton);
            this.imagesTabPage.Controls.Add(this.imageSourceHelpImage);
            this.imagesTabPage.Controls.Add(this.generateAFS2LevelsHelpImage);
            this.imagesTabPage.Controls.Add(this.zoomLevelLabel);
            this.imagesTabPage.Controls.Add(this.zoomLevelTrackBar);
            this.imagesTabPage.Controls.Add(this.groupBox2);
            this.imagesTabPage.Controls.Add(this.label4);
            this.imagesTabPage.Controls.Add(this.afsLevelsCheckBoxList);
            this.imagesTabPage.Controls.Add(this.label3);
            this.imagesTabPage.Controls.Add(this.label2);
            this.imagesTabPage.Controls.Add(this.imageSourceComboBox);
            this.imagesTabPage.Location = new System.Drawing.Point(4, 26);
            this.imagesTabPage.Name = "imagesTabPage";
            this.imagesTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.imagesTabPage.Size = new System.Drawing.Size(480, 655);
            this.imagesTabPage.TabIndex = 0;
            this.imagesTabPage.Text = "Images";
            this.imagesTabPage.UseVisualStyleBackColor = true;
            // 
            // autoSelectAFSLevelsButton
            // 
            this.autoSelectAFSLevelsButton.Location = new System.Drawing.Point(217, 132);
            this.autoSelectAFSLevelsButton.Name = "autoSelectAFSLevelsButton";
            this.autoSelectAFSLevelsButton.Size = new System.Drawing.Size(138, 32);
            this.autoSelectAFSLevelsButton.TabIndex = 11;
            this.autoSelectAFSLevelsButton.Text = "Choose For Me";
            this.autoSelectAFSLevelsButton.UseVisualStyleBackColor = true;
            this.autoSelectAFSLevelsButton.Click += new System.EventHandler(this.AutoSelectAFSLevelsButton_Click);
            // 
            // imageSourceHelpImage
            // 
            this.imageSourceHelpImage.AutoSize = true;
            this.imageSourceHelpImage.Image = ((System.Drawing.Image)(resources.GetObject("imageSourceHelpImage.Image")));
            this.imageSourceHelpImage.Location = new System.Drawing.Point(338, 22);
            this.imageSourceHelpImage.Name = "imageSourceHelpImage";
            this.imageSourceHelpImage.Size = new System.Drawing.Size(16, 17);
            this.imageSourceHelpImage.TabIndex = 12;
            this.imageSourceHelpImage.Text = "  ";
            // 
            // generateAFS2LevelsHelpImage
            // 
            this.generateAFS2LevelsHelpImage.AutoSize = true;
            this.generateAFS2LevelsHelpImage.Image = ((System.Drawing.Image)(resources.GetObject("generateAFS2LevelsHelpImage.Image")));
            this.generateAFS2LevelsHelpImage.Location = new System.Drawing.Point(144, 140);
            this.generateAFS2LevelsHelpImage.Name = "generateAFS2LevelsHelpImage";
            this.generateAFS2LevelsHelpImage.Size = new System.Drawing.Size(16, 17);
            this.generateAFS2LevelsHelpImage.TabIndex = 10;
            this.generateAFS2LevelsHelpImage.Text = "  ";
            // 
            // zoomLevelLabel
            // 
            this.zoomLevelLabel.AutoSize = true;
            this.zoomLevelLabel.Location = new System.Drawing.Point(182, 65);
            this.zoomLevelLabel.Name = "zoomLevelLabel";
            this.zoomLevelLabel.Size = new System.Drawing.Size(22, 17);
            this.zoomLevelLabel.TabIndex = 9;
            this.zoomLevelLabel.Text = "16";
            // 
            // zoomLevelTrackBar
            // 
            this.zoomLevelTrackBar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.zoomLevelTrackBar.LargeChange = 1;
            this.zoomLevelTrackBar.Location = new System.Drawing.Point(16, 88);
            this.zoomLevelTrackBar.Maximum = 20;
            this.zoomLevelTrackBar.Minimum = 12;
            this.zoomLevelTrackBar.Name = "zoomLevelTrackBar";
            this.zoomLevelTrackBar.Size = new System.Drawing.Size(337, 45);
            this.zoomLevelTrackBar.TabIndex = 8;
            this.zoomLevelTrackBar.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.zoomLevelTrackBar.Value = 12;
            this.zoomLevelTrackBar.Scroll += new System.EventHandler(this.zoomLevelTrackBar_Scroll);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.shiftCorrectionLevel);
            this.groupBox2.Controls.Add(this.allowShiftCorrectionCheckBox);
            this.groupBox2.Controls.Add(this.waterMaskingCheckBox);
            this.groupBox2.Controls.Add(this.chooseActionsToRunHelpImage);
            this.groupBox2.Controls.Add(this.runBuiltInElevationConverterCheckBox);
            this.groupBox2.Controls.Add(this.downloadElevationDataCheckBox);
            this.groupBox2.Controls.Add(this.fixMissingTilesCheckBox);
            this.groupBox2.Controls.Add(this.downloadOsmDataCheckBox);
            this.groupBox2.Controls.Add(this.actionSetComboBox);
            this.groupBox2.Controls.Add(this.installSceneryIntoAFSCheckBox);
            this.groupBox2.Controls.Add(this.copySceneryToFsgCheckBox);
            this.groupBox2.Controls.Add(this.convertTargetComboBox);
            this.groupBox2.Controls.Add(this.runGeoConvertCheckBox);
            this.groupBox2.Controls.Add(this.generateAFSFilesCheckBox);
            this.groupBox2.Controls.Add(this.stitchImageTilesCheckBox);
            this.groupBox2.Controls.Add(this.downloadImageTileCheckBox);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(16, 336);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(448, 313);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Actions";
            // 
            // shiftCorrectionLevel
            // 
            this.shiftCorrectionLevel.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.shiftCorrectionLevel.Location = new System.Drawing.Point(308, 121);
            this.shiftCorrectionLevel.Maximum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.shiftCorrectionLevel.Minimum = new decimal(new int[] {
            16,
            0,
            0,
            -2147483648});
            this.shiftCorrectionLevel.Name = "shiftCorrectionLevel";
            this.shiftCorrectionLevel.Size = new System.Drawing.Size(43, 25);
            this.shiftCorrectionLevel.TabIndex = 18;
            this.shiftCorrectionLevel.Visible = false;
            this.shiftCorrectionLevel.ValueChanged += new System.EventHandler(this.shiftCorrectionLevel_ValueChanged);
            // 
            // allowShiftCorrectionCheckBox
            // 
            this.allowShiftCorrectionCheckBox.AutoSize = true;
            this.allowShiftCorrectionCheckBox.Enabled = false;
            this.allowShiftCorrectionCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.allowShiftCorrectionCheckBox.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.allowShiftCorrectionCheckBox.Location = new System.Drawing.Point(191, 122);
            this.allowShiftCorrectionCheckBox.Name = "allowShiftCorrectionCheckBox";
            this.allowShiftCorrectionCheckBox.Size = new System.Drawing.Size(116, 21);
            this.allowShiftCorrectionCheckBox.TabIndex = 15;
            this.allowShiftCorrectionCheckBox.Text = "Shift Correction:";
            this.allowShiftCorrectionCheckBox.UseVisualStyleBackColor = true;
            this.allowShiftCorrectionCheckBox.CheckedChanged += new System.EventHandler(this.allowShiftCorrectionCheckBox_CheckedChanged);
            // 
            // waterMaskingCheckBox
            // 
            this.waterMaskingCheckBox.AutoSize = true;
            this.waterMaskingCheckBox.Enabled = false;
            this.waterMaskingCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.waterMaskingCheckBox.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.waterMaskingCheckBox.Location = new System.Drawing.Point(191, 95);
            this.waterMaskingCheckBox.Name = "waterMaskingCheckBox";
            this.waterMaskingCheckBox.Size = new System.Drawing.Size(192, 21);
            this.waterMaskingCheckBox.TabIndex = 14;
            this.waterMaskingCheckBox.Text = "Use Enhanced Water Masking";
            this.waterMaskingCheckBox.UseVisualStyleBackColor = true;
            this.waterMaskingCheckBox.CheckedChanged += new System.EventHandler(this.waterMaskingCheckBox_CheckedChanged);
            // 
            // chooseActionsToRunHelpImage
            // 
            this.chooseActionsToRunHelpImage.AutoSize = true;
            this.chooseActionsToRunHelpImage.Image = ((System.Drawing.Image)(resources.GetObject("chooseActionsToRunHelpImage.Image")));
            this.chooseActionsToRunHelpImage.Location = new System.Drawing.Point(289, 33);
            this.chooseActionsToRunHelpImage.Name = "chooseActionsToRunHelpImage";
            this.chooseActionsToRunHelpImage.Size = new System.Drawing.Size(16, 17);
            this.chooseActionsToRunHelpImage.TabIndex = 12;
            this.chooseActionsToRunHelpImage.Text = "  ";
            // 
            // downloadElevationDataCheckBox
            // 
            this.downloadElevationDataCheckBox.AutoSize = true;
            this.downloadElevationDataCheckBox.Enabled = false;
            this.downloadElevationDataCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.downloadElevationDataCheckBox.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.downloadElevationDataCheckBox.Location = new System.Drawing.Point(19, 284);
            this.downloadElevationDataCheckBox.Name = "downloadElevationDataCheckBox";
            this.downloadElevationDataCheckBox.Size = new System.Drawing.Size(167, 21);
            this.downloadElevationDataCheckBox.TabIndex = 13;
            this.downloadElevationDataCheckBox.Text = "Download Elevation Data";
            this.downloadElevationDataCheckBox.UseVisualStyleBackColor = true;
            this.downloadElevationDataCheckBox.CheckedChanged += new System.EventHandler(this.downloadElevationDataCheckBox_CheckedChanged);
            // 
            // runBuiltInElevationConverterCheckBox
            // 
            this.runBuiltInElevationConverterCheckBox.AutoSize = true;
            this.runBuiltInElevationConverterCheckBox.Enabled = false;
            this.runBuiltInElevationConverterCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.runBuiltInElevationConverterCheckBox.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.runBuiltInElevationConverterCheckBox.Location = new System.Drawing.Point(194, 284);
            this.runBuiltInElevationConverterCheckBox.Name = "runBuiltInElevationConverterCheckBox";
            this.runBuiltInElevationConverterCheckBox.Size = new System.Drawing.Size(236, 21);
            this.runBuiltInElevationConverterCheckBox.TabIndex = 19;
            this.runBuiltInElevationConverterCheckBox.Text = "Run Built-in converter and Install Data";
            this.runBuiltInElevationConverterCheckBox.UseVisualStyleBackColor = true;
            this.runBuiltInElevationConverterCheckBox.Visible = false;
            this.runBuiltInElevationConverterCheckBox.CheckedChanged += new System.EventHandler(this.runBuiltInElevationConverterCheckBox_CheckedChanged);
            // 
            // fixMissingTilesCheckBox
            // 
            this.fixMissingTilesCheckBox.AutoSize = true;
            this.fixMissingTilesCheckBox.Enabled = false;
            this.fixMissingTilesCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fixMissingTilesCheckBox.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.fixMissingTilesCheckBox.Location = new System.Drawing.Point(190, 68);
            this.fixMissingTilesCheckBox.Name = "fixMissingTilesCheckBox";
            this.fixMissingTilesCheckBox.Size = new System.Drawing.Size(183, 21);
            this.fixMissingTilesCheckBox.TabIndex = 12;
            this.fixMissingTilesCheckBox.Text = "Fix Missing Tiles (PS1-Script)";
            this.fixMissingTilesCheckBox.UseVisualStyleBackColor = true;
            this.fixMissingTilesCheckBox.CheckedChanged += new System.EventHandler(this.fixMissingTiles_CheckedChanged);
            // 
            // downloadOsmDataCheckBox
            // 
            this.downloadOsmDataCheckBox.AutoSize = true;
            this.downloadOsmDataCheckBox.Enabled = false;
            this.downloadOsmDataCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.downloadOsmDataCheckBox.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.downloadOsmDataCheckBox.Location = new System.Drawing.Point(19, 257);
            this.downloadOsmDataCheckBox.Name = "downloadOsmDataCheckBox";
            this.downloadOsmDataCheckBox.Size = new System.Drawing.Size(145, 21);
            this.downloadOsmDataCheckBox.TabIndex = 11;
            this.downloadOsmDataCheckBox.Text = "Download OSM Data";
            this.downloadOsmDataCheckBox.UseVisualStyleBackColor = true;
            this.downloadOsmDataCheckBox.CheckedChanged += new System.EventHandler(this.downloadOsmDataCheckBox_CheckedChanged);
            // 
            // actionSetComboBox
            // 
            this.actionSetComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.actionSetComboBox.FormattingEnabled = true;
            this.actionSetComboBox.Items.AddRange(new object[] {
            "Run Default Actions",
            "Choose Actions To Run"});
            this.actionSetComboBox.Location = new System.Drawing.Point(19, 30);
            this.actionSetComboBox.Name = "actionSetComboBox";
            this.actionSetComboBox.Size = new System.Drawing.Size(256, 25);
            this.actionSetComboBox.TabIndex = 6;
            this.actionSetComboBox.SelectedIndexChanged += new System.EventHandler(this.actionSetComboBox_SelectedIndexChanged);
            // 
            // installSceneryIntoAFSCheckBox
            // 
            this.installSceneryIntoAFSCheckBox.AutoSize = true;
            this.installSceneryIntoAFSCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
            this.installSceneryIntoAFSCheckBox.Location = new System.Drawing.Point(19, 176);
            this.installSceneryIntoAFSCheckBox.Name = "installSceneryIntoAFSCheckBox";
            this.installSceneryIntoAFSCheckBox.Size = new System.Drawing.Size(301, 21);
            this.installSceneryIntoAFSCheckBox.TabIndex = 5;
            this.installSceneryIntoAFSCheckBox.Text = "Install Scenery for FS4";
            this.installSceneryIntoAFSCheckBox.UseVisualStyleBackColor = true;
            this.installSceneryIntoAFSCheckBox.CheckedChanged += new System.EventHandler(this.installSceneryIntoAFSCheckBox_CheckedChanged);
            // 
            // copySceneryToFsgCheckBox
            // 
            this.copySceneryToFsgCheckBox.AutoSize = true;
            this.copySceneryToFsgCheckBox.Enabled = false;
            this.copySceneryToFsgCheckBox.Location = new System.Drawing.Point(19, 203);
            this.copySceneryToFsgCheckBox.Name = "copySceneryToFsgCheckBox";
            this.copySceneryToFsgCheckBox.Size = new System.Drawing.Size(290, 21);
            this.copySceneryToFsgCheckBox.TabIndex = 19;
            this.copySceneryToFsgCheckBox.Text = "Copy Scenery to FSG Scenery Working Folder";
            this.copySceneryToFsgCheckBox.UseVisualStyleBackColor = true;
            this.copySceneryToFsgCheckBox.CheckedChanged += new System.EventHandler(this.copySceneryToFsgCheckBox_CheckedChanged);
            // 
            // convertTargetComboBox
            // 
            this.convertTargetComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.convertTargetComboBox.FormattingEnabled = true;
            this.convertTargetComboBox.Items.AddRange(new object[] {
            "Aerofly FS4",
            "Aerofly FSG (Android)",
            "FS4 and FSG (Android)"});
            this.convertTargetComboBox.Location = new System.Drawing.Point(190, 147);
            this.convertTargetComboBox.Name = "convertTargetComboBox";
            this.convertTargetComboBox.Size = new System.Drawing.Size(161, 25);
            this.convertTargetComboBox.TabIndex = 4;
            this.convertTargetComboBox.SelectedIndexChanged += new System.EventHandler(this.convertTargetComboBox_SelectedIndexChanged);
            // 
            // runGeoConvertCheckBox
            // 
            this.runGeoConvertCheckBox.AutoSize = true;
            this.runGeoConvertCheckBox.Enabled = false;
            this.runGeoConvertCheckBox.Location = new System.Drawing.Point(19, 149);
            this.runGeoConvertCheckBox.Name = "runGeoConvertCheckBox";
            this.runGeoConvertCheckBox.Size = new System.Drawing.Size(122, 21);
            this.runGeoConvertCheckBox.TabIndex = 3;
            this.runGeoConvertCheckBox.Text = "Run GeoConvert";
            this.runGeoConvertCheckBox.UseVisualStyleBackColor = true;
            this.runGeoConvertCheckBox.CheckedChanged += new System.EventHandler(this.runGeoConvertCheckBox_CheckedChanged);
            // 
            // generateAFSFilesCheckBox
            // 
            this.generateAFSFilesCheckBox.AutoSize = true;
            this.generateAFSFilesCheckBox.Enabled = false;
            this.generateAFSFilesCheckBox.Location = new System.Drawing.Point(19, 122);
            this.generateAFSFilesCheckBox.Name = "generateAFSFilesCheckBox";
            this.generateAFSFilesCheckBox.Size = new System.Drawing.Size(165, 21);
            this.generateAFSFilesCheckBox.TabIndex = 2;
            this.generateAFSFilesCheckBox.Text = "Generate AID/TMC Files";
            this.generateAFSFilesCheckBox.UseVisualStyleBackColor = true;
            this.generateAFSFilesCheckBox.CheckedChanged += new System.EventHandler(this.generateAFSFilesCheckBox_CheckedChanged);
            // 
            // stitchImageTilesCheckBox
            // 
            this.stitchImageTilesCheckBox.AutoSize = true;
            this.stitchImageTilesCheckBox.Enabled = false;
            this.stitchImageTilesCheckBox.Location = new System.Drawing.Point(19, 95);
            this.stitchImageTilesCheckBox.Name = "stitchImageTilesCheckBox";
            this.stitchImageTilesCheckBox.Size = new System.Drawing.Size(131, 21);
            this.stitchImageTilesCheckBox.TabIndex = 1;
            this.stitchImageTilesCheckBox.Text = "Stitch Image Tiles:";
            this.stitchImageTilesCheckBox.UseVisualStyleBackColor = true;
            this.stitchImageTilesCheckBox.CheckedChanged += new System.EventHandler(this.stitchImageTilesCheckBox_CheckedChanged);
            // 
            // downloadImageTileCheckBox
            // 
            this.downloadImageTileCheckBox.AutoSize = true;
            this.downloadImageTileCheckBox.Enabled = false;
            this.downloadImageTileCheckBox.Location = new System.Drawing.Point(19, 68);
            this.downloadImageTileCheckBox.Name = "downloadImageTileCheckBox";
            this.downloadImageTileCheckBox.Size = new System.Drawing.Size(159, 21);
            this.downloadImageTileCheckBox.TabIndex = 0;
            this.downloadImageTileCheckBox.Text = "Download Image Tiles:";
            this.downloadImageTileCheckBox.UseVisualStyleBackColor = true;
            this.downloadImageTileCheckBox.CheckedChanged += new System.EventHandler(this.downloadImageTileCheckBox_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Generate AFS Levels";
            // 
            // afsLevelsCheckBoxList
            // 
            this.afsLevelsCheckBoxList.CheckOnClick = true;
            this.afsLevelsCheckBoxList.FormattingEnabled = true;
            this.afsLevelsCheckBoxList.Location = new System.Drawing.Point(16, 177);
            this.afsLevelsCheckBoxList.Name = "afsLevelsCheckBoxList";
            this.afsLevelsCheckBoxList.Size = new System.Drawing.Size(339, 144);
            this.afsLevelsCheckBoxList.TabIndex = 7;
            this.afsLevelsCheckBoxList.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.gridSquareLevelsCheckBoxList_ItemCheck);
            this.afsLevelsCheckBoxList.SelectedIndexChanged += new System.EventHandler(this.afsLevelsCheckBoxList_SelectedIndexChanged);
            this.afsLevelsCheckBoxList.Leave += new System.EventHandler(this.afsLevelsCheckBoxList_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Image Detail (Zoom Level)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Image Source";
            // 
            // imageSourceComboBox
            // 
            this.imageSourceComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.imageSourceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.imageSourceComboBox.FormattingEnabled = true;
            this.imageSourceComboBox.ImageList = null;
            this.imageSourceComboBox.Location = new System.Drawing.Point(112, 19);
            this.imageSourceComboBox.Name = "imageSourceComboBox";
            this.imageSourceComboBox.Size = new System.Drawing.Size(220, 26);
            this.imageSourceComboBox.TabIndex = 1;
            this.imageSourceComboBox.SelectedIndexChanged += new System.EventHandler(this.imageSourceComboBox_SelectedIndexChanged);
            // 
            // movingMapTabPage
            // 
            this.movingMapTabPage.CausesValidation = false;
            this.movingMapTabPage.Controls.Add(this.panel3DRadioButtonDLL);
            this.movingMapTabPage.Controls.Add(this.panel3DRadioButtonUDP);
            this.movingMapTabPage.Controls.Add(this.panel3DPreview);
            this.movingMapTabPage.Controls.Add(this.groupBox4);
            this.movingMapTabPage.Controls.Add(this.usgsTestButton);
            this.movingMapTabPage.Controls.Add(this.groupBox3);
            this.movingMapTabPage.Controls.Add(this.label1);
            this.movingMapTabPage.Controls.Add(this.comboBox1);
            this.movingMapTabPage.Controls.Add(this.label8);
            this.movingMapTabPage.Controls.Add(this.elevationAfsLevelCheckBoxList);
            this.movingMapTabPage.Location = new System.Drawing.Point(4, 26);
            this.movingMapTabPage.Name = "movingMapTabPage";
            this.movingMapTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.movingMapTabPage.Size = new System.Drawing.Size(413, 655);
            this.movingMapTabPage.TabIndex = 1;
            this.movingMapTabPage.Text = "Moving Map";
            this.movingMapTabPage.UseVisualStyleBackColor = true;
            // 
            // panel3DRadioButtonDLL
            // 
            this.panel3DRadioButtonDLL.AutoSize = true;
            this.panel3DRadioButtonDLL.Location = new System.Drawing.Point(80, 614);
            this.panel3DRadioButtonDLL.Name = "panel3DRadioButtonDLL";
            this.panel3DRadioButtonDLL.Size = new System.Drawing.Size(153, 21);
            this.panel3DRadioButtonDLL.TabIndex = 25;
            this.panel3DRadioButtonDLL.Text = "DLL (Shared Memory)";
            this.panel3DRadioButtonDLL.UseVisualStyleBackColor = true;
            this.panel3DRadioButtonDLL.CheckedChanged += new System.EventHandler(this.panel3DRadioButtonHUD_CheckedChanged);
            // 
            // panel3DRadioButtonUDP
            // 
            this.panel3DRadioButtonUDP.AutoSize = true;
            this.panel3DRadioButtonUDP.Checked = true;
            this.panel3DRadioButtonUDP.Location = new System.Drawing.Point(17, 614);
            this.panel3DRadioButtonUDP.Name = "panel3DRadioButtonUDP";
            this.panel3DRadioButtonUDP.Size = new System.Drawing.Size(51, 21);
            this.panel3DRadioButtonUDP.TabIndex = 23;
            this.panel3DRadioButtonUDP.TabStop = true;
            this.panel3DRadioButtonUDP.Text = "UDP";
            this.panel3DRadioButtonUDP.UseVisualStyleBackColor = true;
            this.panel3DRadioButtonUDP.CheckedChanged += new System.EventHandler(this.panel3DRadioButtonHUD_CheckedChanged);
            // 
            // panel3DPreview
            // 
            this.panel3DPreview.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panel3DPreview.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel3DPreview.Location = new System.Drawing.Point(17, 347);
            this.panel3DPreview.Name = "panel3DPreview";
            this.panel3DPreview.Size = new System.Drawing.Size(380, 261);
            this.panel3DPreview.TabIndex = 21;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.movingMapHideTilesCheckBox);
            this.groupBox4.Controls.Add(this.movingMapTraceFlightCheckBox);
            this.groupBox4.Controls.Add(this.movingMapFixCheckBox);
            this.groupBox4.Controls.Add(this.panel3DViewButton);
            this.groupBox4.Controls.Add(this.movingMapRadioButtonFeet);
            this.groupBox4.Controls.Add(this.movingMapRadioButtonMetric);
            this.groupBox4.Controls.Add(this.movingMapHelpImage);
            this.groupBox4.Controls.Add(this.movingMapStartStopButton);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.MovingMapOutputPositionData);
            this.groupBox4.Controls.Add(this.movingMapOutputFlightData);
            this.groupBox4.Location = new System.Drawing.Point(16, 19);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(381, 314);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Moving Map";
            // 
            // movingMapHideTilesCheckBox
            // 
            this.movingMapHideTilesCheckBox.AutoSize = true;
            this.movingMapHideTilesCheckBox.Location = new System.Drawing.Point(218, 281);
            this.movingMapHideTilesCheckBox.Name = "movingMapHideTilesCheckBox";
            this.movingMapHideTilesCheckBox.Size = new System.Drawing.Size(134, 21);
            this.movingMapHideTilesCheckBox.TabIndex = 30;
            this.movingMapHideTilesCheckBox.Text = "Hide working Tiles";
            this.movingMapHideTilesCheckBox.UseVisualStyleBackColor = true;
            this.movingMapHideTilesCheckBox.CheckedChanged += new System.EventHandler(this.movingMapHideTilesCheckBox_CheckedChanged);
            // 
            // movingMapTraceFlightCheckBox
            // 
            this.movingMapTraceFlightCheckBox.AutoSize = true;
            this.movingMapTraceFlightCheckBox.Location = new System.Drawing.Point(218, 254);
            this.movingMapTraceFlightCheckBox.Name = "movingMapTraceFlightCheckBox";
            this.movingMapTraceFlightCheckBox.Size = new System.Drawing.Size(131, 21);
            this.movingMapTraceFlightCheckBox.TabIndex = 29;
            this.movingMapTraceFlightCheckBox.Text = "Trace Flight Route";
            this.movingMapTraceFlightCheckBox.UseVisualStyleBackColor = true;
            this.movingMapTraceFlightCheckBox.CheckedChanged += new System.EventHandler(this.movingMapTraceFlightCheckBox_CheckedChanged);
            // 
            // movingMapFixCheckBox
            // 
            this.movingMapFixCheckBox.AutoSize = true;
            this.movingMapFixCheckBox.Checked = true;
            this.movingMapFixCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.movingMapFixCheckBox.Location = new System.Drawing.Point(218, 227);
            this.movingMapFixCheckBox.Name = "movingMapFixCheckBox";
            this.movingMapFixCheckBox.Size = new System.Drawing.Size(86, 21);
            this.movingMapFixCheckBox.TabIndex = 28;
            this.movingMapFixCheckBox.Text = "Map fixed";
            this.movingMapFixCheckBox.UseVisualStyleBackColor = true;
            // 
            // panel3DViewButton
            // 
            this.panel3DViewButton.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.panel3DViewButton.Location = new System.Drawing.Point(245, 122);
            this.panel3DViewButton.Name = "panel3DViewButton";
            this.panel3DViewButton.Size = new System.Drawing.Size(130, 31);
            this.panel3DViewButton.TabIndex = 20;
            this.panel3DViewButton.Text = "Test 3D Viewpanel";
            this.panel3DViewButton.UseVisualStyleBackColor = true;
            this.panel3DViewButton.Visible = false;
            // 
            // movingMapRadioButtonFeet
            // 
            this.movingMapRadioButtonFeet.AutoSize = true;
            this.movingMapRadioButtonFeet.Checked = true;
            this.movingMapRadioButtonFeet.Location = new System.Drawing.Point(14, 226);
            this.movingMapRadioButtonFeet.Name = "movingMapRadioButtonFeet";
            this.movingMapRadioButtonFeet.Size = new System.Drawing.Size(84, 21);
            this.movingMapRadioButtonFeet.TabIndex = 27;
            this.movingMapRadioButtonFeet.TabStop = true;
            this.movingMapRadioButtonFeet.Text = "feet/knots";
            this.movingMapRadioButtonFeet.UseVisualStyleBackColor = true;
            // 
            // movingMapRadioButtonMetric
            // 
            this.movingMapRadioButtonMetric.AutoSize = true;
            this.movingMapRadioButtonMetric.Location = new System.Drawing.Point(104, 226);
            this.movingMapRadioButtonMetric.Name = "movingMapRadioButtonMetric";
            this.movingMapRadioButtonMetric.Size = new System.Drawing.Size(62, 21);
            this.movingMapRadioButtonMetric.TabIndex = 26;
            this.movingMapRadioButtonMetric.Text = "metric";
            this.movingMapRadioButtonMetric.UseVisualStyleBackColor = true;
            // 
            // movingMapHelpImage
            // 
            this.movingMapHelpImage.AutoSize = true;
            this.movingMapHelpImage.Image = ((System.Drawing.Image)(resources.GetObject("movingMapHelpImage.Image")));
            this.movingMapHelpImage.Location = new System.Drawing.Point(345, 31);
            this.movingMapHelpImage.Name = "movingMapHelpImage";
            this.movingMapHelpImage.Size = new System.Drawing.Size(16, 17);
            this.movingMapHelpImage.TabIndex = 25;
            this.movingMapHelpImage.Text = "  ";
            this.movingMapHelpImage.Click += new System.EventHandler(this.movingMapHelpImage_Click);
            // 
            // movingMapStartStopButton
            // 
            this.movingMapStartStopButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.movingMapStartStopButton.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.movingMapStartStopButton.Location = new System.Drawing.Point(104, 122);
            this.movingMapStartStopButton.Name = "movingMapStartStopButton";
            this.movingMapStartStopButton.Size = new System.Drawing.Size(135, 31);
            this.movingMapStartStopButton.TabIndex = 20;
            this.movingMapStartStopButton.Text = "Test Moving Map";
            this.movingMapStartStopButton.UseVisualStyleBackColor = true;
            this.movingMapStartStopButton.Visible = false;
            this.movingMapStartStopButton.Click += new System.EventHandler(this.movingMapStartStopButton_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 136);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(106, 17);
            this.label9.TabIndex = 24;
            this.label9.Text = "Console/Position";
            // 
            // MovingMapOutputPositionData
            // 
            this.MovingMapOutputPositionData.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MovingMapOutputPositionData.ForeColor = System.Drawing.SystemColors.ControlText;
            this.MovingMapOutputPositionData.Location = new System.Drawing.Point(12, 156);
            this.MovingMapOutputPositionData.Multiline = true;
            this.MovingMapOutputPositionData.Name = "MovingMapOutputPositionData";
            this.MovingMapOutputPositionData.Size = new System.Drawing.Size(327, 60);
            this.MovingMapOutputPositionData.TabIndex = 23;
            // 
            // movingMapOutputFlightData
            // 
            this.movingMapOutputFlightData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.movingMapOutputFlightData.ForeColor = System.Drawing.SystemColors.ControlText;
            this.movingMapOutputFlightData.Location = new System.Drawing.Point(10, 31);
            this.movingMapOutputFlightData.Multiline = true;
            this.movingMapOutputFlightData.Name = "movingMapOutputFlightData";
            this.movingMapOutputFlightData.Size = new System.Drawing.Size(329, 93);
            this.movingMapOutputFlightData.TabIndex = 22;
            this.movingMapOutputFlightData.Text = "Heading:\r\nAltitude:\r\nSpeed:\r\nVS:";
            // 
            // usgsTestButton
            // 
            this.usgsTestButton.Location = new System.Drawing.Point(28, 573);
            this.usgsTestButton.Name = "usgsTestButton";
            this.usgsTestButton.Size = new System.Drawing.Size(139, 23);
            this.usgsTestButton.TabIndex = 17;
            this.usgsTestButton.Text = "Get USGS Inventory";
            this.usgsTestButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.usgsTestButton.UseVisualStyleBackColor = true;
            this.usgsTestButton.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.comboBox2);
            this.groupBox3.Controls.Add(this.checkBox1);
            this.groupBox3.Controls.Add(this.checkBox4);
            this.groupBox3.Controls.Add(this.checkBox5);
            this.groupBox3.Controls.Add(this.checkBox6);
            this.groupBox3.Location = new System.Drawing.Point(16, 379);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(381, 188);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Actions";
            this.groupBox3.Visible = false;
            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "Run Default Actions",
            "Choose Actions To Run"});
            this.comboBox2.Location = new System.Drawing.Point(19, 30);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(299, 25);
            this.comboBox2.TabIndex = 6;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Enabled = false;
            this.checkBox1.Location = new System.Drawing.Point(19, 149);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(307, 21);
            this.checkBox1.TabIndex = 5;
            this.checkBox1.Text = "Install Elevation Data In AFS User Scenery Folder";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Enabled = false;
            this.checkBox4.Location = new System.Drawing.Point(19, 122);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(122, 21);
            this.checkBox4.TabIndex = 2;
            this.checkBox4.Text = "Run GeoConvert";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Enabled = false;
            this.checkBox5.Location = new System.Drawing.Point(19, 95);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(173, 21);
            this.checkBox5.TabIndex = 1;
            this.checkBox5.Text = "Generate AID / TMC Files";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Enabled = false;
            this.checkBox6.Location = new System.Drawing.Point(19, 68);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(173, 21);
            this.checkBox6.TabIndex = 0;
            this.checkBox6.Text = "Download Elevation Data";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 17);
            this.label1.TabIndex = 15;
            this.label1.Text = "Source";
            this.label1.Visible = false;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ASTER GDEM v2",
            "3DEP 1/3 Arc Second"});
            this.comboBox1.Location = new System.Drawing.Point(112, 19);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(243, 25);
            this.comboBox1.TabIndex = 14;
            this.comboBox1.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 17);
            this.label8.TabIndex = 12;
            this.label8.Text = "Generate AFS Levels";
            this.label8.Visible = false;
            // 
            // elevationAfsLevelCheckBoxList
            // 
            this.elevationAfsLevelCheckBoxList.CheckOnClick = true;
            this.elevationAfsLevelCheckBoxList.FormattingEnabled = true;
            this.elevationAfsLevelCheckBoxList.Location = new System.Drawing.Point(16, 86);
            this.elevationAfsLevelCheckBoxList.Name = "elevationAfsLevelCheckBoxList";
            this.elevationAfsLevelCheckBoxList.Size = new System.Drawing.Size(339, 164);
            this.elevationAfsLevelCheckBoxList.TabIndex = 11;
            this.elevationAfsLevelCheckBoxList.Visible = false;
            // 
            // startStopButton
            // 
            this.startStopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.startStopButton.Enabled = false;
            this.startStopButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startStopButton.Location = new System.Drawing.Point(12, 760);
            this.startStopButton.Name = "startStopButton";
            this.startStopButton.Size = new System.Drawing.Size(417, 63);
            this.startStopButton.TabIndex = 3;
            this.startStopButton.Text = "Start";
            this.startStopButton.UseVisualStyleBackColor = true;
            this.startStopButton.Click += new System.EventHandler(this.ButtonStart_Click);
            // 
            // shutdownCheckbox
            // 
            this.shutdownCheckbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.shutdownCheckbox.AutoSize = true;
            this.shutdownCheckbox.Enabled = false;
            this.shutdownCheckbox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shutdownCheckbox.Location = new System.Drawing.Point(12, 736);
            this.shutdownCheckbox.Name = "shutdownCheckbox";
            this.shutdownCheckbox.Size = new System.Drawing.Size(223, 21);
            this.shutdownCheckbox.TabIndex = 8;
            this.shutdownCheckbox.Text = "Shut Down Computer When Done";
            this.shutdownCheckbox.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "arrow_down.png");
            this.imageList1.Images.SetKeyName(1, "arrow_down_active.png");
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 23);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1584, 861);
            this.Controls.Add(this.shutdownCheckbox);
            this.Controls.Add(this.sideTabControl);
            this.Controls.Add(this.startStopButton);
            this.Controls.Add(this.mainTabControl);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "AeroScenery";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.mainTabControl.ResumeLayout(false);
            this.mapTabPage.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.progressTabPage.ResumeLayout(false);
            this.progressTabPage.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.downloadersScrollPanel.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.sideTabControl.ResumeLayout(false);
            this.imagesTabPage.ResumeLayout(false);
            this.imagesTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zoomLevelTrackBar)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.shiftCorrectionLevel)).EndInit();
            this.movingMapTabPage.ResumeLayout(false);
            this.movingMapTabPage.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl mainMap;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton settingsButton;
        private System.Windows.Forms.TabControl mainTabControl;
        private System.Windows.Forms.TabPage mapTabPage;
        private System.Windows.Forms.TabPage progressTabPage;
        private System.Windows.Forms.TabControl sideTabControl;
        private System.Windows.Forms.TabPage imagesTabPage;
        private System.Windows.Forms.TabPage movingMapTabPage;
        private System.Windows.Forms.Button startStopButton;
        private System.Windows.Forms.CheckBox downloadImageTileCheckBox;
        private System.Windows.Forms.ToolStripButton helpToolStripButton;
        private System.Windows.Forms.ProgressBar currentActionProgressBar;
        private System.Windows.Forms.Label parentTaskLabel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.FlowLayoutPanel downloadersScrollPanel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label childTaskLabel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TextBox logTextBox;
        private UI.DownloadThreadProgressControl downloadThreadProgress2;
        private UI.DownloadThreadProgressControl downloadThreadProgress1;
        private UI.DownloadThreadProgressControl downloadThreadProgress4;
        private UI.DownloadThreadProgressControl downloadThreadProgress3;
        private UI.DownloadThreadProgressControl downloadThreadProgress6;
        private UI.DownloadThreadProgressControl downloadThreadProgress5;
        private UI.DownloadThreadProgressControl downloadThreadProgress8;
        private UI.DownloadThreadProgressControl downloadThreadProgress7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox convertTargetComboBox;
        private System.Windows.Forms.CheckBox runGeoConvertCheckBox;
        private System.Windows.Forms.CheckBox generateAFSFilesCheckBox;
        private System.Windows.Forms.CheckBox stitchImageTilesCheckBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckedListBox afsLevelsCheckBoxList;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private ImageComboBox imageSourceComboBox;
        private System.Windows.Forms.CheckBox installSceneryIntoAFSCheckBox;
        private System.Windows.Forms.CheckBox copySceneryToFsgCheckBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton deleteImagesToolStripButton;
        private System.Windows.Forms.ToolStripButton openImageFolderToolstripButton;
        private System.Windows.Forms.ToolStripDropDownButton openMapToolStripDropDownButton;
        private System.Windows.Forms.ToolStripButton resetSquareToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel gridSquareLabel;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel toolStripDownloadedLabel;
        private System.Windows.Forms.ToolStripMenuItem openInGoogleMapsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openInBingMApsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ComboBox actionSetComboBox;
        private System.Windows.Forms.TrackBar zoomLevelTrackBar;
        private System.Windows.Forms.Label zoomLevelLabel;
        private System.Windows.Forms.Label generateAFS2LevelsHelpImage;
        private System.Windows.Forms.Label imageSourceHelpImage;
        private System.Windows.Forms.CheckBox shutdownCheckbox;
        private System.Windows.Forms.ToolStripStatusLabel statusStripLabel1;
        private System.Windows.Forms.ToolStripStatusLabel statusStripSceneryLabel;
        private System.Windows.Forms.ToolStripStatusLabel statusStripImageProcessingLabel;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripComboBox gridSquareSelectionSizeToolstripCombo;
        private System.Windows.Forms.ToolStripLabel versionToolStripLabel;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.CheckedListBox elevationAfsLevelCheckBoxList;
        private System.Windows.Forms.Button usgsTestButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.Button autoSelectAFSLevelsButton;
        private System.Windows.Forms.ToolStripButton showAirportsToolstripButton;
        private System.Windows.Forms.ToolStripButton showStreamedCoverageToolstripButton;
        private System.Windows.Forms.ToolStripDropDownButton mapTypeToolStripDropDown;
        private System.Windows.Forms.ToolStripMenuItem hybridToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem satelliteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem bingHybridMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bingSatelliteMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem binStandardMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openStreetMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton installSceneryToolStripButton;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton copyToClipboardToolStripButton;
        private System.Windows.Forms.ToolStripLabel gridSquareBoundaryBox;
        private System.Windows.Forms.ToolStripMenuItem openInGoogleEarthToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem googleTerrainMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton openUserFolderToolstripButton;
        private System.Windows.Forms.ToolStripButton toolStripSearchTileButton;
        private System.Windows.Forms.CheckBox downloadOsmDataCheckBox;
        private System.Windows.Forms.CheckBox fixMissingTilesCheckBox;
        private System.Windows.Forms.CheckBox downloadElevationDataCheckBox;
        private System.Windows.Forms.CheckBox runBuiltInElevationConverterCheckBox;
        private System.Windows.Forms.Label chooseActionsToRunHelpImage;
        private System.Windows.Forms.TextBox movingMapOutputFlightData;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button movingMapStartStopButton;
        private System.Windows.Forms.TextBox MovingMapOutputPositionData;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label movingMapHelpImage;
        private System.Windows.Forms.RadioButton movingMapRadioButtonMetric;
        private System.Windows.Forms.RadioButton movingMapRadioButtonFeet;
        private System.Windows.Forms.CheckBox movingMapFixCheckBox;
        private System.Windows.Forms.CheckBox movingMapTraceFlightCheckBox;
        private System.Windows.Forms.CheckBox movingMapHideTilesCheckBox;
        private System.Windows.Forms.Button panel3DViewButton;
        private System.Windows.Forms.Panel panel3DPreview;
        private System.Windows.Forms.RadioButton panel3DRadioButtonDLL;
        private System.Windows.Forms.RadioButton panel3DRadioButtonUDP;
        private System.Windows.Forms.CheckBox waterMaskingCheckBox;
        private System.Windows.Forms.CheckBox allowShiftCorrectionCheckBox;
        private System.Windows.Forms.NumericUpDown shiftCorrectionLevel;
        private System.Windows.Forms.Label runElapsedLabel;
        private System.Windows.Forms.Label stepElapsedLabel;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusStripElapsedLabel;
    }
}

