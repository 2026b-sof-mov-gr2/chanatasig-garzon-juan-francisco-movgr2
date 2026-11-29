# PoliCanchas – CRUD funcional en memoria (.NET MAUI)

## Abrir y ejecutar
1. Extrae el zip en una carpeta y abre **`PoliCanchas.sln`** en Visual Studio 2022.
2. Elige el emulador de Android y presiona ▶. La app abre en Login.
   **Usuario de prueba:** `estudiante@epn.edu.ec` · contraseña `epn12345` (también se muestra en la pantalla de Login).
3. Si aparece el error de rutas largas (MAX_PATH), deja `Directory.Build.props` junto a la `.sln`, borra `bin` y `obj` y recompila.

## Usuarios (en memoria)
- **Login** valida correo y contraseña contra los usuarios registrados; si no coinciden muestra un mensaje de error.
- **Registro** crea un usuario nuevo y valida: nombre, correo institucional `@epn.edu.ec`, contraseña de al menos 8 caracteres, confirmación igual, términos aceptados y correo no repetido.
- El nombre del usuario aparece en el saludo de Inicio y en Perfil. **Cerrar sesión** vuelve al Login.
- Código: `Models/Usuario.cs`, `Services/AuthService.cs`, `Views/LoginPage` y `Views/RegistroPage`.

## Qué hace el CRUD
Las reservas viven en una lista en memoria. Al cerrar la app se pierden y vuelven los 3 datos de ejemplo.

| Operación | Cómo se usa | Dónde está el código |
|---|---|---|
| **Create** | Botón **+** en Inicio → llenar cancha y nombre → *Crear reserva* | `Views/CrearReservaPage.xaml(.cs)` → `ReservaService.Crear` |
| **Read** | Lista de reservas en Inicio, con contador, estado por colores y **filtros** (búsqueda por texto y por estado) | `Views/InicioPage.xaml` (CollectionView) → `ReservaService.Reservas` |
| **Update** | Tocar una reserva → editar → *Guardar cambios* | `Views/EditarReservaPage.xaml(.cs)` → `ReservaService.Actualizar` |
| **Delete** | Botón **Eliminar** → confirmar. El aviso inferior permite **Deshacer** durante 4 s | `Views/InicioPage.xaml.cs` → `ReservaService.Eliminar` / `Restaurar` |

Filtros de Inicio (`Views/InicioPage.xaml.cs`, método `Refrescar`):
- Búsqueda por texto: coincide con el nombre de la cancha o con el solicitante.
- Chips por estado: Todas · Disponible · Reservada · Ocupada. Se combinan con la búsqueda.
- El título muestra "Reservas (X de Y)" cuando hay un filtro activo, y "Sin resultados" si nada coincide.

Validaciones:
- *Crear reserva* queda deshabilitado hasta elegir cancha y escribir el nombre.
- No se permite una reserva con la misma cancha, fecha y hora que otra (mensaje de horario no disponible).
- La fecha mínima al crear es hoy.
- Si la lista queda vacía se muestra "No hay reservas".

## Archivos nuevos o modificados respecto al taller 05
- `Models/Reserva.cs`: entidad (Id, Cancha, Solicitante, Fecha, Hora, Estado) y propiedades de presentación.
- `Services/ReservaService.cs`: almacén en memoria (singleton con `ObservableCollection<Reserva>`).
- `Models/Usuario.cs` y `Services/AuthService.cs`: usuarios y sesión en memoria.
- `Services/FechaHelper.cs`: fecha y hora actual y conversión de los pickers.
- `Views/InicioPage`, `CrearReservaPage` y `EditarReservaPage`: ahora enlazadas a los datos.
- `Views/DisponibilidadPage`: el botón **Reservar** abre el formulario de crear.

## Conceptos MAUI que aparecen (por si te preguntan)
- `ObservableCollection` + `CollectionView` + `{Binding}`: la lista se actualiza sola al agregar, editar o eliminar.
- `DataTemplate` con `x:DataType`: cómo se dibuja cada reserva.
- Shell: `Routing.RegisterRoute` y `GoToAsync`; el objeto viaja a Editar con un diccionario y `[QueryProperty]`.
- Layouts: `Grid`, `VerticalStackLayout`, `HorizontalStackLayout`, `ScrollView`, `Border`.
