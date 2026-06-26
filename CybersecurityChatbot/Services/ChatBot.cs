// ChatBot.cs
// Core chatbot logic — ported and expanded from Part 1.
// This class is the brain of the application. It receives user input,
// coordinates with KeywordResponder, SentimentDetector, and MemoryStore,
// and returns the final response string to be displayed by the GUI.
//
// MainWindow.xaml.cs calls ONLY this class. All response-building logic
// lives here, never in the code-behind.

using System;
using System.Collections.Generic;
using CybersecurityChatbot.Models;
using CybersecurityChatbot.Services;


namespace CybersecurityChatbot
{
    public class ChatBot
    {
       
        // Class-level fields 
        private readonly DatabaseManager _db;

        // Handles keyword detection and cybersecurity topic responses.
        private readonly KeywordResponder _keywords;

        // Detects emotional words in the user's message.
        private readonly SentimentDetector _sentiment;

        // Stores user information, such as name, favourite topic, and previous topics.
        private readonly MemoryStore _memory;

        private readonly ActivityLog _activityLog;

        // ── ASCII art (from Part 1) 
        // Displayed in the GUI sidebar as a header graphic.

        public static readonly string AsciiArt =
            "🎀 ██████╗██╗   ██╗██████╗ ███████╗██████╗     ██████╗  ██████╗ ████████╗ 🎀\n" +
           "💖 ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗    ██╔══██╗██╔═══██╗╚══██╔══╝ 💖\n" +
           "✨ ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝    ██████╔╝██║   ██║   ██║    ✨\n" +
           "🌸 ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗    ██╔══██╗██║   ██║   ██║    🌸\n" +
           "💅 ╚██████╗   ██║   ██████╔╝███████╗██║  ██║    ██████╔╝╚██████╔╝   ██║    💅\n" +
           "🎀  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝    ╚═════╝  ╚═════╝    ╚═╝    🎀\n" +
            "\n" +
            "            💻✨ Y O U R   C Y B E R   B E S T I E ✨💻";

        // Chitchat responses (from Part 1) 
        private readonly Dictionary<string, string> _chitchat =
            new Dictionary<string, string>
            {
                ["how are you"] = "I'm doing great, thank you for asking! 😊 I'm always ready to help you stay safer online.",
                ["what is your purpose"] = "My purpose is to be your personal Cybersecurity Awareness Assistant!",
                ["what can i ask"] = "You can ask me about passwords, phishing, scams, privacy, malware, 2FA, safe browsing, or social engineering.",
                ["hello"] = "Hello! 👋 Great to see you. What cybersecurity topic can I help you with?",
                ["hi"] = "Hi there! 👋 I'm ready to help you stay safe online.",
                ["hey"] = "Hey! 👋 What cybersecurity question can I answer for you today?",
                ["help"] = "You can ask me about passwords, phishing, scams, privacy, malware, 2FA, safe browsing, or social engineering.",
                ["thank you"] = "You're very welcome! 😊 Stay vigilant online.",
                ["thanks"] = "Happy to help! 🛡️",
                ["bye"] = "Goodbye! Stay cyber-safe!",
                ["goodbye"] = "Take care! Keep practising good cybersecurity habits."
            };

        // Creates the helper classes used by the chatbot.
        public ChatBot()
        {

            _db = new DatabaseManager();

            _keywords = new KeywordResponder();
            _sentiment = new SentimentDetector();
            _memory = new MemoryStore();

            _activityLog = new ActivityLog();
        }

        // Allows MainWindow to read saved user/session data if needed.
        public MemoryStore Memory => _memory;

        // Returns the first message shown when the app opens.
        public string GetGreeting()
        {
            return "👋 Hello! Welcome to the Cybersecurity Awareness Assistant.\n\n" +
                   "Before we start — what is your name?";
        }


        // Receives user input and returns the chatbot's response.
        public string GetResponse(string userInput)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(userInput))
                return "⚠️ I didn't catch anything. Please type a message!";

            string input = userInput.Trim();

            // First message is the user's name
            if (!_memory.HasIntroduced)
            {
                _memory.UserName = CapitaliseName(input);
                _memory.HasIntroduced = true;
                return BuildWelcomeMessage(_memory.UserName);
            }

            // Detect sentiment
            string? detectedSentiment = _sentiment.Detect(input);

            if (detectedSentiment != null)
                _memory.LastSentiment = detectedSentiment;

            // Detect favourite topic
            string? interest = _keywords.DetectInterest(input);

            if (interest != null)
            {
                _memory.FavouriteTopic = interest;
                _memory.RecordTopic(interest);

                string tip = _keywords.GetRandomResponse(interest);

                return $"Great! I'll remember that you're interested in {interest}.\n\n" +
                       $"Here is your first tip:\n\n{tip}" +
                       BuildFollowUpHint(interest);
            }

            // Follow-up questions
            if (_keywords.IsFollowUp(input) && !string.IsNullOrEmpty(_memory.LastTopic))
            {
                string tip = _keywords.GetRandomResponse(_memory.LastTopic);

                return _memory.PersonalisedOpening(
                    $"Here is another tip about {_memory.LastTopic}:\n\n{tip}" +
                    BuildFollowUpHint(_memory.LastTopic));
            }

            // Add Task
            if (input.ToLower().Contains("add task"))
            {
                return "Please type:\nTask Title | Task Description";
            }

            // Show Tasks
            if (input.ToLower() == "show tasks")
            {
                return ShowTasks();
            }

            if (input.ToLower() == "show activity log")
            {
                return ShowActivityLog();
            }

            // Save Task
            if (input.Contains("|"))
            {
                return AddTaskFromInput(input);
            }

            if (input.ToLower().StartsWith("complete task"))
            {
                return CompleteTask(input);
            }

            if (input.ToLower().StartsWith("delete task"))
            {
                return DeleteTask(input);
            }

            if (input.ToLower().StartsWith("set reminder"))
            {
                return AddReminder(input);
            }

            if (input.ToLower() == "show reminders")
            {
                return ShowReminders();
            }

            // Default response
            return BuildFallbackResponse();
        }

        private string ShowActivityLog()
        {
            List<string> logs = _activityLog.GetLogs();

            if (logs.Count == 0)
            {
                return "📝 No activity has been recorded yet.";
            }

            string result = "📝 Activity Log\n\n";

            foreach (string log in logs)
            {
                result += $"• {log}\n";
            }

            return result;
        }
        private string ShowTasks()
        {
            List<CyberTask> tasks = _db.GetTasks();

            if (tasks.Count == 0)
            {
                return "📋 You don't have any tasks yet.";
            }

            string result = "📋 Your Cybersecurity Tasks\n\n";

            foreach (CyberTask task in tasks)
            {
                result += $"ID: {task.Id}\n";
                result += $"Title: {task.Title}\n";
                result += $"Description: {task.Description}\n";
                result += $"Status: {(task.IsCompleted ? "✅ Completed" : "⏳ Pending")}";

                if (task.ReminderDate.HasValue)
                {
                    result += $"\nReminder: {task.ReminderDate.Value:dd MMM yyyy HH:mm}";
                }

                result += "\n\n";
            }

            return result;
        }

        private string CompleteTask(string input)
        {
            try
            {
                string[] parts = input.Split(' ');

                if (parts.Length < 3)
                {
                    return "Usage: complete task <id>";
                }

                int id = int.Parse(parts[2]);

                bool success = _db.CompleteTask(id);

                if (success)
                {
                    return $"✅ Task {id} marked as completed!";
                }

                return "❌ Failed to update task.";
            }
            catch
            {
                return "❌ Invalid task ID. Use: complete task <number>";
            }
        }
        private string DeleteTask(string input)
        {
            try
            {
                string[] parts = input.Split(' ');

                if (parts.Length < 3)
                {
                    return "Usage: delete task <id>";
                }

                int id = int.Parse(parts[2]);

                bool success = _db.DeleteTask(id);

                if (success)
                {
                    return $"🗑 Task {id} deleted successfully!";
                }

                return "❌ Failed to delete task.";
            }
            catch
            {
                return "❌ Invalid task ID. Use: delete task <number>";
            }
        }

        private string AddReminder(string input)
        {
            try
            {
                // Remove the command text
                string details = input.Substring("set reminder".Length).Trim();

                string[] parts = details.Split('|');

                if (parts.Length < 3)
                {
                    return "Usage:\nset reminder Title | Description | yyyy-MM-dd HH:mm";
                }

                if (!DateTime.TryParse(parts[2].Trim(), out DateTime reminder))
                {
                    return "❌ Invalid date format.\nExample: 2026-07-01 18:00";
                }

                CyberTask task = new CyberTask
                {
                    Title = parts[0].Trim(),
                    Description = parts[1].Trim(),
                    ReminderDate = reminder,
                    IsCompleted = false
                };

                bool success = _db.AddTask(task);

                if (success)
                {
                    return $"⏰ Reminder created for {reminder:dd MMM yyyy HH:mm}";
                }

                return "❌ Failed to save reminder.";
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        private string ShowReminders()
        {
            List<CyberTask> reminders = _db.GetReminders();

            if (reminders.Count == 0)
            {
                return "📅 You have no reminders.";
            }

            string result = "📅 Upcoming Reminders:\n\n";

            foreach (CyberTask reminder in reminders)
            {
                result +=
                    $"ID: {reminder.Id}\n" +
                    $"Task: {reminder.Title}\n" +
                    $"Description: {reminder.Description}\n" +
                    $"Reminder: {reminder.ReminderDate:dd MMM yyyy HH:mm}\n\n";
            }

            return result;
        }

        // Finds a matching chitchat response.
        private string? GetChitchatResponse(string input)
        {
            string lower = input.ToLower();

            foreach (var item in _chitchat)
            {
                if (lower.Contains(item.Key))
                    return item.Value;
            }

            return null;
        }

        // Adds memory-based personalisation to casual responses.
        private string ApplyMemoryPersonalisation(string response)
        {
            if (!string.IsNullOrEmpty(_memory.FavouriteTopic) &&
                !response.Contains(_memory.FavouriteTopic))
            {
                response += $"\n\nRemember, you can ask me more about {_memory.FavouriteTopic} any time.";
            }

            return response;
        }

        // Builds the welcome message after the user's name is saved.
        private string BuildWelcomeMessage(string name)
        {
            return $"Welcome, {name}! It's great to meet you.\n\n" +
                   "You can ask me about passwords, phishing, scams, privacy, malware, 2FA, safe browsing, or social engineering.";
        }

        // Builds a fallback response if the bot does not understand.
        private string BuildFallbackResponse()
        {
            return "I'm not sure I understood that. Try asking about passwords, phishing, scams, privacy, malware, 2FA, safe browsing, or social engineering.";
        }

        // Encourages the user to continue the conversation.
        private string BuildFollowUpHint(string topic)
        {
            return $"\n\nType \"tell me more\" for another {topic} tip.";
        }

        // Capitalises the user's first name.
        private string CapitaliseName(string input)
        {
            string word = input.Trim().Split(' ')[0];

            if (string.IsNullOrEmpty(word))
                return input;

            return char.ToUpper(word[0]) + word.Substring(1).ToLower();
        }

        private string AddTaskFromInput(string input)
        {
            try
            {
                string[] parts = input.Split('|');

                if (parts.Length < 2)
                {
                    return "Please use this format:\nTask Title | Task Description";
                }

                CyberTask task = new CyberTask
                {
                    Title = parts[0].Trim(),
                    Description = parts[1].Trim(),
                    ReminderDate = null,
                    IsCompleted = false
                };

                bool success = _db.AddTask(task);

                if (success)
                {
                    return $"✅ Task \"{task.Title}\" was saved successfully!";
                }

                return "❌ Failed to save the task.";
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }
    }
}