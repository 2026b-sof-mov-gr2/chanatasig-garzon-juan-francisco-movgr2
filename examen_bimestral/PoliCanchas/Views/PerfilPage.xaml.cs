using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FechaHora.Text = $"Ahora: {FechaHelper.Ahora()}";

        // Datos del usuario con la sesión iniciada
        var usuario = AuthService.Instancia.UsuarioActual;
        NombreLabel.Text = usuario?.Nombre ?? "Nombre del usuario";
        CorreoLabel.Text = usuario?.Correo ?? "usuario@epn.edu.ec";
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        AuthService.Instancia.CerrarSesion();
        await Shell.Current.GoToAsync("//Login");
    }
}
