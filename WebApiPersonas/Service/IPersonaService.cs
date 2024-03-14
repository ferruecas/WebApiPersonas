using WebApiPersonas.DTO;
using WebApiPersonas.Models;

namespace WebApiPersonas.Service
{
    public interface IPersonaService
    {
        public Task<IEnumerable<object>> GetPersonas();

        public Task<Persona> PostPersonas(DTOPersonasPost body);
        public Task<Persona> PutPersonas(Guid id, DTOPersonasPost body);
        public Task<Persona> DeletePersonas(Guid id);
    }
}
