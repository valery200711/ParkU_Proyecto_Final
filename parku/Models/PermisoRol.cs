using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class PermisoRol
{
    public int Id { get; set; }

    public int Rol { get; set; }

    public int Permiso { get; set; }

    public virtual Permiso? PermisoNavigation { get; set; } 

    public virtual Rol? RolNavigation { get; set; }
}
