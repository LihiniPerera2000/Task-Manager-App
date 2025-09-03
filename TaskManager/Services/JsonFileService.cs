using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class JsonFileService
    {
        private readonly string _filePath;

        public JsonFileService(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.WebRootPath, "data", "projects.json");
        }

        public List<Project> GetProjects()
        {
            if (!File.Exists(_filePath)) return new List<Project>();

            var json = File.ReadAllText(_filePath);
            return string.IsNullOrWhiteSpace(json)
                ? new List<Project>()
                : JsonSerializer.Deserialize<List<Project>>(json) ?? new List<Project>();
        }

        public void SaveProjects(List<Project> projects)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(projects, options);
            File.WriteAllText(_filePath, json);
        }
    }
}
