using log4net;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using AeroScenery.AFS2;
using AeroScenery.ImageProcessing;
using AeroScenery.Controls;
using AeroScenery.Download;
using AeroScenery.Data;

namespace AeroScenery.UI
{
    public partial class SettingsForm : Form
    {
        private readonly ILog log = LogManager.GetLogger("AeroScenery");

        private ImageProcessingPreviewForm imageProcessingPreviewForm;

        private bool updateImagePreview;
        private bool showMessageStartAppAgain = false;

        private Label ourAirportsStatusLabel;
        private Label ourRunwaysStatusLabel;
        private ToolTip converterHelpToolTip;
        private ToolTip sequentialGeoConvertToolTip;
        private const string SdkFolderToolTip =
            "Aerofly FS2 GeoConvert converts stitched images when the SDK converter is selected.\nUse the 'Get Aerofly FS2 SDK' link next to that option to download it.\nSet this to aerofly_fs_2_geoconvert.exe (not the SDK root and not only the aerofly_fs_2_geoconvert folder).\nIf you paste a folder path, AeroScenery fills in the executable. Elevation mesh conversion uses the same file.";
        private const string SequentialGeoConvertToolTipText =
            "When several grid squares are selected, run GeoConvert one square after another instead of all at once.\nThis is built into AeroScenery (the old GeoConvert Wrapper EXE is no longer used).\nEnable this if you also want 'Install Scenery' or 'Shut down PC when finished' to wait until every GeoConvert job has ended.";
        private const string BuiltInSequentialToolTipText =
            "The built-in converter always processes selected grid squares one after another. Sequential GeoConvert is only used with the Aerofly FS2 SDK.";

        public SettingsForm()
        {
            InitializeComponent();
            this.fsgWorkingFolderLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.fsgWorkingFolderLabel.BringToFront();
            this.fsgWorkingFolderTextBox.BringToFront();
            this.fsgWorkingFolderButton.BringToFront();
            this.updateImagePreview = true;
            this.BuildOurAirportsSettingsGroup();

            this.converterHelpToolTip = new ToolTip();
            this.converterHelpToolTip.IsBalloon = true;
            this.converterHelpToolTip.InitialDelay = 500;
            this.converterHelpToolTip.SetToolTip(this.converterThreadsHelpImage, "How many CPU threads the built-in converter may use.\nAutomatic sets half the logical processors so the PC stays usable while a square converts.");
            this.converterHelpToolTip.SetToolTip(this.useBuiltInConverterRadioButton, "Converts TMC files to TTC in this process. No Aerofly SDK GeoConvert is launched.");
            this.converterHelpToolTip.SetToolTip(this.useSdkGeoConvertRadioButton, "Runs aerofly_fs_2_geoconvert.exe from the path below.");
            this.converterHelpToolTip.SetToolTip(this.sdkGeoConvertHelpImage, SdkFolderToolTip);
            this.converterHelpToolTip.SetToolTip(this.label3, SdkFolderToolTip);
            this.converterHelpToolTip.SetToolTip(this.afsSDKFolderTextBox, SdkFolderToolTip);
            this.afsSDKFolderTextBox.Leave += this.AfsSDKFolderTextBox_Leave;

            ToolTip toolTip2 = new ToolTip();
            toolTip2.IsBalloon = true;
            toolTip2.InitialDelay = 500;
            toolTip2.SetToolTip(this.elevationMapHelpImage, "A free OpenTopography.org API key is required to download elevation data.\nWhen a key is set, 'Download Elevation Data (30m)' appears for the selected area.\nAfter the GeoTIFF images have downloaded, run mesh_conv.bat to convert them with GeoConvert into .tth files for Aerofly.");

            ToolTip toolTip6 = new ToolTip();
            toolTip6.IsBalloon = true;
            toolTip6.InitialDelay = 500;
            toolTip6.SetToolTip(this.imageProcessingHelpImage, "Adjust images before GeoConvert.\nAfter changing the parameters, run the single step 'Stitch Image Tiles' again to apply them.\nIf the downloaded image tiles are gone, that step can adjust the existing stitched images instead. Those files are overwritten. A backup copy is created once in the stitched folder's backup directory if it is not already there.\n'Remove alpha channel' replaces the sea alpha channel with a default dark blue (masked Google images only).");

            this.sequentialGeoConvertToolTip = new ToolTip();
            this.sequentialGeoConvertToolTip.IsBalloon = true;
            this.sequentialGeoConvertToolTip.InitialDelay = 500;
            this.sequentialGeoConvertToolTip.SetToolTip(this.useGeoConvertWrapperCheckBox, SequentialGeoConvertToolTipText);

            var settingsExtraTip = new ToolTip();
            settingsExtraTip.IsBalloon = true;
            settingsExtraTip.InitialDelay = 500;
            settingsExtraTip.SetToolTip(this.label65, "Enables automatic water masking using Carto Basemaps to detect water (API key needed under Image Sources).\nThe Fade out and Replace 100% sliders (distance from the shoreline) can usually be left at the defaults 2 and 5.");
            settingsExtraTip.SetToolTip(this.labelGamma, "Shader gamma. 1.0 is neutral. Higher values darken the midtones, lower values lighten them.");
            settingsExtraTip.SetToolTip(this.labelBleach, "SweetFX bleach. 0.0 is off. Higher values lift contrast toward a bleached look.");
            settingsExtraTip.SetToolTip(this.labelVibrance, "Raises pale colors and barely moves colors that are already strong. Negative values mute the pale colors first. 0.0 is off.");
            settingsExtraTip.SetToolTip(this.labelSnowCover, "Covers forest green, meadow green, and brown fields with snow. 0.0 is off. 1.0 keeps some ground texture. 2.0 covers further, 3.0 is the strongest cover.");
            settingsExtraTip.SetToolTip(this.cartodbKeyTextBox, "Carto Basemaps API key used for enhanced water masking.\nUse the 'Get a Carto Basemaps API Key' link if you do not have one.");
            settingsExtraTip.SetToolTip(this.label54, "Shows 'Download OSM Data' under Actions on the main window and downloads .osm data directly from OpenStreetMap.");
            settingsExtraTip.SetToolTip(this.AllowShiftCorrectionEnabledCheckBox, "Shows Shift Correction on the main window so you can apply a north-south offset when GeoConvert runs.");
            settingsExtraTip.SetToolTip(this.fsgWorkingFolderLabel, "Separate from the FS4 Install Folder. FSG Android scenery will be assembled here so you can zip the folder and rename it to .tme.");
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;

            settings.WorkingDirectory = PathWithTrailingDirectorySeparatorChar(this.workingFolderTextBox.Text);
            settings.AeroSceneryDBDirectory = PathWithTrailingDirectorySeparatorChar(this.aeroSceneryDatabaseFolderTextBox.Text);
            settings.AFS2SDKDirectory = GeoConvertSdkPath.NormalizeToExe(this.afsSDKFolderTextBox.Text);
            this.afsSDKFolderTextBox.Text = settings.AFS2SDKDirectory;
            settings.AFS2UserDirectory = PathWithTrailingDirectorySeparatorChar(this.afs2UserFolderTextBox.Text);
            settings.FsgWorkingDirectory = PathWithTrailingDirectorySeparatorChar(this.fsgWorkingFolderTextBox.Text);
            //settings.AFS4UserDirectory = PathWithTrailingDirectorySeparatorChar(this.afs4UserFolderTextBox.Text);
            settings.QGISDirectory = PathWithTrailingDirectorySeparatorChar(this.qgisFolderTextBox.Text);

            settings.AFSSceneryFolder = PathWithTrailingDirectorySeparatorChar(this.afsSceneryFolderTextBox.Text);
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace(" ", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("#", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("%", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("*", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("&", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("?", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("/", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("+", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace(".", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace(",", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace(":", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace(";", "");
            settings.AFSSceneryFolder = settings.AFSSceneryFolder.Replace("__", "_");

            settings.UserAgent = this.userAgentTextBox.Text;

            if (!String.IsNullOrEmpty(this.downloadWaitTextBox.Text))
            {
                settings.DownloadWaitMs = int.Parse(this.downloadWaitTextBox.Text);
            }

            if (!String.IsNullOrEmpty(this.downloadWaitRandomTextBox.Text))
            {
                settings.DownloadWaitRandomMs = int.Parse(this.downloadWaitRandomTextBox.Text);
            }

            if (Convert.ToInt32(this.simultaneousDownloadsComboBox.Text) != settings.SimultaneousDownloads)
            {
                int simultaneous = Convert.ToInt32(this.simultaneousDownloadsComboBox.Text);
                if (simultaneous < 1)
                {
                    simultaneous = 1;
                }
                if (simultaneous > DownloadManager.MaxSimultaneousDownloads)
                {
                    simultaneous = DownloadManager.MaxSimultaneousDownloads;
                }
                settings.SimultaneousDownloads = simultaneous;
            }
            /*
            switch (this.simultaneousDownloadsComboBox.SelectedIndex)
            {
                case 0:
                    settings.SimultaneousDownloads = 4;
                    break;
                case 1:
                    settings.SimultaneousDownloads = 6;
                    break;
                case 2:
                    settings.SimultaneousDownloads = 8;
                    break;
            }
            */

            if (!String.IsNullOrEmpty(this.maxTilesPerStitchedImageTextBox.Text))
            {
                settings.MaximumStitchedImageSize = int.Parse(this.maxTilesPerStitchedImageTextBox.Text);
            }

            // Index 0 = yes, index 1 = no
            if (this.gcWriteImagesWithMaskCombo.SelectedIndex == 0)
            {
                settings.GeoConvertWriteImagesWithMask = true;
            }
            else
            {
                settings.GeoConvertWriteImagesWithMask = false;
            }

            if (this.gcWriteRawFilesComboBox.SelectedIndex == 0)
            {
                settings.GeoConvertWriteRawFiles= true;
            }
            else
            {
                settings.GeoConvertWriteRawFiles = false;
            }

            settings.GeoConvertUseWrapper = useGeoConvertWrapperCheckBox.Checked;
            settings.ShowMultipleConcurrentSquaresWarning = multipleConcurrentSquaresWarningCheckBox.Checked;
            settings.UseBuiltInTtcConverter = this.useBuiltInConverterRadioButton.Checked;
            settings.ConverterThreads = (int)this.converterThreadsNumeric.Value;

            //if (this.gcDoMultipleSmallerRunsComboBox.SelectedIndex == 0)
            //{
            //    settings.GeoConvertDoMultipleSmallerRuns= true;
            //}
            //else
            //{
            //    settings.GeoConvertDoMultipleSmallerRuns = false;
            //}

            settings.USGSPassword = this.usgsPasswordTextBox.Text.Trim();
            settings.USGSUsername = this.usgsUsernameTextBox.Text.Trim();
            settings.LinzApiKey = this.linzKeyTextBox.Text.Trim();
            settings.MapboxApiKey = this.mapboxKeyTextBox.Text.Trim();

            settings.OpenTopographyApiKey = this.openTopographyAPITextBox.Text.Trim();
            settings.OpenTopographyDataSet = this.openTopographyDataSetTextBox.Text;
            if (String.IsNullOrEmpty(settings.OpenTopographyApiKey))
            {
                settings.DownloadElevationData = false;
                settings.RunBuiltInElevationConverter = false;
            }
            settings.HereWeGoApiKey = this.herewegoKeyTextBox.Text.Trim();
            settings.CartoDBApiKey = this.cartodbKeyTextBox.Text.Trim();

            settings.DownloadOSMDataEnable = enableDownloadOsmDataCheckBox.Checked;
            if (settings.DownloadOSMDataEnable == false)
            {
                settings.DownloadOsmData = false;
            }

            settings.FixMissingTilesEnable = this.FixMissingTilesEnabledCheckBox.Checked;
            if (this.FixMissingTilesEnabledCheckBox.Checked == false)
            {
                settings.FixMissingTilesProcessing = false;
            }

            settings.ShrinkTMCGridSquareCoords = double.Parse(this.shrinkTMCGridSquaresTextBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture);

            // Image processing
            settings.EnableImageProcessing = this.imageProcessingEnabledCheckBox.Checked;
            settings.BrightnessAdjustment = this.imgProcBrightnessSlider.Value;
            settings.ContrastAdjustment = this.imgProcContrastSlider.Value;
            settings.SaturationAdjustment = this.imgProcSaturationSlider.Value;
            settings.SharpnessAdjustment = this.imgProcSharpnessSlider.Value;
            settings.RedAdjustment = this.imgProcRedSlider.Value;
            settings.GreenAdjustment = this.imgProcGreenSlider.Value;
            settings.BlueAdjustment = this.imgProcBlueSlider.Value;
            settings.GammaAdjustment = this.TenthsToDouble(this.imgProcGammaSlider.Value);
            settings.BleachAdjustment = this.TenthsToDouble(this.imgProcBleachSlider.Value);
            settings.VibranceAdjustment = this.TenthsToDouble(this.imgProcVibranceSlider.Value);
            settings.SnowGroundCover = this.TenthsToDouble(this.imgProcSnowCoverSlider.Value);
            settings.RemoveAlphaChannelAdjustment = this.imageRemoveAlphaChannelCheckBox.Checked;

            settings.WaterMaskingEnable = this.WaterMaskingEnabledCheckBox.Checked;
            if (this.WaterMaskingEnabledCheckBox.Checked == false)
            {
                settings.WaterMaskingProcessing = false;
            }
            settings.WaterFadeThresholdDistance = this.waterFadeThresholdSlider.Value;
            settings.WaterReplaceThresholdDistance = this.waterReplaceThresholdSlider.Value;

            settings.AllowShiftCorrectionEnable = this.AllowShiftCorrectionEnabledCheckBox.Checked;
            if (this.AllowShiftCorrectionEnabledCheckBox.Checked == false) 
            { 
                settings.AllowShiftCorrectionProcessing = false;
                settings.AllowShiftCorrectionLevel = 0;
            } 

            AeroSceneryManager.Instance.SaveSettings();
            //this.Hide();
            this.Close();

            log.Info("Settings saved");

            if (showMessageStartAppAgain) 
            {
                var messageBox = new CustomMessageBox("Please restart the App to make the changes effective.",
                    "AeroScenery",
                    MessageBoxIcon.Warning);

                messageBox.ShowDialog();
                
            }
        }

        private void SettingsForm_Shown(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;

            this.workingFolderTextBox.Text = settings.WorkingDirectory;
            this.aeroSceneryDatabaseFolderTextBox.Text = settings.AeroSceneryDBDirectory;
            this.afsSDKFolderTextBox.Text = GeoConvertSdkPath.NormalizeToExe(settings.AFS2SDKDirectory);
            this.afs2UserFolderTextBox.Text = settings.AFS2UserDirectory;
            this.fsgWorkingFolderTextBox.Text = settings.FsgWorkingDirectory;
            this.qgisFolderTextBox.Text = settings.QGISDirectory;
            this.afsSceneryFolderTextBox.Text = settings.AFSSceneryFolder;

            this.userAgentTextBox.Text = settings.UserAgent;
            this.downloadWaitTextBox.Text = settings.DownloadWaitMs.ToString();
            this.downloadWaitRandomTextBox.Text = settings.DownloadWaitRandomMs.ToString();

            this.simultaneousDownloadsComboBox.Text = Convert.ToString(settings.SimultaneousDownloads);

            this.maxTilesPerStitchedImageTextBox.Text = settings.MaximumStitchedImageSize.GetValueOrDefault(66).ToString();

            this.RefreshOurAirportsStatus();
            this.RefreshOurRunwaysStatus();

            if (settings.GeoConvertWriteImagesWithMask.Value)
            {
                this.gcWriteImagesWithMaskCombo.SelectedIndex = 0;
            }
            else
            {
                this.gcWriteImagesWithMaskCombo.SelectedIndex = 1;
            }

            if (settings.GeoConvertWriteRawFiles.Value)
            {
                this.gcWriteRawFilesComboBox.SelectedIndex = 0;
            }
            else
            {
                this.gcWriteRawFilesComboBox.SelectedIndex = 1;
            }

            useGeoConvertWrapperCheckBox.Checked = settings.GeoConvertUseWrapper.Value;
            multipleConcurrentSquaresWarningCheckBox.Checked = settings.ShowMultipleConcurrentSquaresWarning.Value;

            int maxThreads = Math.Max(1, Environment.ProcessorCount);
            this.converterThreadsNumeric.Maximum = maxThreads;
            int threads = settings.ConverterThreads.GetValueOrDefault(TtcConverter.DefaultThreads());
            if (threads < 1)
            {
                threads = 1;
            }
            if (threads > maxThreads)
            {
                threads = maxThreads;
            }
            this.converterThreadsNumeric.Value = threads;
            this.UpdateConverterThreadsInfoLabel();

            bool useBuiltIn = settings.UseBuiltInTtcConverter.GetValueOrDefault(true);
            this.useBuiltInConverterRadioButton.Checked = useBuiltIn;
            this.useSdkGeoConvertRadioButton.Checked = !useBuiltIn;
            this.UpdateConverterOptionRows();

            this.usgsUsernameTextBox.Text = settings.USGSUsername;
            this.usgsPasswordTextBox.Text = settings.USGSPassword;
            this.linzKeyTextBox.Text = settings.LinzApiKey;
            this.mapboxKeyTextBox.Text = settings.MapboxApiKey;
            this.openTopographyAPITextBox.Text = settings.OpenTopographyApiKey;
            this.openTopographyDataSetTextBox.Text = settings.OpenTopographyDataSet;
            this.herewegoKeyTextBox.Text = settings.HereWeGoApiKey;
            this.cartodbKeyTextBox.Text = settings.CartoDBApiKey;

            this.enableDownloadOsmDataCheckBox.Checked = settings.DownloadOSMDataEnable.Value;

            this.shrinkTMCGridSquaresTextBox.Text = Convert.ToString(settings.ShrinkTMCGridSquareCoords, CultureInfo.InvariantCulture);

            // Image processing
            this.imageProcessingEnabledCheckBox.Checked = settings.EnableImageProcessing.Value;

            this.SetIntegerSlider(this.imgProcBrightnessSlider, this.imgProcBrightnessTextBox, settings.BrightnessAdjustment.Value);
            this.SetIntegerSlider(this.imgProcContrastSlider, this.imgProcContrastTextBox, settings.ContrastAdjustment.Value);
            this.SetIntegerSlider(this.imgProcSaturationSlider, this.imgProcSaturationTextBox, settings.SaturationAdjustment.Value);
            this.SetIntegerSlider(this.imgProcSharpnessSlider, this.imgProcSharpnessTextBox, settings.SharpnessAdjustment.Value);
            this.SetIntegerSlider(this.imgProcRedSlider, this.imgProcRedTextBox, settings.RedAdjustment.Value);
            this.SetIntegerSlider(this.imgProcGreenSlider, this.imgProcGreenTextBox, settings.GreenAdjustment.Value);
            this.SetIntegerSlider(this.imgProcBlueSlider, this.imgProcBlueTextBox, settings.BlueAdjustment.Value);
            this.SetTenthsSlider(this.imgProcGammaSlider, this.imgProcGammaTextBox, settings.GammaAdjustment.GetValueOrDefault(1.0));
            this.SetTenthsSlider(this.imgProcBleachSlider, this.imgProcBleachTextBox, settings.BleachAdjustment.GetValueOrDefault(0.0));
            this.SetTenthsSlider(this.imgProcVibranceSlider, this.imgProcVibranceTextBox, settings.VibranceAdjustment.GetValueOrDefault(0.0));
            this.SetTenthsSlider(this.imgProcSnowCoverSlider, this.imgProcSnowCoverTextBox, settings.SnowGroundCover.GetValueOrDefault(0.0));

            this.imageRemoveAlphaChannelCheckBox.Checked = settings.RemoveAlphaChannelAdjustment.Value;

            this.WaterMaskingEnabledCheckBox.Checked = settings.WaterMaskingEnable.Value;

            this.waterFadeThresholdSlider.Value = settings.WaterFadeThresholdDistance.Value;
            this.waterFadeThresholdTextBox.Text = settings.WaterFadeThresholdDistance.Value.ToString();
            this.waterReplaceThresholdSlider.Value = settings.WaterReplaceThresholdDistance.Value;
            this.waterReplaceThresholdTextBox.Text = settings.WaterReplaceThresholdDistance.Value.ToString();

            this.FixMissingTilesEnabledCheckBox.Checked = settings.FixMissingTilesEnable.Value;
            this.AllowShiftCorrectionEnabledCheckBox.Checked = settings.AllowShiftCorrectionEnable.Value;


            // Enable or disable sliders depending on whether image processing is enabled
            if (this.imageProcessingEnabledCheckBox.Checked)
            {
                this.ToggleImageProcessingControlsEnabled(true);
            }
            else
            {
                this.ToggleImageProcessingControlsEnabled(false);
            }

            if (this.WaterMaskingEnabledCheckBox.Checked)
            {
                this.ToggleImageWaterMaskingControlsEnabled(true);
            }
            else
            {
                this.ToggleImageWaterMaskingControlsEnabled(false);
            }

        }

        private void ConverterModeRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            this.UpdateConverterOptionRows();
        }

        private void UpdateConverterOptionRows()
        {
            bool builtIn = this.useBuiltInConverterRadioButton.Checked;

            this.converterThreadsLabel.Visible = builtIn;
            this.converterThreadsNumeric.Visible = builtIn;
            this.converterThreadsHelpImage.Visible = builtIn;
            this.converterThreadsAutoButton.Visible = builtIn;
            this.converterThreadsInfoLabel.Visible = builtIn;

            this.label3.Visible = !builtIn;
            this.afsSDKFolderTextBox.Visible = !builtIn;
            this.sdkButton.Visible = !builtIn;
            this.sdkGeoConvertHelpImage.Visible = !builtIn;

            this.useGeoConvertWrapperCheckBox.Enabled = !builtIn;
            this.multipleConcurrentSquaresWarningCheckBox.Enabled = !builtIn;

            if (builtIn)
            {
                this.converterHelpToolTip.SetToolTip(this.sdkGeoConvertHelpImage, "");
                this.sequentialGeoConvertToolTip.SetToolTip(this.useGeoConvertWrapperCheckBox, BuiltInSequentialToolTipText);
            }
            else
            {
                this.converterHelpToolTip.SetToolTip(this.sdkGeoConvertHelpImage, SdkFolderToolTip);
                this.sequentialGeoConvertToolTip.SetToolTip(this.useGeoConvertWrapperCheckBox, SequentialGeoConvertToolTipText);
            }
        }

        private void ConverterThreadsNumeric_ValueChanged(object sender, EventArgs e)
        {
            this.UpdateConverterThreadsInfoLabel();
        }

        private void ConverterThreadsAutoButton_Click(object sender, EventArgs e)
        {
            int autoThreads = TtcConverter.DefaultThreads();
            decimal max = this.converterThreadsNumeric.Maximum;
            if (autoThreads > max)
            {
                autoThreads = (int)max;
            }
            this.converterThreadsNumeric.Value = autoThreads;
        }

        private void UpdateConverterThreadsInfoLabel()
        {
            int selected = (int)this.converterThreadsNumeric.Value;
            int total = Math.Max(1, Environment.ProcessorCount);
            int percent = (int)Math.Round(100.0 * selected / total);
            this.converterThreadsInfoLabel.Text = String.Format("{0} of {1} logical processors ({2}%)",
                selected, total, percent);
        }

        private void ToggleImageProcessingControlsEnabled(bool enabled)
        {
            this.imgProcBrightnessSlider.Enabled = enabled;
            this.imgProcBrightnessTextBox.Enabled = enabled;

            this.imgProcContrastSlider.Enabled = enabled;
            this.imgProcContrastTextBox.Enabled = enabled;

            this.imgProcSaturationSlider.Enabled = enabled;
            this.imgProcSaturationTextBox.Enabled = enabled;

            this.imgProcSharpnessSlider.Enabled = enabled;
            this.imgProcSharpnessTextBox.Enabled = enabled;

            this.imgProcRedSlider.Enabled = enabled;
            this.imgProcRedTextBox.Enabled = enabled;
            this.imgProcGreenSlider.Enabled = enabled;
            this.imgProcGreenTextBox.Enabled = enabled;
            this.imgProcBlueSlider.Enabled = enabled;
            this.imgProcBlueTextBox.Enabled = enabled;

            this.imgProcGammaSlider.Enabled = enabled;
            this.imgProcGammaTextBox.Enabled = enabled;
            this.imgProcBleachSlider.Enabled = enabled;
            this.imgProcBleachTextBox.Enabled = enabled;
            this.imgProcVibranceSlider.Enabled = enabled;
            this.imgProcVibranceTextBox.Enabled = enabled;
            this.imgProcSnowCoverSlider.Enabled = enabled;
            this.imgProcSnowCoverTextBox.Enabled = enabled;
        }

        private void ToggleImageWaterMaskingControlsEnabled(bool enabled)
        {
            this.waterFadeThresholdSlider.Enabled = enabled;
            this.waterFadeThresholdTextBox.Enabled = enabled;

            this.waterReplaceThresholdSlider.Enabled = enabled;
            this.waterReplaceThresholdTextBox.Enabled = enabled;
        }

        private void WorkingFolderButton_Click(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;
            this.folderBrowserDialog1.SelectedPath = this.workingFolderTextBox.Text;

            DialogResult result = this.folderBrowserDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.workingFolderTextBox.Text = folderBrowserDialog1.SelectedPath;
                //#FIX_f (else Cancel would not work)
                //settings.WorkingDirectory = this.workingFolderTextBox.Text;
            }
        }

        private void AerosceneryDatabaseFolderButton_Click(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;
            this.folderBrowserDialog1.SelectedPath = this.aeroSceneryDatabaseFolderTextBox.Text;

            DialogResult result = this.folderBrowserDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.aeroSceneryDatabaseFolderTextBox.Text = folderBrowserDialog1.SelectedPath;
                //#FIX_f (else Cancel would not work)
                //settings.AeroSceneryDBDirectory = this.aeroSceneryDatabaseFolderTextBox.Text;
            }
        }

        private void SdkButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select aerofly_fs_2_geoconvert.exe";
                dialog.Filter = "Aerofly FS2 GeoConvert|aerofly_fs_2_geoconvert.exe|Executable files (*.exe)|*.exe|All files (*.*)|*.*";
                dialog.CheckFileExists = true;
                dialog.CheckPathExists = true;

                string current = GeoConvertSdkPath.NormalizeToExe(this.afsSDKFolderTextBox.Text);
                if (File.Exists(current))
                {
                    dialog.InitialDirectory = Path.GetDirectoryName(current);
                    dialog.FileName = Path.GetFileName(current);
                }
                else if (Directory.Exists(this.afsSDKFolderTextBox.Text))
                {
                    dialog.InitialDirectory = this.afsSDKFolderTextBox.Text;
                    dialog.FileName = GeoConvertSdkPath.ExeFileName;
                }
                else
                {
                    dialog.FileName = GeoConvertSdkPath.ExeFileName;
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    this.afsSDKFolderTextBox.Text = GeoConvertSdkPath.NormalizeToExe(dialog.FileName);
                }
            }
        }

        private void AfsSDKFolderTextBox_Leave(object sender, EventArgs e)
        {
            this.afsSDKFolderTextBox.Text = GeoConvertSdkPath.NormalizeToExe(this.afsSDKFolderTextBox.Text);
        }

        private void AfsUserFolderButton_Click(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;
            this.folderBrowserDialog1.SelectedPath = this.afs2UserFolderTextBox.Text;

            DialogResult result = this.folderBrowserDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.afs2UserFolderTextBox.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void FsgWorkingFolderButton_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialog1.SelectedPath = this.fsgWorkingFolderTextBox.Text;

            DialogResult result = this.folderBrowserDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.fsgWorkingFolderTextBox.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void QgisFolderButton_Click(object sender, EventArgs e)
        {
            var settings = AeroSceneryManager.Instance.Settings;
            this.folderBrowserDialog1.SelectedPath = this.qgisFolderTextBox.Text;

            DialogResult result = this.folderBrowserDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.qgisFolderTextBox.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private string PathWithTrailingDirectorySeparatorChar(string path)
        {
            if (!String.IsNullOrEmpty(path))
            {
                // They're always one character but EndsWith is shorter than
                // array style access to last path character. Change this
                // if performance are a (measured) issue.
                string separator1 = Path.DirectorySeparatorChar.ToString();
                string separator2 = Path.AltDirectorySeparatorChar.ToString();

                // Trailing white spaces are always ignored but folders may have
                // leading spaces. It's unusual but it may happen. If it's an issue
                // then just replace TrimEnd() with Trim(). Tnx Paul Groke to point this out.
                path = path.TrimEnd();

                // Argument is always a directory name then if there is one
                // of allowed separators then I have nothing to do.
                if (path.EndsWith(separator1) || path.EndsWith(separator2))
                    return path;

                // If there is the "alt" separator then I add a trailing one.
                // Note that URI format (file://drive:\path\filename.ext) is
                // not supported in most .NET I/O functions then we don't support it
                // here too. If you have to then simply revert this check:
                // if (path.Contains(separator1))
                //     return path + separator1;
                //
                // return path + separator2;
                if (path.Contains(separator2))
                    return path + separator2;

                // If there is not an "alt" separator I add a "normal" one.
                // It means path may be with normal one or it has not any separator
                // (for example if it's just a directory name). In this case I
                // default to normal as users expect.
                return path + separator1;
            }

            return path;

        }

        private void MaxTilesPerStitchedImageTextBox_TextChanged(object sender, EventArgs e)
        {
            var numbersOnly = this.GetInteger(this.maxTilesPerStitchedImageTextBox.Text);

            if (this.maxTilesPerStitchedImageTextBox.Text != numbersOnly)
            {
                this.maxTilesPerStitchedImageTextBox.Text = numbersOnly;
            }

            int maxTiles = 0;
            if (int.TryParse(this.maxTilesPerStitchedImageTextBox.Text, out maxTiles))
            {
                int resolution = 256 * maxTiles;
                this.maxTilesPerStitchedImageInfoLabel.Text = string.Format("tiles x {0} tiles. ({1}px x {2}px)", maxTiles, resolution, resolution);
            }

        }

        private string GetInteger(string input)
        {
            return new string(input.Where(c => char.IsDigit(c)).ToArray());
        }

        private string GetDecimal(string input)
        {
            return new string(input.Where(c => char.IsDigit(c) || c == '.').ToArray());
        }

        private string GetSignedInteger(string input)
        {
            return new string(input.Where(c => char.IsDigit(c) || c == '-').ToArray());
        }

        private void DownloadWaitTextBox_TextChanged(object sender, EventArgs e)
        {
            var numbersOnly = this.GetInteger(this.downloadWaitTextBox.Text);

            if (this.downloadWaitTextBox.Text != numbersOnly)
            {
                this.downloadWaitTextBox.Text = numbersOnly;
            }
        }

        private void DownloadWaitRandomTextBox_TextChanged(object sender, EventArgs e)
        {
            var numbersOnly = this.GetInteger(this.downloadWaitRandomTextBox.Text);

            if (this.downloadWaitRandomTextBox.Text != numbersOnly)
            {
                this.downloadWaitRandomTextBox.Text = numbersOnly;
            }
        }

        private void CreateUSGSAccountLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://ers.cr.usgs.gov/register/");
        }

        private void ShrinkTMCGridSquaresTextBox_TextChanged(object sender, EventArgs e)
        {
            var numbersOnly = this.GetDecimal(this.shrinkTMCGridSquaresTextBox.Text);

            if (this.shrinkTMCGridSquaresTextBox.Text != numbersOnly)
            {
                this.shrinkTMCGridSquaresTextBox.Text = numbersOnly;
            }
        }

        private void AddUserFolderToConfigButton_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {

        }


        private async void UpdateImagePreview()
        {
            if (this.updateImagePreview)
            {
                if (this.imageProcessingPreviewForm != null)
                {
                    if (this.imageProcessingPreviewForm.Visible)
                    {
                        var imageProcessingSettings = new ImageProcessingSettings();
                        imageProcessingSettings.BrightnessAdjustment = this.imgProcBrightnessSlider.Value;
                        imageProcessingSettings.ContrastAdjustment = this.imgProcContrastSlider.Value;
                        imageProcessingSettings.SaturationAdjustment = this.imgProcSaturationSlider.Value;
                        imageProcessingSettings.SharpnessAdjustment = this.imgProcSharpnessSlider.Value;
                        imageProcessingSettings.RedAdjustment = this.imgProcRedSlider.Value;
                        imageProcessingSettings.GreenAdjustment = this.imgProcGreenSlider.Value;
                        imageProcessingSettings.BlueAdjustment = this.imgProcBlueSlider.Value;
                        imageProcessingSettings.GammaAdjustment = this.TenthsToDouble(this.imgProcGammaSlider.Value);
                        imageProcessingSettings.BleachAdjustment = this.TenthsToDouble(this.imgProcBleachSlider.Value);
                        imageProcessingSettings.VibranceAdjustment = this.TenthsToDouble(this.imgProcVibranceSlider.Value);
                        imageProcessingSettings.SnowGroundCover = this.TenthsToDouble(this.imgProcSnowCoverSlider.Value);

                        await this.imageProcessingPreviewForm.UpdateImage(imageProcessingSettings);
                    }
                }
            }

        }


        private void ImgProcBrightnessSlider_ValueChanged(object sender, EventArgs e)
        {
            if (imgProcBrightnessTextBox.Text != imgProcBrightnessSlider.Value.ToString())
            {
                imgProcBrightnessTextBox.Text = imgProcBrightnessSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }


        private void ImgProcContrastSlider_ValueChanged(object sender, EventArgs e)
        {
            if (imgProcContrastTextBox.Text != imgProcContrastSlider.Value.ToString())
            {
                imgProcContrastTextBox.Text = imgProcContrastSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void ImgProcSaturationSliderValueChanged(object sender, EventArgs e)
        {
            if (imgProcSaturationTextBox.Text != imgProcSaturationSlider.Value.ToString())
            {
                imgProcSaturationTextBox.Text = imgProcSaturationSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void ImgProcSharpnessSlider_ValueChanged(object sender, EventArgs e)
        {
            if (imgProcSharpnessTextBox.Text != imgProcSharpnessSlider.Value.ToString())
            {
                imgProcSharpnessTextBox.Text = imgProcSharpnessSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void ImgProcRedSlider_ValueChanged(object sender, EventArgs e)
        {
            if (imgProcRedTextBox.Text != imgProcRedSlider.Value.ToString())
            {
                imgProcRedTextBox.Text = imgProcRedSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void ImgProcGreenSlider_ValueChanged(object sender, EventArgs e)
        {
            if (imgProcGreenTextBox.Text != imgProcGreenSlider.Value.ToString())
            {
                imgProcGreenTextBox.Text = imgProcGreenSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void ImgProcBlueSlider_ValueChanged(object sender, EventArgs e)
        {
            if (imgProcBlueTextBox.Text != imgProcBlueSlider.Value.ToString())
            {
                imgProcBlueTextBox.Text = imgProcBlueSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void ImgProcBrightnessTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcBrightnessTextBox);
        }

        private void ImgProcContrastTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcBlueTextBox);
        }

        private void ImgProcSaturationTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcSaturationTextBox);        
        }

        private void ImgProcSharpessTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcSharpnessTextBox);
        }

        private void ImgProcRedTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcRedTextBox);
        }

        private void ImgProcGreenTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcGreenTextBox);
        }

        private void ImgProcBlueTextBox_Leave(object sender, EventArgs e)
        {
            this.FixLoneNegativeSign(imgProcBlueTextBox);
        }

        private void FixLoneNegativeSign(TextBox textBox)
        {
            if (textBox.Text == "-")
            {
                textBox.Text = "0";
            }
        }

        private void SetIntegerSlider(TrackBar slider, TextBox textBox, int value)
        {
            if (value < slider.Minimum)
            {
                value = slider.Minimum;
            }

            if (value > slider.Maximum)
            {
                value = slider.Maximum;
            }

            slider.Value = value;
            textBox.Text = value.ToString();
        }

        private void SetTenthsSlider(TrackBar slider, TextBox textBox, double value)
        {
            int tenths = this.DoubleToTenths(value);
            if (tenths < slider.Minimum)
            {
                tenths = slider.Minimum;
            }

            if (tenths > slider.Maximum)
            {
                tenths = slider.Maximum;
            }

            slider.Value = tenths;
            textBox.Text = this.FormatTenths(tenths);
        }

        private double TenthsToDouble(int tenths)
        {
            return tenths / 10.0;
        }

        private int DoubleToTenths(double value)
        {
            return (int)Math.Round(value * 10.0);
        }

        private string FormatTenths(int tenths)
        {
            return this.TenthsToDouble(tenths).ToString("0.0", CultureInfo.InvariantCulture);
        }

        private void SyncTenthsTextBox(TrackBar slider, TextBox textBox)
        {
            string formatted = this.FormatTenths(slider.Value);
            if (textBox.Text != formatted)
            {
                textBox.Text = formatted;
            }
        }

        private void TenthsTextBoxTextChanged(TextBox textBox, TrackBar slider)
        {
            string text = textBox.Text.Replace(',', '.');
            if (text == "" || text == "-" || text == "." || text == "-." || text.EndsWith("."))
            {
                return;
            }

            double parsed;
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
            {
                return;
            }

            int tenths = this.DoubleToTenths(parsed);
            if (tenths < slider.Minimum)
            {
                tenths = slider.Minimum;
            }

            if (tenths > slider.Maximum)
            {
                tenths = slider.Maximum;
            }

            if (slider.Value != tenths)
            {
                slider.Value = tenths;
            }

            if (tenths != this.DoubleToTenths(parsed))
            {
                textBox.Text = this.FormatTenths(tenths);
            }
        }

        private void FormatTenthsTextBox(TextBox textBox, TrackBar slider)
        {
            textBox.Text = this.FormatTenths(slider.Value);
        }

        private void ImgProcTextBoxTextChanged(TextBox textBox, TrackBar slider, int minValue, int maxValue)
        {
            var validatedText = this.GetSignedInteger(textBox.Text);

            if (validatedText != "-")
            {
                int intVal;

                if (int.TryParse(validatedText, out intVal))
                {
                    if (intVal < minValue)
                        intVal = minValue;

                    if (intVal > maxValue)
                        intVal = maxValue;

                    slider.Value = intVal;
                }

                if (textBox.Text != intVal.ToString())
                {
                    textBox.Text = intVal.ToString();
                }
            }
        }

        private void ImgProcBrightnessTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcBrightnessTextBox, this.imgProcBrightnessSlider, -50, 50);
        }

        private void ImgProcContrastTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcContrastTextBox, this.imgProcContrastSlider, -50, 50);
        }

        private void ImgProcSaturationTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcSaturationTextBox, this.imgProcSaturationSlider, -50, 50);
        }

        private void ImgProcSharpessTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcSharpnessTextBox, this.imgProcSharpnessSlider, 0, 10);
        }

        private void ImgProcRedTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcRedTextBox, this.imgProcRedSlider, -20, 20);
        }

        private void ImgProcGreenTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcGreenTextBox, this.imgProcGreenSlider, -20, 20);
        }

        private void ImgProcBlueTextBox_TextChanged(object sender, EventArgs e)
        {
            this.ImgProcTextBoxTextChanged(this.imgProcBlueTextBox, this.imgProcBlueSlider, -20, 20);
        }

        private void ImgProcGammaSlider_ValueChanged(object sender, EventArgs e)
        {
            this.SyncTenthsTextBox(this.imgProcGammaSlider, this.imgProcGammaTextBox);
            this.UpdateImagePreview();
        }

        private void ImgProcBleachSlider_ValueChanged(object sender, EventArgs e)
        {
            this.SyncTenthsTextBox(this.imgProcBleachSlider, this.imgProcBleachTextBox);
            this.UpdateImagePreview();
        }

        private void ImgProcVibranceSlider_ValueChanged(object sender, EventArgs e)
        {
            this.SyncTenthsTextBox(this.imgProcVibranceSlider, this.imgProcVibranceTextBox);
            this.UpdateImagePreview();
        }

        private void ImgProcSnowCoverSlider_ValueChanged(object sender, EventArgs e)
        {
            this.SyncTenthsTextBox(this.imgProcSnowCoverSlider, this.imgProcSnowCoverTextBox);
            this.UpdateImagePreview();
        }

        private void ImgProcGammaTextBox_TextChanged(object sender, EventArgs e)
        {
            this.TenthsTextBoxTextChanged(this.imgProcGammaTextBox, this.imgProcGammaSlider);
        }

        private void ImgProcBleachTextBox_TextChanged(object sender, EventArgs e)
        {
            this.TenthsTextBoxTextChanged(this.imgProcBleachTextBox, this.imgProcBleachSlider);
        }

        private void ImgProcVibranceTextBox_TextChanged(object sender, EventArgs e)
        {
            this.TenthsTextBoxTextChanged(this.imgProcVibranceTextBox, this.imgProcVibranceSlider);
        }

        private void ImgProcSnowCoverTextBox_TextChanged(object sender, EventArgs e)
        {
            this.TenthsTextBoxTextChanged(this.imgProcSnowCoverTextBox, this.imgProcSnowCoverSlider);
        }

        private void ImgProcGammaTextBox_Leave(object sender, EventArgs e)
        {
            this.FormatTenthsTextBox(this.imgProcGammaTextBox, this.imgProcGammaSlider);
        }

        private void ImgProcBleachTextBox_Leave(object sender, EventArgs e)
        {
            this.FormatTenthsTextBox(this.imgProcBleachTextBox, this.imgProcBleachSlider);
        }

        private void ImgProcVibranceTextBox_Leave(object sender, EventArgs e)
        {
            this.FormatTenthsTextBox(this.imgProcVibranceTextBox, this.imgProcVibranceSlider);
        }

        private void ImgProcSnowCoverTextBox_Leave(object sender, EventArgs e)
        {
            this.FormatTenthsTextBox(this.imgProcSnowCoverTextBox, this.imgProcSnowCoverSlider);
        }

        private void ImageProcessingEnabledCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.imageProcessingEnabledCheckBox.Checked)
            {
                this.ToggleImageProcessingControlsEnabled(true);
            }
            else
            {
                this.ToggleImageProcessingControlsEnabled(false);
                this.imageRemoveAlphaChannelCheckBox.Checked = false;

            }
        }

        private void ShowPreviewWindowButton_Click(object sender, EventArgs e)
        {
            if (this.imageProcessingPreviewForm != null)
            {
                if (this.imageProcessingPreviewForm.IsDisposed)
                {
                    this.imageProcessingPreviewForm = null;
                }
                else
                {
                    this.imageProcessingPreviewForm.Show();
                }
            }

            if (this.imageProcessingPreviewForm == null)
            {
                this.imageProcessingPreviewForm = new ImageProcessingPreviewForm();
            }


            this.imageProcessingPreviewForm.StartPosition = FormStartPosition.Manual;
            this.imageProcessingPreviewForm.Height = this.Height;
            this.imageProcessingPreviewForm.Left = this.Right;
            this.imageProcessingPreviewForm.Top = this.Top;

            this.imageProcessingPreviewForm.Show();
            this.UpdateImagePreview();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            this.updateImagePreview = false;
            this.imgProcBrightnessSlider.Value = 0;
            this.imgProcContrastSlider.Value = 0;
            this.imgProcSaturationSlider.Value = 0;
            this.imgProcSharpnessSlider.Value = 0;
            this.imgProcRedSlider.Value = 0;
            this.imgProcGreenSlider.Value = 0;
            this.imgProcBlueSlider.Value = 0;
            this.imgProcGammaSlider.Value = 10;
            this.imgProcBleachSlider.Value = 0;
            this.imgProcVibranceSlider.Value = 0;
            this.imgProcSnowCoverSlider.Value = 0;
            this.waterReplaceThresholdSlider.Value = 5;
            this.waterFadeThresholdSlider.Value = 2;
            this.updateImagePreview = true;

            this.UpdateImagePreview();
        }
 
        private void LinkLabel1_Click(object sender, EventArgs e)
        {
            //System.Diagnostics.Process.Start("https://www.linz.govt.nz/data/linz-data-service/guides-and-documentation/creating-an-api-key");
            System.Diagnostics.Process.Start("https://basemaps.linz.govt.nz/?i=nz-satellite-2021-2022-10m#@-41.3768088,172.9687500,z5.2493");
        }
 
        private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://account.mapbox.com/auth/signup/");
        }

        private void LinkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://portal.opentopography.org/login");
        }
        private void LinkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://platform.here.com/");
        }

        private void LinkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://trac.osgeo.org/osgeo4w/");
        }

        private void LinkLabel6_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://carto.com/basemaps/apikey/");
        }

        private void GetAeroflySdkLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.aerofly-sim.de/aerofly_fs_2_sdk/");
        }

        private void AfsSceneryFolderTextBox_TextChanged(object sender, EventArgs e)
        {
            this.afsSceneryFolderTextBox.Text = PathWithTrailingDirectorySeparatorChar(this.afsSceneryFolderTextBox.Text);
            this.afsSceneryFolderTextBox.Text = this.afsSceneryFolderTextBox.Text.ToLower();
            this.afsSceneryFolderTextBox.Text = this.afsSceneryFolderTextBox.Text.Replace("\\\\", "\\");

            if (this.afsSceneryFolderTextBox.Text == "")
            {
                this.afsSceneryFolderTextBox.Text = "myscenery";
            }
        }

        private void WaterMaskingEnabledCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.WaterMaskingEnabledCheckBox.Checked)
            {
                this.ToggleImageWaterMaskingControlsEnabled(true);
            }
            else
            {
                this.ToggleImageWaterMaskingControlsEnabled(false);
            }
        }

        private void WaterFadeThresholdSlider_ValueChanged(object sender, EventArgs e)
        {
            if (waterFadeThresholdTextBox.Text != waterFadeThresholdSlider.Value.ToString())
            {
                waterFadeThresholdTextBox.Text = waterFadeThresholdSlider.Value.ToString();
            }

            if (waterReplaceThresholdSlider.Value < waterFadeThresholdSlider.Value)
            {
                waterReplaceThresholdSlider.Value = waterFadeThresholdSlider.Value;
                waterReplaceThresholdTextBox.Text = waterFadeThresholdSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }
        private void WaterReplaceThresholdSlider_ValueChanged(object sender, EventArgs e)
        {
            if (waterReplaceThresholdTextBox.Text != waterReplaceThresholdSlider.Value.ToString())
            {
                waterReplaceThresholdTextBox.Text = waterReplaceThresholdSlider.Value.ToString();
            }

            if (waterFadeThresholdSlider.Value > waterReplaceThresholdSlider.Value) 
            {
                waterFadeThresholdSlider.Value = waterReplaceThresholdSlider.Value;
                waterFadeThresholdTextBox.Text = waterReplaceThresholdSlider.Value.ToString();
            }

            this.UpdateImagePreview();
        }

        private void BuildOurAirportsSettingsGroup()
        {
            this.tabPage5.Text = "Extras";

            var group = new GroupBox();
            group.Text = "Airports on map";
            group.Location = new System.Drawing.Point(18, 255);
            group.Size = new System.Drawing.Size(653, 215);
            group.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            var infoLabel = new Label();
            infoLabel.AutoSize = true;
            infoLabel.Location = new System.Drawing.Point(20, 24);
            infoLabel.MaximumSize = new System.Drawing.Size(610, 0);
            infoLabel.Text = "Optional. Import airports.csv for map markers. Import runways.csv to show runway details in the airport popup.";

            var link = new LinkLabel();
            link.AutoSize = true;
            link.Location = new System.Drawing.Point(20, 58);
            link.Text = "Download OurAirports CSV files";
            link.LinkClicked += (s, e) =>
            {
                System.Diagnostics.Process.Start(OurAirportsImporter.DownloadUrl);
            };

            this.ourAirportsStatusLabel = new Label();
            this.ourAirportsStatusLabel.AutoSize = true;
            this.ourAirportsStatusLabel.Location = new System.Drawing.Point(20, 84);
            this.ourAirportsStatusLabel.MaximumSize = new System.Drawing.Size(400, 0);
            this.ourAirportsStatusLabel.Text = "Airports: not imported.";

            var importAirportsButton = new Button();
            importAirportsButton.Text = "Import airports.csv";
            importAirportsButton.Location = new System.Drawing.Point(430, 78);
            importAirportsButton.Size = new System.Drawing.Size(200, 32);
            importAirportsButton.UseVisualStyleBackColor = true;
            importAirportsButton.Click += ImportOurAirportsButton_Click;

            this.ourRunwaysStatusLabel = new Label();
            this.ourRunwaysStatusLabel.AutoSize = true;
            this.ourRunwaysStatusLabel.Location = new System.Drawing.Point(20, 128);
            this.ourRunwaysStatusLabel.MaximumSize = new System.Drawing.Size(400, 0);
            this.ourRunwaysStatusLabel.Text = "Runways: not imported.";

            var importRunwaysButton = new Button();
            importRunwaysButton.Text = "Import runways.csv";
            importRunwaysButton.Location = new System.Drawing.Point(430, 122);
            importRunwaysButton.Size = new System.Drawing.Size(200, 32);
            importRunwaysButton.UseVisualStyleBackColor = true;
            importRunwaysButton.Click += ImportOurRunwaysButton_Click;

            group.Controls.Add(infoLabel);
            group.Controls.Add(link);
            group.Controls.Add(this.ourAirportsStatusLabel);
            group.Controls.Add(importAirportsButton);
            group.Controls.Add(this.ourRunwaysStatusLabel);
            group.Controls.Add(importRunwaysButton);
            this.tabPage5.Controls.Add(group);
            group.BringToFront();
        }

        private SqlLiteDataRepository CreateAirportRepository()
        {
            var repo = new SqlLiteDataRepository();
            repo.Settings = AeroSceneryManager.Instance.Settings;
            return repo;
        }

        private void RefreshOurAirportsStatus()
        {
            if (this.ourAirportsStatusLabel == null)
            {
                return;
            }

            var repo = this.CreateAirportRepository();
            var info = repo.GetOurAirportsImportInfo();
            if (info == null || info.RowCount <= 0)
            {
                this.ourAirportsStatusLabel.Text = "Airports: not imported.";
                return;
            }

            this.ourAirportsStatusLabel.Text = string.Format("{0} airports imported {1} UTC", info.RowCount, info.ImportedUtc);
        }

        private void RefreshOurRunwaysStatus()
        {
            if (this.ourRunwaysStatusLabel == null)
            {
                return;
            }

            var repo = this.CreateAirportRepository();
            var info = repo.GetOurRunwaysImportInfo();
            if (info == null || info.RowCount <= 0)
            {
                this.ourRunwaysStatusLabel.Text = "Runways: not imported.";
                return;
            }

            this.ourRunwaysStatusLabel.Text = string.Format("{0} runways imported {1} UTC", info.RowCount, info.ImportedUtc);
        }

        private bool TryCopyCsvFromDialog(string destPath, string title, string defaultFileName)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = title;
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.FileName = defaultFileName;
                dialog.InitialDirectory = OurAirportsImporter.GetCsvDirectory();
                if (File.Exists(destPath))
                {
                    dialog.FileName = destPath;
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                if (!string.Equals(dialog.FileName, destPath, StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(dialog.FileName, destPath, true);
                }
            }

            return true;
        }

        private void ImportOurAirportsButton_Click(object sender, EventArgs e)
        {
            try
            {
                var destPath = OurAirportsImporter.GetCsvPath();
                if (!this.TryCopyCsvFromDialog(destPath, "Select OurAirports airports.csv", "airports.csv"))
                {
                    return;
                }

                var csvFile = new FileInfo(destPath);
                var repo = this.CreateAirportRepository();
                var previous = repo.GetOurAirportsImportInfo();
                var lastWrite = csvFile.LastWriteTimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                if (previous != null
                    && previous.FileLength == csvFile.Length
                    && previous.FileLastWriteUtc == lastWrite
                    && previous.RowCount > 0
                    && repo.OurAirportsHaveUrls())
                {
                    CustomMessageBox already = new CustomMessageBox(
                        "The OurAirports file has not changed since the last import.",
                        "AeroScenery",
                        MessageBoxIcon.Information);
                    already.ShowDialog(this);
                    this.RefreshOurAirportsStatus();
                    return;
                }

                this.Cursor = Cursors.WaitCursor;
                var importer = new OurAirportsImporter();
                var airports = importer.ReadAirports(destPath);
                repo.ReplaceOurAirports(airports, csvFile);
                this.Cursor = Cursors.Default;

                this.RefreshOurAirportsStatus();
                CustomMessageBox done = new CustomMessageBox(
                    string.Format("Imported {0} airports into the AeroScenery database.\nShow Airports is available on the map toolbar.", airports.Count),
                    "AeroScenery",
                    MessageBoxIcon.Information);
                done.ShowDialog(this);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                this.log.Error("OurAirports import failed", ex);
                CustomMessageBox failed = new CustomMessageBox(
                    "Could not import airports.csv.\nDownload the current file from OurAirports and try again.",
                    "AeroScenery",
                    MessageBoxIcon.Error);
                failed.ShowDialog(this);
            }
        }

        private void ImportOurRunwaysButton_Click(object sender, EventArgs e)
        {
            try
            {
                var destPath = OurAirportsImporter.GetRunwaysCsvPath();
                if (!this.TryCopyCsvFromDialog(destPath, "Select OurAirports runways.csv", "runways.csv"))
                {
                    return;
                }

                var csvFile = new FileInfo(destPath);
                var repo = this.CreateAirportRepository();
                var previous = repo.GetOurRunwaysImportInfo();
                var lastWrite = csvFile.LastWriteTimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                if (previous != null
                    && previous.FileLength == csvFile.Length
                    && previous.FileLastWriteUtc == lastWrite
                    && previous.RowCount > 0)
                {
                    CustomMessageBox already = new CustomMessageBox(
                        "The runways.csv file has not changed since the last import.",
                        "AeroScenery",
                        MessageBoxIcon.Information);
                    already.ShowDialog(this);
                    this.RefreshOurRunwaysStatus();
                    return;
                }

                this.Cursor = Cursors.WaitCursor;
                var importer = new OurAirportsImporter();
                var runways = importer.ReadRunways(destPath);
                repo.ReplaceOurRunways(runways, csvFile);
                this.Cursor = Cursors.Default;

                this.RefreshOurRunwaysStatus();
                CustomMessageBox done = new CustomMessageBox(
                    string.Format("Imported {0} runways into the AeroScenery database.", runways.Count),
                    "AeroScenery",
                    MessageBoxIcon.Information);
                done.ShowDialog(this);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                this.log.Error("OurRunways import failed", ex);
                CustomMessageBox failed = new CustomMessageBox(
                    "Could not import runways.csv.\nDownload the current file from OurAirports and try again.",
                    "AeroScenery",
                    MessageBoxIcon.Error);
                failed.ShowDialog(this);
            }
        }

    }
}
