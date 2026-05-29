// Code-behind for the main chat window.
// This file handles only UI events and rendering.
// All chatbot logic is delegated to ChatBot.cs and its supporting classes.

using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using CybersecurityChatbot.Services;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        // Main chatbot object. This handles the chatbot logic.
        private readonly ChatBot _bot;

        // Timer used to update the live clock in the interface.
        private readonly DispatcherTimer _clock;

        // Quick-topic button definitions: button label and message to send.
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

        public object TxtAsciiArt { get; }

        public MainWindow()
        {
            InitializeComponent();

            _bot = new ChatBot();

            // Display the ASCII art logo from ChatBot.cs.
            TxtAsciiArt.Text = ChatBot.AsciiArt;

            // Create the quick-topic buttons.
            BuildQuickTopicButtons();

            // Start the live clock.
            _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _clock.Tick += (s, e) =>
                TxtClock.Text = DateTime.Now.ToString("HH:mm:ss   dd MMM yyyy");

            _clock.Start();
            TxtClock.Text = DateTime.Now.ToString("HH:mm:ss   dd MMM yyyy");

            // Run setup once the window has loaded.
            Loaded += OnWindowLoaded;
        }

        // Window loaded 

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            // Play the WAV voice greeting (Part 1 requirement carried over)
            PlayVoiceGreeting();

            // Show the bot's opening message
            ShowBotMessage(_bot.GetGreeting());

            TxtInput.Focus();
        }

        // Voice greeting

        /// <summary>
        /// Plays greeting.wav from the application folder.
        /// If the file does not exist the app continues silently — no crash.
        /// </summary>
        private void PlayVoiceGreeting()
        {
            string wavPath = Path.Combine
                (AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

            if (!File.Exists(wavPath)) return;

            try
            {
                Task.Run(() =>
                {
                    using var player = new SoundPlayer(wavPath);
                    player.PlaySync();
                });
            }
            catch (Exception ex)
            {
                // Audio failure must never crash the app
                System.Diagnostics.Debug.WriteLine($"Audio error: {ex.Message}");
            }
        }

        // Quick-topic buttons 

        private void BuildQuickTopicButtons()
        {
            foreach (var (label, message) in _quickTopics)
            {
                var btn = new Button
                {
                    Content = label,
                    Tag = message,
                    Height = 31,
                    Margin = new Thickness(0, 0, 0, 5),
                    Cursor = Cursors.Hand,
                    FontSize = 11.5,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Padding = new Thickness(10, 0, 0, 0),
                    Foreground = new SolidColorBrush(Color.FromRgb(0xC9, 0xD1, 0xD9)),
                    Background = new SolidColorBrush(Color.FromRgb(0x21, 0x26, 0x2D)),
                };

                btn.Style = BuildTopicButtonStyle();
                btn.Click += QuickTopicButton_Click;
                QuickTopicsPanel.Children.Add(btn);
            }
        }

        private void QuickTopicButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string msg)
            {
                TxtInput.Text = msg;
                SendMessage();
            }
        }

        // Send message 

        private void BtnSend_Click(object sender, RoutedEventArgs e) => SendMessage();

        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SendMessage();
            }
        }

        /// <summary>
        /// Reads the input box, shows the user's bubble, asks ChatBot for a
        /// response, then shows the bot's bubble. Updates the sidebar.
        /// This method contains NO chatbot logic — it only coordinates display.
        /// </summary>
        private async void SendMessage()
        {
            string userText = TxtInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userText))
            {
                return;
            }

            // Show the user's message first.
            ShowUserMessage(userText);

            // Clear and refocus the input box.
            TxtInput.Clear();
            TxtInput.Focus();

            // Small delay so the user message appears before the bot replies.
            await Task.Delay(320);

            // Ask ChatBot.cs for the response.
            string response = _bot.GetResponse(userText);

            // Display the bot response and refresh memory details.
            ShowBotMessage(response);
            RefreshSidebar();

        }

        //  Message rendering 

        /// <summary>Renders a right-aligned blue bubble for the user's message.</summary>
        private void ShowUserMessage(string text)
        {
            var container = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x1F, 0x6F, 0xEB)),
                CornerRadius = new CornerRadius(16, 4, 16, 16),
                Padding = new Thickness(13, 9, 13, 9),
                MaxWidth = 480,
                HorizontalAlignment = HorizontalAlignment.Right,
            };

            var tb = new TextBlock
            {
                Text = text,
                Foreground = Brushes.White,
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 19,
            };

            bubble.Child = tb;
            Grid.SetColumn(bubble, 1);
            container.Children.Add(bubble);

            FadeIn(container);
            ChatPanel.Children.Add(container);
            ScrollToBottom();
        }

        /// <summary>Renders a left-aligned dark bubble for the bot's response.</summary>
        private void ShowBotMessage(string text)
        {
            var container = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Shield avatar
            var avatar = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(17),
                Background = new SolidColorBrush(Color.FromRgb(0x21, 0x26, 0x2D)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x39, 0xD3, 0x53)),
                BorderThickness = new Thickness(1.5),
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 0, 9, 0),
                Child = new TextBlock
                {
                    Text = "🛡",
                    FontSize = 15,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                },
            };

            // Message bubble
            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x21, 0x26, 0x2D)),
                CornerRadius = new CornerRadius(4, 16, 16, 16),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x30, 0x36, 0x3D)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(13, 9, 13, 9),
                MaxWidth = 540,
            };

            var inner = new StackPanel();

            var tb = new TextBlock
            {
                Text = text,
                Foreground = new SolidColorBrush(Color.FromRgb(0xE6, 0xED, 0xF3)),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20,
            };

            var timestamp = new TextBlock
            {
                Text = DateTime.Now.ToString("HH:mm"),
                FontSize = 10,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8B, 0x94, 0x9E)),
                Margin = new Thickness(0, 5, 0, 0),
            };

            inner.Children.Add(tb);
            inner.Children.Add(timestamp);
            bubble.Child = inner;

            Grid.SetColumn(avatar, 0);
            Grid.SetColumn(bubble, 1);
            container.Children.Add(avatar);
            container.Children.Add(bubble);

            FadeIn(container);
            ChatPanel.Children.Add(container);
            ScrollToBottom();
        }

        // Sidebar update 

        /// <summary>
        /// Reads the current MemoryStore state from ChatBot and updates the
        /// sidebar labels. Called after every bot response.
        /// </summary>
        private void RefreshSidebar()
        {
            var mem = _bot.Memory;

            TxtUserName.Text = string.IsNullOrEmpty(mem.UserName)
                ? "Name: —"
                : $"Name: {mem.UserName}";

            TxtFavTopic.Text = string.IsNullOrEmpty(mem.FavouriteTopic)
                ? "Favourite topic: —"
                : $"Favourite topic: {mem.FavouriteTopic}";

            TxtMood.Text = string.IsNullOrEmpty(mem.LastSentiment)
                ? "Mood: —"
                : $"Mood: {Capitalise(mem.LastSentiment)}";

            TxtTopicsExplored.Text = mem.TopicsExplored.Count > 0
                ? string.Join(", ", mem.TopicsExplored)
                : "None yet — start asking!";
        }

        // Helpers 

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ChatPanel.Children.Clear();
            ShowBotMessage("Conversation cleared! 🗑️  How can I help you?");
        }

        private void ScrollToBottom()
        {
            ChatScroll.UpdateLayout();
            ChatScroll.ScrollToBottom();
        }

        /// <summary>Applies a short fade-in animation when a message bubble appears.</summary>
        private void FadeIn(UIElement element)
        {
            element.Opacity = 0;
            var anim = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(280));
            element.BeginAnimation(UIElement.OpacityProperty, anim);

            var tt = new TranslateTransform(0, 12);
            element.RenderTransform = tt;
            var slide = new DoubleAnimation(12, 0, TimeSpan.FromMilliseconds(280))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
            };
            tt.BeginAnimation(TranslateTransform.YProperty, slide);
        }

        private string Capitalise(string s) =>
            string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);

        /// <summary>
        /// Builds the reusable style for quick-topic sidebar buttons.
        /// Defined here in code-behind to keep the XAML clean.
        /// </summary>
        private Style BuildTopicButtonStyle()
        {
            var style = new Style(typeof(Button));
            var ct = new ControlTemplate(typeof(Button));

            var bd = new FrameworkElementFactory(typeof(Border));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0x21, 0x26, 0x2D)));
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0x30, 0x36, 0x3D)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));

            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.MarginProperty, new Thickness(10, 0, 0, 0));
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);

            ct.VisualTree = bd;

            var hover = new Trigger { Property = IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(ForegroundProperty, new SolidColorBrush(Color.FromRgb(0xE6, 0xED, 0xF3))));
            ct.Triggers.Add(hover);

            style.Setters.Add(new Setter(TemplateProperty, ct));
            return style;
        }
    }
}