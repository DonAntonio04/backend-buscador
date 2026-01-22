using Microsoft.AspNetCore.Mvc;
using UserApi.Models;

namespace UserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
       
        private static readonly List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "Leanne Graham", Email = "Sincere@april.biz", Address = new Address { City = "Gwenborough" } },
            new User { Id = 2, Name = "Ervin Howell", Email = "Shanna@melissa.tv", Address = new Address { City = "Wisokyburgh" } },
            new User { Id = 3, Name = "Clementine Bauch", Email = "Nathan@yesenia.net", Address = new Address { City = "McKenziehaven" } },
            new User { Id = 4, Name = "Patricia Lebsack", Email = "Julianne.OConner@kory.org", Address = new Address { City = "South Elvis" } },
            new User { Id = 5, Name = "Chelsey Dietrich", Email = "Lucio_Hettinger@annie.ca", Address = new Address { City = "Roscoeview" } },
        };

        
        [HttpGet]
        public ActionResult<IEnumerable<User>> Get()
        {
        
            return Ok(_users);
        }

      
        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);

        
            if (user == null)
            {
                return NotFound(new { message = $"El usuario con id {id} no existe." });
            }

            return Ok(user);
        }
    }
}