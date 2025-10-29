using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Mantenimiento
{
    public int IdMantenimiento { get; set; }

    public int? IdAsignacion { get; set; }

    public string? AccionesRealizadas { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaEjecucion { get; set; }

    public bool? ConfirmadoPorUsuario { get; set; }

    public bool? ValidadoPorSupervisor { get; set; }

    public virtual Asignacion? IdAsignacionNavigation { get; set; }
}
