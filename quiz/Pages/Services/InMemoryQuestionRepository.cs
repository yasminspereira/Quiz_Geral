using QuizApp.Models;

namespace QuizApp.Services
{
    public interface IQuestionRepository
    {
        List<Question> GetQuestions();
    }

    public class InMemoryQuestionRepository : IQuestionRepository
    {
        private readonly List<Question> _questions = new()
        {
            new Question
            {
                Id = 1,
                Text = "Em C#, qual palavra-chave cria uma nova instância de um objeto?",
                Options = new List<string>{ "class", "var", "new", "object" },
                CorrectIndex = 2
            },
            new Question
            {
                Id = 2,
                Text = "Qual tag HTML define um link?",
                Options = new List<string>{ "<a>", "<link>", "<href>", "<url>" },
                CorrectIndex = 0
            },
            new Question
            {
                Id = 3,
                Text = "Em HTTP, qual método é usado tipicamente para enviar dados de formulário?",
                Options = new List<string>{ "GET", "POST", "PUT", "PATCH" },
                CorrectIndex = 1
            }
        };

        public List<Question> GetQuestions() => _questions;
    }
}