using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace WordTrainer
{
    public class JsonStorage<T> : IDataStorage<T>
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly string path;

        public JsonStorage(string path)
        {
            this.path = path;
        }

        public bool Exists => File.Exists(path);

        public T Load()
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, options)
                ?? throw new InvalidDataException("Файл пустой или повреждён: " + path);
        }

        public void Save(T data)
        {
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(path, JsonSerializer.Serialize(data, options));
        }
    }
}
