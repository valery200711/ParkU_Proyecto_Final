using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Parqueadero
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool? Estado { get; set; }

    public virtual ICollection<Celdum> Celda { get; set; } = new List<Celdum>();
}
