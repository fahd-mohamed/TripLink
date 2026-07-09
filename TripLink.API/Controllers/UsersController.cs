using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TripLink.Application.Interfaces;
using TripLink.Domain.Entities;

namespace TripLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public UsersController(IUserRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repository.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            var existingUser = await _repository.GetByIdAsync(id);

            if (existingUser == null)
                return NotFound();

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.PhoneNumber = user.PhoneNumber;
            existingUser.ProfileImage = user.ProfileImage;
            existingUser.NationalId = user.NationalId;
            existingUser.IsVerified = user.IsVerified;
            existingUser.Rating = user.Rating;

            await _repository.UpdateAsync(existingUser);
            await _repository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            await _repository.DeleteAsync(user);
            await _repository.SaveChangesAsync();

            return NoContent();
        }
    }
}

