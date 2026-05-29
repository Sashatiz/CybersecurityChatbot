// Detects simple emotional sentiments in the user's typed input.
// When a sentiment is found, the chatbot adjusts its response to sound more empathetic.

using System.Collections.Generic;

namespace CybersecurityChatbot.Services
{
    public class SentimentDetector
    {
        // Maps words or phrases the user might type to a sentiment category.
        private readonly Dictionary<string, string> _sentimentKeywords = new Dictionary<string, string>
        {
            // Worried / anxious
            { "worried", "worried" },
            { "scared", "worried" },
            { "anxious", "worried" },
            { "afraid", "worried" },
            { "nervous", "worried" },
            { "stressed", "worried" },
            { "concerned", "worried" },
            { "unsafe", "worried" },

            // Confused
            { "confused", "confused" },
            { "lost", "confused" },
            { "unsure", "confused" },
            { "not sure", "confused" },
            { "don't understand", "confused" },
            { "dont understand", "confused" },
            { "what does", "confused" },
            { "what is", "confused" },

            // Frustrated
            { "frustrated", "frustrated" },
            { "angry", "frustrated" },
            { "annoyed", "frustrated" },
            { "fed up", "frustrated" },
            { "sick of", "frustrated" },
            { "tired of", "frustrated" },

            // Curious
            { "curious", "curious" },
            { "interested", "curious" },
            { "want to know", "curious" },
            { "tell me more", "curious" },
            { "how does", "curious" },
            { "why does", "curious" },

            // Excited / positive
            { "excited", "excited" },
            { "great", "excited" },
            { "awesome", "excited" },
            { "love this", "excited" },
            { "amazing", "excited" },
        };

        // Empathetic messages used before the normal cybersecurity response.
        private readonly Dictionary<string, string> _preambles = new Dictionary<string, string>
        {
            ["worried"] =
                "It is normal to feel worried about cyber threats. " +
                "The good news is that learning about them is the first step to protecting yourself.\n\n",

            ["confused"] =
                "No need to worry. Cybersecurity can seem complicated at first, " +
                "so I will explain it simply.\n\n",

            ["frustrated"] =
                "I understand that this can feel frustrating. " +
                "Let's work through it step by step.\n\n",

            ["curious"] =
                "Great question. The more you understand cybersecurity, " +
                "the safer you can be online.\n\n",

            ["excited"] =
                "I like your enthusiasm. Staying interested in cybersecurity " +
                "is a great habit to build.\n\n",
        };

        // Scans the user's input and returns the matching sentiment category.
        public string? Detect(string input)
        {
            string lower = input.ToLower();

            foreach (var item in _sentimentKeywords)
            {
                if (lower.Contains(item.Key))
                {
                    return item.Value;
                }
            }

            return null;
        }

        // Returns the matching empathetic preamble for a sentiment.
        public string GetPreamble(string sentiment)
        {
            return _preambles.TryGetValue(sentiment, out string? preamble)
                ? preamble
                : string.Empty;
        }

        internal string DetectEmotion(string lowerInput)
        {
            throw new NotImplementedException();
        }
    }
}