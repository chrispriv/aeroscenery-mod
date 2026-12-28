using AeroScenery.AFS2;
using GMap.NET.WindowsForms;
using System.Collections.Generic;
using System.Drawing;

namespace AeroScenery.UI
{
    public class GMapControlManager
    {
        public GMapControl GMapControl { get; set; }

        public GMapOverlay DrawGridSquare(AFS2GridSquare gridSquare, GridSquareDisplayType gridSquareDisplayType)
        {
            GMapPolygon polygon = new GMapPolygon(gridSquare.Coordinates, gridSquare.Name);

            switch (gridSquareDisplayType)
            {
                case GridSquareDisplayType.Selected:
                    polygon.Fill = new SolidBrush(Color.FromArgb(40, Color.Blue));
                    polygon.Stroke = new Pen(Color.Blue, 1);
                    break;
                case GridSquareDisplayType.Active:
                    polygon.Fill = new SolidBrush(Color.FromArgb(40, Color.Blue));
                    polygon.Stroke = new Pen(Color.DeepSkyBlue, 2);
                    break;
                case GridSquareDisplayType.Downloaded:
                    polygon.Fill = new SolidBrush(Color.FromArgb(40, Color.Orange));
                    polygon.Stroke = new Pen(Color.Orange, 1);
                    break;
                case GridSquareDisplayType.Show:
                    polygon.Fill = new SolidBrush(Color.FromArgb(40, Color.GhostWhite));
                    polygon.Stroke = new Pen(Color.GhostWhite, 1);
                    break;
                case GridSquareDisplayType.Data:
                    polygon.Fill = new SolidBrush(Color.FromArgb(20, Color.Green));
                    polygon.Stroke = new Pen(Color.Green, 1);
                    break;

                default:
                    break;
            }


            GMapOverlay polygonOverlay = new GMapOverlay(gridSquare.Name);
            polygonOverlay.Polygons.Add(polygon);
            this.GMapControl.Overlays.Add(polygonOverlay);

            this.GMapControl.Refresh();
            // GMap.NET only paints a newly added overlay after a visibility toggle.
            polygonOverlay.IsVisibile = false;
            polygonOverlay.IsVisibile = true;

            return polygonOverlay;
        }

        /// <summary>
        /// Draws streamed Aerofly image tiles as one display-only overlay.
        /// Tiles must already be ordered from level 9 to 14 so finer coverage paints on top.
        /// </summary>
        public GMapOverlay DrawStreamedCoverage(IList<StreamedTtcTile> tiles)
        {
            GMapOverlay overlay = new GMapOverlay("StreamedCoverage");
            overlay.IsHitTestVisible = false;

            if (tiles != null)
            {
                foreach (StreamedTtcTile tile in tiles)
                {
                    GMapPolygon polygon = new GMapPolygon(tile.Coordinates, tile.Name);
                    polygon.Fill = new SolidBrush(Color.FromArgb(FillAlpha(tile.Level), Color.Red));
                    polygon.Stroke = new Pen(Color.FromArgb(StrokeAlpha(tile.Level), Color.DarkRed), 1);
                    overlay.Polygons.Add(polygon);
                }
            }

            this.GMapControl.Overlays.Add(overlay);
            this.GMapControl.Refresh();
            // GMap.NET only paints a newly added overlay after a visibility toggle.
            overlay.IsVisibile = false;
            overlay.IsVisibile = true;

            return overlay;
        }

        private static int FillAlpha(int level)
        {
            switch (level)
            {
                case 9: return 25;
                case 10: return 35;
                case 11: return 50;
                case 12: return 65;
                case 13: return 85;
                case 14: return 110;
                default: return 40;
            }
        }

        private static int StrokeAlpha(int level)
        {
            switch (level)
            {
                case 9: return 90;
                case 10: return 110;
                case 11: return 130;
                case 12: return 150;
                case 13: return 175;
                case 14: return 210;
                default: return 140;
            }
        }

    }
}
