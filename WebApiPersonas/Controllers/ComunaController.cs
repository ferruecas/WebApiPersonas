using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPersonas.Models;

namespace WebApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComunaController : ControllerBase
    {
        private readonly PruebaTecnicaContext _context;

        public ComunaController(PruebaTecnicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Comuna>> Get()
        {

            var comunas = await _context.Comuna.ToListAsync();
            var comunaSinDuplicados = new HashSet<Comuna>(comunas);
            return comunaSinDuplicados;
        }        
    }
}
