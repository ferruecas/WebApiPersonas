using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPersonas.Models;

namespace WebApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CiudadController : ControllerBase
    {
        private readonly PruebaTecnicaContext _context;

        public CiudadController(PruebaTecnicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Ciudad>> Get()
        {
            return await _context.Ciudad.OrderBy(c => c.Nombre).ToListAsync();
        }        
    }
}
