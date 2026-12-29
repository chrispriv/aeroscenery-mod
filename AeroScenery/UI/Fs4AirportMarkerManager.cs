using AeroScenery.Data;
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
    /// One FS4 airport placed from OurAirports coordinates.
    /// </summary>
    public class Fs4AirportMarker
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public long SizeBytes { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    /// <summary>
    /// Shows FS4 included airports as grey pins with a name label.
    /// These markers do not open airport details.
    /// </summary>
    public class Fs4AirportMarkerManager
    {
        public GMapControl GMapControl { get; set; }

        private const double PinScale = 0.8;

        private readonly GMapOverlay airportMarkers;
        private readonly List<GMapMarker> markers;
        private IList<Fs4AirportMarker> airports;
        private Bitmap pinBitmap;
        private readonly Brush labelBrush = new SolidBrush(Color.FromArgb(220, 220, 220));

        public Fs4AirportMarkerManager()
        {
            this.airportMarkers = new GMapOverlay("Fs4AirportMarkers");
            this.markers = new List<GMapMarker>();
        }

        public void Show(IList<Fs4AirportMarker> airports, double zoom)
        {
            this.airports = airports;
            this.UpdateForZoom(zoom);
        }

        public void UpdateForZoom(double zoom)
        {
            this.ClearMarkers();
            this.EnsureOverlayOnMap();

            if (this.airports == null || this.GMapControl == null)
            {
                return;
            }

            string[] types = OurAirportsImporter.TypesForZoom(zoom);
            if (types.Length == 0)
            {
                this.GMapControl.Refresh();
                return;
            }

            this.EnsurePinBitmap();
            bool showLabels = zoom >= 10;

            foreach (Fs4AirportMarker airport in this.airports)
            {
                if (!IsVisibleType(airport.Type, types))
                {
                    continue;
                }

                var marker = new GMarkerGoogle(
                    new PointLatLng(airport.Latitude, airport.Longitude),
                    new Bitmap(this.pinBitmap));
                marker.Offset = new Point(-this.pinBitmap.Width / 2, -this.pinBitmap.Height);
                marker.ToolTipText = airport.Name;
                marker.ToolTipMode = showLabels ? MarkerTooltipMode.Always : MarkerTooltipMode.OnMouseOver;
                marker.ToolTip.Fill = Brushes.Transparent;
                marker.ToolTip.Foreground = this.labelBrush;
                marker.ToolTip.Stroke = Pens.Transparent;
                Font labelFont = CreateLabelFont(airport);
                marker.ToolTip.Font = labelFont;
                marker.ToolTip.TextPadding = new Size(LabelPadding(labelFont), 2);
                // Default GMap offset is (14, -44). Keep the label close to the pin head and just above the orange windsock.
                marker.ToolTip.Offset = new Point(6, -34);
                this.airportMarkers.Markers.Add(marker);
                this.markers.Add(marker);
            }

            this.GMapControl.Refresh();
        }

        private static Font CreateLabelFont(Fs4AirportMarker airport)
        {
            const long tinyPadBytes = 50L * 1024L;
            const long detailedBytes = 1L * 1024L * 1024L;
            const long veryDetailedBytes = 8L * 1024L * 1024L;
            const long outstandingBytes = 30L * 1024L * 1024L;

            bool smallPad = airport != null
                && airport.SizeBytes < tinyPadBytes
                && !String.IsNullOrEmpty(airport.Type)
                && (airport.Type.Equals("heliport", StringComparison.OrdinalIgnoreCase)
                    || airport.Type.Equals("seaplane_base", StringComparison.OrdinalIgnoreCase));

            if (smallPad)
            {
                return new Font("Segoe UI", 9, FontStyle.Regular);
            }

            long sizeBytes = airport == null ? 0 : airport.SizeBytes;
            if (sizeBytes >= outstandingBytes)
            {
                return new Font("Segoe UI", 12, FontStyle.Bold);
            }

            if (sizeBytes >= veryDetailedBytes)
            {
                return new Font("Segoe UI", 12, FontStyle.Regular);
            }

            if (sizeBytes >= detailedBytes)
            {
                return new Font("Segoe UI", 11, FontStyle.Regular);
            }

            return new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private static int LabelPadding(Font font)
        {
            if (font != null && font.Size >= 12)
            {
                return 20;
            }

            if (font != null && font.Size >= 11)
            {
                return 16;
            }

            return 14;
        }

        private static bool IsVisibleType(string type, string[] types)
        {
            if (String.IsNullOrEmpty(type) || types == null)
            {
                return false;
            }

            foreach (string candidate in types)
            {
                if (candidate.Equals(type, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public void Hide()
        {
            this.airports = null;
            this.ClearMarkers();
            if (this.GMapControl != null && this.GMapControl.Overlays.Contains(this.airportMarkers))
            {
                this.GMapControl.Overlays.Remove(this.airportMarkers);
            }
        }

        public void BringToFront()
        {
            if (this.GMapControl == null || !this.GMapControl.Overlays.Contains(this.airportMarkers))
            {
                return;
            }

            this.GMapControl.Overlays.Remove(this.airportMarkers);
            this.GMapControl.Overlays.Add(this.airportMarkers);
        }

        private void EnsureOverlayOnMap()
        {
            if (this.GMapControl == null)
            {
                return;
            }

            if (this.GMapControl.Overlays.Contains(this.airportMarkers))
            {
                this.GMapControl.Overlays.Remove(this.airportMarkers);
            }

            this.GMapControl.Overlays.Add(this.airportMarkers);
        }

        private void ClearMarkers()
        {
            this.airportMarkers.Markers.Clear();
            this.markers.Clear();
        }

        private void EnsurePinBitmap()
        {
            if (this.pinBitmap == null)
            {
                using (Bitmap source = new Bitmap(AeroSceneryImages.airport_icon_grey))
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
