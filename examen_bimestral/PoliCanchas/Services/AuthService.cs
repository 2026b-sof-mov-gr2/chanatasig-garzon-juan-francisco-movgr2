using PoliCanchas.Models;

namespace PoliCanchas.Services;

/// <summary>
/// Usuarios y sesión EN MEMORIA. Hay un usuario de prueba y se pueden registrar más
/// mientras la app esté abierta.
/// </summary>
public class AuthService
{
    public static AuthService Instancia { get; } = new();

    public const string DominioInstitucional = "@epn.edu.ec";

    // Credenciales del usuario de prueba (se muestran en la pantalla de Login)
    public const string CorreoDemo = "estudiante@epn.edu.ec";
    public const string ClaveDemo = "epn12345";

    private readonly List<Usuario> _usuarios = new();

    /// <summary>Usuario con la sesión iniciada (null si no hay sesión).</summary>
    public Usuario? UsuarioActual { get; private set; }

    private AuthService()
    {
        _usuarios.Add(new Usuario { Nombre = "Estudiante EPN", Correo = CorreoDemo, Clave = ClaveDemo });
    }

    public static bool CorreoValido(string correo)
        => correo.EndsWith(DominioInstitucional, StringComparison.OrdinalIgnoreCase)
           && correo.Length > DominioInstitucional.Length
           && !correo.Contains(' ');

    /// <summary>Inicia sesión si el correo y la contraseña coinciden con un usuario registrado.</summary>
    public bool IniciarSesion(string correo, string clave)
    {
        var usuario = _usuarios.FirstOrDefault(u =>
            u.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase) && u.Clave == clave);

        UsuarioActual = usuario;
        return usuario is not null;
    }

    /// <summary>Registra un usuario nuevo e inicia sesión. Devuelve false si el correo ya existe.</summary>
    public bool Registrar(string nombre, string correo, string clave)
    {
        if (_usuarios.Any(u => u.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase)))
            return false;

        var usuario = new Usuario { Nombre = nombre.Trim(), Correo = correo.Trim(), Clave = clave };
        _usuarios.Add(usuario);
        UsuarioActual = usuario;
        return true;
    }

    public void CerrarSesion() => UsuarioActual = null;
}
