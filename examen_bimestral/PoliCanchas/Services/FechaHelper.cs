using System.Globalization;

namespace PoliCanchas.Services;

/// <summary>Fecha y hora actual con el formato de las pantallas: "Mar 10 nov 2026 · 11:19".</summary>
public static class FechaHelper
{
    private static readonly CultureInfo Es = new("es-EC");

    public static string Ahora()
    {
        var texto = DateTime.Now.ToString("ddd d MMM yyyy · HH:mm", Es).Replace(".", "");
        return char.ToUpper(texto[0], Es) + texto[1..];
    }

    // DatePicker.Date y TimePicker.Time son anulables en .NET 9: estos métodos funcionan en ambos casos.
    public static DateTime ComoFecha(object? valor) => valor is DateTime d ? d : DateTime.Today;

    public static TimeSpan ComoHora(object? valor) => valor is TimeSpan t ? t : TimeSpan.Zero;
}
