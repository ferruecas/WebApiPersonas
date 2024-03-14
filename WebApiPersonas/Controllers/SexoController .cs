using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPersonas.Models;

namespace WebApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SexoController : ControllerBase
    {
        private readonly PruebaTecnicaContext _context;

        public SexoController(PruebaTecnicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Sexo>> Get()
        {
            return await _context.Sexo.ToListAsync();
        }        
    }
}
