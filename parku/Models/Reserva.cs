using System;
using System.Collections.Generic;

namespace parku.Models;

public partial class Reserva
{
    public int Id { get; set; }

    public int Vehiculo { get; set; }

    public int Celda { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime FechaHoraReserva { get; set; }

    public byte? Estado { get; set; }

    public virtual Celdum? CeldaNavigation { get; set; } 

    public virtual Vehiculo? VehiculoNavigation { get; set; } 
}
