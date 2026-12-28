using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;

namespace AeroScenery.Common
{
    public class NominatimSearchResult
    {
        public string DisplayName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string ListLabel
        {
            get
            {
                return this.DisplayName;
            }
        }
    }

    /// <summary>
    /// Forward geocoding through Nominatim. Unlike GMap GetPoints, this keeps the place name
    /// so a location search with several hits can show a selection list.
    /// </summary>
    public static class NominatimLocationSearch
    {
        private const string SearchUrlFormat = "https://nominatim.openstreetmap.org/search?q={0}&format=json&limit=10";

        public static List<NominatimSearchResult> Search(string query)
        {
            var results = new List<NominatimSearchResult>();
            if (String.IsNullOrWhiteSpace(query))
            {
                return results;
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string url = String.Format(SearchUrlFormat, Uri.EscapeDataString(query.Trim()));
            string json;
            using (var client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.UserAgent] = "AeroScenery location search (https://github.com/chrispriv/aeroscenery-mod)";
                json = client.DownloadString(url);
            }

            var items = JsonConvert.DeserializeObject<List<NominatimJsonResult>>(json);
            if (items == null)
            {
                return results;
            }

            foreach (var item in items)
            {
                double latitude;
                double longitude;
                if (!Double.TryParse(item.lat, NumberStyles.Float, CultureInfo.InvariantCulture, out latitude)
                    || !Double.TryParse(item.lon, NumberStyles.Float, CultureInfo.InvariantCulture, out longitude))
                {
                    continue;
                }

                string displayName = String.IsNullOrWhiteSpace(item.display_name) ? query.Trim() : item.display_name.Trim();
                results.Add(new NominatimSearchResult
                {
                    DisplayName = displayName,
                    Latitude = latitude,
                    Longitude = longitude
                });
            }

            MarkDuplicateNames(results);
            return results;
        }

        private static void MarkDuplicateNames(List<NominatimSearchResult> results)
        {
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var result in results)
            {
                int count;
                counts.TryGetValue(result.DisplayName, out count);
                counts[result.DisplayName] = count + 1;
            }

            foreach (var result in results)
            {
                if (counts[result.DisplayName] > 1)
                {
                    result.DisplayName = String.Format(
                        CultureInfo.InvariantCulture,
                        "{0} ({1:0.#####}, {2:0.#####})",
                        result.DisplayName,
                        result.Latitude,
                        result.Longitude);
                }
            }
        }

        private class NominatimJsonResult
        {
            public string lat { get; set; }
            public string lon { get; set; }
            public string display_name { get; set; }
        }
    }
}
