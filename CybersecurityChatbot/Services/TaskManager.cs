using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    public class TaskManager
    {
        private readonly List<CyberTask> _tasks;
        private int _nextId;

        public TaskManager()
        {
            _tasks = new List<CyberTask>();
            _nextId = 1;
        }

        public void AddTask(string title, string description, System.DateTime? reminder = null)
        {
            CyberTask task = new CyberTask
            {
                Id = _nextId++,
                Title = title,
                Description = description,
                ReminderDate = reminder
            };

            _tasks.Add(task);
        }

        public List<CyberTask> GetTasks()
        {
            return _tasks;
        }

        public bool CompleteTask(int id)
        {
            CyberTask task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return false;

            task.IsCompleted = true;
            return true;
        }

        public bool DeleteTask(int id)
        {
            CyberTask task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return false;

            _tasks.Remove(task);
            return true;
        }
    }
}