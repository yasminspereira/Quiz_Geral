using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QuizASP.Pages.Quiz
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Pergunta1 { get; set; }

        [BindProperty]
        public string Pergunta2 { get; set; }

        public string Resultado { get; set; }

        public void OnPost()
        {
            int pontos = 0;

            if (Pergunta1 == "365") pontos++;
            if (Pergunta2 == "Brasília") pontos++;

            Resultado = $"Você acertou {pontos} de 2 perguntas!";
        }
    }
}
