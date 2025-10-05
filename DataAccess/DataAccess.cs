using System.Text.Json;

namespace MiApi.Data
{
    public class DataAccess<T>
    {
        private readonly string FilePath;
        private static readonly object _lock = new();

        public DataAccess(string FilePath)
        {
            this.FilePath = FilePath;
        }

        private List<T> ReadData()
        {
            if (!File.Exists(FilePath))
            { return new List<T>(); }
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
        private void SaveData(List<T> data)
        {
            lock (_lock)
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(FilePath, json);
            }
        }

        public List<T> GetAll()
        {
            lock (_lock)
            {
                return ReadData();
            }
        }
        public void Add(T nuevo)
        {
            lock (_lock)
            {
                var jsonLoad = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<List<T>>(jsonLoad) ?? new List<T>();
                
                data.Add(nuevo);

                var options = new JsonSerializerOptions { WriteIndented = true };
                var jsonSave = JsonSerializer.Serialize(data, options);
                File.WriteAllText(FilePath, jsonSave);
            }
        }
    }
}