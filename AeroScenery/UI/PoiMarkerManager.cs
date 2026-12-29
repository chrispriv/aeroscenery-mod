using AeroScenery.AFS2;
using AeroScenery.Resources;
using GMap.NET;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace AeroScenery.UI
{
    /// <summary>
    /// Shows Aerofly POI groups as pins with a name label.
    /// </summary>
    public class PoiMarkerManager
    {
        public GMapControl GMapControl { get; set; }

        private const double PinScale = 0.8;

        private const double MinZoom = 5;

        private readonly GMapOverlay poiMarkers;
        private readonly List<GMapMarker> markers;
        private IList<Fs4PoiGroup> groups;
        private Bitmap pinBitmap;
        private readonly Brush labelBrush = new SolidBrush(Color.FromArgb(220, 220, 220));

        public PoiMarkerManager()
        {
            this.poiMarkers = new GMapOverlay("Fs4PoiMarkers");
            this.markers = new List<GMapMarker>();
        }

        public void Show(IList<Fs4PoiGroup> groups, double zoom)
        {
            this.groups = groups;
            this.UpdateForZoom(zoom);
        }

        public void UpdateForZoom(double zoom)
        {
            this.ClearMarkers();
            this.EnsureOverlayOnMap();

            if (this.groups == null || this.GMapControl == null || zoom < MinZoom)
            {
                if (this.GMapControl != null)
                {
                    this.GMapControl.Refresh();
                }
                return;
            }

            this.EnsurePinBitmap();
            bool showLabels = zoom >= 10;

            foreach (Fs4PoiGroup group in this.groups)
            {
                var marker = new GMarkerGoogle(
                    new PointLatLng(group.Latitude, group.Longitude),
                    new Bitmap(this.pinBitmap));
                marker.Offset = new Point(-this.pinBitmap.Width / 2, -this.pinBitmap.Height);
                marker.ToolTipText = group.DisplayName;
                marker.ToolTipMode = showLabels ? MarkerTooltipMode.Always : MarkerTooltipMode.OnMouseOver;
                marker.ToolTip.Fill = Brushes.Transparent;
                marker.ToolTip.Foreground = this.labelBrush;
                marker.ToolTip.Stroke = Pens.Transparent;
                marker.ToolTip.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                // GMap measures the label tightly; extra width keeps the last letter visible.
                marker.ToolTip.TextPadding = new Size(14, 2);
                // Default GMap offset is (14, -44). The POI pin leans right, so a smaller pull-in is enough.
                marker.ToolTip.Offset = new Point(8, -40);
                marker.Tag = group.FolderName;
                this.poiMarkers.Markers.Add(marker);
                this.markers.Add(marker);
            }

            this.GMapControl.Refresh();
        }

        public void Hide()
        {
            this.groups = null;
            this.ClearMarkers();
            if (this.GMapControl != null && this.GMapControl.Overlays.Contains(this.poiMarkers))
            {
                this.GMapControl.Overlays.Remove(this.poiMarkers);
            }
        }

        public void BringToFront()
        {
            if (this.GMapControl == null || !this.GMapControl.Overlays.Contains(this.poiMarkers))
            {
                return;
            }

            this.GMapControl.Overlays.Remove(this.poiMarkers);
            this.GMapControl.Overlays.Add(this.poiMarkers);
        }

        private void EnsureOverlayOnMap()
        {
            if (this.GMapControl == null)
            {
                return;
            }

            if (this.GMapControl.Overlays.Contains(this.poiMarkers))
            {
                this.GMapControl.Overlays.Remove(this.poiMarkers);
            }

            this.GMapControl.Overlays.Add(this.poiMarkers);
        }

        private void ClearMarkers()
        {
            this.poiMarkers.Markers.Clear();
            this.markers.Clear();
        }

        private void EnsurePinBitmap()
        {
            if (this.pinBitmap == null)
            {
                using (Bitmap source = new Bitmap(AeroSceneryImages.poi_icon_grey))
                {
                    int width = Math.Max(1, (int)Math.Round(source.Width * PinScale));
                    int height = Math.Max(1, (int)Math.Round(source.Height * PinScale));
                    this.pinBitmap = new Bitmap(width, height);
                    using (Graphics graphics = Graphics.FromImage(this.pinBitmap))
                    {
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graphics.DrawImage(source, 0, 0, width, height);
                    }
                }
            }
        }
    }
}
