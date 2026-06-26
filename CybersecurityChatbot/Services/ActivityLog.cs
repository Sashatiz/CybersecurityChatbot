using System;
using System.Collections.Generic;

namespace CybersecurityChatbot.Services
{
    public class ActivityLog
    {
        private readonly List<string> _logs = new();

        public void AddLog(string action)
        {
            string log = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {action}";
            _logs.Add(log);
        }

        public List<string> GetLogs()
        {
            return _logs;
        }
    }
}