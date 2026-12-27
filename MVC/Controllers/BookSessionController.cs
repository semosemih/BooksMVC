using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    [Authorize]
    public class BookSessionController : Controller
    {
        private readonly BookSessionService _bookSessionService;

        public BookSessionController(BookSessionService bookSessionService)
        {
            _bookSessionService = bookSessionService;
        }

        public IActionResult Index() => View(_bookSessionService.Get());
        
        public IActionResult Add(int bookId)
        {
            _bookSessionService.Add(bookId);
            TempData["Message"] = "Temporary book added.";
            return RedirectToAction("Index", "Books");
        }

        public IActionResult Remove(int bookId)
        {
            _bookSessionService.Remove(bookId);
            TempData["Message"] = "Temporary book removed.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear()
        {
            _bookSessionService.Clear();
            TempData["Message"] = "All temporary books cleared.";
            return RedirectToAction(nameof(Index));
        }
    }
}
