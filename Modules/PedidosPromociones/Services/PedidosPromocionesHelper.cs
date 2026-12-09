using Backend.Data;
using Backend.Modules.PedidosPromociones.DTOs;
using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PedidosPromociones.Services;

internal static class PedidosPromocionesHelper
{
    public static (bool Valida, string? MensajeError) ValidarPromocionParaUso(
        Promocion promo,
        decimal montoBase,
        long? tiendaIdObjetivo,
        DateTime ahoraUtc)
    {
        if (!promo.Activa)
            return (false, $"La promoción '{promo.Nombre}' está desactivada.");

        if (ahoraUtc < promo.FechaInicio || ahoraUtc > promo.FechaFin)
            return (false, $"La promoción '{promo.Nombre}' no se encuentra vigente.");

        if (promo.UsosMaximos.HasValue && promo.UsosActuales >= promo.UsosMaximos.Value)
            return (false, $"La promoción '{promo.Nombre}' alcanzó su límite máximo de usos.");

        if (tiendaIdObjetivo.HasValue)
        {
            if (promo.TiendaId.HasValue && promo.TiendaId.Value != tiendaIdObjetivo.Value)
                return (false, $"La promoción '{promo.Nombre}' pertenece a otra tienda y no puede aplicarse a la tienda {tiendaIdObjetivo.Value}.");
        }
        else if (promo.TiendaId.HasValue)
        {
            return (false, $"La promoción '{promo.Nombre}' es exclusiva de la tienda {promo.TiendaId.Value} y no puede aplicarse como promoción global.");
        }

        if (promo.MontoMinimoCompra.HasValue && montoBase < promo.MontoMinimoCompra.Value)
            return (false, $"El monto mínimo de compra para '{promo.Nombre}' es {promo.MontoMinimoCompra.Value:0.00}.");

        return (true, null);
    }

    public static decimal CalcularDescuentoPromocion(Promocion promo, decimal subtotal, decimal costoEnvio)
    {
        var descuento = promo.TipoDescuento switch
        {
            "PORCENTAJE" => Math.Round(subtotal * (promo.ValorDescuento / 100m), 2, MidpointRounding.AwayFromZero),
            "MONTO_FIJO" => promo.ValorDescuento,
            "ENVIO_GRATIS" => costoEnvio,
            _ => 0.00m
        };

        var tope = promo.TipoDescuento == "ENVIO_GRATIS" ? costoEnvio : subtotal;
        return Math.Clamp(descuento, 0.00m, Math.Max(0.00m, tope));
    }

    public static (bool Valido, string? MensajeError, PedidoDetalle? Detalle) ConstruirDetalle(CrearDetalleItemDto item)
    {
        if (string.IsNullOrWhiteSpace(item.NombreProducto))
            return (false, "El nombre del producto es obligatorio.", null);

        if (string.IsNullOrWhiteSpace(item.Sku))
            return (false, "El SKU del producto es obligatorio.", null);

        if (item.Cantidad <= 0)
            return (false, $"La cantidad para SKU '{item.Sku}' debe ser mayor que cero.", null);

        if (item.PrecioUnitario < 0)
            return (false, $"El precio unitario para SKU '{item.Sku}' no puede ser negativo.", null);

        if (item.DescuentoLinea < 0 || item.ImpuestoLinea < 0)
            return (false, $"Los descuentos e impuestos de línea para SKU '{item.Sku}' no pueden ser negativos.", null);

        var bruto = Math.Round(item.Cantidad * item.PrecioUnitario, 2, MidpointRounding.AwayFromZero);
        if (item.DescuentoLinea > bruto)
            return (false, $"El descuento de línea para SKU '{item.Sku}' no puede superar el importe bruto.", null);

        var subtotalLinea = Math.Round(bruto - item.DescuentoLinea, 2, MidpointRounding.AwayFromZero);

        var detalle = new PedidoDetalle
        {
            VarianteId = item.VarianteId,
            AlmacenId = item.AlmacenId,
            NombreProducto = item.NombreProducto.Trim(),
            Sku = item.Sku.Trim(),
            Cantidad = item.Cantidad,
            PrecioUnitario = item.PrecioUnitario,
            DescuentoLinea = item.DescuentoLinea,
            ImpuestoLinea = item.ImpuestoLinea,
            SubtotalLinea = subtotalLinea
        };

        return (true, null, detalle);
    }

    public static void RecalcularMontosSubpedido(PedidoEmpresa subpedido)
    {
        subpedido.Subtotal = subpedido.Detalles.Sum(d => d.SubtotalLinea);
        subpedido.Impuestos = subpedido.Detalles.Sum(d => d.ImpuestoLinea);

        var baseConEnvio = Math.Max(0.00m, subpedido.Subtotal - subpedido.Descuento) + subpedido.CostoEnvio;
        subpedido.TotalSubpedido = Math.Round(baseConEnvio + subpedido.Impuestos, 2, MidpointRounding.AwayFromZero);

        // Comisión aplicada sobre la base neta de productos (subtotal - descuento)
        var baseComision = Math.Max(0.00m, subpedido.Subtotal - subpedido.Descuento);
        subpedido.MontoComision = Math.Round(baseComision * (subpedido.PorcentajeComisionAplicado / 100m), 2, MidpointRounding.AwayFromZero);
        subpedido.MontoNetoEmpresa = Math.Round(subpedido.TotalSubpedido - subpedido.MontoComision, 2, MidpointRounding.AwayFromZero);
    }

    public static async Task<bool> TryIncrementarUsoPromocionAsync(
        AppDbContext context,
        long promocionId,
        DateTime ahoraUtc,
        CancellationToken cancellationToken)
    {
        var filasAfectadas = await context.Promociones
            .Where(p => p.PromocionId == promocionId
                && p.Activa
                && p.FechaInicio <= ahoraUtc
                && p.FechaFin >= ahoraUtc
                && (!p.UsosMaximos.HasValue || p.UsosActuales < p.UsosMaximos.Value))
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(p => p.UsosActuales, p => p.UsosActuales + 1),
                cancellationToken);

        return filasAfectadas == 1;
    }
}
