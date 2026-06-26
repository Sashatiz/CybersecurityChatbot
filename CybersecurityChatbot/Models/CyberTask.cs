using System;

namespace CybersecurityChatbot.Models
{
    public class CyberTask
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime? ReminderDate { get; set; }

        public bool IsCompleted { get; set; }

        public CyberTask()
        {
            Title = "";
            Description = "";
            ReminderDate = null;
            IsCompleted = false;
        }

        public override string ToString()
        {
            string status = IsCompleted ? "✅ Completed" : "⏳ Pending";

            if (ReminderDate.HasValue)
            {
                return $"{Title} ({status}) - Reminder: {ReminderDate.Value:dd MMM yyyy HH:mm}";
            }

            return $"{Title} ({status})";
        }
    }
}