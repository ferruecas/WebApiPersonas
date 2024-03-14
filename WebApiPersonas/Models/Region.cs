using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApiPersonas.Models;

public partial class Region
{
    [Key]
    public short Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public string NombreOficial { get; set; } = null!;

    public int CodigoLibroClaseElectronico { get; set; }

}
