using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wordleProject.Data;
using wordleProject.Models;

namespace wordleProject.Controllers
{
    public class GameController : Controller
    {
        private readonly wordleProjectContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GameController(wordleProjectContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET: /Game/Play
        public IActionResult Play()
        {
            var session = _httpContextAccessor.HttpContext!.Session;
            var selectedWord = session.GetString("SelectedWord");

            if (string.IsNullOrEmpty(selectedWord))
            {
                // Kies een willekeurig woord uit de database
                var word = _context.Wordlemodel
                    .OrderBy(r => Guid.NewGuid())
                    .FirstOrDefault();

                if (word != null)
                {
                    selectedWord = word.Letters.ToLower(); // altijd lowercase
                    session.SetString("SelectedWord", selectedWord);
                }
            }

            ViewData["Word"] = selectedWord;
            ViewData["Guesses"] = session.GetString("Guesses") ?? ""; // opgeslagen gokken
            return View();
        }

        [HttpPost]
        public IActionResult CheckGuess(string guess)
        {
            var session = _httpContextAccessor.HttpContext!.Session;
            var selectedWord = session.GetString("SelectedWord");

            if (string.IsNullOrEmpty(selectedWord))
            {
                var word = _context.Wordlemodel.OrderBy(r => Guid.NewGuid()).FirstOrDefault();
                if (word != null)
                {
                    selectedWord = word.Letters;
                    session.SetString("SelectedWord", selectedWord);
                }
            }

            // Feedback berekenen
            var targetLetters = selectedWord.ToCharArray();
            var feedback = new List<string>();

            for (int i = 0; i < 5; i++)
            {
                if (guess[i] == targetLetters[i])
                {
                    feedback.Add("correct");
                    targetLetters[i] = '*';
                }
                else
                {
                    feedback.Add("");
                }
            }

            for (int i = 0; i < 5; i++)
            {
                if (feedback[i] == "")
                {
                    if (targetLetters.Contains(guess[i]))
                    {
                        feedback[i] = "present";
                        var index = Array.IndexOf(targetLetters, guess[i]);
                        targetLetters[index] = '*';
                    }
                    else
                    {
                        feedback[i] = "absent";
                    }
                }
            }

            ViewData["Feedback"] = feedback;
            ViewData["Guess"] = guess;
            ViewData["Word"] = selectedWord;

            // Nieuwe woord als correct
            if (guess == selectedWord)
            {
                var newWord = _context.Wordlemodel.OrderBy(r => Guid.NewGuid()).FirstOrDefault();
                if (newWord != null)
                {
                    session.SetString("SelectedWord", newWord.Letters);
                }
            }

            return View("Play");
        }



    }
}
