using Microsoft.AspNetCore.Mvc;
using System.CodeDom;
using System.Data.Entity;
using WebApiPersonas.DTO;
using WebApiPersonas.Models;

namespace WebApiPersonas.Service
{
    public class PersonaService:IPersonaService 
    {
        private readonly PruebaTecnicaContext _context;

        public PersonaService(PruebaTecnicaContext context)
        {
            _context = context;
        }
        public async  Task<IEnumerable<object>> GetPersonas()
        {
            var personas =  _context.Persona.ToList();

            var resultado = personas.Select(p => new
            {
                p.Id,
                Run = $"{p.RunCuerpo}-{p.RunDigito}",
                p.RunCuerpo,
                p.RunDigito,
                p.Nombres,
                p.ApellidoPaterno,
                p.ApellidoMaterno,
                p.Email,
                p.SexoCodigo,
                p.FechaNacimiento,
                p.RegionCodigo,
                p.CiudadCodigo,
                p.ComunaCodigo,
                p.Direccion,
                p.Telefono,
                p.Observaciones,
            });
            return resultado;
        }

        public async Task<Persona> PostPersonas(DTOPersonasPost body)
        {
            // Verificar si el email ya existe en la base de datos
            if (_context.Persona.Any(p => p.Email == body.Email))
            {
               throw new Exception("El email ya existe en la base de datos.");
            }

            // Verificar si el teléfono ya existe en la base de datos
            if ( _context.Persona.Any(p => p.Telefono == body.Telefono))
            {
                throw new Exception("El teléfono ya existe en la base de datos.");
            }

            Guid nuevoGuid = Guid.NewGuid();
            while ( _context.Persona.Any(p => p.Id == nuevoGuid))
            {
                nuevoGuid = Guid.NewGuid();
            }
            var persona = new Persona();

            (int Cuerpo, string Digito) = DividirDato(body.Run);

            persona.RunCuerpo = Cuerpo;
            persona.RunDigito = Digito;
            persona.Id = nuevoGuid;
            persona.Nombres = body.Nombres;
            persona.ApellidoMaterno = body.ApellidoMaterno;
            persona.ApellidoPaterno = body.ApellidoPaterno;
            persona.CiudadCodigo = body.CiudadCodigo;
            persona.ComunaCodigo = body.ComunaCodigo;
            persona.RegionCodigo = body.RegionCodigo;
            persona.Email = body.Email;
            persona.Telefono = body.Telefono;
            persona.Direccion = body.Direccion;
            persona.Observaciones = body.Observaciones;
            persona.FechaNacimiento = body.FechaNacimiento;
            persona.SexoCodigo = body.SexoCodigo;

            _context.Add(persona);
            await _context.SaveChangesAsync();      

            return persona;
        }
        private static (int, string) DividirDato(string dato)
        {
            string[] partes = dato.Split('-');

            int cuerpo = 0;
            int.TryParse(partes[0].Replace(".", ""), out cuerpo);

            string digito = partes[1];

            return (cuerpo, digito);
        }
        public async Task<Persona> PutPersonas(Guid id, DTOPersonasPost body)
        {

            var personaExistente = await _context.Persona.FindAsync(id);
            if (personaExistente == null)
            {
                throw new Exception("La persona no existe en la Base de datos.");
            }
            // Verificar si el email ya existe en la base de datos
            if (_context.Persona.Any(p => p.Email == body.Email))
            {
                throw new Exception("El email ya existe en la base de datos.");
            }

            // Verificar si el teléfono ya existe en la base de datos
            if (_context.Persona.Any(p => p.Telefono == body.Telefono))
            {
                throw new Exception("El teléfono ya existe en la base de datos.");
            }

            Guid nuevoGuid = Guid.NewGuid();
            while (_context.Persona.Any(p => p.Id == nuevoGuid))
            {
                nuevoGuid = Guid.NewGuid();
            }

            personaExistente.Nombres = body.Nombres;
            personaExistente.ApellidoMaterno = body.ApellidoMaterno;
            personaExistente.ApellidoPaterno = body.ApellidoPaterno;
            personaExistente.CiudadCodigo = body.CiudadCodigo;
            personaExistente.ComunaCodigo = body.ComunaCodigo;
            personaExistente.RegionCodigo = body.RegionCodigo;
            personaExistente.Email = body.Email;
            personaExistente.Telefono = body.Telefono;
            personaExistente.Direccion = body.Direccion;
            personaExistente.Observaciones = body.Observaciones;
            personaExistente.FechaNacimiento = body.FechaNacimiento;
            personaExistente.SexoCodigo = body.SexoCodigo;


            await _context.SaveChangesAsync();


            return personaExistente;
        }
        public async Task<Persona> DeletePersonas(Guid id)
        {
            // Buscar la persona por su ID
            var persona = await _context.Persona.FindAsync(id);
            if (persona == null)
            {
                throw new Exception("La persona no existe en la Base de datos.");
            }


            _context.Persona.Remove(persona);
            await _context.SaveChangesAsync();

            return persona;
        }


    }
}
