using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Cotizacion
{
    public int IdCotizacion { get; set; }

    public int? IdUsuarioSolicita { get; set; }

    public string? Descripcion { get; set; }

    public string? Proveedor { get; set; }

    public decimal? MontoEstimado { get; set; }

    public DateTime? FechaSolicitud { get; set; }

    public string? Estado { get; set; }

    public virtual Usuario? IdUsuarioSolicitaNavigation { get; set; }

    public virtual ICollection<OrdenCompra> OrdenCompras { get; set; } = new List<OrdenCompra>();
}
