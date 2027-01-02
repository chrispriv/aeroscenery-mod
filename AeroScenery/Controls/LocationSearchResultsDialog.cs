using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AeroScenery.Controls
{
    /// <summary>
    /// Lets the user pick one Nominatim hit before the map jumps to that location.
    /// </summary>
    public class LocationSearchResultsDialog : Form
    {
        private readonly ListBox resultsListBox;
        private readonly Button okButton;
        private readonly Button cancelButton;

        public int SelectedIndex
        {
            get { return this.resultsListBox.SelectedIndex; }
        }

        public LocationSearchResultsDialog(string query, IList<string> labels)
        {
            this.Text = "Location Search";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowInTaskbar = false;
            this.ClientSize = new Size(560, 320);

            var promptLabel = new Label();
            promptLabel.AutoSize = false;
            promptLabel.SetBounds(12, 12, 536, 36);
            promptLabel.Text = "Several locations were found for '" + query + "'. Select one:";

            this.resultsListBox = new ListBox();
            this.resultsListBox.SetBounds(12, 52, 536, 220);
            this.resultsListBox.HorizontalScrollbar = true;
            this.resultsListBox.IntegralHeight = false;
            if (labels != null)
            {
                foreach (string label in labels)
                {
                    this.resultsListBox.Items.Add(label);
                }
            }
            if (this.resultsListBox.Items.Count > 0)
            {
                this.resultsListBox.SelectedIndex = 0;
            }
            this.resultsListBox.DoubleClick += this.ResultsListBox_DoubleClick;

            this.okButton = new Button();
            this.okButton.Text = "OK";
            this.okButton.DialogResult = DialogResult.OK;
            this.okButton.SetBounds(388, 284, 75, 23);

            this.cancelButton = new Button();
            this.cancelButton.Text = "Cancel";
            this.cancelButton.DialogResult = DialogResult.Cancel;
            this.cancelButton.SetBounds(473, 284, 75, 23);

            this.AcceptButton = this.okButton;
            this.CancelButton = this.cancelButton;
            this.Controls.Add(promptLabel);
            this.Controls.Add(this.resultsListBox);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.cancelButton);
        }

        private void ResultsListBox_DoubleClick(object sender, EventArgs e)
        {
            if (this.resultsListBox.SelectedIndex >= 0)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
