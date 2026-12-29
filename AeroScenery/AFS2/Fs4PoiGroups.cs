using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace AeroScenery.AFS2
{
    /// <summary>
    /// One Aerofly POI group, placed from its scenery\poi folder name.
    /// The coordinates in the name are truncated to two decimals.
    /// </summary>
    public class Fs4PoiGroup
    {
        public string FolderName { get; set; }
        public string GroupName { get; set; }
        public string DisplayName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    /// <summary>
    /// Reads POI group folders such as e00144n4360_toulouse_city.
    /// Individual objects inside the .tsl files are not opened.
    /// </summary>
    public static class Fs4PoiGroups
    {
        private static readonly Regex FolderPattern = new Regex(
            @"^([ew])(\d{5})([ns])(\d{4})_(.+)$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static List<Fs4PoiGroup> Scan(string poiDirectory)
        {
            var groups = new List<Fs4PoiGroup>();
            if (String.IsNullOrEmpty(poiDirectory) || !Directory.Exists(poiDirectory))
            {
                return groups;
            }

            foreach (string path in Directory.EnumerateDirectories(poiDirectory))
            {
                Fs4PoiGroup group;
                if (TryParse(Path.GetFileName(path), out group))
                {
                    groups.Add(group);
                }
            }

            groups.Sort(CompareGroups);
            return groups;
        }

        public static bool TryParse(string folderName, out Fs4PoiGroup group)
        {
            group = null;
            if (String.IsNullOrEmpty(folderName))
            {
                return false;
            }

            string name = folderName.TrimStart('_');
            Match match = FolderPattern.Match(name);
            if (!match.Success)
            {
                return false;
            }

            int lonHundredths;
            int latHundredths;
            if (!Int32.TryParse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out lonHundredths)
                || !Int32.TryParse(match.Groups[4].Value, NumberStyles.None, CultureInfo.InvariantCulture, out latHundredths))
            {
                return false;
            }

            double longitude = lonHundredths / 100.0;
            double latitude = latHundredths / 100.0;
            if (match.Groups[1].Value.Equals("w", StringComparison.OrdinalIgnoreCase))
            {
                longitude = -longitude;
            }
            if (match.Groups[3].Value.Equals("s", StringComparison.OrdinalIgnoreCase))
            {
                latitude = -latitude;
            }

            string groupName = match.Groups[5].Value;
            group = new Fs4PoiGroup();
            group.FolderName = folderName;
            group.GroupName = groupName;
            group.DisplayName = groupName.Replace('_', ' ');
            group.Latitude = latitude;
            group.Longitude = longitude;
            return true;
        }

        private static int CompareGroups(Fs4PoiGroup left, Fs4PoiGroup right)
        {
            return String.Compare(left.DisplayName, right.DisplayName, StringComparison.OrdinalIgnoreCase);
        }
    }
}
