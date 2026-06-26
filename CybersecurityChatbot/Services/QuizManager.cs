using System.Collections.Generic;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    public class QuizManager
    {
        private readonly List<QuizQuestion> _questions;
        private int _currentQuestionIndex;
        private int _score;

        public QuizManager()
        {
            _questions = new List<QuizQuestion>();
            _currentQuestionIndex = 0;
            _score = 0;

            LoadQuestions();
        }

        private void LoadQuestions()
        {
            _questions.Add(new QuizQuestion
            {
                Question = "What is phishing?",
                Options = new[]
                {
                    "A cyber scam",
                    "A firewall",
                    "A password manager",
                    "A web browser"
                },
                CorrectAnswer = 0,
                Explanation = "Phishing is a cyber scam that tricks users into revealing sensitive information."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "Which password is the strongest?",
                Options = new[]
                {
                    "password123",
                    "12345678",
                    "MyDog",
                    "T!g3r#2026$"
                },
                CorrectAnswer = 3,
                Explanation = "Strong passwords contain uppercase, lowercase, numbers and special characters."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "What does 2FA stand for?",
                Options = new[]
                {
                    "Two-Factor Authentication",
                    "Two File Access",
                    "Two Firewall Applications",
                    "Two Form Approval"
                },
                CorrectAnswer = 0,
                Explanation = "2FA adds an extra layer of account security."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "Which is an example of malware?",
                Options = new[]
                {
                    "Virus",
                    "Google Chrome",
                    "Microsoft Word",
                    "Bluetooth"
                },
                CorrectAnswer = 0,
                Explanation = "Viruses, worms, ransomware and trojans are malware."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "Before clicking a link in an email, you should...",
                Options = new[]
                {
                    "Click immediately",
                    "Check who sent it",
                    "Forward it",
                    "Ignore every email"
                },
                CorrectAnswer = 1,
                Explanation = "Always verify the sender before clicking links."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "A VPN mainly helps by...",
                Options = new[]
                {
                    "Encrypting internet traffic",
                    "Making passwords",
                    "Deleting viruses",
                    "Charging your laptop"
                },
                CorrectAnswer = 0,
                Explanation = "VPNs encrypt your internet connection."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "Public Wi-Fi is...",
                Options = new[]
                {
                    "Always secure",
                    "Usually riskier than private Wi-Fi",
                    "Faster than fibre",
                    "Protected by default"
                },
                CorrectAnswer = 1,
                Explanation = "Public Wi-Fi can expose your information if not protected."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "Social engineering attacks target...",
                Options = new[]
                {
                    "People",
                    "Computer fans",
                    "Printers",
                    "Monitors"
                },
                CorrectAnswer = 0,
                Explanation = "Social engineering manipulates people into giving away information."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "Which information should NEVER be shared?",
                Options = new[]
                {
                    "Your password",
                    "Your first name",
                    "Favourite colour",
                    "Country"
                },
                CorrectAnswer = 0,
                Explanation = "Passwords should always remain private."
            });

            _questions.Add(new QuizQuestion
            {
                Question = "The safest way to update software is...",
                Options = new[]
                {
                    "Ignore updates",
                    "Download from trusted official sources",
                    "Use random websites",
                    "Wait years"
                },
                CorrectAnswer = 1,
                Explanation = "Official sources provide verified and secure updates."
            });
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (_currentQuestionIndex >= _questions.Count)
                return null;

            return _questions[_currentQuestionIndex];
        }

        public bool SubmitAnswer(int answer)
        {
            if (_currentQuestionIndex >= _questions.Count)
                return false;

            bool correct = answer == _questions[_currentQuestionIndex].CorrectAnswer;

            if (correct)
                _score++;

            _currentQuestionIndex++;

            return correct;
        }

        public bool HasMoreQuestions()
        {
            return _currentQuestionIndex < _questions.Count;
        }

        public int GetScore()
        {
            return _score;
        }

        public int TotalQuestions()
        {
            return _questions.Count;
        }

        public void RestartQuiz()
        {
            _currentQuestionIndex = 0;
            _score = 0;
        }
    }
}