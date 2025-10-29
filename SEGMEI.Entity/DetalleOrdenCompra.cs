using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class DetalleOrdenCompra
{
    public int IdDetalleOrden { get; set; }

    public int? IdOrdenCompra { get; set; }

    public int? IdInventario { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public decimal? Total { get; set; }

    public virtual Inventario? IdInventarioNavigation { get; set; }

    public virtual OrdenCompra? IdOrdenCompraNavigation { get; set; }
}
