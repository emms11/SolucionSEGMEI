using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Equipo
{
    public int IdEquipo { get; set; }

    public string? CodigoInventario { get; set; }

    public string? Nombre { get; set; }

    public string? Tipo { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public string? Serie { get; set; }

    public int? IdUbicacion { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaAdquisicion { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Ubicacion? IdUbicacionNavigation { get; set; }

    public virtual ICollection<Solicitud> Solicituds { get; set; } = new List<Solicitud>();
}
