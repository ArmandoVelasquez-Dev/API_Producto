using System;
using System.Collections.Generic;

namespace UMGProductos.Models;

public partial class TbSolicitudWhatsapp
{
    public int IdSolicitudWhatsapp { get; set; }

    public int? UsuarioId { get; set; }

    public string? Mensaje { get; set; }

    public string? Cliente { get; set; }
}
