using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int Rol { get; set; }

    public virtual ICollection<Pqr> Pqrs { get; set; } = new List<Pqr>();

    public virtual Rol? RolNavigation { get; set; }

    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
