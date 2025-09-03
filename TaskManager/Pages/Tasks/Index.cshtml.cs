//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using TaskManager.Models;
//using TaskManager.Services;

//namespace TaskManager.Pages.Tasks
//{
//    public class IndexModel : PageModel
//    {
//        private readonly JsonFileService _jsonService;

//        public IndexModel(JsonFileService jsonService)
//        {
//            _jsonService = jsonService;
//        }

//        public Project Project { get; set; }
//        public string ProjectName => Project?.Name ?? "";
//        public List<TaskItem> TaskList => Project?.Tasks ?? new();

//        [BindProperty(SupportsGet = true)]
//        public int ProjectId { get; set; }

//        [BindProperty]
//        public string TaskDescription { get; set; }

//        public IActionResult OnGet()
//        {
//            var projects = _jsonService.GetProjects();
//            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

//            if (Project == null) return RedirectToPage("/Projects/Index");

//            return Page();
//        }

//        public IActionResult OnPost()
//        {
//            var projects = _jsonService.GetProjects();
//            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

//            if (Project == null) return RedirectToPage("/Projects/Index");

//            var newTask = new TaskItem
//            {
//                Id = Project.Tasks.Any() ? Project.Tasks.Max(t => t.Id) + 1 : 1,
//                Description = TaskDescription,
//                IsCompleted = false
//            };

//            Project.Tasks.Add(newTask);

//            _jsonService.SaveProjects(projects);

//            return RedirectToPage(new { projectId = ProjectId });
//        }
//    }
//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Models;
using TaskManager.Services;
using System.Linq;

namespace TaskManager.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly JsonFileService _jsonService;

        public IndexModel(JsonFileService jsonService)
        {
            _jsonService = jsonService;
        }

        public Project Project { get; set; }
        public string ProjectName => Project?.Name ?? "";
        public List<TaskItem> TaskList => Project?.Tasks ?? new();

        [BindProperty(SupportsGet = true)]
        public int ProjectId { get; set; }

        [BindProperty]
        public string TaskDescription { get; set; }

        [BindProperty]
        public int TaskId { get; set; }

        [BindProperty]
        public string NewTaskName { get; set; }

        public IActionResult OnGet()
        {
            var projects = _jsonService.GetProjects();
            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

            if (Project == null)
                return RedirectToPage("/Projects/Index");

            return Page();
        }

        // ✅ Add new task
        public IActionResult OnPost()
        {
            var projects = _jsonService.GetProjects();
            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

            if (Project == null)
                return RedirectToPage("/Projects/Index");

            var newTask = new TaskItem
            {
                Id = Project.Tasks.Any() ? Project.Tasks.Max(t => t.Id) + 1 : 1,
                Description = TaskDescription,
                IsCompleted = false
            };

            Project.Tasks.Add(newTask);
            _jsonService.SaveProjects(projects);

            return RedirectToPage(new { projectId = ProjectId });
        }

        // ✅ Toggle task ✔ / ⬜
        public IActionResult OnPostToggle(int taskId)
        {
            var projects = _jsonService.GetProjects();
            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

            if (Project == null)
                return RedirectToPage("/Projects/Index");

            var task = Project.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                _jsonService.SaveProjects(projects);
            }

            return RedirectToPage(new { projectId = ProjectId });
        }

        // ✅ Rename task
        public IActionResult OnPostRename(int taskId, string newTaskName)
        {
            var projects = _jsonService.GetProjects();
            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

            if (Project == null)
                return RedirectToPage("/Projects/Index");

            var task = Project.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null && !string.IsNullOrWhiteSpace(newTaskName))
            {
                task.Description = newTaskName.Trim();
                _jsonService.SaveProjects(projects);
            }

            return RedirectToPage(new { projectId = ProjectId });
        }

        // ✅ Delete task
        public IActionResult OnPostDelete(int taskId)
        {
            var projects = _jsonService.GetProjects();
            Project = projects.FirstOrDefault(p => p.Id == ProjectId);

            if (Project == null)
                return RedirectToPage("/Projects/Index");

            var task = Project.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                Project.Tasks.Remove(task);
                _jsonService.SaveProjects(projects);
            }

            return RedirectToPage(new { projectId = ProjectId });
        }
    }
}


