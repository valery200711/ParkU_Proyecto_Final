using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class CeldaParqueo
{
    public int Id { get; set; } 

    public int Vehiculo { get; set; }

    public int Celda { get; set; }

    public virtual Celdum? CeldaNavigation { get; set; }

    public virtual Vehiculo? VehiculoNavigation { get; set; }
}
