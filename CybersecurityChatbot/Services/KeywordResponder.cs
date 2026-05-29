// Handles cybersecurity keyword detection and response selection.
// Each topic has multiple responses stored in a List<string>.
// Random selection keeps the conversation varied and engaging.
// Also handles follow-up detection and conversation flow continuity.

using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot.Services
{
    public class KeywordResponder
    {
        private readonly Random _random = new Random();

        // Dictionary maps a cybersecurity topic to possible responses.
        private readonly Dictionary<string, List<string>> _responses =
            new Dictionary<string, List<string>>
            {
                ["password"] = new List<string>
                {
                    "Use a strong, unique password for every account. Aim for at least 12 characters using uppercase letters, lowercase letters, numbers, and symbols.",
                    "Never reuse the same password across different websites. If one site gets hacked, attackers may try that same password elsewhere.",
                    "A password manager can generate and securely store complex passwords for you.",
                    "Avoid using personal details in passwords, such as your name, birthday, ID number, or pet's name.",
                },

                ["phishing"] = new List<string>
                {
                    "Phishing emails often impersonate trusted companies. Always check the sender's actual email address before clicking links.",
                    "Be suspicious of messages that create urgency, such as account closure warnings or fake payment demands.",
                    "Hover over links before clicking to check where they really lead.",
                    "When in doubt, go directly to the organisation's official website instead of clicking a link.",
                },

                ["scam"] = new List<string>
                {
                    "If something sounds too good to be true, it is probably a scam.",
                    "Never send money, gift cards, or cryptocurrency to someone you only met online.",
                    "Scammers often impersonate banks, SARS, SAPS, or delivery companies.",
                    "Be cautious of online relationships where the person avoids video calls or in-person meetings.",
                },

                ["privacy"] = new List<string>
                {
                    "Review your social media privacy settings regularly.",
                    "Be careful about what permissions you give to apps.",
                    "Use a VPN when connecting to public Wi-Fi.",
                    "Remove old third-party apps that still have access to your accounts.",
                },

                ["malware"] = new List<string>
                {
                    "Keep your operating system and apps updated.",
                    "Only download software from official sources.",
                    "Use reputable antivirus software and keep it updated.",
                    "Never plug in unknown USB drives.",
                },

                ["2fa"] = new List<string>
                {
                    "Enable two-factor authentication wherever possible.",
                    "Authenticator apps are usually safer than SMS-based 2FA.",
                    "Start by enabling 2FA on email, banking, and social media accounts.",
                },

                ["safe browsing"] = new List<string>
                {
                    "Check for HTTPS before entering sensitive information.",
                    "Keep your browser updated.",
                    "Avoid entering passwords on public computers.",
                },

                ["social engineering"] = new List<string>
                {
                    "Social engineering attacks manipulate people rather than technology.",
                    "Verify unusual requests through a separate official channel.",
                    "Slow down when someone uses urgency or authority to pressure you.",
                },
            };

        // ── Keyword aliases ────────────────────────────────────────────────────
        // Maps words a user might type to the canonical topic key above.
        private readonly Dictionary<string, string> _aliases = new Dictionary<string, string>
        {
            ["passwords"] = "password",
            ["passcode"] = "password",
            ["passphrase"] = "password",
            ["phish"] = "phishing",
            ["phishing email"] = "phishing",
            ["scams"] = "scam",
            ["fraud"] = "scam",
            ["cybercrime"] = "scam",
            ["privacy"] = "privacy",
            ["private"] = "privacy",
            ["data protection"] = "privacy",
            ["virus"] = "malware",
            ["viruses"] = "malware",
            ["ransomware"] = "malware",
            ["spyware"] = "malware",
            ["two factor"] = "2fa",
            ["two-factor"] = "2fa",
            ["authentication"] = "2fa",
            ["mfa"] = "2fa",
            ["browsing"] = "safe browsing",
            ["browser"] = "safe browsing",
            ["internet safety"] = "safe browsing",
            ["online safety"] = "safe browsing",
            ["social engineer"] = "social engineering",
            ["manipulation"] = "social engineering",
            ["pretexting"] = "social engineering",
        };

        // Follow-up phrases 
        // When the user types one of these, the bot gives another tip on the
        // same topic without needing to detect a keyword again.
        private readonly List<string> _followUpPhrases = new List<string>
        {
            "tell me more",
            "more",
            "another tip",
            "give me another",
            "what else",
            "continue",
            "go on",
            "elaborate",
            "expand",
            "explain more",
            "more tips",
            "keep going",
        };

        // Topic interest phrases 
        // When detected, the matched topic is saved to MemoryStore as the
        // user's favourite topic for later personalisation.
        private readonly Dictionary<string, string> _interestPhrases =
            new Dictionary<string, string>
            {
                ["interested in password"] = "password",
                ["interested in phishing"] = "phishing",
                ["interested in privacy"] = "privacy",
                ["interested in scam"] = "scam",
                ["interested in malware"] = "malware",
                ["interested in 2fa"] = "2fa",
                ["favourite topic is password"] = "password",
                ["favourite topic is privacy"] = "privacy",
                ["care about privacy"] = "privacy",
                ["want to learn about password"] = "password",
                ["want to learn about phishing"] = "phishing",
            };

        // Public Methods 

        /// <summary>
        /// Detects the canonical topic key in the user's input.
        /// Checks aliases first, then direct keyword matches.
        /// Returns null if no topic is found.
        /// </summary>
        public string? DetectTopic(string input)
        {
            string lower = input.ToLower();

            // Check aliases first (longer phrases take priority)
            foreach (var kvp in _aliases)
            {
                if (lower.Contains(kvp.Key))
                    return kvp.Value;
            }

            // Check primary topic keys directly
            foreach (var key in _responses.Keys)
            {
                if (lower.Contains(key))
                    return key;
            }

            return null;
        }

        /// <summary>
        /// Returns a randomly selected response for the given topic.
        /// Each call may return a different tip, keeping the conversation varied.
        /// </summary>
        public string GetRandomResponse(string topic)
        {
            if (_responses.TryGetValue(topic, out List<string>? tips))
                return tips[_random.Next(tips.Count)];

            return string.Empty;
        }

        /// <summary>
        /// Returns true if the user's input is asking for more information
        /// on the previously discussed topic.
        /// </summary>
        public bool IsFollowUp(string input)
        {
            string lower = input.ToLower();
            return _followUpPhrases.Any(phrase => lower.Contains(phrase));
        }

        /// <summary>
        /// Detects if the user expressed interest in a specific topic.
        /// Returns the topic name, or null if not found.
        /// </summary>
        public string? DetectInterest(string input)
        {
            string lower = input.ToLower();
            foreach (var kvp in _interestPhrases)
            {
                if (lower.Contains(kvp.Key))
                    return kvp.Value;
            }
            return null;
        }

        /// <summary>Returns all available topic keys for display purposes.</summary>
        public IEnumerable<string> GetAllTopics() => _responses.Keys;

        internal string GetFollowUpResponse()
        {
            throw new NotImplementedException();
        }

        internal string GetKeywordResponse(string lowerInput)
        {
            throw new NotImplementedException();
        }
    }
}
