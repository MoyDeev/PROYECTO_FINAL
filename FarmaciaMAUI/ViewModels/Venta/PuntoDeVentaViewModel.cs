using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

// Línea del carrito del punto de venta.
public partial class LineaVenta(ProductoVentaDto producto, int cantidad) : ObservableObject
{
    public ProductoVentaDto Producto { get; } = producto;
    public int IdProducto => Producto.IdProducto;
    public string Nombre => Producto.Nombre;
    public string Presentacion => Producto.Presentacion;
    public decimal PrecioVenta => Producto.PrecioVenta;
    public int ExistenciaVendible => Producto.ExistenciaVendible;

    [ObservableProperty] public partial int Cantidad { get; set; } = cantidad;

    public decimal Subtotal => Cantidad * PrecioVenta;

    partial void OnCantidadChanged(int value) => OnPropertyChanged(nameof(Subtotal));
}

public partial class PuntoDeVentaViewModel(
    IVentaServicio ventaServicio,
    SesionActual sesionActual) : ObservableObject
{
    private List<ProductoVentaDto> todosLosProductos = [];

    [ObservableProperty] public partial bool Ocupado { get; set; }
    [ObservableProperty] public partial bool Cargado { get; set; }
    [ObservableProperty] public partial string Mensaje { get; set; } = string.Empty;
    [ObservableProperty] public partial string TextoBusqueda { get; set; } = string.Empty;
    [ObservableProperty] public partial List<ProductoVentaDto> Productos { get; set; } = [];
    [ObservableProperty] public partial decimal Total { get; set; }
    [ObservableProperty] public partial int Articulos { get; set; }

    // Estado de la ventana emergente de cobro.
    [ObservableProperty] public partial bool CobroVisible { get; set; }
    [ObservableProperty] public partial bool CobroRegistrado { get; set; }
    [ObservableProperty] public partial bool Registrando { get; set; }
    [ObservableProperty] public partial string EfectivoRecibido { get; set; } = string.Empty;
    [ObservableProperty] public partial decimal MontoRecibido { get; set; }
    [ObservableProperty] public partial bool MontoCapturado { get; set; }
    [ObservableProperty] public partial decimal Cambio { get; set; }
    [ObservableProperty] public partial decimal Faltante { get; set; }
    [ObservableProperty] public partial bool PagoSuficiente { get; set; }

    public ObservableCollection<LineaVenta> Carrito { get; } = [];

    public string Cajero => sesionActual.EstaIniciada ? sesionActual.Nombre : "Sin sesión";

    // Estados visibles de la ventana emergente de cobro.
    public bool MostrarCaptura => CobroVisible && !CobroRegistrado;
    public bool MostrarExito => CobroVisible && CobroRegistrado;
    public bool MostrarCambio => MontoCapturado && PagoSuficiente;
    public bool MostrarFaltante => MontoCapturado && !PagoSuficiente;
    public bool PuedeRegistrar => PagoSuficiente && !Registrando;
    public bool HayMensaje => !string.IsNullOrWhiteSpace(Mensaje);

    partial void OnTextoBusquedaChanged(string value) => FiltrarProductos();

    partial void OnEfectivoRecibidoChanged(string value) => CalcularCambio();

    partial void OnTotalChanged(decimal value)
    {
        if (!CobroRegistrado)
        {
            CalcularCambio();
        }
    }

    partial void OnCobroVisibleChanged(bool value) => NotificarEstadosCobro();

    partial void OnCobroRegistradoChanged(bool value) => NotificarEstadosCobro();

    partial void OnMontoCapturadoChanged(bool value) => NotificarEstadosCobro();

    partial void OnPagoSuficienteChanged(bool value) => NotificarEstadosCobro();

    partial void OnRegistrandoChanged(bool value) => OnPropertyChanged(nameof(PuedeRegistrar));

    partial void OnMensajeChanged(string value) => OnPropertyChanged(nameof(HayMensaje));

    // Refresca los estados derivados de la ventana de cobro.
    private void NotificarEstadosCobro()
    {
        OnPropertyChanged(nameof(MostrarCaptura));
        OnPropertyChanged(nameof(MostrarExito));
        OnPropertyChanged(nameof(MostrarCambio));
        OnPropertyChanged(nameof(MostrarFaltante));
        OnPropertyChanged(nameof(PuedeRegistrar));
    }

    // Carga el catálogo vendible al entrar al punto de venta.
    [RelayCommand]
    private async Task Cargar()
    {
        if (Ocupado)
        {
            return;
        }

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            todosLosProductos = await ventaServicio.ObtenerProductos();
            FiltrarProductos();
            Cargado = true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Mensaje = $"No se pudo cargar el catálogo. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Agrega un producto al carrito o incrementa su cantidad.
    public void AgregarProducto(ProductoVentaDto producto)
    {
        if (Ocupado)
        {
            return;
        }

        if (producto.ExistenciaVendible <= 0)
        {
            Mensaje = $"'{producto.Nombre}' no tiene existencia vendible.";
            return;
        }

        var linea = Carrito.FirstOrDefault(item => item.IdProducto == producto.IdProducto);

        if (linea is null)
        {
            Carrito.Add(new LineaVenta(producto, 1));
        }
        else if (linea.Cantidad < linea.ExistenciaVendible)
        {
            linea.Cantidad++;
        }
        else
        {
            Mensaje = $"No hay más existencia de '{producto.Nombre}'.";
            return;
        }

        Mensaje = string.Empty;
        Recalcular();
    }

    // Aumenta la cantidad de una línea sin superar la existencia vendible.
    public void Aumentar(LineaVenta linea)
    {
        if (linea.Cantidad >= linea.ExistenciaVendible)
        {
            Mensaje = $"No hay más existencia de '{linea.Nombre}'.";
            return;
        }

        linea.Cantidad++;
        Mensaje = string.Empty;
        Recalcular();
    }

    // Disminuye la cantidad; si llega a cero se quita del carrito.
    public void Disminuir(LineaVenta linea)
    {
        if (linea.Cantidad > 1)
        {
            linea.Cantidad--;
        }
        else
        {
            Carrito.Remove(linea);
        }

        Mensaje = string.Empty;
        Recalcular();
    }

    public void Quitar(LineaVenta linea)
    {
        Carrito.Remove(linea);
        Mensaje = string.Empty;
        Recalcular();
    }

    [RelayCommand]
    private void Limpiar()
    {
        Carrito.Clear();
        Mensaje = string.Empty;
        Recalcular();
    }

    // Abre la ventana emergente para capturar el efectivo recibido.
    [RelayCommand]
    private void AbrirCobro()
    {
        if (Ocupado || Registrando)
        {
            return;
        }

        if (!sesionActual.EstaIniciada)
        {
            Mensaje = "La sesión terminó. Vuelve a iniciar sesión.";
            return;
        }

        if (Carrito.Count == 0)
        {
            Mensaje = "Agrega al menos un producto a la venta.";
            return;
        }

        Mensaje = string.Empty;
        CobroRegistrado = false;
        EfectivoRecibido = string.Empty;
        CobroVisible = true;
    }

    // Cierra la ventana emergente sin registrar la venta.
    [RelayCommand]
    private void CerrarCobro()
    {
        if (Registrando)
        {
            return;
        }

        CobroRegistrado = false;
        CobroVisible = false;
        EfectivoRecibido = string.Empty;
    }

    // Llena el efectivo con el total exacto de la venta.
    [RelayCommand]
    private void UsarExacto() =>
        EfectivoRecibido = Total.ToString("0.00", CultureInfo.InvariantCulture);

    // Llena el efectivo con el billete o monto elegido.
    [RelayCommand]
    private void UsarMonto(string monto)
    {
        if (decimal.TryParse(monto, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor))
        {
            EfectivoRecibido = valor.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }

    // Registra la venta con el efectivo capturado y muestra el cambio.
    [RelayCommand]
    private async Task ConfirmarCobro()
    {
        if (Registrando)
        {
            return;
        }

        if (!PagoSuficiente)
        {
            Mensaje = "El efectivo recibido no cubre el total de la venta.";
            return;
        }

        if (!sesionActual.EstaIniciada)
        {
            Mensaje = "La sesión terminó. Vuelve a iniciar sesión.";
            CobroVisible = false;
            return;
        }

        if (Carrito.Count == 0)
        {
            Mensaje = "Agrega al menos un producto a la venta.";
            CobroVisible = false;
            return;
        }

        var detalles = Carrito
            .Select(linea => new DetalleVentaEntradaDto(linea.IdProducto, linea.Cantidad))
            .ToList();

        var recibido = MontoRecibido;

        Registrando = true;
        Mensaje = string.Empty;

        try
        {
            var venta = await ventaServicio.RegistrarVenta(
                new RegistrarVentaDto(sesionActual.IdUsuario, detalles));

            // El cambio se calcula con el total que confirmó la API.
            CobroRegistrado = true;
            Cambio = Math.Max(0m, recibido - venta.Total);
            Faltante = 0m;
            Mensaje = $"Venta {venta.IdVenta} registrada.";

            Carrito.Clear();
            Recalcular();

            try
            {
                todosLosProductos = await ventaServicio.ObtenerProductos();
                FiltrarProductos();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                Mensaje += " No se pudo actualizar el catálogo; presiona Actualizar.";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Mensaje = $"No se pudo registrar la venta. {ex.Message}";
        }
        finally
        {
            Registrando = false;
        }
    }

    private void FiltrarProductos()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;

        Productos = texto.Length == 0
            ? todosLosProductos
            : todosLosProductos
                .Where(producto =>
                    producto.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    producto.CodigoBarras.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
    }

    private void Recalcular()
    {
        Total = Carrito.Sum(linea => linea.Subtotal);
        Articulos = Carrito.Sum(linea => linea.Cantidad);
    }

    // Calcula el cambio en vivo mientras el cajero escribe el efectivo.
    private void CalcularCambio()
    {
        if (CobroRegistrado)
        {
            return;
        }

        if (!TryParseMonto(EfectivoRecibido, out var recibido) || recibido <= 0m)
        {
            MontoRecibido = 0m;
            MontoCapturado = false;
            Cambio = 0m;
            Faltante = 0m;
            PagoSuficiente = false;
            return;
        }

        MontoRecibido = recibido;
        MontoCapturado = true;

        if (recibido >= Total)
        {
            Cambio = recibido - Total;
            Faltante = 0m;
            PagoSuficiente = true;
        }
        else
        {
            Cambio = 0m;
            Faltante = Total - recibido;
            PagoSuficiente = false;
        }
    }

    // Acepta montos escritos con punto o coma decimal y separadores de miles.
    private static bool TryParseMonto(string? texto, out decimal monto)
    {
        monto = 0m;

        if (string.IsNullOrWhiteSpace(texto))
        {
            return false;
        }

        var limpio = texto.Trim().Replace("$", string.Empty).Replace(" ", string.Empty);

        if (limpio.Length == 0)
        {
            return false;
        }

        var ultimaComa = limpio.LastIndexOf(',');
        var ultimoPunto = limpio.LastIndexOf('.');

        if (ultimaComa >= 0 && ultimoPunto >= 0)
        {
            // El separador que aparece al final es el decimal; el otro es de miles.
            limpio = ultimaComa > ultimoPunto
                ? limpio.Replace(".", string.Empty).Replace(',', '.')
                : limpio.Replace(",", string.Empty);
        }
        else if (ultimaComa >= 0)
        {
            // Una sola coma se toma como decimal; varias, como separador de miles.
            limpio = limpio.Count(caracter => caracter == ',') == 1
                ? limpio.Replace(',', '.')
                : limpio.Replace(",", string.Empty);
        }

        if (!decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out monto))
        {
            return false;
        }

        monto = Math.Round(monto, 2, MidpointRounding.AwayFromZero);
        return monto >= 0m;
    }

    public static string FormatearMoneda(decimal valor) =>
        valor.ToString("C2", CultureInfo.GetCultureInfo("es-MX"));
}
