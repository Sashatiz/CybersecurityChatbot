// ChatBot.cs
// Core chatbot logic — ported and expanded from Part 1.
// This class is the brain of the application. It receives user input,
// coordinates with KeywordResponder, SentimentDetector, and MemoryStore,
// and returns the final response string to be displayed by the GUI.
//
// MainWindow.xaml.cs calls ONLY this class. All response-building logic
// lives here, never in the code-behind.

using System.Collections.Generic;
using CybersecurityChatbot.Services;


namespace CybersecurityChatbot
{
    public class ChatBot
    {
        // Class-level fields 

        // Handles keyword detection and cybersecurity topic responses.
        private readonly KeywordResponder _keywords;

        // Detects emotional words in the user's message.
        private readonly SentimentDetector _sentiment;

        // Stores user information, such as name, favourite topic, and previous topics.
        private readonly MemoryStore _memory;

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
            _keywords = new KeywordResponder();
            _sentiment = new SentimentDetector();
            _memory = new MemoryStore();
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
            // Input validation (from Part 1) 
            if (string.IsNullOrWhiteSpace(userInput))
                return "⚠️ I didn't catch anything. please type a message!";

            string input = userInput.Trim();

            // First message is treated as the user's name.
            if (!_memory.HasIntroduced)
            {
                _memory.UserName = CapitaliseName(input);
                _memory.HasIntroduced = true;
                return BuildWelcomeMessage(_memory.UserName);
            }

            //  Detect the user's emotion. 
            string? detectedSentiment = _sentiment.Detect(input);

            if (detectedSentiment != null)
                _memory.LastSentiment = detectedSentiment;

            // Detect whether the user says they are interested in a topic.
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

            // Give another tip about the previous topic. 
            if (_keywords.IsFollowUp(input) && !string.IsNullOrEmpty(_memory.LastTopic))
            {
                string tip = _keywords.GetRandomResponse(_memory.LastTopic);

                return _memory.PersonalisedOpening(
                    $"here is another tip about {_memory.LastTopic}:\n\n{tip}" +
                    BuildFollowUpHint(_memory.LastTopic));
            }

            // Default response when no topic is found.
            return BuildFallbackResponse();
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
    }
}