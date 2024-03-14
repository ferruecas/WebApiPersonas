using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApiPersonas.Models;

public partial class Sexo
{
    [Key]
    public short Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public string Letra { get; set; } = null!;
}
