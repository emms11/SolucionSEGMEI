using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Solicitud
{
    public int IdSolicitud { get; set; }

    public int? IdUsuarioSolicita { get; set; }

    public int? IdEquipo { get; set; }

    public string? TipoMantenimiento { get; set; }

    public string? DescripcionProblema { get; set; }

    public string? Prioridad { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaSolicitud { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public int? IdSupervisorAprobacion { get; set; }

    public virtual ICollection<Asignacion> Asignacions { get; set; } = new List<Asignacion>();

    public virtual Equipo? IdEquipoNavigation { get; set; }

    public virtual Usuario? IdSupervisorAprobacionNavigation { get; set; }

    public virtual Usuario? IdUsuarioSolicitaNavigation { get; set; }
}
