using System;
using System.Collections.Generic;

namespace UMGProductos.Models;

public partial class TblUsuario
{
    public int IdUsuario { get; set; }

    public string NombresUsuario { get; set; } = null!;

    public string? ApellidosUsuario { get; set; }

    public string Usuario { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public bool? Estado { get; set; }
}
