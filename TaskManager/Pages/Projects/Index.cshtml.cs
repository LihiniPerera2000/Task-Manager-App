using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Projects
{
    public class IndexModel : PageModel
    {
        private readonly JsonFileService _jsonService;

        public IndexModel(JsonFileService jsonService)
        {
            _jsonService = jsonService;
        }

        public List<Project> ProjectList { get; set; } = new();

        [BindProperty]
        public string ProjectName { get; set; }

        public void OnGet()
        {
            ProjectList = _jsonService.GetProjects();
        }

        public IActionResult OnPost()
        {
            var projects = _jsonService.GetProjects();

            var newProject = new Project
            {
                Id = projects.Any() ? projects.Max(p => p.Id) + 1 : 1,
                Name = ProjectName
            };

            projects.Add(newProject);
            _jsonService.SaveProjects(projects);

            return RedirectToPage();
        }
    }
}



