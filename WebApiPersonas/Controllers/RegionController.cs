using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPersonas.Models;

namespace WebApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionController : ControllerBase
    {
        private readonly PruebaTecnicaContext _context;

        public RegionController(PruebaTecnicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Region>> Get()
        {
            return await _context.Region.ToListAsync();
        }        
    }
}
