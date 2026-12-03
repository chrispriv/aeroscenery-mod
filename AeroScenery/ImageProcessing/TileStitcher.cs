using AeroScenery.Common;
using AeroScenery.Controls;
using AeroScenery.OrthoPhotoSources;
using log4net;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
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
            CopyTilePixels(dest, src, destX, destY, new Rectangle(0, 0, src.Width, src.Height));
        }

        private static void CopyTilePixels(Bitmap dest, Bitmap src, int destX, int destY, Rectangle srcRect)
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

            BitmapData destData = dest.LockBits(destRect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Bitmap converted = null;
            BitmapData srcData = null;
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

                srcData = src32.LockBits(srcRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                int rowBytes = w * 4;
                byte[] row = new byte[rowBytes];
                for (int y = 0; y < h; y++)
                {
                    IntPtr srcRow = IntPtr.Add(srcData.Scan0, y * srcData.Stride);
                    IntPtr destRow = IntPtr.Add(destData.Scan0, y * destData.Stride);
                    Marshal.Copy(srcRow, row, 0, rowBytes);
                    Marshal.Copy(row, 0, destRow, rowBytes);
                }
            }
            finally
            {
                if (srcData != null)
                {
                    (converted ?? src).UnlockBits(srcData);
                }
                dest.UnlockBits(destData);
                if (converted != null)
                {
                    converted.Dispose();
                }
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
