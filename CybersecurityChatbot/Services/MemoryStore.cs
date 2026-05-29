// MemoryStore.cs
// Stores information that the chatbot remembers about the user during the session.
// This allows the bot to personalise responses and refer back to earlier details.

using System.Collections.Generic;

namespace CybersecurityChatbot.Services
{
    public class MemoryStore
    {
        // Stores the user's name after it is captured at the start.
        public string UserName { get; set; } = string.Empty;

        // Stores the topic the user says they are most interested in.
        public string FavouriteTopic { get; set; } = string.Empty;

        // Stores the last cybersecurity topic discussed.
        // This is used when the user asks for "more" or "another tip".
        public string LastTopic { get; set; } = string.Empty;

        // Tracks whether the chatbot has already captured the user's name.
        public bool HasIntroduced { get; set; } = false;

        // Stores the user's most recently detected mood or emotion.
        public string LastSentiment { get; set; } = string.Empty;

        // Stores all cybersecurity topics discussed during the current session.
        public List<string> TopicsExplored { get; set; } = new List<string>();

        // Records a topic as discussed and updates the latest topic.
        public void RecordTopic(string topic)
        {
            if (!TopicsExplored.Contains(topic))
            {
                TopicsExplored.Add(topic);
            }

            LastTopic = topic;
        }

        // Returns the user's name in a sentence-friendly format.
        public string NameInline()
        {
            return string.IsNullOrWhiteSpace(UserName) ? "" : $", {UserName}";
        }

        // Adds the user's name before a response when the name is available.
        public string PersonalisedOpening(string continuation)
        {
            if (string.IsNullOrWhiteSpace(UserName))
            {
                return continuation;
            }

            return $"{UserName}, {continuation}";
        }

        internal string GetMemorySummary()
        {
            throw new NotImplementedException();
        }

        internal void SaveFavouriteTopic(string topic)
        {
            throw new NotImplementedException();
        }

        internal void SaveName(string input)
        {
            throw new NotImplementedException();
        }
    }
}