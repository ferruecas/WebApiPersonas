using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApiPersonas.Models;

public partial class Comuna
{
    public short RegionCodigo { get; set; }

    public short CiudadCodigo { get; set; }

    [Key]
    public short Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public int CodigoPostal { get; set; }

    public int CodigoLibroClaseElectronico { get; set; }

}
