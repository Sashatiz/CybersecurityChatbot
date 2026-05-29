using System;

namespace CybersecurityChatbot.Services
{
    // This class controls the main chatbot conversation logic.
    // MainWindow.xaml.cs should call this class instead of storing chatbot logic itself.
    public class ChatBot
    {
        // These classes handle separate parts of the chatbot's behavior.
        private readonly KeywordResponder keywordResponder;
        private readonly SentimentDetector sentimentDetector;
        private readonly MemoryStore memoryStore;

        // Tracks whether the chatbot has already saved the user's name.
        private bool nameCaptured = false;

        public ChatBot()
        {
            // Create the helper objects used by the chatbot.
            keywordResponder = new KeywordResponder();
            sentimentDetector = new SentimentDetector();
            memoryStore = new MemoryStore();
        }

        // First message shown when the chatbot starts.
        public string GetGreeting()
        {
            return "Hello! Welcome to the Cybersecurity Awareness Bot. What is your name?";
        }

        // Receives the user's message and returns the chatbot's response.
        public string GetResponse(string input)
        {
            // Prevent errors if the input is empty or null.
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please enter a message so I can help.";
            }

            input = input.Trim();

            // If this is the first message, treat it as the user's name.
            if (!nameCaptured)
            {
                memoryStore.SaveName(input);
                nameCaptured = true;

                return $"Nice to meet you, {input}! You can ask me about passwords, phishing, scams, privacy, and safe browsing.";
            }

            // Convert input to lowercase so keyword checking is easier.
            string lowerInput = input.ToLower();

            // Detect the user's emotion or tone.
            string sentiment = sentimentDetector.DetectEmotion(lowerInput);

            // Check whether the user wants the bot to remember something.
            string memoryResponse = HandleMemory(lowerInput);

            if (!string.IsNullOrEmpty(memoryResponse))
            {
                return memoryResponse;
            }

            // Check for follow-up questions.
            if (lowerInput.Contains("more") ||
                lowerInput.Contains("another tip") ||
                lowerInput.Contains("explain more"))
            {
                return keywordResponder.GetFollowUpResponse();
            }

            // Show the saved user information.
            if (lowerInput.Contains("remember"))
            {
                return memoryStore.GetMemorySummary();
            }

            // Respond to simple conversational questions.
            if (lowerInput.Contains("how are you"))
            {
                return "I'm functioning perfectly and ready to help keep you safe online!";
            }

            // Explain the chatbot's purpose.
            if (lowerInput.Contains("purpose"))
            {
                return "My purpose is to educate users about cybersecurity awareness and online safety.";
            }

            // Check if the message contains cybersecurity keywords.
            string keywordResponse = keywordResponder.GetKeywordResponse(lowerInput);

            if (!string.IsNullOrEmpty(keywordResponse))
            {
                return sentiment + "\n\n" + keywordResponse;
            }

            // Default response if the chatbot does not understand the message.
            return "I'm not sure I understand. Can you try rephrasing?";
        }

        // Handles memory-related messages, such as the user's favourite topic.
        private string HandleMemory(string input)
        {
            if (input.Contains("i like"))
            {
                // Extract the topic after the words "i like".
                string topic = input.Replace("i like", "").Trim();

                if (string.IsNullOrWhiteSpace(topic))
                {
                    return "Please tell me what topic you like, e.g. 'I like phishing'.";
                }

                memoryStore.SaveFavouriteTopic(topic);

                return $"Great! I'll remember that you're interested in {topic}.";
            }

            return "";
        }
    }
}