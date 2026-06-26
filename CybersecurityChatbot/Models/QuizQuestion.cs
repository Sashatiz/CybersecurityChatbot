namespace CybersecurityChatbot.Models
{
    public class QuizQuestion
    {
        public string Question { get; set; }

        public string[] Options { get; set; }

        public int CorrectAnswer { get; set; }

        public string Explanation { get; set; }

        public QuizQuestion()
        {
            Question = string.Empty;
            Options = new string[4];
            Explanation = string.Empty;
        }
    }
}
