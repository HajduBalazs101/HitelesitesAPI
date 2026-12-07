using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private HitelesitContext _context;
        private UserController(HitelesitContext context)
        {
            _context = context;
        }

        [HttpPost("NewUser")]
        public async Task<IActionResult> NewUser([FromBody] User user)
        {
            try 
            {   
                if(user is null)
                {
                    return BadRequest("A felhasználó adatai hiányoznak.");
                }
                
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen létrehozva.", Obj = user });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new{ Message = "Hiba a létrehozás során: " + ex.Message, Obj = user });
            }
        }

        [HttpPut("ModUser")]
        public async Task<IActionResult> ModUser([FromBody] User user)
        {
            try
            {
                var modUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == user.Id);
                if (modUser is null)
                {
                    return BadRequest("A felhasználó nem található.");
                }
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen módosítva.", Obj = user });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a módosítás során: " + ex.Message, Obj = user });
            }
        }

        [HttpDelete("DelUser")]
        public async Task<IActionResult> DelUser([FromQuery] int id)
        {
            try
            {
                var delUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (delUser is null)
                {
                    return BadRequest("A felhasználó nem található.");
                }
                _context.Users.Remove(delUser);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen törölve.", Obj = delUser });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a törlés során: " + ex.Message});
            }
        }

        [HttpGet("ById/{id}")]
        public async Task<IActionResult> ById([FromQuery] int id)
        {
            try
            {
                var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (user is null)
                {
                    return NotFound("A felhasználó nem található.");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a lekérés során: " + ex.Message });
            }
        }
    }
}
