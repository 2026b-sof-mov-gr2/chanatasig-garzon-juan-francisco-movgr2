using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class RegistroPage : ContentPage
{
    public RegistroPage()
    {
        InitializeComponent();
    }

    private void OnVerClave(object? sender, TappedEventArgs e)
        => ClaveEntry.IsPassword = !ClaveEntry.IsPassword;

    private void OnVerClave2(object? sender, TappedEventArgs e)
        => Clave2Entry.IsPassword = !Clave2Entry.IsPassword;

    // Muestra "Las contraseñas coinciden" mientras las dos cajas sean iguales
    private void OnClaveCambiada(object? sender, TextChangedEventArgs e)
    {
        string c1 = ClaveEntry.Text ?? "";
        string c2 = Clave2Entry.Text ?? "";
        AvisoCoinciden.IsVisible = c2.Length > 0 && c1 == c2;
    }

    // Devuelve el mensaje del primer error, o null si todo está correcto
    private string? Validar()
    {
        string nombre = NombreEntry.Text?.Trim() ?? "";
        string correo = CorreoEntry.Text?.Trim() ?? "";
        string clave = ClaveEntry.Text ?? "";
        string clave2 = Clave2Entry.Text ?? "";

        if (nombre == "")
            return "Escribe tu nombre completo.";
        if (!AuthService.CorreoValido(correo))
            return $"Usa tu correo institucional ({AuthService.DominioInstitucional}).";
        if (clave.Length < 8)
            return "La contraseña debe tener al menos 8 caracteres.";
        if (clave != clave2)
            return "Las contraseñas no coinciden.";
        if (!TerminosCheck.IsChecked)
            return "Debes aceptar los términos y condiciones.";
        return null;
    }

    // ---------- Registro de usuario (en memoria) ----------
    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        string? error = Validar();

        if (error is null &&
            !AuthService.Instancia.Registrar(
                NombreEntry.Text!.Trim(), CorreoEntry.Text!.Trim(), ClaveEntry.Text!))
        {
            error = "Ya existe una cuenta con ese correo.";
        }

        if (error is not null)
        {
            ErrorLabel.Text = error;
            ErrorLabel.IsVisible = true;
            return;
        }

        ErrorLabel.IsVisible = false;
        await Shell.Current.GoToAsync("//Main/Inicio");
    }

    private async void OnLoginTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}
