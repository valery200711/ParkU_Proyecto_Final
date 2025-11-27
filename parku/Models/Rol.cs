using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Rol
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<PermisoRol> PermisoRols { get; set; } = new List<PermisoRol>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
