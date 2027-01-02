using AeroScenery.Common;
using AeroScenery.Controls;
using AeroScenery.OrthoPhotoSources;
using log4net;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace AeroScenery.ImageProcessing
{
    public class TileStitcher
    {
        // The prefix of each image tile and aero file, e.g. g_19_ 
        private string filenamePrefix;

        private XmlSerializer xmlSerializer;
        private XmlSerializer stitchedImageXmlSerializer;
        private ImageProcessingFilters imageProcessingFilters;

        private readonly ILog log = LogManager.GetLogger("AeroScenery");

        //public async Task StitchImageTilesAsync(string tileDownloadDirectory, string stitchedTilesDirectory, bool deleteOriginals, IProgress<TileStitcherProgress> progress)
        public async Task StitchImageTilesAsync(string tileDownloadDirectory, string stitchedTilesDirectory, string stitchedMaskTilesDirectory, bool deleteOriginals, OrthophotoSource orthophotSource, IProgress<TileStitcherProgress> progress)
        {
            // TODO This method really needs refactoring, ev. adding interception of errors/ exceptions
            /*
            {
                await Task.Run(() => ...);
            }
            catch (Exception ex)
            {
                new Exception("...", ex);
            }
            */

            await Task.Run(() =>
            {
                var tileStitcherProgress = new TileStitcherProgress();

                this.imageProcessingFilters = new ImageProcessingFilters();
                this.xmlSerializer = new XmlSerializer(typeof(ImageTile));
                this.stitchedImageXmlSerializer = new XmlSerializer(typeof(StitchedImage));

                int startTileX;
                int startTileY;
                int endTileX;
                int endTileY;
                int tileCount;

                // Get the top left tile X & Y and the bottom right tile X & Y
                // We can work everything else out from this
                this.GetStartingAndEndTileXY(tileDownloadDirectory, out startTileX, out startTileY, out endTileX, out endTileY, out tileCount);

                if (tileCount == 0)
                {
                    log.WarnFormat("No downloaded image tiles found in {0}. Stitching was skipped.", tileDownloadDirectory);
                }

                if (tileCount > 0)
                {
                    //Debug.WriteLine("startTileX " + startTileX);
                    //Debug.WriteLine("startTileY " + startTileY);
                    //Debug.WriteLine("endTileX " + endTileX);
                    //Debug.WriteLine("endTileY " + endTileY);

                    int numberOfTilesX = (endTileX - startTileX) + 1;
                    int numberOfTilesY = (endTileY - startTileY) + 1;

                    //Debug.WriteLine("Tiles X " + numberOfTilesX);
                    //Debug.WriteLine("Tiles Y " + numberOfTilesY);
                    //Debug.WriteLine("Filename prefix " + filenamePrefix);

                    var firstImageTile = this.LoadImageTile(tileDownloadDirectory, startTileX, startTileY);

                    // Get some info from the first tile. We can assume all tiles have these
                    // properties or something is very wrong
                    var imageSource = firstImageTile.Source;
                    var zoomLevel = firstImageTile.ZoomLevel;
                    var tileWidth = firstImageTile.Width;
                    var tileHeight = firstImageTile.Height;

                    int maxTilesPerStitchedImageX = AeroSceneryManager.Instance.Settings.MaximumStitchedImageSize.Value;
                    int maxTilesPerStitchedImageY = AeroSceneryManager.Instance.Settings.MaximumStitchedImageSize.Value;

                    // Calculate the size of our stitched images in each direction
                    var imageSizeX = maxTilesPerStitchedImageX * tileWidth;
                    var imageSizeY = maxTilesPerStitchedImageY * tileHeight;
                    double stitchMegabytes = (imageSizeX * (double)imageSizeY * 4.0) / (1024.0 * 1024.0);
                    log.InfoFormat("Stitch canvas {0}x{1} px ({2:0} MB). Low-RAM PCs can misplace tiles if GDI+ DrawImage is used on this size.",
                        imageSizeX, imageSizeY, stitchMegabytes);


                    // Calculate how many images we need
                    var requiredStitchedImagesX = (int)Math.Ceiling((float)numberOfTilesX / (float)maxTilesPerStitchedImageX);
                    var requiredStitchedImagesY = (int)Math.Ceiling((float)numberOfTilesY / (float)maxTilesPerStitchedImageY);
                    var requiredStichedImages = requiredStitchedImagesX * requiredStitchedImagesY;

                    int imageTileOffsetX = 0;
                    int imagetileOffsetY = 0;

                    tileStitcherProgress.TotalStitchedImages = requiredStichedImages;

                    // Loop through each stitched image that we will need
                    for (int stitchedImagesYIx = 0; stitchedImagesYIx < requiredStitchedImagesY; stitchedImagesYIx++)
                    {

                        for (int stitchedImagesXIx = 0; stitchedImagesXIx < requiredStitchedImagesX; stitchedImagesXIx++)
                        {
                            imageTileOffsetX = stitchedImagesXIx * maxTilesPerStitchedImageX;
                            imagetileOffsetY = stitchedImagesYIx * maxTilesPerStitchedImageY;

                            // This might not be right, but it's a reasonable estimate. We wont know until we read each file
                            tileStitcherProgress.TotalImageTilesForCurrentStitchedImage = maxTilesPerStitchedImageX * maxTilesPerStitchedImageY;

                            int columnsUsed = 0;
                            int rowsUsed = 0;

                            // By giving these incorrect values, we can be sure they will we overwritten without having
                            // to make them nullable and do null checks
                            double northLatitude = -500;
                            double westLongitude = 500;
                            double southLatitude = 500;
                            double eastLongitude = -500;

                            try
                            {
                            using (Bitmap bitmap = new System.Drawing.Bitmap(imageSizeX, imageSizeY, PixelFormat.Format32bppArgb))
                            {
                                bitmap.MakeTransparent();

                                    tileStitcherProgress.CurrentTilesRenderedForCurrentStitchedImage = 0;

                                    // Work left to right, top to bottom
                                    // Loop through rows
                                    for (int yIx = 0; yIx < maxTilesPerStitchedImageY; yIx++)
                                    {
                                        bool rowHasImages = false;

                                        // Loop through columns
                                        for (int xIx = 0; xIx < maxTilesPerStitchedImageX; xIx++)
                                        {
                                            int currentTileX = xIx + imageTileOffsetX + startTileX;
                                            int currentTileY = yIx + imagetileOffsetY + startTileY;

                                            var imageTileData = this.LoadImageTile(tileDownloadDirectory, currentTileX, currentTileY);

                                            if (imageTileData != null)
                                            {
                                                // Even if all the images in this row are invalid, the aero files are present
                                                // so an attempt was made to download something
                                                rowHasImages = true;

                                                // Update our overall stitched image lat and long maxima and minima
                                                // We want the highest NorthLatitude value of any image tile for this stitched image
                                                if (imageTileData.NorthLatitude > northLatitude)
                                                {
                                                    northLatitude = imageTileData.NorthLatitude;
                                                }

                                                // We want the lowest SouthLatitude value of any image tile for this stitched image
                                                if (imageTileData.SouthLatitude < southLatitude)
                                                {
                                                    southLatitude = imageTileData.SouthLatitude;
                                                }

                                                // We want the lowest WestLongitude value of any image tile for this stitched image
                                                if (imageTileData.WestLongitude < westLongitude)
                                                {
                                                    westLongitude = imageTileData.WestLongitude;
                                                }

                                                // We want the highest EastLongitude value of any image tile for this stitched image
                                                if (imageTileData.EastLongitude > eastLongitude)
                                                {
                                                    eastLongitude = imageTileData.EastLongitude;
                                                }

                                                var imageTileFilename = tileDownloadDirectory + imageTileData.FileName + "." + imageTileData.ImageExtension;

                                                Bitmap tile = null;

                                                try
                                                {
                                                    tile = new Bitmap(imageTileFilename);

                                                    int imagePointX = xIx * imageTileData.Width;
                                                    int imagePointY = yIx * imageTileData.Height;

                                                    CopyTilePixels(bitmap, tile, imagePointX, imagePointY);
                                                    tileStitcherProgress.CurrentTilesRenderedForCurrentStitchedImage++;
                                                    progress.Report(tileStitcherProgress);
                                                }
                                                catch (Exception ex)
                                                {
                                                    log.Error("Failed to copy image tile into the stitched image: " + imageTileFilename, ex);
                                                }
                                                finally
                                                {
                                                    // Even if the image was invalid, we still had an aero file for it
                                                    // so it counts as a used column
                                                    var colsUsedInThisRow = xIx + 1;

                                                    if (columnsUsed < colsUsedInThisRow)
                                                    {
                                                        columnsUsed = colsUsedInThisRow;
                                                    }

                                                    if (tile != null)
                                                    {
                                                        tile.Dispose();
                                                    }
                                                }

                                            }

                                        }

                                        if (rowHasImages)
                                        {
                                            rowsUsed++;
                                        }
                                    }

                                var stitchFilename = String.Format("{0}_{1}_stitch_{2}_{3}.png", imageSource, zoomLevel, stitchedImagesXIx + 1, stitchedImagesYIx + 1);
                                var stitchedImage = new StitchedImage();

                                stitchedImage.ImageExtension = "png";
                                stitchedImage.NorthLatitude = northLatitude;
                                stitchedImage.WestLongitude = westLongitude;
                                stitchedImage.SouthLatitude = southLatitude;
                                stitchedImage.EastLongitude = eastLongitude;
                                stitchedImage.Width = columnsUsed * tileWidth;
                                stitchedImage.Height = rowsUsed * tileHeight;
                                stitchedImage.Source = imageSource;
                                stitchedImage.ZoomLevel = zoomLevel;
                                stitchedImage.StichedImageSetX = stitchedImagesXIx + 1;
                                stitchedImage.StichedImageSetY = stitchedImagesYIx + 1;

                                //Debug.WriteLine("Rows Used " + rowsUsed);
                                //Debug.WriteLine("Columns Used " + columnsUsed);

                                var settings = AeroSceneryManager.Instance.Settings;

                                bool skipOverlaySources = (orthophotSource == OrthophotoSource.GoogleMaps)
                                    || (orthophotSource == OrthophotoSource.GoogleRoads)
                                    || (orthophotSource == OrthophotoSource.OSMMaps)
                                    || (orthophotSource == OrthophotoSource.CartoDBLight);

                                bool adjustStitchedImages = settings.EnableImageProcessing.GetValueOrDefault(false) && !skipOverlaySources;
                                bool removeAlpha = adjustStitchedImages && settings.RemoveAlphaChannelAdjustment.GetValueOrDefault(false);
                                bool applyWaterMasking = settings.WaterMaskingEnable.GetValueOrDefault(false)
                                    && settings.WaterMaskingProcessing.GetValueOrDefault(false)
                                    && !skipOverlaySources;

                                if (adjustStitchedImages)
                                {
                                    log.InfoFormat("Starting Image processing on stitched image {0}", stitchFilename);

                                    var imageProcessingSettings = new ImageProcessingSettings();
                                    imageProcessingSettings.BrightnessAdjustment = settings.BrightnessAdjustment;
                                    imageProcessingSettings.ContrastAdjustment = settings.ContrastAdjustment;
                                    imageProcessingSettings.SaturationAdjustment = settings.SaturationAdjustment;
                                    imageProcessingSettings.SharpnessAdjustment = settings.SharpnessAdjustment;
                                    imageProcessingSettings.RedAdjustment = settings.RedAdjustment;
                                    imageProcessingSettings.GreenAdjustment = settings.GreenAdjustment;
                                    imageProcessingSettings.BlueAdjustment = settings.BlueAdjustment;
                                    imageProcessingSettings.GammaAdjustment = settings.GammaAdjustment;
                                    imageProcessingSettings.BleachAdjustment = settings.BleachAdjustment;
                                    imageProcessingSettings.VibranceAdjustment = settings.VibranceAdjustment;
                                    imageProcessingSettings.SnowGroundCover = settings.SnowGroundCover;

                                    this.imageProcessingFilters.ApplyFilters(imageProcessingSettings, bitmap);
                                }

                                    if (removeAlpha || applyWaterMasking)
                                    {
                                        var stitchMaskFilename = String.Format("{0}_{1}_stitch_{2}_{3}.png", "c-mask", zoomLevel, stitchedImagesXIx + 1, stitchedImagesYIx + 1);

                                        Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
                                        BitmapData bmpData = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);

                                        unsafe
                                        {
                                            byte* ptr = (byte*)bmpData.Scan0;

                                            int height = bitmap.Height;
                                            int width = bitmap.Width;
                                            int stride = bmpData.Stride;

                                            if (removeAlpha)
                                            {
                                                for (int y = 0; y < stitchedImage.Height; y++)
                                                {
                                                    byte* row = ptr + (y * stride);
                                                    for (int x = 0; x < stitchedImage.Width; x++)
                                                    {
                                                        byte* pixel = row + x * 4; // ARGB => 4 bytes
                                                        if (pixel[3] == 0) // A = 0 (letztes Byte in Little Endian)
                                                        {
                                                            pixel[0] = 30;  // B
                                                            pixel[1] = 20;  // G
                                                            pixel[2] = 10;  // R
                                                            pixel[3] = 255; // A
                                                        }
                                                    }
                                                }
                                            }

                                            // ...
                                            if (applyWaterMasking) 
                                            {
                                                var osmStichedImageFilePath = stitchedMaskTilesDirectory + stitchMaskFilename;

                                                if (File.Exists(osmStichedImageFilePath)) 
                                                {

                                                    var detector = new OsmFeatureDetector();
                                                    var matrix = detector.DetectFeatures(osmStichedImageFilePath);

                                                    var coastDistanceBuilder = new WaterDistanceMatrixBuilder();
                                                    var distanceMatrix = coastDistanceBuilder.BuildWaterDistanceMatrix(matrix);

                                                    log.InfoFormat("Applying water masking to stitched image {0} (Input folder: {1})", stitchFilename, tileDownloadDirectory);
                                                    int zoomFactor = (int)Math.Pow(2, zoomLevel - 12); // e.g. zoom level 15 = zoom level 8
                                                    int fadeThreshold = (int)(Math.Pow(settings.WaterFadeThresholdDistance.Value, 2)) * zoomFactor;
                                                    int replaceThreshold = (int)(Math.Pow(settings.WaterReplaceThresholdDistance.Value, 2)) * zoomFactor;

                                                    var waterMasker = new WaterMaskingEngine(fadeThreshold: fadeThreshold, hardThreshold: replaceThreshold);
                                                    waterMasker.ApplyWaterMask(ptr, stitchedImage.Width, stitchedImage.Height, stride, matrix, distanceMatrix);


                                                    //Testing code for OSM-Masking (visualization of OSM-Features)
                                                    /*
                                                    for (int y = 0; y < stitchedImage.Height; y++)
                                                    {
                                                        byte* row = ptr + (y * stride);
                                                        for (int x = 0; x < stitchedImage.Width; x++)
                                                        {
                                                            //Set pixel RGB 10/20/30 value based on OSM-Masking (just for first testing purposes!)
                                                            if (matrix.GetFeature(x, y) == OsmFeatureType.Water1 || matrix.GetFeature(x, y) == OsmFeatureType.Water2 || matrix.GetFeature(x, y) == OsmFeatureType.Water3)
                                                            {
                                                                // Water-Handling: blue for testing
                                                                byte* pixel = row + x * 4;//ARGB => 4 bytes
                                                                byte b = 255;
                                                                byte g = 0;
                                                                byte r = 0;
                                                            }

                                                            if (matrix.GetFeature(x, y) == OsmFeatureType.Building1 || matrix.GetFeature(x, y) == OsmFeatureType.Building2)
                                                            {
                                                                // Building-Handling: yellow for testing
                                                                byte* pixel = row + x * 4; //ARGB => 4 bytes
                                                                pixel[0] = 57;  // B
                                                                pixel[1] = 230;  // G
                                                                pixel[2] = 232;  // R
                                                            }
                                                            if (matrix.GetFeature(x, y) == OsmFeatureType.Road1)
                                                            {
                                                                // Road-Handling: red for testing
                                                                byte* pixel = row + x * 4; //ARGB => 4 bytes
                                                                pixel[0] = 0;  // B
                                                                pixel[1] = 0;  // G
                                                                pixel[2] = 255;  // R
                                                            }
                                                            if (matrix.GetFeature(x, y) == OsmFeatureType.Forest)
                                                            {
                                                                // Forest-Handling: green for testing
                                                                byte* pixel = row + x * 4; //ARGB => 4 bytes
                                                                pixel[0] = 32;  // B
                                                                pixel[1] = 63;  // G
                                                                pixel[2] = 7;  // R
                                                            }
                                                            if (matrix.GetFeature(x, y) == OsmFeatureType.Runway)
                                                            {
                                                                // Runway-Handling: pink for testing
                                                                byte* pixel = row + x * 4; //ARGB => 4 bytes
                                                                pixel[0] = 127;  // B
                                                                pixel[1] = 13;  // G
                                                                pixel[2] = 140;  // R
                                                            }

                                                        }
                                                    }
                                                    */
                                                }
                                                else 
                                                {
                                                    //throw new FileNotFoundException("OSM file not found: " + osmStichedImageFilePath);
                                                    log.InfoFormat("OSM file not found for water masking: {0} (Input folder: {1})", stitchFilename, tileDownloadDirectory);
                                                }

                                            }

                                        }

                                        bitmap.UnlockBits(bmpData);
                                    }

                                // Have we drawn an image to the maximum number of rows and columns for this image?
                                if (columnsUsed == maxTilesPerStitchedImageX && rowsUsed == maxTilesPerStitchedImageY)
                                {
                                    // Save the bitmap as it is
                                    log.InfoFormat("Saving stitched image {0} (Input folder: {1})", stitchFilename, tileDownloadDirectory);
                                    bitmap.Save(stitchedTilesDirectory + stitchFilename, ImageFormat.Png);
                                    tileStitcherProgress.CurrentStitchedImage++;
                                }
                                else
                                {
                                    // Resize the bitmap down to the used number of rows and columns
                                    log.InfoFormat("Cropping stitched image {0} (Input folder: {1})", stitchFilename, tileDownloadDirectory);
                                    CropBitmap(bitmap, new Rectangle(0, 0, columnsUsed * tileWidth, rowsUsed * tileHeight), stitchedTilesDirectory, stitchFilename);
                                    tileStitcherProgress.CurrentStitchedImage++;
                                }

                                this.SaveStitchedImageAeroFile(this.stitchedImageXmlSerializer, stitchedImage, stitchedTilesDirectory);
                            }
                            }
                            catch (OutOfMemoryException ex)
                            {
                                log.Error(String.Format(
                                    "Not enough memory to stitch a {0}x{1} image (~{2:0} MB). Reduce Max tiles per stitched image in Settings.",
                                    imageSizeX, imageSizeY, stitchMegabytes), ex);
                                var messageBox = new CustomMessageBox(
                                    "Not enough memory to stitch images at the current Max tiles per stitched image setting. Try 32 or 24 in Settings.",
                                    "AeroScenery",
                                    MessageBoxIcon.Error);
                                messageBox.ShowDialog();
                                return;
                            }

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();
                        }

                    }

                    if (deleteOriginals)
                    {
                    }

                }


            });
        }


        /// <summary>
        /// Applies the current Adjust Stitched Images settings to PNG files already in the stitched folder.
        /// Used when the downloaded tiles are gone and the stitched images are the remaining source.
        /// Water masking runs afterwards when that option is on, using the CartoDB mask images.
        /// </summary>
        public async Task AdjustExistingStitchedImagesAsync(string stitchedTilesDirectory, string stitchedMaskTilesDirectory, OrthophotoSource orthophotoSource, IProgress<TileStitcherProgress> progress)
        {
            await Task.Run(() =>
            {
                var settings = AeroSceneryManager.Instance.Settings;
                bool skipOverlaySources = (orthophotoSource == OrthophotoSource.GoogleMaps)
                    || (orthophotoSource == OrthophotoSource.GoogleRoads)
                    || (orthophotoSource == OrthophotoSource.OSMMaps)
                    || (orthophotoSource == OrthophotoSource.CartoDBLight);

                if (settings == null || !settings.EnableImageProcessing.GetValueOrDefault(false) || skipOverlaySources)
                {
                    log.Warn("Adjust Stitched Images is off, or the current image source does not use these adjustments. Existing stitched images were left unchanged.");
                    return;
                }

                if (!Directory.Exists(stitchedTilesDirectory))
                {
                    log.WarnFormat("No stitched image folder found: {0}", stitchedTilesDirectory);
                    return;
                }

                string[] stitchedFiles = this.GetCanonicalStitchedImageFiles(stitchedTilesDirectory);
                if (stitchedFiles.Length == 0)
                {
                    log.WarnFormat("No stitched images found in {0}", stitchedTilesDirectory);
                    return;
                }

                this.BackupStitchedImagesOnce(stitchedTilesDirectory, stitchedFiles);

                this.imageProcessingFilters = new ImageProcessingFilters();
                bool removeAlpha = settings.RemoveAlphaChannelAdjustment.GetValueOrDefault(false);
                bool applyWaterMasking = settings.WaterMaskingEnable.GetValueOrDefault(false)
                    && settings.WaterMaskingProcessing.GetValueOrDefault(false);
                var imageProcessingSettings = this.CreateImageProcessingSettings(settings);
                var tileStitcherProgress = new TileStitcherProgress();
                tileStitcherProgress.TotalStitchedImages = stitchedFiles.Length;
                tileStitcherProgress.TotalImageTilesForCurrentStitchedImage = 1;

                log.InfoFormat("Adjusting {0} existing stitched image(s) in {1}", stitchedFiles.Length, stitchedTilesDirectory);

                for (int i = 0; i < stitchedFiles.Length; i++)
                {
                    if (!AeroSceneryManager.Instance.ActionsAreRunning)
                    {
                        log.Info("Adjusting existing stitched images was stopped.");
                        return;
                    }

                    string stitchPath = stitchedFiles[i];
                    string stitchFilename = Path.GetFileName(stitchPath);
                    tileStitcherProgress.CurrentStitchedImage = i;
                    tileStitcherProgress.CurrentTilesRenderedForCurrentStitchedImage = 0;
                    if (progress != null)
                    {
                        progress.Report(tileStitcherProgress);
                    }

                    try
                    {
                        log.InfoFormat("Starting Image processing on existing stitched image {0}", stitchFilename);
                        this.AdjustOneStitchedImage(stitchPath, imageProcessingSettings, removeAlpha, applyWaterMasking, stitchedMaskTilesDirectory);
                        tileStitcherProgress.CurrentStitchedImage = i + 1;
                        tileStitcherProgress.CurrentTilesRenderedForCurrentStitchedImage = 1;
                        if (progress != null)
                        {
                            progress.Report(tileStitcherProgress);
                        }
                        log.InfoFormat("Saved adjusted stitched image {0}", stitchFilename);
                    }
                    catch (OutOfMemoryException ex)
                    {
                        log.Error("Not enough memory to adjust stitched image " + stitchFilename, ex);
                        var messageBox = new CustomMessageBox(
                            "Not enough memory to adjust the stitched images. Close other programs and try again.",
                            "AeroScenery",
                            MessageBoxIcon.Error);
                        messageBox.ShowDialog();
                        return;
                    }
                    catch (Exception ex)
                    {
                        log.Error("Failed to adjust stitched image " + stitchFilename, ex);
                        var messageBox = new CustomMessageBox(
                            String.Format("Could not adjust the stitched image {0}.", stitchFilename),
                            "AeroScenery",
                            MessageBoxIcon.Error);
                        messageBox.ShowDialog();
                        return;
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }
            });
        }

        /// <summary>
        /// Stitched orthophoto files use the stitch name written by this program.
        /// Copy/paste backups such as "name - Copy.png" stay out of the adjust loop.
        /// </summary>
        public string[] GetCanonicalStitchedImageFiles(string stitchedTilesDirectory)
        {
            if (String.IsNullOrEmpty(stitchedTilesDirectory) || !Directory.Exists(stitchedTilesDirectory))
            {
                return new string[0];
            }

            var namePattern = new Regex(@"^[A-Za-z0-9._-]+_\d+_stitch_\d+_\d+\.png$", RegexOptions.IgnoreCase);
            string[] files = Directory.GetFiles(stitchedTilesDirectory, "*_stitch_*.png")
                .Where(path => namePattern.IsMatch(Path.GetFileName(path)))
                .ToArray();
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            return files;
        }

        /// <summary>
        /// Copies each stitched image into backup once. An existing backup file is left unchanged.
        /// </summary>
        private void BackupStitchedImagesOnce(string stitchedTilesDirectory, string[] stitchedFiles)
        {
            string backupDirectory = Path.Combine(stitchedTilesDirectory, "backup");
            if (!Directory.Exists(backupDirectory))
            {
                Directory.CreateDirectory(backupDirectory);
                log.InfoFormat("Created stitched image backup folder {0}", backupDirectory);
            }

            int copied = 0;
            int kept = 0;
            foreach (string stitchPath in stitchedFiles)
            {
                string backupPath = Path.Combine(backupDirectory, Path.GetFileName(stitchPath));
                if (File.Exists(backupPath))
                {
                    kept++;
                    continue;
                }

                File.Copy(stitchPath, backupPath, false);
                copied++;
            }

            log.InfoFormat("Stitched image backup: {0} copied, {1} already present in {2}", copied, kept, backupDirectory);
        }

        private ImageProcessingSettings CreateImageProcessingSettings(Settings settings)
        {
            var imageProcessingSettings = new ImageProcessingSettings();
            imageProcessingSettings.BrightnessAdjustment = settings.BrightnessAdjustment;
            imageProcessingSettings.ContrastAdjustment = settings.ContrastAdjustment;
            imageProcessingSettings.SaturationAdjustment = settings.SaturationAdjustment;
            imageProcessingSettings.SharpnessAdjustment = settings.SharpnessAdjustment;
            imageProcessingSettings.RedAdjustment = settings.RedAdjustment;
            imageProcessingSettings.GreenAdjustment = settings.GreenAdjustment;
            imageProcessingSettings.BlueAdjustment = settings.BlueAdjustment;
            imageProcessingSettings.GammaAdjustment = settings.GammaAdjustment;
            imageProcessingSettings.BleachAdjustment = settings.BleachAdjustment;
            imageProcessingSettings.VibranceAdjustment = settings.VibranceAdjustment;
            imageProcessingSettings.SnowGroundCover = settings.SnowGroundCover;
            return imageProcessingSettings;
        }

        private void AdjustOneStitchedImage(string stitchPath, ImageProcessingSettings imageProcessingSettings, bool removeAlpha, bool applyWaterMasking, string stitchedMaskTilesDirectory)
        {
            string tempPath = stitchPath + ".adjusting.png";
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            try
            {
                byte[] fileBytes = File.ReadAllBytes(stitchPath);
                using (var stream = new MemoryStream(fileBytes))
                using (var loaded = new Bitmap(stream))
                {
                    Bitmap bitmap = loaded;
                    Bitmap converted = null;
                    try
                    {
                        if (loaded.PixelFormat != PixelFormat.Format32bppArgb)
                        {
                            converted = new Bitmap(loaded.Width, loaded.Height, PixelFormat.Format32bppArgb);
                            using (var graphics = Graphics.FromImage(converted))
                            {
                                graphics.DrawImage(loaded, 0, 0, loaded.Width, loaded.Height);
                            }
                            bitmap = converted;
                        }

                        this.imageProcessingFilters.ApplyFilters(imageProcessingSettings, bitmap);

                        if (removeAlpha)
                        {
                            this.ReplaceTransparentPixels(bitmap);
                        }

                        if (applyWaterMasking)
                        {
                            this.ApplyWaterMaskingToStitchedImage(bitmap, stitchPath, stitchedMaskTilesDirectory);
                        }

                        bitmap.Save(tempPath, ImageFormat.Png);
                    }
                    finally
                    {
                        if (converted != null)
                        {
                            converted.Dispose();
                        }
                    }
                }

                File.Replace(tempPath, stitchPath, null);
            }
            catch
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
                throw;
            }
        }

        private void ApplyWaterMaskingToStitchedImage(Bitmap bitmap, string stitchPath, string stitchedMaskTilesDirectory)
        {
            string stitchFilename = Path.GetFileName(stitchPath);
            Match match = Regex.Match(stitchFilename, @"_(\d+)_stitch_(\d+)_(\d+)\.png$", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                log.WarnFormat("Could not match a CartoDB mask image for {0}", stitchFilename);
                return;
            }

            int zoomLevel = int.Parse(match.Groups[1].Value);
            string maskFilename = String.Format("c-mask_{0}_stitch_{1}_{2}.png", zoomLevel, match.Groups[2].Value, match.Groups[3].Value);
            string maskPath = Path.Combine(stitchedMaskTilesDirectory ?? "", maskFilename);
            if (!File.Exists(maskPath))
            {
                log.InfoFormat("OSM file not found for water masking: {0}", maskPath);
                return;
            }

            var settings = AeroSceneryManager.Instance.Settings;
            var detector = new OsmFeatureDetector();
            var matrix = detector.DetectFeatures(maskPath);
            if (matrix.Width != bitmap.Width || matrix.Height != bitmap.Height)
            {
                log.WarnFormat("CartoDB mask image {0} is {1}x{2}, but the stitched image is {3}x{4}. Water masking was skipped.",
                    maskFilename, matrix.Width, matrix.Height, bitmap.Width, bitmap.Height);
                return;
            }

            var coastDistanceBuilder = new WaterDistanceMatrixBuilder();
            var distanceMatrix = coastDistanceBuilder.BuildWaterDistanceMatrix(matrix);

            log.InfoFormat("Applying water masking to existing stitched image {0}", stitchFilename);
            int zoomFactor = (int)Math.Pow(2, zoomLevel - 12);
            int fadeThreshold = (int)(Math.Pow(settings.WaterFadeThresholdDistance.Value, 2)) * zoomFactor;
            int replaceThreshold = (int)(Math.Pow(settings.WaterReplaceThresholdDistance.Value, 2)) * zoomFactor;
            var waterMasker = new WaterMaskingEngine(fadeThreshold: fadeThreshold, hardThreshold: replaceThreshold);

            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData bmpData = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                unsafe
                {
                    byte* ptr = (byte*)bmpData.Scan0;
                    waterMasker.ApplyWaterMask(ptr, bitmap.Width, bitmap.Height, bmpData.Stride, matrix, distanceMatrix);
                }
            }
            finally
            {
                bitmap.UnlockBits(bmpData);
            }
        }

        private void ReplaceTransparentPixels(Bitmap bitmap)
        {
            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData bmpData = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                unsafe
                {
                    byte* ptr = (byte*)bmpData.Scan0;
                    int stride = bmpData.Stride;
                    for (int y = 0; y < bitmap.Height; y++)
                    {
                        byte* row = ptr + (y * stride);
                        for (int x = 0; x < bitmap.Width; x++)
                        {
                            byte* pixel = row + x * 4;
                            if (pixel[3] == 0)
                            {
                                pixel[0] = 30;
                                pixel[1] = 20;
                                pixel[2] = 10;
                                pixel[3] = 255;
                            }
                        }
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(bmpData);
            }
        }

        public void CropBitmap(Bitmap bitmap, Rectangle rectangle, string stitchedTilesDirectory, string stitchFilename)
        {
            try
            {
                if (rectangle.Width > 0 && rectangle.Height > 0)
                {
                    using (var croppedBitmap = new Bitmap(rectangle.Width, rectangle.Height, PixelFormat.Format32bppArgb))
                    {
                        CopyTilePixels(croppedBitmap, bitmap, 0, 0, rectangle);
                        croppedBitmap.Save(stitchedTilesDirectory + stitchFilename, ImageFormat.Png);
                    }

                    GC.Collect();
                }
                else
                {
                    log.ErrorFormat("Crop rectangle for image {0} was 0 width or height", stitchFilename);
                }

            }
            catch (Exception ex)
            {
                log.Error("There was an error cropping the file " + stitchFilename, ex);

                var messageBox = new CustomMessageBox(String.Format("There was an error cropping the file {0}.", stitchFilename), 
                    "AeroScenery", 
                    MessageBoxIcon.Error);

                messageBox.ShowDialog();
            }


        }

        /// <summary>
        /// Copies pixels without GDI+ DrawImage. DrawImage on a ~1 GB stitch canvas (66 x 256 px tiles)
        /// allocates large scratch buffers and, on 8 GB PCs, often places 256 px tiles at the wrong
        /// offset while still writing a complete PNG.
        /// </summary>
        private static void CopyTilePixels(Bitmap dest, Bitmap src, int destX, int destY)
        {
            CopyTilePixels(dest, src, destX, destY, false);
        }

        private static void CopyTilePixels(Bitmap dest, Bitmap src, int destX, int destY, bool matchEdgeTone)
        {
            CopyTilePixels(dest, src, destX, destY, new Rectangle(0, 0, src.Width, src.Height), matchEdgeTone);
        }

        private static void CopyTilePixels(Bitmap dest, Bitmap src, int destX, int destY, Rectangle srcRect, bool matchEdgeTone = false)
        {
            int w = srcRect.Width;
            int h = srcRect.Height;
            if (destX < 0 || destY < 0 || w <= 0 || h <= 0)
            {
                return;
            }
            if (destX + w > dest.Width)
            {
                w = dest.Width - destX;
            }
            if (destY + h > dest.Height)
            {
                h = dest.Height - destY;
            }
            if (w <= 0 || h <= 0)
            {
                return;
            }

            srcRect = new Rectangle(srcRect.X, srcRect.Y, w, h);
            var destRect = new Rectangle(destX, destY, w, h);

            Bitmap converted = null;
            BitmapData srcData = null;
            BitmapData destData = null;
            try
            {
                Bitmap src32 = src;
                if (src.PixelFormat != PixelFormat.Format32bppArgb)
                {
                    converted = new Bitmap(w, h, PixelFormat.Format32bppArgb);
                    using (var g = Graphics.FromImage(converted))
                    {
                        g.DrawImageUnscaled(src, -srcRect.X, -srcRect.Y);
                    }
                    src32 = converted;
                    srcRect = new Rectangle(0, 0, w, h);
                }

                ToneAdjust tone = matchEdgeTone
                    ? MeasureEdgeTone(dest, src32, destX, destY, w, h)
                    : ToneAdjust.Identity;

                destData = dest.LockBits(destRect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                srcData = src32.LockBits(srcRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                int rowBytes = w * 4;
                byte[] row = new byte[rowBytes];
                for (int y = 0; y < h; y++)
                {
                    IntPtr srcRow = IntPtr.Add(srcData.Scan0, y * srcData.Stride);
                    IntPtr destRow = IntPtr.Add(destData.Scan0, y * destData.Stride);
                    Marshal.Copy(srcRow, row, 0, rowBytes);
                    if (tone.Active)
                    {
                        for (int x = 0; x < rowBytes; x += 4)
                        {
                            row[x] = ApplyTone(row[x], tone.GainB, tone.BiasB);
                            row[x + 1] = ApplyTone(row[x + 1], tone.GainG, tone.BiasG);
                            row[x + 2] = ApplyTone(row[x + 2], tone.GainR, tone.BiasR);
                        }
                    }
                    Marshal.Copy(row, 0, destRow, rowBytes);
                }
            }
            finally
            {
                if (srcData != null)
                {
                    (converted ?? src).UnlockBits(srcData);
                }
                if (destData != null)
                {
                    dest.UnlockBits(destData);
                }
                if (converted != null)
                {
                    converted.Dispose();
                }
            }
        }

        private struct ToneAdjust
        {
            public bool Active;
            public float GainB;
            public float GainG;
            public float GainR;
            public float BiasB;
            public float BiasG;
            public float BiasR;

            public static ToneAdjust Identity
            {
                get
                {
                    return new ToneAdjust
                    {
                        Active = false,
                        GainB = 1f,
                        GainG = 1f,
                        GainR = 1f
                    };
                }
            }
        }

        /// <summary>
        /// Fit one gain and bias per channel so this tile's shared edge matches the neighbor
        /// already written on the left and above. Missing neighbors (transparent canvas) are ignored.
        /// </summary>
        private static ToneAdjust MeasureEdgeTone(Bitmap dest, Bitmap src, int destX, int destY, int w, int h)
        {
            const int strip = 4;
            int depth = Math.Min(strip, Math.Min(w, h));
            if (depth <= 0)
            {
                return ToneAdjust.Identity;
            }

            long srcB = 0, srcG = 0, srcR = 0, srcB2 = 0, srcG2 = 0, srcR2 = 0;
            long dstB = 0, dstG = 0, dstR = 0, dstB2 = 0, dstG2 = 0, dstR2 = 0;
            int count = 0;

            if (destX > 0)
            {
                var srcEdge = new Rectangle(0, 0, depth, h);
                var dstEdge = new Rectangle(destX - depth, destY, depth, h);
                AccumulateSharedEdge(src, srcEdge, dest, dstEdge, true, ref srcB, ref srcG, ref srcR, ref srcB2, ref srcG2, ref srcR2, ref dstB, ref dstG, ref dstR, ref dstB2, ref dstG2, ref dstR2, ref count);
            }
            if (destY > 0)
            {
                var srcEdge = new Rectangle(0, 0, w, depth);
                var dstEdge = new Rectangle(destX, destY - depth, w, depth);
                AccumulateSharedEdge(src, srcEdge, dest, dstEdge, true, ref srcB, ref srcG, ref srcR, ref srcB2, ref srcG2, ref srcR2, ref dstB, ref dstG, ref dstR, ref dstB2, ref dstG2, ref dstR2, ref count);
            }

            if (count < 64)
            {
                return ToneAdjust.Identity;
            }

            float n = count;
            return new ToneAdjust
            {
                Active = true,
                GainB = EdgeGain(srcB, srcB2, dstB, dstB2, n),
                GainG = EdgeGain(srcG, srcG2, dstG, dstG2, n),
                GainR = EdgeGain(srcR, srcR2, dstR, dstR2, n),
                BiasB = EdgeBias(srcB, srcB2, dstB, dstB2, n),
                BiasG = EdgeBias(srcG, srcG2, dstG, dstG2, n),
                BiasR = EdgeBias(srcR, srcR2, dstR, dstR2, n)
            };
        }

        private static float EdgeGain(long srcSum, long srcSum2, long dstSum, long dstSum2, float n)
        {
            float srcMean = srcSum / n;
            float dstMean = dstSum / n;
            float srcVar = srcSum2 / n - srcMean * srcMean;
            float dstVar = dstSum2 / n - dstMean * dstMean;
            if (srcVar < 25f || dstVar < 1f)
            {
                return 1f;
            }
            float gain = (float)Math.Sqrt(dstVar / srcVar);
            if (gain < 0.75f)
            {
                return 0.75f;
            }
            if (gain > 1.35f)
            {
                return 1.35f;
            }
            return gain;
        }

        private static float EdgeBias(long srcSum, long srcSum2, long dstSum, long dstSum2, float n)
        {
            float gain = EdgeGain(srcSum, srcSum2, dstSum, dstSum2, n);
            return dstSum / n - gain * (srcSum / n);
        }

        private static byte ApplyTone(byte value, float gain, float bias)
        {
            int v = (int)(gain * value + bias + 0.5f);
            if (v < 0)
            {
                return 0;
            }
            if (v > 255)
            {
                return 255;
            }
            return (byte)v;
        }

        /// <summary>
        /// Adds pixels where the destination edge was already painted (alpha &gt;= 128).
        /// Source and destination rectangles must be the same size.
        /// </summary>
        private static void AccumulateSharedEdge(
            Bitmap src, Rectangle srcRect, Bitmap dest, Rectangle destRect, bool destMustBeOpaque,
            ref long srcB, ref long srcG, ref long srcR, ref long srcB2, ref long srcG2, ref long srcR2,
            ref long dstB, ref long dstG, ref long dstR, ref long dstB2, ref long dstG2, ref long dstR2,
            ref int count)
        {
            if (srcRect.Width != destRect.Width || srcRect.Height != destRect.Height || srcRect.Width <= 0 || srcRect.Height <= 0)
            {
                return;
            }
            if (destRect.X < 0 || destRect.Y < 0 || destRect.Right > dest.Width || destRect.Bottom > dest.Height)
            {
                return;
            }

            BitmapData srcData = src.LockBits(srcRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData dstData = dest.LockBits(destRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                if (srcData.Stride < 0 || dstData.Stride < 0)
                {
                    return;
                }

                int srcBytes = srcData.Stride * srcRect.Height;
                int dstBytes = dstData.Stride * destRect.Height;
                byte[] srcBuf = new byte[srcBytes];
                byte[] dstBuf = new byte[dstBytes];
                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBytes);
                Marshal.Copy(dstData.Scan0, dstBuf, 0, dstBytes);

                for (int y = 0; y < srcRect.Height; y++)
                {
                    int srcRow = y * srcData.Stride;
                    int dstRow = y * dstData.Stride;
                    for (int x = 0; x < srcRect.Width; x++)
                    {
                        int si = srcRow + x * 4;
                        int di = dstRow + x * 4;
                        if (destMustBeOpaque && dstBuf[di + 3] < 128)
                        {
                            continue;
                        }
                        byte sb = srcBuf[si];
                        byte sg = srcBuf[si + 1];
                        byte sr = srcBuf[si + 2];
                        byte db = dstBuf[di];
                        byte dg = dstBuf[di + 1];
                        byte dr = dstBuf[di + 2];
                        srcB += sb;
                        srcG += sg;
                        srcR += sr;
                        srcB2 += (long)sb * sb;
                        srcG2 += (long)sg * sg;
                        srcR2 += (long)sr * sr;
                        dstB += db;
                        dstG += dg;
                        dstR += dr;
                        dstB2 += (long)db * db;
                        dstG2 += (long)dg * dg;
                        dstR2 += (long)dr * dr;
                        count++;
                    }
                }
            }
            finally
            {
                src.UnlockBits(srcData);
                dest.UnlockBits(dstData);
            }
        }


        private ImageTile LoadImageTile(string tileDownloadDirectory, int tileX, int tileY)
        {
            string filePath = string.Format("{0}{1}{2}_{3}.aero", tileDownloadDirectory, this.filenamePrefix, tileX, tileY);

            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        var imageTile = (ImageTile)xmlSerializer.Deserialize(reader);
                        reader.Close();
                        return imageTile;
                    }
                }
                catch (Exception ex)
                {
                    log.Error("There was an error loading the aero file " + filePath, ex);
                }
            }


            return null;

        }

        private void GetStartingAndEndTileXY(string tileDownloadDirectory, out int startTileX, out int startTileY, out int endTileX, out int endTileY, out int tileCount)
        {
            var aeroFiles = Directory.EnumerateFiles(tileDownloadDirectory, "*.aero").ToList();
            tileCount = aeroFiles.Count();

            int lowestTileNumberX = int.MaxValue;
            int lowestTileNumberY = int.MaxValue;

            int highestTileNumberX = 0;
            int highestTileNumberY = 0;

            bool filenamePrefixSet = false;

            foreach (string aeroFile in aeroFiles)
            {
                var cleanedFileName = aeroFile.Replace('\\', '/');
                var filepathParts = cleanedFileName.Split('/');
                var filename = filepathParts[filepathParts.Length - 1];
                filename = filename.Replace(".aero", "");

                var filenameParts = filename.Split('_');

                var tileX = int.Parse(filenameParts[(filenameParts.Length - 1) - 1]);
                var tileY = int.Parse(filenameParts[filenameParts.Length - 1]);
                var zoomLevel = filenameParts[(filenameParts.Length - 1) - 2];
                var orthoSource = "";

                // More than 4 if we have a country specific ortho source
                // e.g. us_usgs
                if (filenameParts.Length > 4)
                {
                    orthoSource = String.Format("{0}_{1}", filenameParts[0], filenameParts[1]);
                }
                else
                {
                    orthoSource = filenameParts[0];
                }

                if (!filenamePrefixSet)
                {
                    this.filenamePrefix = String.Format("{0}_{1}_", orthoSource, zoomLevel);
                    filenamePrefixSet = true;
                }


                if (tileX < lowestTileNumberX)
                {
                    lowestTileNumberX = tileX;
                }

                if (tileY < lowestTileNumberY)
                {
                    lowestTileNumberY = tileY;
                }

                if (tileX > highestTileNumberX)
                {
                    highestTileNumberX = tileX;
                }

                if (tileY > highestTileNumberY)
                {
                    highestTileNumberY = tileY;
                }
            }

            var value = new Tuple<int, int>(lowestTileNumberX, lowestTileNumberY);

            startTileX = lowestTileNumberX;
            startTileY = lowestTileNumberY;
            endTileX = highestTileNumberX;
            endTileY = highestTileNumberY;
        }


        private void SaveStitchedImageAeroFile(XmlSerializer xmlSerializer, StitchedImage stitchedImage, string path)
        {
            using (TextWriter tw = new StreamWriter(path + stitchedImage.FileName + ".aero"))
            {
                xmlSerializer.Serialize(tw, stitchedImage);
            }
        }

    }
}
