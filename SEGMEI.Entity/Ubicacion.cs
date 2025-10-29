using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Ubicacion
{
    public int IdUbicacion { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public bool? EsActivo { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
}
