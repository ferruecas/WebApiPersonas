using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPersonas.DTO;
using WebApiPersonas.Models;
using WebApiPersonas.Service;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IPersonaService _personaService;

        public PersonaController(PruebaTecnicaContext context, IPersonaService personaService)
        {
            _context = context;
            _personaService = personaService;
        }

        [HttpGet]
        public async Task<IEnumerable<object>> Get()
        {
            return await _personaService.GetPersonas();         

            
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersona(Guid id)
        {
            var persona = await _context.Persona.FindAsync(id);

            if (persona == null)
            {
                return NotFound();
            }

            return Ok(persona);
        }



        [HttpPost]
        public async Task<IActionResult> Post(DTOPersonasPost body)
        {
            try
            {
               Persona persona= await _personaService.PostPersonas(body);

                return CreatedAtAction(nameof(GetPersona), new { id = persona.Nombres }, persona);
            }
            catch (Exception ex)
            {

                return Conflict(ex.Message);
            }

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, DTOPersonasPost body)
        {
            try
            {
                Persona persona = await _personaService.PutPersonas(id, body);

                return CreatedAtAction(nameof(GetPersona), new { id = persona.Nombres }, persona);
            }
            catch (Exception ex)
            {

                return Conflict(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            // Buscar la persona por su ID
            var persona = await _context.Persona.FindAsync(id);
            if (persona == null)
            {
                return NotFound();
            }

            // Eliminar la persona de la base de datos
            _context.Persona.Remove(persona);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
