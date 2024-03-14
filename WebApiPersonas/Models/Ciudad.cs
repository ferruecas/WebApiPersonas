using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApiPersonas.Models;

public partial class Ciudad
{
    public short RegionCodigo { get; set; }

    [Key]
    public short Codigo { get; set; }

    public string Nombre { get; set; } = null!;

}
