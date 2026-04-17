using System;
using System.Collections.Generic;

namespace UMGProductos.Models;

public partial class TblCarrera
{
    public int IdCarrera { get; set; }

    public string? NombreCarrera { get; set; }

    public virtual ICollection<TblEstudiante> TblEstudiantes { get; set; } = new List<TblEstudiante>();
}
