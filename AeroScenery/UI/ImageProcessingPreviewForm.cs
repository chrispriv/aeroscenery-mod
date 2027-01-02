using AeroScenery.ImageProcessing;
using AeroScenery.OrthoPhotoSources;
using AForge;
using AForge.Imaging.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AeroScenery.UI
{
    public partial class ImageProcessingPreviewForm : Form
    {
        // The original preview bitmap without any adjustments.
        // Large stitched images are reduced to a centered 1:1 crop first.
        private Bitmap originalPreviewImage;
        private ImageProcessingSettings currentImageProcessingSettings;

        private const int PreviewCropWidth = 1920;
        private const int PreviewCropHeight = 1440;

        /*Semi Rural Green
Semi Rual Arid
Rural Green
Rural Arid
Urban 1
Urban 2*/

        public ImageProcessingPreviewForm()
        {
            InitializeComponent();

            // Bind combobox to dictionary
            var previewImages = new Dictionary<int, string>();

            previewImages.Add(1, "Semi Rural Green");
            previewImages.Add(2, "Semi Rual Arid");
            previewImages.Add(3, "Rural Green");
            previewImages.Add(4, "Rural Arid");
            previewImages.Add(5, "Urban 1");
            previewImages.Add(6, "Urban 2");
            previewImages.Add(7, "Urban 3");

            this.previewImageCombo.DataSource = new BindingSource(previewImages, null);
            previewImageCombo.DisplayMember = "Value";
            previewImageCombo.ValueMember = "Key";

            // Get combobox selection (in handler)

            this.previewImageCombo.SelectedIndex = 0;
        }

        public async Task UpdateImage(ImageProcessingSettings imageProcessingSettings)
        {
            this.currentImageProcessingSettings = imageProcessingSettings;

            if (this.originalPreviewImage == null)
            {
                return;
            }

            Bitmap tempBitmap = (Bitmap)this.originalPreviewImage.Clone();

            await Task.Run(() =>
            {
                ImageProcessingFilters imageProcessingFilters = new ImageProcessingFilters();
                imageProcessingFilters.ApplyPreviewFilters(imageProcessingSettings, tempBitmap);

                lock (this.previewPictureBox)
                {
                    Image previous = this.previewPictureBox.Image;
                    this.previewPictureBox.Image = tempBitmap;
                    if (previous != null
                        && !Object.ReferenceEquals(previous, this.originalPreviewImage)
                        && !Object.ReferenceEquals(previous, tempBitmap))
                    {
                        previous.Dispose();
                    }
                }
            });

        }

        private void ImageProcessingPreviewForm_Load(object sender, EventArgs e)
        {
            var applicationPath = AeroSceneryManager.Instance.ApplicationPath;
            var pathToImage = String.Format("{0}{1}Resources{1}SampleImages{1}semi_rural_green.jpg", applicationPath, Path.DirectorySeparatorChar);

            this.SetPreviewImage(new Bitmap(pathToImage));
        }

        private void PreviewImageCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var seletedItem = (KeyValuePair<int, string>)previewImageCombo.SelectedItem;
            int key = seletedItem.Key;

            var applicationPath = AeroSceneryManager.Instance.ApplicationPath;

            var imageName = "";

            switch (key)
            {
                //Semi Rural Green
                case 1:
                    imageName = "semi_rural_green.jpg";
                    break;
                //Semi Rual Arid
                case 2:
                    imageName = "semi_rural_arid.jpg";
                    break;
                //Rural Green
                case 3:
                    imageName = "rural_green.jpg";
                    break;
                //Rural Arid
                case 4:
                    imageName = "rural_arid.jpg";
                    break;
                //Urban 1
                case 5:
                    imageName = "urban1.jpg";
                    break;
                //Urban 2
                case 6:
                    imageName = "urban2.jpg";
                    break;
                // Urban 3
                case 7:
                    imageName = "urban3.jpg";
                    break;
            }

            var pathToImage = String.Format("{0}{1}Resources{1}SampleImages{1}{2}", applicationPath, Path.DirectorySeparatorChar, imageName);

            this.SetPreviewImage(new Bitmap(pathToImage));
        }

        private void OpenImageButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Open Image File";
                dialog.FileName = "";
                dialog.Filter = "PNG Files (*.png)|*.png|JPEG Files (*.jpg)|*.jpg|All Files (*.*)|*.*";
                dialog.InitialDirectory = this.GetOpenImageInitialDirectory();
                dialog.CheckFileExists = true;
                dialog.CheckPathExists = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.SetPreviewImage(new Bitmap(dialog.FileName));
                }
            }
        }

        /// <summary>
        /// Keeps a centered 1:1 crop when the image is larger than the preview crop.
        /// The full bitmap is released afterwards so slider updates stay responsive.
        /// </summary>
        private void SetPreviewImage(Bitmap loaded)
        {
            Bitmap preview = CreatePreviewCrop(loaded);
            if (!Object.ReferenceEquals(preview, loaded))
            {
                loaded.Dispose();
            }

            Image previous = this.previewPictureBox.Image;
            Bitmap oldOriginal = this.originalPreviewImage;
            this.originalPreviewImage = preview;
            this.previewPictureBox.Image = preview;

            if (oldOriginal != null && !Object.ReferenceEquals(oldOriginal, preview))
            {
                oldOriginal.Dispose();
            }
            if (previous != null
                && !Object.ReferenceEquals(previous, preview)
                && !Object.ReferenceEquals(previous, oldOriginal))
            {
                previous.Dispose();
            }

            this.RefreshPreviewFilters();
        }

        private async void RefreshPreviewFilters()
        {
            if (this.currentImageProcessingSettings == null)
            {
                return;
            }

            await this.UpdateImage(this.currentImageProcessingSettings);
        }

        private static Bitmap CreatePreviewCrop(Bitmap source)
        {
            int width = Math.Min(PreviewCropWidth, source.Width);
            int height = Math.Min(PreviewCropHeight, source.Height);
            if (width == source.Width && height == source.Height)
            {
                return source;
            }

            int x = (source.Width - width) / 2;
            int y = (source.Height - height) / 2;
            var crop = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(crop))
            {
                graphics.DrawImage(
                    source,
                    new Rectangle(0, 0, width, height),
                    new Rectangle(x, y, width, height),
                    GraphicsUnit.Pixel);
            }

            return crop;
        }

        /// <summary>
        /// Prefer the active tile's image-source folder so both stitched and geoconvert-raw images are reachable.
        /// Fall back to the tile working folder used by the map right-click, then to the old default.
        /// </summary>
        private string GetOpenImageInitialDirectory()
        {
            var settings = AeroSceneryManager.Instance.Settings;
            string fallback = settings.AFS2Directory;

            MainForm mainForm = null;
            foreach (Form form in Application.OpenForms)
            {
                mainForm = form as MainForm;
                if (mainForm != null)
                {
                    break;
                }
            }

            var square = mainForm == null ? null : mainForm.SelectedAFS2GridSquare;
            if (square == null || String.IsNullOrEmpty(square.Name) || String.IsNullOrEmpty(settings.WorkingDirectory))
            {
                return fallback;
            }

            string tileDirectory = Path.Combine(settings.WorkingDirectory, square.Name);
            if (settings.OrthophotoSource.HasValue)
            {
                string sourceName = OrthophotoSourceDirectoryName.GetDirectoryName(settings.OrthophotoSource.Value);
                string sourceDirectory = Path.Combine(tileDirectory, sourceName);
                if (Directory.Exists(sourceDirectory))
                {
                    return sourceDirectory;
                }
            }

            if (Directory.Exists(tileDirectory))
            {
                return tileDirectory;
            }

            return fallback;
        }
    }
}
