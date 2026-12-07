using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class BefizetesController : ControllerBase
    {
        private HitelesitContext _context;

        public BefizetesController(HitelesitContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try 
            { 
                var befizetesek = _context.Befizetes.AsNoTracking().ToList();
                return Ok(befizetesek);
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }
    }
}
