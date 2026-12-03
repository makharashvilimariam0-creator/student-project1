using System.Text.Json;

namespace student_project.Services
{
    internal class JsonFileService<T>
    {
        private readonly string filePath;
        private readonly JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public JsonFileService(string filePath)
        {
            this.filePath = filePath;
        }

        public void SaveChanges(List<T> data) 
        {
            using StreamWriter sw = new StreamWriter(filePath);
            sw.Write(JsonSerializer.Serialize(data, jsonSerializerOptions));
        }

        public List<T> GetDataFromFile()
        {
            if (File.Exists(filePath))
            {
                using StreamReader sr = new StreamReader(filePath);
                string jsonFromFile = sr.ReadToEnd();
                return JsonSerializer.Deserialize<List<T>>(jsonFromFile, jsonSerializerOptions) ?? [];
            }

            using StreamWriter sw = new StreamWriter(filePath);
            sw.Write(JsonSerializer.Serialize(new List<T>(), jsonSerializerOptions));
            return [];
        }
    }
}
