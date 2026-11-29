using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        DemoLabel.Text = $"{AuthService.CorreoDemo}  ·  {AuthService.ClaveDemo}";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FechaHora.Text = FechaHelper.Ahora();

        // Al volver (por ejemplo tras cerrar sesión) los campos quedan limpios
        ClaveEntry.Text = "";
        ErrorLabel.IsVisible = false;
    }

    private void OnVerClave(object? sender, TappedEventArgs e)
        => ClaveEntry.IsPassword = !ClaveEntry.IsPassword;

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        string correo = CorreoEntry.Text?.Trim() ?? "";
        string clave = ClaveEntry.Text ?? "";

        if (correo == "" || clave == "")
        {
            MostrarError("Ingresa tu correo y tu contraseña.");
            return;
        }

        if (!AuthService.Instancia.IniciarSesion(correo, clave))
        {
            MostrarError("Correo o contraseña incorrectos.");
            return;
        }

        ErrorLabel.IsVisible = false;
        await Shell.Current.GoToAsync("//Main/Inicio");
    }

    private async void OnRegistroTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("Registro");

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
