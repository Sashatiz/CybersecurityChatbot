// Code-behind for the main chat window.
// Handles UI events only. Business logic is in ChatBot + Services.

using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CybersecurityChatbot.Services;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        // Chatbot engine (READONLY → must be assigned in constructor ONLY)
        private readonly ChatBot _bot;

        // Database manager
        private readonly DatabaseManager _db;

        // Clock timer
        private DispatcherTimer _clock;

        // Quick topics
        private readonly (string Label, string Message)[] _quickTopics =
        {
            ("🔐 Passwords", "Tell me about password safety"),
            ("🎣 Phishing", "Tell me about phishing"),
            ("⚠️ Scams", "Tell me about scams"),
            ("🛡️ Privacy", "Tell me about privacy"),
            ("🦠 Malware", "Tell me about malware"),
            ("🔒 2FA", "Tell me about 2FA"),
            ("🌐 Safe Browsing", "Tell me about safe browsing"),
            ("🎭 Social Engineering", "Tell me about social engineering"),
        };

        public MainWindow()
        {
            InitializeComponent();

            // MUST be inside constructor because fields are readonly
            _bot = new ChatBot();
            _db = new DatabaseManager();

            // Test DB connection
            if (_db.TestConnection())
            {
                MessageBox.Show("✅ Connected to MySQL successfully!");
            }
            else
            {
                MessageBox.Show("❌ Could not connect to MySQL.");
            }

            SetupClock();
            LoadQuickTopics();
            PlayStartupSound();
        }

        // ================= CLOCK =================
        private void SetupClock()
        {
            _clock = new DispatcherTimer();
            _clock.Interval = TimeSpan.FromSeconds(1);

            _clock.Tick += (s, e) =>
            {
                TxtClock.Text = DateTime.Now.ToString("HH:mm:ss");
            };

            _clock.Start();
        }

        // ================= QUICK TOPICS =================
        private void LoadQuickTopics()
        {
            QuickTopicsPanel.Children.Clear();

            foreach (var topic in _quickTopics)
            {
                Button btn = new Button
                {
                    Content = topic.Label,
                    Margin = new Thickness(5),
                    Padding = new Thickness(8)
                };

                btn.Click += (s, e) =>
                {
                    SendMessage(topic.Message);
                };

                QuickTopicsPanel.Children.Add(btn);
            }
        }

        // ================= SEND MESSAGE =================
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage(TxtInput.Text);
        }

        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage(TxtInput.Text);
            }
        }

        private void SendMessage(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return;

            string userMessage = input.Trim();

            TxtInput.Clear();

            string response = _bot.GetResponse(userMessage);

            DisplayMessage("You", userMessage);
            DisplayMessage("Bot", response);
        }

        // ================= CHAT DISPLAY =================
        private void DisplayMessage(string sender, string message)
        {
            TextBlock text = new TextBlock
            {
                Text = $"{sender}: {message}",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(5)
            };

            ChatPanel.Children.Add(text);
            ChatScroll.ScrollToEnd();
        }

        // ================= SOUND =================
        private void PlayStartupSound()
        {
            try
            {
                string path = "Assets/startup.wav";

                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                }
            }
            catch
            {
                // silent fail
            }
        }
    }
}