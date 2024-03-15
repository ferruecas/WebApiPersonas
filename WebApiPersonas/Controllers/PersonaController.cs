using Microsoft.AspNetCore.Mvc;
using WebApiPersonas.DTO;
using WebApiPersonas.Models;
using WebApiPersonas.Service;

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
                return StatusCode(200, new
                {                  
                    response = new
                    {
                        menssage = "Creacion Exitosa.",
                        code ="00",
                        data = body,
                    },                   
                    timestamp = DateTime.UtcNow,                    
                });

            }
            catch (Exception ex)
            {

                return StatusCode(210, new
                {

                    response = new
                    {
                        menssage = ex.Message,
                        code = "20",
                        data = body,
                    },
                    timestamp = DateTime.UtcNow,

                });
            }

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, DTOPersonasPost body)
        {
            try
            {
                Persona persona = await _personaService.PutPersonas(id, body);

                return StatusCode(200, new
                {
                    response = new
                    {
                        menssage = "Persona Modificada Exitosamente.",
                        code = "00",
                        data = persona,
                    },
                    timestamp = DateTime.UtcNow,
                });
            }
            catch (Exception ex)
            {
                return StatusCode(210, new
                {

                    response = new
                    {
                        menssage = ex.Message,
                        code = "20",
                        data = body,
                    },
                    timestamp = DateTime.UtcNow,

                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                Persona persona = await _personaService.DeletePersonas(id);

                return StatusCode(200, new
                {
                    response = new
                    {
                        menssage = "Persona eliminada Exitosamente.",
                        code = "00",
                        data = persona,
                    },
                    timestamp = DateTime.UtcNow,
                });

            }
            catch (Exception ex)
            {

                return StatusCode(210, new
                {

                    response = new
                    {
                        menssage = ex.Message,
                        code = "20",                        
                    },
                    timestamp = DateTime.UtcNow,

                });
            } 
        }

    }
}
