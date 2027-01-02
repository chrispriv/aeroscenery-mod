using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AeroScenery.UI
{
    public partial class DeleteSquareOptionsForm : Form
    {
        public bool DeleteMapImageTiles { get; set; }
        public bool DeleteStitchedImages { get; set; }
        public bool DeleteGeoconvertRawImages { get; set; }
        public bool DeleteTTCFiles { get; set; }
        public bool DeleteOSMFolder { get; set; }

        public DeleteSquareOptionsForm()
        {
            InitializeComponent();
        }

        private void MapImageTilesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            this.DeleteMapImageTiles = this.mapImageTilesCheckBox.Checked;

            if (!this.mapImageTilesCheckBox.Checked)
            {
                this.allFilesCheckBox.Checked = false;
            }
        }

        private void StitchedImagesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            this.DeleteStitchedImages = this.stitchedImagesCheckBox.Checked;

            if (!this.stitchedImagesCheckBox.Checked)
            {
                this.allFilesCheckBox.Checked = false;
            }
        }

        private void RawImagesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            this.DeleteGeoconvertRawImages = this.rawImagesCheckBox.Checked;

            if (!this.rawImagesCheckBox.Checked)
            {
                this.allFilesCheckBox.Checked = false;
            }
        }

        private void TtcFilesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            this.DeleteTTCFiles = this.ttcFilesCheckBox.Checked;

            if (!this.ttcFilesCheckBox.Checked)
            {
                this.allFilesCheckBox.Checked = false;
            }
        }

        private void OsmFolderCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            this.DeleteOSMFolder = this.osmFolderCheckBox.Checked;

            if (!this.osmFolderCheckBox.Checked)
            {
                this.allFilesCheckBox.Checked = false;
            }
        }

        private void AllFilesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.allFilesCheckBox.Checked)
            {
                this.mapImageTilesCheckBox.Checked = true;
                this.stitchedImagesCheckBox.Checked = true;
                this.rawImagesCheckBox.Checked = true;
                this.ttcFilesCheckBox.Checked = true;
                this.osmFolderCheckBox.Checked = true;
            }
        }


        private void OkButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

    }
}
