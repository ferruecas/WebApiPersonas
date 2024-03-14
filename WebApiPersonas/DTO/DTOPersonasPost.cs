using WebApiPersonas.Models;

namespace WebApiPersonas.DTO
{
    public class DTOPersonasPost
    {       
        public string? Run { get; set; }

        public string Nombres { get; set; } = null!;

        public string ApellidoPaterno { get; set; } = null!;

        public string? ApellidoMaterno { get; set; }

        public string? Email { get; set; }

        public short SexoCodigo { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        public short? RegionCodigo { get; set; } = 0;

        public short? CiudadCodigo { get; set; } = 0;

        public short? ComunaCodigo { get; set; } = 0;

        public string? Direccion { get; set; }

        public int? Telefono { get; set; }

        public string? Observaciones { get; set; }

    }
}
