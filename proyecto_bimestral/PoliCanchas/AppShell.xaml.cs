using PoliCanchas.Views;

namespace PoliCanchas;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pantallas que se abren "encima" (con flecha de regreso)
        Routing.RegisterRoute("Registro", typeof(RegistroPage));
        Routing.RegisterRoute("CrearReserva", typeof(CrearReservaPage));
        Routing.RegisterRoute("EditarReserva", typeof(EditarReservaPage));
    }
}
