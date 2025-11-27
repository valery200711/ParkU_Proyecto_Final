using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Permiso
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<PermisoRol> PermisoRols { get; set; } = new List<PermisoRol>();
}
