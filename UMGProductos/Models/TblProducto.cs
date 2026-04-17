using System;
using System.Collections.Generic;

namespace UMGProductos.Models;

public partial class TblProducto
{
    public int IdProducto { get; set; }

    public string? Nombre { get; set; }

    public decimal? Precio { get; set; }

    public int? Cantidad { get; set; }

    public bool? Estado { get; set; }
}
