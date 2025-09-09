namespace QuizApp.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public int CorrectIndex { get; set; }
    }

    public class QuizViewModel
    {
        public List<QuestionItem> Questions { get; set; } = new();
        public int? Score { get; set; }
        public int Total => Questions?.Count ?? 0;
    }

    public class QuestionItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public int? SelectedIndex { get; set; }
    }

    public class ResultViewModel
    {
        public int Score { get; set; }
        public int Total { get; set; }
    }
}