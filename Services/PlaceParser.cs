
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestaurantRoulette.Data;
using RestaurantRoulette.Models;

namespace RestaurantRoulette.Services
{
    public class PlaceParser : IPlaceParser
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PlaceParser> _logger;

        public PlaceParser(ApplicationDbContext context, ILogger<PlaceParser> logger)
        {
            _context = context;
            _logger = logger;
        }

        private static Uri? GetLink(JToken place)
        {
            var contacts = place.SelectToken("contact_groups[0].contacts") as JArray;
            var websiteContact = contacts?
                .FirstOrDefault(c => string.Equals((string?)c["type"], "website", StringComparison.OrdinalIgnoreCase));
            var linkAddress = websiteContact?["url"]?.ToString();

            return Uri.TryCreate(linkAddress, UriKind.Absolute, out var uri) ? uri : null;
        }

        public async Task<IEnumerable<Place>> ParseAsync(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8);
            string json = await reader.ReadToEndAsync();
            var rawPlaces = JArray.Parse(json);

            var dbCategories = await _context.Categories.ToListAsync();
            var categoryMap = dbCategories
                .Where(c => !string.IsNullOrWhiteSpace(c.Name))
                .ToDictionary(c => c.Name.Trim().ToLowerInvariant(), c => c);

            //var result = (Places: new List<Place>(), Categories: new List<Category>());
            var result = new List<Place>();

            foreach (var place in rawPlaces)
            {
                var org = place["org"];
                if (org == null || org["primary"] == null) continue;

                ReadOnlySpan<char> rawExternalId = place["id"].ToString().AsSpan();
                int idx = rawExternalId.IndexOf('_');

                ReadOnlySpan<char> numberExternalId = idx >= 0 ? rawExternalId[..idx] : rawExternalId;

                if (!long.TryParse(numberExternalId, out var externalId))
                {
                    _logger.LogWarning(
                        "Expected 'numberExternalId' to be a number but found value: {numberExternalIdValue}" +
                        ", rawExternalId: {rawExternalId}",
                        numberExternalId.ToString(),
                        rawExternalId.ToString());

                    continue;
                }

                var name = org["primary"]?.ToString();
                var attributeNames = place
                    .SelectTokens("attribute_groups[*].attributes[*].name")
                    .Select(t => t?.ToString())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();

                var description = string.Join(", ", attributeNames);

                var categoryNames = place
                    .SelectTokens("rubrics[*].name")
                    .Select(t => t?.ToString())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();
                //else
                //{
                //    _logger.LogWarning(
                //        "Expected 'extension' to be a string but found {ExtensionType}. Value: {ExtensionValue}",
                //        extension.Type,
                //        extension.ToString(Formatting.None));
                //}
                var placeCategories = new List<Category>();

                foreach (var categoryName in categoryNames)
                {
                    var normalizedName = categoryName!.Trim().ToLowerInvariant();
                    if (categoryMap.TryGetValue(normalizedName, out var category))
                    {
                        placeCategories.Add(category);
                    }
                    else
                    {
                        var newCategory = new Category
                        {
                            Name = normalizedName,
                        };
                        //_context.Categories.Add(newCategory);
                        placeCategories.Add(newCategory);
                        categoryMap[normalizedName] = newCategory;
                    }
                }

                result.Add(new Place
                {
                    ExternalId = externalId,
                    Name = name,
                    Description = description,
                    Link = GetLink(place),
                    Categories = placeCategories,
                });
            }

            return result;
        }
    }
}
