using Microsoft.AspNetCore.Mvc;
using HelloApp.Interfaces;
using HelloApp.Classes;

namespace MvcApp.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorController(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        [HttpGet("api/authors")]
        public async Task<List<AuthorResponse>> AllAuthors()
        {
            var result = new List<AuthorResponse>();

            var authors = _authorRepository.GetAll();
            foreach (var author in authors) result.Add(new AuthorResponse { Id = author.Id, Name = author.Name });

            return result;
        }

        [HttpGet("api/authors/{id}")]
        public async Task<AuthorResponse?> AuthorByID(int id)
        {
            var author = _authorRepository.GetById(id);
            if (author == null) return null;

            return new AuthorResponse { Id = author.Id, Name = author.Name };
        }

        [HttpPost("api/authors")]
        public async Task<IActionResult> NewAuthor(CreateAuthorRequest authorReq)
        {
            _authorRepository.Create(new Author { Name = authorReq.Name });
            return Ok();
        }

        [HttpPut("api/authors/{id}")]
        public async Task<IActionResult> ChangeAuthor(int id, UpdateAuthorRequest authorReq)
        {
            var author = _authorRepository.GetById(id);
            if (author == null) return NotFound();

            author.Name = authorReq.Name;

            _authorRepository.Update(author);
            return Ok();
        }

        [HttpDelete("api/authors/{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            _authorRepository.Delete(id);
            return NoContent();
        }

        [HttpGet("api/authors/{id}/books")]
        public async Task<List<BookResponse>> BookByID(int id)
        {
            var result = new List<BookResponse>();

            var books = _authorRepository.GetBooksByAuthorId(id);
            foreach (var book in books) result.Add(new BookResponse { Id = book.Id, Title = book.Title, ReleaseDate = book.ReleaseDate, AuthorId = book.AuthorId });

            return result;
        }
    }
}
