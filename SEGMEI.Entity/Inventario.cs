using System;
using System.Collections.Generic;

namespace SEGMEI.Entity;

public partial class Inventario
{
    public int IdInventario { get; set; }

    public string? CodigoRepuesto { get; set; }

    public string? NombreRepuesto { get; set; }

    public string? Descripcion { get; set; }

    public int? Cantidad { get; set; }

    public string? UnidadMedida { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? EsActivo { get; set; }

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompras { get; set; } = new List<DetalleOrdenCompra>();
}
