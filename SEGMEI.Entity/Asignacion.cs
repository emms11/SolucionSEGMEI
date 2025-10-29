using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Asignacion
{
    public int IdAsignacion { get; set; }

    public int? IdSolicitud { get; set; }

    public int? IdTecnico { get; set; }

    public DateTime? FechaAsignacion { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string? Estado { get; set; }

    public virtual Solicitud? IdSolicitudNavigation { get; set; }

    public virtual Usuario? IdTecnicoNavigation { get; set; }

    public virtual ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();
}
