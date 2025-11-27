using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Celdum
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int Parqueadero { get; set; }

    public bool? Estado { get; set; }

    public virtual ICollection<CeldaParqueo> CeldaParqueos { get; set; } = new List<CeldaParqueo>();

    public virtual ICollection<IngresoSalidum> IngresoSalida { get; set; } = new List<IngresoSalidum>();

    public virtual Parqueadero? ParqueaderoNavigation { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
