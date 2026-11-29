namespace PoliCanchas.Models;

/// <summary>Usuario de la app (se guarda solo en memoria).</summary>
public class Usuario
{
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Clave { get; set; } = "";

    public string PrimerNombre =>
        Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? Nombre;
}
