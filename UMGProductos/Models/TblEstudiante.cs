using System;
using System.Collections.Generic;

namespace UMGProductos.Models;

public partial class TblEstudiante
{
    public int IdEstudiante { get; set; }

    public string NombreEstudiante { get; set; } = null!;

    public string? ApellidoEstudiante { get; set; }

    public int? Edad { get; set; }

    public int IdCarrera { get; set; }

    public virtual TblCarrera IdCarreraNavigation { get; set; } = null!;
}
