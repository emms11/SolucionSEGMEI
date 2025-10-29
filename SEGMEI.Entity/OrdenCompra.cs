using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class OrdenCompra
{
    public int IdOrdenCompra { get; set; }

    public int? IdCotizacion { get; set; }

    public string? NumeroOrden { get; set; }

    public DateTime? FechaOrden { get; set; }

    public int? AprobadoPor { get; set; }

    public string? Estado { get; set; }

    public virtual Usuario? AprobadoPorNavigation { get; set; }

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompras { get; set; } = new List<DetalleOrdenCompra>();

    public virtual Cotizacion? IdCotizacionNavigation { get; set; }
}
