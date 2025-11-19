using Microsoft.AspNetCore.Mvc;
using CegautokAPI.Models;

namespace CegautokAPI.Controllers
{
    [Route("User/[controller]")]
    [ApiController]
    public class UsersController : Controller
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    List<User> users = context.Users.ToList();
                    return Ok(users);
                }
                catch (Exception ex)
                {
                    List<User> valasz = new List<User>();
                    User hiba = new User()
                    {
                        Id = -1,
                        Name = $"Hiba történt: {ex.Message}",
                    };
                    valasz.Add(hiba);
                    return BadRequest(valasz);
                }
            }
        }
        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    User valasz = context.Users.FirstOrDefault(u => u.Id == id);
                    if (valasz != null)
                    {
                        return Ok(valasz);
                    }
                    else
                    {
                        User hiba = new User()
                        {
                            Id = -1,
                            Name = "Nincs ilyen azonosítójú felhasználó!"
                        };
                        return NotFound(hiba);
                    }
                }
                catch (Exception ex)
                {
                    User hiba = new User()
                    {
                        Id = -1,
                        Name = $"Hiba történt: {ex.Message}"
                    };
                    return BadRequest(hiba);
                }
            }
        }
    }
}
