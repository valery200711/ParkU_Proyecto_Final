using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Vehiculo
{
    public int Id { get; set; }

    public int? Conductor { get; set; }

    public string? Tipo { get; set; }

    public string Placa { get; set; } = null;

    public string? Marca { get; set; }

    public bool? Estado { get; set; }

    public virtual ICollection<CeldaParqueo> CeldaParqueos { get; set; } = new List<CeldaParqueo>();

    public virtual Usuario? ConductorNavigation { get; set; }

    public virtual ICollection<IngresoSalidum> IngresoSalida { get; set; } = new List<IngresoSalidum>();

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
