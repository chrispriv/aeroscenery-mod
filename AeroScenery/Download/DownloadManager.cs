using AeroScenery.Common;
using AeroScenery.OrthophotoSources;
using AeroScenery.OrthoPhotoSources;
using log4net;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AeroScenery.Download
{

    public class DownloadManager
    {
        private int downloadThreads = 4; // = Default Value (without override from Settings)

        public const int MaxSimultaneousDownloads = 16;

        private int maxDownloadRetryAttempts = 10;  // 10 attempts instead of 5 for a better reliability
        private readonly ILog log = LogManager.GetLogger("AeroScenery");

        private CancellationTokenSource cancellationTokenSource;

        // Shared across the download workers. An empty array means the server confirmed there is no image.
        private readonly ConcurrentDictionary<string, byte[]> gcjSourceCache = new ConcurrentDictionary<string, byte[]>();
        private readonly ConcurrentDictionary<string, object> gcjSourceLocks = new ConcurrentDictionary<string, object>();
        private int gcjTilesWithoutImagery;

        public DownloadManager()
        {
            cancellationTokenSource = new CancellationTokenSource();
        }

        public void StopDownloads()
        {
            cancellationTokenSource.Cancel();
        }

//        public async Task DownloadImageTiles(OrthophotoSource orthophotoSource, List<ImageTile> imageTiles, IProgress<DownloadThreadProgress> threadProgress, 
//            string downloadDirectory, GenericOrthophotoSource orthophotoSourceInstance)
        public async Task DownloadImageTiles(OrthophotoSource orthophotoSource, List<ImageTile> imageTiles, IProgress<DownloadThreadProgress> threadProgress,
            string downloadDirectory, GenericOrthophotoSource orthophotoSourceInstance, int downloadThreads)
        {
            //Override numbers of Simultaneous Downloads from Settings
            this.downloadThreads = downloadThreads;
            if (this.downloadThreads < 1)
            {
                this.downloadThreads = 1;
            }
            if (this.downloadThreads > MaxSimultaneousDownloads)
            {
                this.downloadThreads = MaxSimultaneousDownloads;
            }

            // Clarity answers in about 2.5 seconds per tile. Overlap that wait on every worker
            // the progress UI can show. Eight connections leave most of the wait in a queue.
            if (orthophotoSource == OrthophotoSource.EsriClarity && this.downloadThreads < MaxSimultaneousDownloads)
            {
                this.downloadThreads = MaxSimultaneousDownloads;
            }

            // .NET Framework otherwise keeps two connections per host. ArcGIS (Clarity) answers in
            // about two seconds per tile, so that cap turns a parallel download into a queue.
            ServicePointManager.Expect100Continue = false;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            if (ServicePointManager.DefaultConnectionLimit < this.downloadThreads)
            {
                ServicePointManager.DefaultConnectionLimit = this.downloadThreads;
            }

            // GetAsync(...).Result holds a thread-pool thread for the whole request. The default
            // pool does not grow fast enough, so raising Simultaneous Downloads above the core
            // count used to starve workers instead of speeding the run up. Size the pool for the
            // chosen worker count so those downloads actually overlap.
            int minWorkerThreads;
            int minCompletionPortThreads;
            ThreadPool.GetMinThreads(out minWorkerThreads, out minCompletionPortThreads);
            if (minWorkerThreads < this.downloadThreads + 8)
            {
                ThreadPool.SetMinThreads(this.downloadThreads + 8, minCompletionPortThreads);
            }

            // Reset cancellation token status
            cancellationTokenSource = new CancellationTokenSource();

            // StopDownloads replaces this token. Workers must keep the token from this run.
            var token = cancellationTokenSource.Token;

            if (imageTiles.Count > 0)
            {
                bool gcj02Source = Gcj02TileRenderer.UsesGcj02(orthophotoSource);
                if (gcj02Source)
                {
                    gcjSourceCache.Clear();
                    gcjSourceLocks.Clear();
                    gcjTilesWithoutImagery = 0;
                }

                // Writes in addition a PowerShell Script containing a cataolg of all tiles do be downloaded, that allows to download missing tiles manually by running the script
                log.InfoFormat("Writing catalog of tiles as PowerShell Script for manual download of {0} image tiles from {1}", imageTiles.Count, orthophotoSource.ToString());
                using (StreamWriter text = new StreamWriter($@"{downloadDirectory}/_imagetiles_download_catalog.ps1"))
                {
                    text.WriteLine("Set-ExecutionPolicy Bypass -scope Process -Force");
                    text.WriteLine();
                    text.WriteLine("$client = new-object System.Net.WebClient");
                    text.WriteLine("$client.Headers['User-Agent'] = 'myUserAgentString'");
                    
                    text.WriteLine();

                    if (gcj02Source)
                    {
                        text.WriteLine("# Amap and Tencent imagery is GCJ-02. AeroScenery resamples each tile onto the WGS84 bounds in the .aero file.");
                        text.WriteLine("# A direct download of the tile URL would put the shifted picture back, so those commands are omitted.");
                    }
                    else
                    {
                        for (int i = 0; i < imageTiles.Count; i++)
                        {
                            text.WriteLine($@"Write-Host 'Download missing tiles {i + 1} / {imageTiles.Count}: { imageTiles[i].FileName}.{ imageTiles[i].ImageExtension}'");
                            //text.WriteLine($@"if (-not(Test-path '{imageTiles[i].FileName}.{imageTiles[i].ImageExtension}' -PathType leaf))");
                            text.WriteLine($@"if ((-not(Test-path '{imageTiles[i].FileName}.{imageTiles[i].ImageExtension}' -PathType leaf)) -or ([int]$(Get-Item '{imageTiles[i].FileName}.{imageTiles[i].ImageExtension}').length -eq 0))");
                            text.WriteLine("{");
                            text.WriteLine($@"$client.DownloadFile('{imageTiles[i].URL}','{imageTiles[i].FileName}.{imageTiles[i].ImageExtension}')");
                            text.WriteLine("}");
                        }
                    }

                    text.WriteLine($@"Write-Host ''");
                    //text.WriteLine($@"Read-Host -Prompt 'Download of missing image tiles finsihed - Press ENTER to quit'");
                    text.WriteLine($@"Write-Host 'Download of missing image tiles finsihed'");
                }


                log.InfoFormat("Beginning download of {0} image tiles from {1} using {2} simultaneous connections", imageTiles.Count, orthophotoSource.ToString(), this.downloadThreads);
                if (gcj02Source)
                {
                    log.Info("Amap and Tencent imagery is GCJ-02. Each tile is resampled onto the WGS84 bounds stored in its .aero file.");
                }

                // Stop clears the caller's list. Workers use this copy so indexes stay valid.
                imageTiles = new List<ImageTile>(imageTiles);

                int downloadsPerThread = imageTiles.Count / this.downloadThreads;
                int downloadsPerThreadMod = imageTiles.Count % this.downloadThreads;

                var tasks = new List<Task>();

                    // Spawn the required number of threads
                    for (int i = 0; i < this.downloadThreads; i++)
                    {
                        var threadNumber = i;

                        tasks.Add(Task.Run(async () =>
                        {
                            var xmlSerializer = new XmlSerializer(typeof(ImageTile));


                            var maxWait = AeroSceneryManager.Instance.Settings.DownloadWaitMs.Value + AeroSceneryManager.Instance.Settings.DownloadWaitRandomMs.Value;
                            var minWait = AeroSceneryManager.Instance.Settings.DownloadWaitMs.Value - AeroSceneryManager.Instance.Settings.DownloadWaitRandomMs.Value;
                            // One seed per worker so the wait jitter does not lock-step.
                            Random random = new Random(Guid.NewGuid().GetHashCode());


                            var downloadThreadProgress = new DownloadThreadProgress();
                            downloadThreadProgress.TotalFiles = downloadsPerThread;
                            downloadThreadProgress.DownloadThreadNumber = threadNumber;

                            if (threadNumber == this.downloadThreads - 1)
                            {
                                downloadThreadProgress.TotalFiles += downloadsPerThreadMod;
                            }

                        //Debug.WriteLine("Thread " + threadNumber.ToString());
                        var cookieContainer = new CookieContainer();

                            using (var handler = new HttpClientHandler()
                            {
                                CookieContainer = cookieContainer,
                                MaxConnectionsPerServer = this.downloadThreads
                            })
                            {
                                using (HttpClient httpClient = new HttpClient(handler))
                                {
                                    long lastDownloadTimestamp = DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond;

                                // Work through this threads share of downloads
                                for (int j = 0 + (threadNumber * downloadsPerThread); j < (threadNumber + 1) * downloadsPerThread; j++)
                                    {
                                        if (token.IsCancellationRequested)
                                        {
                                            break;
                                        }

                                        int waitTime = random.Next(minWait, maxWait);
                                        var waitTimeSpan = new TimeSpan(waitTime * TimeSpan.TicksPerMillisecond);
                                        await Task.Delay(waitTimeSpan);

                                        // For speed up first check if the Image tile already exists or if the tile is empty before proceeding with the Download and Saving of the Image (for the last tile no check will be implemented)
                                        //if (!File.Exists(downloadDirectory + imageTiles[j].FileName + "." + imageTiles[j].ImageExtension))
                                        if ((!File.Exists(downloadDirectory + imageTiles[j].FileName + "." + imageTiles[j].ImageExtension)) || (new FileInfo(downloadDirectory + imageTiles[j].FileName + "." + imageTiles[j].ImageExtension).Length == 0))
                                        {
                                            // We nee to re-eval this. If the user has cancelled, image tiles will be cleared (source program code of Version 1.1.3)
                                            if (imageTiles != null && imageTiles.Count > 0)
                                            {
                                                await this.DownloadFile(httpClient, cookieContainer, imageTiles[j], downloadDirectory, orthophotoSource, orthophotoSourceInstance, waitTimeSpan);
                                            }

                                            // We nee to re-eval this. If the user has cancelled, image tiles will be cleared (source program code of Version 1.1.3)
                                            if (imageTiles != null && imageTiles.Count > 0)
                                            {

                                                this.SaveImageTileAeroFile(xmlSerializer, imageTiles[j], downloadDirectory);

                                            }
                                        }

                                        downloadThreadProgress.FilesDownloaded++;
                                        threadProgress.Report(downloadThreadProgress);

                                        //Debug.WriteLine("Thread " + threadNumber.ToString() + " Index " + j.ToString());

                                    }

                                // If this is the 'last' thread, also work through the remainder 
                                if (threadNumber == this.downloadThreads - 1)
                                    {
                                        for (int k = 0; k < downloadsPerThreadMod; k++)
                                        {
                                            if (token.IsCancellationRequested)
                                            {
                                                break;
                                            }


                                            int waitTime = random.Next(minWait, maxWait);
                                            var waitTimeSpan = new TimeSpan(waitTime * TimeSpan.TicksPerMillisecond);
                                            await Task.Delay(waitTimeSpan);

                                            var index = k + (downloadsPerThread * this.downloadThreads);

                                            if ((!File.Exists(downloadDirectory + imageTiles[index].FileName + "." + imageTiles[index].ImageExtension)) || (new FileInfo(downloadDirectory + imageTiles[index].FileName + "." + imageTiles[index].ImageExtension).Length == 0))
                                            {
                                                if (imageTiles != null && imageTiles.Count > 0)
                                                {
                                                    await this.DownloadFile(httpClient, cookieContainer, imageTiles[index], downloadDirectory, orthophotoSource, orthophotoSourceInstance, waitTimeSpan);
                                                }

                                                if (imageTiles != null && imageTiles.Count > 0)
                                                {
                                                    this.SaveImageTileAeroFile(xmlSerializer, imageTiles[index], downloadDirectory);
                                                }
                                            }

                                            downloadThreadProgress.FilesDownloaded++;
                                            threadProgress.Report(downloadThreadProgress);

                                        //Debug.WriteLine("Thread " + threadNumber.ToString() + "Index " + k.ToString());

                                        }
                                    }

                                }

                            }

                            xmlSerializer = null;

                        }, token));
                    }


                await Task.WhenAll(tasks);

                if (gcj02Source)
                {
                    if (gcjTilesWithoutImagery > 0)
                    {
                        log.InfoFormat("{0} tiles had no imagery after the GCJ-02 alignment and were left empty.", gcjTilesWithoutImagery);
                    }

                    gcjSourceCache.Clear();
                    gcjSourceLocks.Clear();
                }

                log.InfoFormat("Finished download of {0} image tiles from {1}", imageTiles.Count, orthophotoSource.ToString());

            }
        }

        private async Task DownloadFile(HttpClient httpClient, CookieContainer cookieContainer, ImageTile imageTile, string path, 
            OrthophotoSource orthophotoSource, GenericOrthophotoSource orthophotoSourceInstance, TimeSpan retryWaitTimeSpan)
        {
            string fullFilePath = path + imageTile.FileName + "." + imageTile.ImageExtension;

            if (Gcj02TileRenderer.UsesGcj02(orthophotoSource))
            {
                await DownloadGcj02AlignedTile(httpClient, imageTile, fullFilePath, orthophotoSource);
                return;
            }

            cookieContainer = new CookieContainer();
            cookieContainer.Add(new Uri(imageTile.URL), new Cookie("APISID", Guid.NewGuid().ToString()));
            cookieContainer.Add(new Uri(imageTile.URL), new Cookie("NID", "119=" + Guid.NewGuid().ToString()));
            cookieContainer.Add(new Uri(imageTile.URL), new Cookie("NID", "129=" + Guid.NewGuid().ToString()));
            cookieContainer.Add(new Uri(imageTile.URL), new Cookie("_ga", "GA1.3.456545.34536772112" + Guid.NewGuid().ToString()));

            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(AeroSceneryManager.Instance.Settings.UserAgent);
            httpClient.DefaultRequestHeaders.Referrer = new Uri("http://google.com/");
            httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.5");
            httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate");
            if (orthophotoSource == OrthophotoSource.EsriClarity)
            {
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "image/jpeg,image/png,image/*;q=0.8,*/*;q=0.5");
            }
            else
            {
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json, text/javascript, */*; q=0.01");
            }

            if (orthophotoSourceInstance.AdditionalHttpHeaders != null)
            {
                foreach (var key in orthophotoSourceInstance.AdditionalHttpHeaders.Keys)
                {
                    if (key.ToLower() == "referrer" || key.ToLower() == "referer")
                    {
                        httpClient.DefaultRequestHeaders.Referrer = new Uri(orthophotoSourceInstance.AdditionalHttpHeaders[key]);
                    }
                    else
                    {
                        httpClient.DefaultRequestHeaders.Add(key, orthophotoSourceInstance.AdditionalHttpHeaders[key]);
                    }
                }
            }

            try
            {
                var responseResult = httpClient.GetAsync(imageTile.URL);

                bool saveFile = true;


                switch (orthophotoSource)
                {
                    case OrthophotoSource.Bing:
                        // If we are Bing we might be served a valid image but there is really no tile available
                        // Check the Bing tile info header
                        if (responseResult.Result.Headers.Contains("X-VE-Tile-Info"))
                        {
                            var tileInfoHeaderValue = responseResult.Result.Headers.GetValues("X-VE-Tile-Info").FirstOrDefault();

                            // If there is really no file, the header value will be no-tile
                            // In this case we shouldn't save the image
                            if (tileInfoHeaderValue == "no-tile")
                            {
                                saveFile = false;
                            }
                        }

                        break;
                    case OrthophotoSource.US_USGS:

                        // Added to fix this error
                        // https://stackoverflow.com/questions/2859790/the-request-was-aborted-could-not-create-ssl-tls-secure-channel
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        // If we don't get a success status code or not modified, try again
                        if (!(responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified))
                        {
                            log.DebugFormat("Invalid USGS tile {0}. Status is {1}", imageTile.FileName, responseResult.Result.StatusCode);

                            for (int i = 0; i < maxDownloadRetryAttempts; i++)
                            {
                                await Task.Delay(retryWaitTimeSpan);

                                responseResult = httpClient.GetAsync(imageTile.URL);

                                if (responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified)
                                {
                                    break;
                                }
                                else
                                {
                                    log.DebugFormat("Invalid USGS tile {0}. Retry {1} Status is {0}", imageTile.FileName, i, responseResult.Result.StatusCode);
                                }
                            }
                        }

                        break;
                    case OrthophotoSource.ArcGIS:

                        // Added to fix this error
                        // https://stackoverflow.com/questions/2859790/the-request-was-aborted-could-not-create-ssl-tls-secure-channel
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        // If we don't get a success status code or not modified, try again
                        if (!(responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified))
                        {
                            log.DebugFormat("Invalid ArcGIS tile {0}. Status is {1}", imageTile.FileName, responseResult.Result.StatusCode);

                            // ArcGIS throttles; retry more often than other sources (also raise wait/randomize in Settings).
                            for (int i = 0; i < maxDownloadRetryAttempts * 3; i++)
                            {
                                await Task.Delay(retryWaitTimeSpan);

                                responseResult = httpClient.GetAsync(imageTile.URL);

                                if (responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified)
                                {
                                    break;
                                }
                                else
                                {
                                    log.DebugFormat("Invalid ArcGIS tile {0}. Retry {1} Status is {0}", imageTile.FileName, i, responseResult.Result.StatusCode);
                                }
                            }
                        }

                        break;
                    case OrthophotoSource.CH_Geoportal:

                        // Added to fix this error
                        // https://stackoverflow.com/questions/2859790/the-request-was-aborted-could-not-create-ssl-tls-secure-channel
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        // If we don't get a success status code or not modified, try again
                        if (!(responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified))
                        {
                            log.DebugFormat("Invalid CH_Geoportal tile {0}. Status is {1}", imageTile.FileName, responseResult.Result.StatusCode);

                            for (int i = 0; i < maxDownloadRetryAttempts; i++)
                            {
                                await Task.Delay(retryWaitTimeSpan);

                                responseResult = httpClient.GetAsync(imageTile.URL);

                                if (responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified)
                                {
                                    break;
                                }
                                else
                                {
                                    log.DebugFormat("Invalid CH_Geoportal tile {0}. Retry {1} Status is {0}", imageTile.FileName, i, responseResult.Result.StatusCode);
                                }
                            }
                        }

                        break;

                    case OrthophotoSource.HereWeGo:

                        // Added to fix this error
                        // https://stackoverflow.com/questions/2859790/the-request-was-aborted-could-not-create-ssl-tls-secure-channel
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        // If we don't get a success status code or not modified, try again
                        if (!(responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified))
                        {
                            log.DebugFormat("Invalid HereWeGo tile {0}. Status is {1}", imageTile.FileName, responseResult.Result.StatusCode);

                            // HereWeGo throttles; retry more often than other sources (also raise wait/randomize in Settings).
                            for (int i = 0; i < maxDownloadRetryAttempts * 3; i++)
                            {
                                await Task.Delay(retryWaitTimeSpan);

                                responseResult = httpClient.GetAsync(imageTile.URL);

                                if (responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified)
                                {
                                    break;
                                }
                                else
                                {
                                    log.DebugFormat("Invalid HereWeGo tile {0}. Retry {1} Status is {0}", imageTile.FileName, i, responseResult.Result.StatusCode);
                                }
                            }
                        }

                        break;

                }


                bool gzipped = false;

                if (responseResult.Result.Content.Headers.Contains("Content-Encoding"))
                {
                    var contentEncodingValue = responseResult.Result.Content.Headers.GetValues("Content-Encoding").FirstOrDefault();

                    if (contentEncodingValue == "gzip")
                    {
                        gzipped = true;
                    }

                }


                if (saveFile && !(responseResult.Result.IsSuccessStatusCode || responseResult.Result.StatusCode == HttpStatusCode.NotModified))
                {
                    saveFile = false;
                    log.DebugFormat("Tile {0} not saved. Status is {1}", imageTile.FileName, responseResult.Result.StatusCode);
                }

                if (saveFile)
                {
                    byte[] payload;
                    using (var memStream = responseResult.Result.Content.ReadAsStreamAsync().Result)
                    {
                        using (var buffer = new MemoryStream())
                        {
                            if (gzipped)
                            {
                                using (GZipStream compressionStream = new GZipStream(memStream, CompressionMode.Decompress))
                                {
                                    compressionStream.CopyTo(buffer);
                                }
                            }
                            else
                            {
                                memStream.CopyTo(buffer);
                            }

                            payload = buffer.ToArray();
                        }
                    }

                    if (!LooksLikeImage(payload))
                    {
                        log.InfoFormat("Skipped {0}: server did not return an image ({1} bytes).", imageTile.FileName, payload.Length);
                    }
                    else
                    {
                        File.WriteAllBytes(fullFilePath, payload);
                    }
                }


            }
            catch (Exception ex)
            {
                log.Error("There was an error downloading " + imageTile.URL, ex);
            }
            finally
            {

            }
        }

        private async Task DownloadGcj02AlignedTile(HttpClient httpClient, ImageTile imageTile, string fullFilePath, OrthophotoSource orthophotoSource)
        {
            await Task.Yield();

            try
            {
                bool saved = Gcj02TileRenderer.TryRender(
                    imageTile.TileX,
                    imageTile.TileY,
                    imageTile.ZoomLevel,
                    (sourceX, sourceY) => FetchGcjSourceTile(httpClient, orthophotoSource, sourceX, sourceY, imageTile.ZoomLevel),
                    fullFilePath);

                if (!saved)
                {
                    Interlocked.Increment(ref gcjTilesWithoutImagery);
                }
            }
            catch (Exception ex)
            {
                Interlocked.Increment(ref gcjTilesWithoutImagery);
                log.Error("There was an error aligning " + imageTile.FileName, ex);
            }
        }

        private byte[] FetchGcjSourceTile(HttpClient httpClient, OrthophotoSource orthophotoSource, int tileX, int tileY, int zoom)
        {
            string key = orthophotoSource.ToString() + ":" + zoom.ToString() + ":" + tileX.ToString() + ":" + tileY.ToString();
            byte[] cached;
            if (gcjSourceCache.TryGetValue(key, out cached))
            {
                return cached.Length == 0 ? null : cached;
            }

            object gate = gcjSourceLocks.GetOrAdd(key, unused => new object());
            lock (gate)
            {
                if (gcjSourceCache.TryGetValue(key, out cached))
                {
                    return cached.Length == 0 ? null : cached;
                }

                string url = Gcj02TileRenderer.SourceTileUrl(orthophotoSource, tileX, tileY, zoom);
                try
                {
                    using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                    {
                        request.Headers.TryAddWithoutValidation("User-Agent", AeroSceneryManager.Instance.Settings.UserAgent);
                        request.Headers.TryAddWithoutValidation("Accept", "image/jpeg,image/png,image/*;q=0.8,*/*;q=0.5");
                        request.Headers.Referrer = new Uri(orthophotoSource == OrthophotoSource.Tencent
                            ? "https://map.qq.com/"
                            : "https://www.amap.com/");

                        var response = httpClient.SendAsync(request).Result;
                        int status = (int)response.StatusCode;
                        if (status == 429 || status >= 500)
                        {
                            return null;
                        }

                        byte[] body = response.IsSuccessStatusCode
                            ? response.Content.ReadAsByteArrayAsync().Result
                            : new byte[0];
                        if (!LooksLikeImage(body))
                        {
                            body = new byte[0];
                        }

                        gcjSourceCache[key] = body;
                        return body.Length == 0 ? null : body;
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        private static bool LooksLikeImage(byte[] payload)
        {
            if (payload == null || payload.Length < 8)
            {
                return false;
            }

            bool jpeg = payload[0] == 0xFF && payload[1] == 0xD8;
            bool png = payload[0] == 0x89 && payload[1] == 0x50 && payload[2] == 0x4E && payload[3] == 0x47;
            return jpeg || png;
        }

        private void SaveImageTileAeroFile(XmlSerializer xmlSerializer, ImageTile imageTile, string path)
        {
            using (TextWriter tw = new StreamWriter(path + imageTile.FileName + ".aero"))
            {
                xmlSerializer.Serialize(tw, imageTile);
            }
        }

    }
}
