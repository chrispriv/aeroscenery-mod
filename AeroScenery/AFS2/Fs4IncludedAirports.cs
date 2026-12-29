using System;
using System.Collections.Generic;
using System.IO;

namespace AeroScenery.AFS2
{
    /// <summary>
    /// Collects FS4 airport codes from streamed .tbf files and install folders.
    /// The compressed airport files are not opened; only a 4-character code is used.
    /// SizeBytes is the streamed .tbf length or the install folder size, whichever is larger.
    /// </summary>
    public static class Fs4IncludedAirports
    {
        public static Dictionary<string, long> Scan(string streamedAirportsDirectory, string installAirportsDirectory)
        {
            var sizes = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            AddStreamedSizes(sizes, streamedAirportsDirectory);
            AddInstallSizes(sizes, installAirportsDirectory);
            return sizes;
        }

        private static void AddStreamedSizes(Dictionary<string, long> sizes, string streamedAirportsDirectory)
        {
            if (String.IsNullOrEmpty(streamedAirportsDirectory) || !Directory.Exists(streamedAirportsDirectory))
            {
                return;
            }

            foreach (string path in Directory.EnumerateFiles(streamedAirportsDirectory, "*.tbf"))
            {
                string code = NormalizeCode(Path.GetFileNameWithoutExtension(path));
                if (code == null)
                {
                    continue;
                }

                long length = 0;
                try
                {
                    length = new FileInfo(path).Length;
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }

                RememberLargest(sizes, code, length);
            }
        }

        private static void AddInstallSizes(Dictionary<string, long> sizes, string installAirportsDirectory)
        {
            if (String.IsNullOrEmpty(installAirportsDirectory) || !Directory.Exists(installAirportsDirectory))
            {
                return;
            }

            foreach (string path in Directory.EnumerateDirectories(installAirportsDirectory, "*", SearchOption.AllDirectories))
            {
                string code = NormalizeCode(Path.GetFileName(path));
                if (code == null)
                {
                    continue;
                }

                RememberLargest(sizes, code, GetDirectorySize(path));
            }
        }

        private static string NormalizeCode(string name)
        {
            if (String.IsNullOrEmpty(name) || name.Length != 4)
            {
                return null;
            }

            return name.ToUpperInvariant();
        }

        private static void RememberLargest(Dictionary<string, long> sizes, string code, long sizeBytes)
        {
            long existing;
            if (!sizes.TryGetValue(code, out existing) || sizeBytes > existing)
            {
                sizes[code] = sizeBytes;
            }
        }

        private static long GetDirectorySize(string directory)
        {
            long size = 0;
            try
            {
                foreach (string file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
                {
                    try
                    {
                        size += new FileInfo(file).Length;
                    }
                    catch (IOException)
                    {
                    }
                    catch (UnauthorizedAccessException)
                    {
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }

            return size;
        }
    }
}
