using Microsoft.AspNetCore.Mvc;
using HelloApp.Interfaces;
using HelloApp.Classes;

namespace MvcApp.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepository _bookRepository;

        public BookController(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        [HttpGet("api/books")]
        public async Task<List<BookResponse>> AllBooks()
        {
            var result = new List<BookResponse>();

            var books = _bookRepository.GetAll();
            foreach (var book in books) result.Add(new BookResponse {Id = book.Id, Title = book.Title, ReleaseDate = book.ReleaseDate, AuthorId = book.AuthorId});

            return result;
        }

        [HttpGet("api/books/{id}")]
        public async Task<BookResponse?> BookByID(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book  == null) return null;

            return new BookResponse { Id = book.Id, AuthorId = book.AuthorId, Title = book.Title, ReleaseDate = book.ReleaseDate };
        }

        [HttpPost("api/books")]
        public async Task<IActionResult> NewBook(CreateBookRequest bookReq)
        {
            _bookRepository.Create(new Book {Title = bookReq.Title, ReleaseDate = bookReq.ReleaseDate, AuthorId = bookReq.AuthorId });
            return Ok();
        }

        [HttpPut("api/books/{id}")]
        public async Task<IActionResult> ChangeBook(int id, UpdateBookRequest bookReq)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();

            book.Title = bookReq.Title;
            book.AuthorId = bookReq.AuthorId;
            book.ReleaseDate = bookReq.ReleaseDate;

            _bookRepository.Update(book);
            return NoContent();
        }

        [HttpDelete("api/books/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            _bookRepository.Delete(id);
            return NoContent();
        }
    }
}
