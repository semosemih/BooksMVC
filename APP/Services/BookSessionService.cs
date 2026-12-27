using APP.Models;
using CORE.Services;
using CORE.Session.Services;

namespace APP.Services
{
    public class BookSessionService
    {
        const string KEY = "BookSession";

        private readonly SessionService _sessionService;

        private IService<BookRequest, BookResponse> _bookService;

        public BookSessionService(SessionService sessionService, IService<BookRequest, BookResponse> bookService)
        {
            _sessionService = sessionService;
            _bookService = bookService;
        }

        public List<BookSessionResponse> Get()
        {
            var sessionBooks = _sessionService
                .Get<List<BookSessionResponse>>(KEY);
            if (sessionBooks is not null)
            {
                sessionBooks = sessionBooks.Where(
                    sb => sb.AuthenticatedUserId
                        == _sessionService.AuthenticatedUserId)
                            .ToList();
                if (sessionBooks.Count > 0)
                {
                    var minimumPriceText = sessionBooks
                        .Min(sb => sb.Price).ToString("C2");
                    var maximumPriceText = sessionBooks
                        .Max(sb => sb.Price).ToString("C2");
                    var averagePriceText = sessionBooks
                        .Average(sb => sb.Price).ToString("C2");
                    sessionBooks.Add(new BookSessionResponse
                    {
                        PriceText = $"<b>Minimum Price:</b> {minimumPriceText}, " +
                                    $"<b>Maximum Price:</b> {maximumPriceText}, " +
                                    $"<b>Average Price:</b> {averagePriceText}"
                    });
                }
                return sessionBooks;
            }
            return new List<BookSessionResponse>();
        }

        public void Add(int bookId)
        {
            var book = _bookService.Single(bookId);
            if (book is not null)
            {
                var sessionBooks = Get();
                if (!sessionBooks.Any(sb => sb.BookId == book.Id && sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId))
                {
                    sessionBooks.Add(new BookSessionResponse
                    {
                        AuthenticatedUserId = _sessionService.AuthenticatedUserId,
                        BookId = book.Id,
                        BookName = book.Name,
                        Price = book.Price,
                        PriceText = book.Price.ToString("C2")
                    });
                    _sessionService.Set(KEY, sessionBooks);
                }
            }
        }

        public void Remove(int bookId)
        {
            var sessionBooks = Get();
            var sessionBook = sessionBooks.FirstOrDefault(sb => sb.BookId == bookId && sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            if (sessionBook is not null)
            {
                sessionBooks.Remove(sessionBook);
                _sessionService.Set(KEY, sessionBooks);
            }
        }

        public void Clear()
        {
            var sessionBooks = Get();
            sessionBooks.RemoveAll(sb => sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionBooks);
        }
    }
}
