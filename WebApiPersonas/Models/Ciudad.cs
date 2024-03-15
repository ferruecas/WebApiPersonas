using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiPersonas.Models;

public partial class Ciudad
{
    [Key]
    public short RegionCodigo { get; set; }

    [Key]
    public short Codigo { get; set; }

    public string Nombre { get; set; } = null!;

}
