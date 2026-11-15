using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.IO;
namespace Cursach
{
    internal class CJsonMenuSaver: ISaveList<List<CItem>>
    {
        private readonly JsonSerializerOptions _options;

        public CJsonMenuSaver()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new CItemConverter() }
            };
        }

        public void Save(List<CItem> data, string path)
        {
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(path, json);
        }

        public List<CItem> Load(string path)
        {
            if (!File.Exists(path)) return new List<CItem>();
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<CItem>>(json, _options) ?? new List<CItem>();
        }
    }

    public class CItemConverter : JsonConverter<CItem>
    {
        public override CItem Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var jsonDoc = JsonDocument.ParseValue(ref reader);
            try
            {
                string type = jsonDoc.RootElement.GetProperty("$type").GetString();

                // Создаем новые опции БЕЗ нашего конвертера, чтобы избежать рекурсии
                var optionsWithoutConverter = new JsonSerializerOptions(options);
                var converter = optionsWithoutConverter.Converters.FirstOrDefault(c => c is CItemConverter);
                if (converter != null) optionsWithoutConverter.Converters.Remove(converter);

                switch (type)
                {
                    case "CBurgerItem":
                        return JsonSerializer.Deserialize<CBurgerItem>(jsonDoc.RootElement.GetRawText(), optionsWithoutConverter);
                    case "CSnackItem":
                        return JsonSerializer.Deserialize<CSnackItem>(jsonDoc.RootElement.GetRawText(), optionsWithoutConverter);
                    case "CDrinkItem":
                        return JsonSerializer.Deserialize<CDrinkItem>(jsonDoc.RootElement.GetRawText(), optionsWithoutConverter);
                    default:
                        throw new NotSupportedException($"Неизвестный тип: {type}");
                }
            }
            finally
            {
                jsonDoc.Dispose();
            }
        }

        public override void Write(Utf8JsonWriter writer, CItem value, JsonSerializerOptions options)
        {
            string type = value.GetType().Name;
            string json = JsonSerializer.Serialize(value, value.GetType(), options);
            var jsonDoc = JsonDocument.Parse(json);
            try
            {
                writer.WriteStartObject();
                writer.WriteString("$type", type);
                foreach (var property in jsonDoc.RootElement.EnumerateObject())
                {
                    property.WriteTo(writer);
                }
                writer.WriteEndObject();
            }
            finally
            {
                jsonDoc.Dispose();
            }
        }
    }
}
