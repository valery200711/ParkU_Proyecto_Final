using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class IngresoSalidum
{
    public int Id { get; set; }

    public string Tipo { get; set; } = null!;

    public int Vehiculo { get; set; }

    public int Celda { get; set; }

    public DateTime FechaHora { get; set; }

    public virtual Celdum? CeldaNavigation { get; set; }

    public virtual Vehiculo? VehiculoNavigation { get; set; } 
}
