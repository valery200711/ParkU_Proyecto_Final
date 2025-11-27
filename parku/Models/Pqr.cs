using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Pqr
{
    public int Id { get; set; }

    public int Usuario { get; set; }

    public string? Descripcion { get; set; }

    public byte? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Usuario? UsuarioNavigation { get; set; }
}
