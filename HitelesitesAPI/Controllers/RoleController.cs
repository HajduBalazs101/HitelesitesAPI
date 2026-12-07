using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private HitelesitContext _context;
        private RoleController(HitelesitContext context)
        {
            _context = context;
        }

        [HttpPost("NewRole")]
        public async Task<IActionResult> NewRole([FromBody] Role role)
        {
            try
            {
                if (role is null)
                {
                    return BadRequest("A szerepkör adatai hiányoznak.");
                }

                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerepkör sikeresen létrehozva.", Obj = role });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a létrehozás során: " + ex.Message, Obj = role });
            }
        }

        [HttpPut("ModRole")]
        public async Task<IActionResult> ModRole([FromBody] Role role)
        {
            try
            {
                var modRole = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == role.Id);
                if (modRole is null)
                {
                    return BadRequest("A szerepkör nem található.");
                }
                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new
                {
                    Message = "A szerepkör sikeresen módosítva.",
                    Obj = role
                });
            }
            catch(Exception ex) {
                return StatusCode(400, new { Message = "Hiba a módosítás során: " + ex.Message, Obj = role });
            }
        }

        [HttpDelete("DelRole")]
        public async Task<IActionResult> DelRole([FromQuery] int id)
        {
            try
            {
                var delRole = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
                if (delRole is null)
                {
                    return BadRequest("A szerepkör nem található.");
                }
                _context.Roles.Remove(delRole);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerepkör sikeresen törölve.", Obj = delRole });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a törlés során: " + ex.Message,});
            }
        }
        [HttpGet("GetRole")]
        public async Task<IActionResult> GetRole([FromQuery] int id)
        {
            try
            {
                var role = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
                if (role is null)
                {
                    return BadRequest("A szerepkör nem található.");
                }
                return StatusCode(200, new { Message = "A szerepkör sikeresen lekérve.", Obj = role });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a lekérés során: " + ex.Message });
            }
        }
    }
}
