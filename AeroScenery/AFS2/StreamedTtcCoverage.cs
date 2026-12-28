using GMap.NET;
using System;
using System.Collections.Generic;
using System.IO;

namespace AeroScenery.AFS2
{
    /// <summary>
    /// One streamed Aerofly image tile, placed from its .ttc filename.
    /// </summary>
    public class StreamedTtcTile
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public List<PointLatLng> Coordinates { get; set; }

        public StreamedTtcTile()
        {
            this.Coordinates = new List<PointLatLng>();
        }
    }

    /// <summary>
    /// Reads streamed map_##_####_####.ttc names from the Aerofly sd image cache.
    /// The file contents are not opened; the name already carries level and position.
    /// </summary>
    public static class StreamedTtcCoverage
    {
        public const int MinLevel = 9;
        public const int MaxLevel = 14;

        public static List<StreamedTtcTile> Scan(string imagesDirectory)
        {
            var tiles = new List<StreamedTtcTile>();
            if (String.IsNullOrEmpty(imagesDirectory) || !Directory.Exists(imagesDirectory))
            {
                return tiles;
            }

            foreach (string path in Directory.EnumerateFiles(imagesDirectory, "map_*.ttc"))
            {
                string fileName = Path.GetFileName(path);
                int level;
                int tileX;
                int tileY;
                bool mask;
                if (!TtcTileName.TryParse(fileName, out level, out tileX, out tileY, out mask))
                {
                    continue;
                }

                if (mask || level < MinLevel || level > MaxLevel)
                {
                    continue;
                }

                tiles.Add(CreateTile(fileName, level, tileX, tileY));
            }

            tiles.Sort(CompareTiles);
            return tiles;
        }

        public static StreamedTtcTile CreateTile(string name, int level, int tileX, int tileY)
        {
            double west = AFS2World.LonOfGridX(tileX, level);
            double east = AFS2World.LonOfGridX(tileX + 1, level);
            double south = AFS2World.LatOfGridY(tileY, level);
            double north = AFS2World.LatOfGridY(tileY + 1, level);

            var tile = new StreamedTtcTile();
            tile.Name = name;
            tile.Level = level;
            tile.TileX = tileX;
            tile.TileY = tileY;
            tile.Coordinates.Add(new PointLatLng(north, west));
            tile.Coordinates.Add(new PointLatLng(north, east));
            tile.Coordinates.Add(new PointLatLng(south, east));
            tile.Coordinates.Add(new PointLatLng(south, west));
            return tile;
        }

        private static int CompareTiles(StreamedTtcTile left, StreamedTtcTile right)
        {
            int levelCompare = left.Level.CompareTo(right.Level);
            if (levelCompare != 0)
            {
                return levelCompare;
            }

            return String.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
