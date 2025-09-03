//using System.Collections.Generic;
//using TaskManager.Models;

//namespace TaskManager.Services
//{
//    public static class DataStore
//    {
//        public static List<Project> Projects { get; set; } = new List<Project>();
//        private static int _projectId = 1;
//        private static int _taskId = 1;

//        public static Project AddProject(string name)
//        {
//            var project = new Project { Id = _projectId++, Name = name };
//            Projects.Add(project);
//            return project;
//        }

//        public static TaskItem AddTask(int projectId, string description)
//        {
//            var project = Projects.Find(p => p.Id == projectId);
//            if (project == null) return null;

//            var task = new TaskItem { Id = _taskId++, Description = description };
//            project.Tasks.Add(task);
//            return task;
//        }
//    }
//}

