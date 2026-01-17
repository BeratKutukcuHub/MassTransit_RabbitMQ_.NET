using System.Text.Json;
using System.Text.Json.Serialization;

namespace SharedBlocks.Shared.Values
{
    public static class JSON
    {
        private static JsonSerializerOptions _opt { get; set; }
        static JSON()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;

            options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

            options.Converters.Add(new JsonStringEnumConverter());

            options.WriteIndented = false;

            options.IgnoreReadOnlyFields = true;
            options.IgnoreReadOnlyProperties = true;
            _opt = options;
        }

        public static string? SerializeOBJ(object values)
        {
            if(values == null) return null;
            return JsonSerializer.Serialize(values, _opt);
        } 
        public static T? DeserializeOBJ<T>(string values)
        {
            if(values == null) return default;
            return JsonSerializer.Deserialize<T>(values, _opt);
        }
    }
}