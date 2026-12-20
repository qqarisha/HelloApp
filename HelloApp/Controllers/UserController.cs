using Microsoft.AspNetCore.Mvc;
using HelloApp.Interfaces;
using HelloApp.Classes;
using HelloApp.Repositories;

namespace MvcApp.Controllers
{
    public class UserController(IUserRepository userRepository, IUserBookRepository userBookRepository) : Controller
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IUserBookRepository _userBookRepository = userBookRepository;

        [HttpGet("api/users")]
        public async Task<List<UserResponse>> AllUsers()
        {
            var result = new List<UserResponse>();

            var users = _userRepository.GetAll();
            foreach (var user in users) result.Add(new UserResponse { Name = user.Name, Id = user.Id });

            return result;
        }

        [HttpGet("api/users/{id}")]
        public async Task<UserResponse?> UserByID(int id)
        {
            var user = _userRepository.GetById(id);
            if (user == null) return null;

            return new UserResponse { Name = user.Name, Id = user.Id };
        }

        [HttpPost("api/users")]
        public async Task<IActionResult> NewUser(CreateUserRequest userReq)
        {
            _userRepository.Create(new User { Name = userReq.Name, Password = userReq.Password});
            return Ok();
        }

        [HttpPut("api/users/{id}")]
        public async Task<IActionResult> ChangeUser(int id, UpdateUserRequest userReq)
        {
            var user = _userRepository.GetById(id);
            if (user == null) return NotFound();

            user.Name = userReq.Name;
            user.Password = userReq.Password;

            _userRepository.Update(user);
            return NoContent();
        }

        [HttpDelete("api/users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            _userRepository.Delete(id);
            return Ok();
        }

        [HttpPost("api/users/{userId}/books/{bookId}/read")]
        public IActionResult MarkAsRead(int userId, int bookId)
        {
            _userBookRepository.MarkAsRead(userId, bookId);
            return Ok();
        }

        [HttpGet("api/users/{userId}/books")]
        public List<BookResponse> GetReadBooks(int userId)
        {
            var result = new List<BookResponse>();

            var books = _userBookRepository.GetReadBooks(userId);
            foreach (var book in books) result.Add(new BookResponse { Id = book.Id, Title = book.Title, ReleaseDate = book.ReleaseDate, AuthorId = book.AuthorId });

            return result;
        }
    }
}
