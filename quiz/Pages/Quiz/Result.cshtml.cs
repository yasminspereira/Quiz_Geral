using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QuizApp.Pages.Quiz
{
    public class ResultModel : PageModel
    {
        public int Score { get; set; }
        public int Total { get; set; }

        public void OnGet(int score, int total)
        {
            Score = score;
            Total = total;
        }
    }
}