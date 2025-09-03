using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace TaskManager.Pages.Projects
{
    public class IndexModel : PageModel
    {
        public List<Project> ProjectList { get; set; } = new List<Project>();

        [BindProperty]
        public string ProjectName { get; set; }

        [BindProperty]
        public string ProjectDescription { get; set; }

        public void OnGet()
        {
            // Load projects
            ProjectList = ProjectStorage.GetProjects();
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrEmpty(ProjectName) && !string.IsNullOrEmpty(ProjectDescription))
            {
                ProjectStorage.AddProject(ProjectName, ProjectDescription);
            }
            return RedirectToPage();
        }
    }

    public static class ProjectStorage
    {
        private static List<Project> _projects = new List<Project>();
        private static int _nextId = 1;

        public static List<Project> GetProjects() => _projects;

        public static void AddProject(string name, string description)
        {
            _projects.Add(new Project
            {
                Id = _nextId++,
                Name = name,
                Description = description
            });
        }
    }

    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}




