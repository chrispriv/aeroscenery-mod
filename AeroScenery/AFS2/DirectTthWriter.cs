using AeroScenery.Extensions.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace AeroScenery.AFS2
{
    /// <summary>
    /// Writes Aerofly elevation tiles from the saved GeoTIFF.
    /// Output goes to geoconvert-tth, the same folder GeoConvert uses.
    /// </summary>
    public static class DirectTthWriter
    {
        public const string OutputFolderName = "geoconvert-tth";

        private const uint FileMagic = 0x0009FBF1;
        private const uint FileVersion = 0x100;
        private const int HeaderSize = 256;
        private const int ChunkHeaderSize = 64;
        private const uint ChunkMagic = 0xA810BEF4;
        private const ulong ChunkConstant = 0x17F34DF32797945CUL;
        private const int GridSize = 1028;
        private const int InteriorSize = 1024;
        private const int Skirt = 2;
        private const short MinElevation = -500;
        private const short MaxElevation = 9000;
        private const int DictSizeLog2 = 21;
        private const int TableUpdateRate = 20;
        private const uint CompressWriteZlibStream = 32;
        private const int CompressSuccess = 3;

        /// <summary>
        /// A 10 m mesh writes only compile level 11. A coarser mesh writes level 10
        /// for grid sizes 7 to 10. Grid size 11 writes level 11 even from a 30 m source,
        /// so a level-11 FS4 area can still be overridden. Never two levels at once.
        /// </summary>
        public static List<int> LevelsFor(int gridSquareLevel, int meshResolutionMeters)
        {
            var levels = new List<int>();
            if (gridSquareLevel < 7 || gridSquareLevel > 11)
            {
                return levels;
            }

            if (meshResolutionMeters <= 20 || gridSquareLevel == 11)
            {
                levels.Add(11);
            }
            else
            {
                levels.Add(10);
            }

            return levels;
        }

        public static bool SupportsGridSquareLevel(int gridSquareLevel)
        {
            return gridSquareLevel >= 7 && gridSquareLevel <= 11;
        }

        public static List<string> WriteFromTerrain(TerrainData terrain, string elevationDirectory, int gridSquareLevel, int meshResolutionMeters,
            double west, double south, double east, double north)
        {
            if (terrain == null || terrain.ElevationGrid == null)
            {
                throw new ArgumentNullException("terrain");
            }

            string outputDirectory = Path.Combine(elevationDirectory, OutputFolderName);
            Directory.CreateDirectory(outputDirectory);

            var written = new List<string>();
            foreach (int level in LevelsFor(gridSquareLevel, meshResolutionMeters))
            {
                int x0, x1, y0, y1;
                TileRange(west, east, south, north, level, out x0, out x1, out y0, out y1);
                for (int gridY = y0; gridY < y1; gridY++)
                {
                    for (int gridX = x0; gridX < x1; gridX++)
                    {
                        ushort[] samples = BuildSamples(terrain, level, gridX, gridY);
                        string path = Path.Combine(outputDirectory, TileFileName(level, gridX, gridY));
                        WriteFile(path, level, samples);
                        written.Add(path);
                    }
                }
            }

            return written;
        }

        /// <summary>
        /// mesh_conv.tmc stores bounds rounded to 7 decimals. That rounding can sit a few
        /// centimetres past a tile edge, which would otherwise request a whole extra tile.
        /// </summary>
        private static void TileRange(double west, double east, double south, double north, int level,
            out int x0, out int x1, out int y0, out int y1)
        {
            AFS2World.TileRange(west, east, south, north, level, out x0, out x1, out y0, out y1);

            const double edgeSlack = 1e-4;
            if (x1 - x0 > 1 && AFS2World.GridX(west, level) - x0 > 1.0 - edgeSlack)
            {
                x0++;
            }
            if (x1 - x0 > 1 && AFS2World.GridX(east, level) - (x1 - 1) < edgeSlack)
            {
                x1--;
            }
            if (y1 - y0 > 1 && AFS2World.GridY(south, level) - y0 > 1.0 - edgeSlack)
            {
                y0++;
            }
            if (y1 - y0 > 1 && AFS2World.GridY(north, level) - (y1 - 1) < edgeSlack)
            {
                y1--;
            }
        }

        public static string TileFileName(int level, int gridX, int gridY)
        {
            int scale = (int)Math.Round(65536.0 / Math.Pow(2, level));
            return string.Format("maph_{0}_{1}_{2}.tth",
                level.ToString("d2"),
                (scale * gridX).ToString("x4"),
                (scale * gridY).ToString("x4"));
        }

        private static ushort[] BuildSamples(TerrainData terrain, int level, int gridX, int gridY)
        {
            var samples = new ushort[GridSize * GridSize];
            for (int y = 0; y < GridSize; y++)
            {
                // Row 0 is the southern edge, matching the shipped FS4 elevation tiles.
                double gridPosY = gridY + (y - Skirt) / (double)InteriorSize;
                double lat = AFS2World.LatOfGridY(gridPosY, level);
                for (int x = 0; x < GridSize; x++)
                {
                    double gridPosX = gridX + (x - Skirt) / (double)InteriorSize;
                    double lon = AFS2World.LonOfGridX(gridPosX, level);
                    double height = Sample(terrain, lon, lat);
                    samples[y * GridSize + x] = Encode(height);
                }
            }
            return samples;
        }

        private static double Sample(TerrainData terrain, double lon, double lat)
        {
            // GeoTIFF origin is the upper-left corner of pixel (0, 0). PixelSizeY is negative.
            double px = (lon - terrain.OriginLongitude) / terrain.PixelSizeX - 0.5;
            double py = (lat - terrain.OriginLatitude) / terrain.PixelSizeY - 0.5;

            int width = terrain.ElevationGrid.GetLength(1);
            int height = terrain.ElevationGrid.GetLength(0);
            if (px < 0) px = 0;
            if (py < 0) py = 0;
            if (px > width - 1) px = width - 1;
            if (py > height - 1) py = height - 1;

            int x0 = (int)Math.Floor(px);
            int y0 = (int)Math.Floor(py);
            int x1 = Math.Min(x0 + 1, width - 1);
            int y1 = Math.Min(y0 + 1, height - 1);
            double ax = px - x0;
            double ay = py - y0;

            double h00 = Finite(terrain.ElevationGrid[y0, x0]);
            double h10 = Finite(terrain.ElevationGrid[y0, x1]);
            double h01 = Finite(terrain.ElevationGrid[y1, x0]);
            double h11 = Finite(terrain.ElevationGrid[y1, x1]);
            double top = h00 + (h10 - h00) * ax;
            double bottom = h01 + (h11 - h01) * ax;
            return top + (bottom - top) * ay;
        }

        private static double Finite(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return 0.0;
            }
            if (value < 0.0)
            {
                return 0.0;
            }
            return value;
        }

        private static ushort Encode(double heightMeters)
        {
            if (heightMeters < MinElevation) heightMeters = MinElevation;
            if (heightMeters > MaxElevation) heightMeters = MaxElevation;
            double normalised = (heightMeters - MinElevation) / (MaxElevation - MinElevation) * 65535.0;
            int value = (int)Math.Round(normalised);
            if (value < 0) value = 0;
            if (value > 65535) value = 65535;
            return (ushort)value;
        }

        private static void WriteFile(string path, int level, ushort[] samples)
        {
            byte[] raw = new byte[samples.Length * 2];
            for (int i = 0; i < samples.Length; i++)
            {
                raw[i * 2] = (byte)(samples[i] & 0xFF);
                raw[i * 2 + 1] = (byte)(samples[i] >> 8);
            }

            byte[] payload = Compress(raw);
            int chunkLength = ChunkHeaderSize + payload.Length;

            byte[] header = new byte[HeaderSize];
            WriteUInt32(header, 0, FileMagic);
            WriteUInt32(header, 4, FileVersion);
            WriteUInt32(header, 8, (uint)level);
            WriteUInt32(header, 12, (uint)chunkLength);
            WriteUInt32(header, 16, (uint)raw.Length);
            WriteInt32(header, 20, MinElevation);
            WriteInt32(header, 24, MaxElevation);
            WriteUInt32(header, 28, GridSize);
            WriteUInt32(header, 32, 2);

            byte[] chunk = new byte[ChunkHeaderSize];
            WriteUInt32(chunk, 0, ChunkHeaderSize);
            WriteUInt32(chunk, 4, ChunkMagic);
            WriteUInt64(chunk, 8, (ulong)raw.Length);
            WriteUInt64(chunk, 16, (ulong)chunkLength);
            WriteUInt64(chunk, 40, ChunkConstant);
            WriteUInt32(chunk, 48, DictSizeLog2);
            WriteUInt32(chunk, 52, TableUpdateRate);

            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(header, 0, header.Length);
                stream.Write(chunk, 0, chunk.Length);
                stream.Write(payload, 0, payload.Length);
            }
        }

        private static byte[] Compress(byte[] raw)
        {
            EnsureLzhamLoaded();

            var parameters = new CompressParams();
            parameters.StructSize = (uint)Marshal.SizeOf(typeof(CompressParams));
            parameters.DictSizeLog2 = DictSizeLog2;
            parameters.Level = 2;
            parameters.TableUpdateRate = TableUpdateRate;
            parameters.MaxHelperThreads = 0;
            parameters.CompressFlags = CompressWriteZlibStream;

            int capacity = raw.Length + raw.Length / 8 + 4096;
            byte[] destination = new byte[capacity];
            UIntPtr destinationLength = (UIntPtr)capacity;
            int status = lzham_compress_memory(ref parameters, destination, ref destinationLength, raw, (UIntPtr)raw.Length, IntPtr.Zero);
            if (status != CompressSuccess)
            {
                throw new InvalidOperationException("LZHAM compression of the elevation tile failed with status " + status + ".");
            }

            int written = (int)destinationLength.ToUInt32();
            var payload = new byte[written];
            Buffer.BlockCopy(destination, 0, payload, 0, written);
            return payload;
        }

        private static void WriteUInt32(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte)value;
            buffer[offset + 1] = (byte)(value >> 8);
            buffer[offset + 2] = (byte)(value >> 16);
            buffer[offset + 3] = (byte)(value >> 24);
        }

        private static void WriteInt32(byte[] buffer, int offset, int value)
        {
            WriteUInt32(buffer, offset, (uint)value);
        }

        private static void WriteUInt64(byte[] buffer, int offset, ulong value)
        {
            for (int i = 0; i < 8; i++)
            {
                buffer[offset + i] = (byte)(value >> (8 * i));
            }
        }

        private static void EnsureLzhamLoaded()
        {
            if (lzhamLoaded)
            {
                return;
            }

            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string besideExe = Path.Combine(directory, "lzham_x64.dll");
            string inNative = Path.Combine(directory, "Native", "lzham_x64.dll");
            string path = File.Exists(besideExe) ? besideExe : inNative;
            if (!File.Exists(path) || LoadLibrary(path) == IntPtr.Zero)
            {
                throw new FileNotFoundException("lzham_x64.dll was not found next to AeroScenery.exe.", path);
            }

            lzhamLoaded = true;
        }

        private static bool lzhamLoaded;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string path);

        [StructLayout(LayoutKind.Sequential)]
        private struct CompressParams
        {
            public uint StructSize;
            public uint DictSizeLog2;
            public int Level;
            public uint TableUpdateRate;
            public int MaxHelperThreads;
            public uint CompressFlags;
            public uint NumSeedBytes;
            public IntPtr SeedBytes;
            public uint TableMaxUpdateInterval;
            public uint TableUpdateIntervalSlowRate;
        }

        [DllImport("lzham_x64.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int lzham_compress_memory(
            ref CompressParams parameters,
            byte[] destination,
            ref UIntPtr destinationLength,
            byte[] source,
            UIntPtr sourceLength,
            IntPtr adler32);
    }
}
