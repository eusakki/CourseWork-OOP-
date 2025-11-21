using System;
using System.Text.Json;
using DAL.Interfaces;

namespace DAL
{
    public class JsonProvider<T> : IProvider<T>
    {
        private readonly string _filePath;

        public JsonProvider(string filePath)
        {
            _filePath = filePath;
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath))
                return new List<T>();

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<T>> (json) ?? new List<T>();
        }

        public void Save(List<T> items)
        {
            var json = JsonSerializer.Serialize(items);
            File.WriteAllText(_filePath, json);
        }
    }
}
