using System;

namespace CybersecurityChatbot.Models
{
    public class ActivityLogEntry
    {
        public DateTime TimeStamp { get; set; }

        public string Activity { get; set; }

        public ActivityLogEntry()
        {
            TimeStamp = DateTime.Now;
            Activity = string.Empty;
        }

        public override string ToString()
        {
            return $"[{TimeStamp:dd/MM/yyyy HH:mm:ss}] {Activity}";
        }
    }
}