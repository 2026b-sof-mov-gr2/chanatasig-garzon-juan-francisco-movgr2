# PoliCanchas – proyecto .NET MAUI (solo interfaces)

## Abrir en Visual Studio 2022
1. Descomprime el zip en una carpeta sin espacios, por ejemplo `C:\Proyectos\PoliCanchas_Proyecto`.
2. Haz doble clic en **`PoliCanchas.sln`** (o *Archivo → Abrir → Proyecto o solución*).
3. Si Visual Studio ofrece restaurar paquetes, acepta. La primera vez descarga NuGet, así que necesita internet.
4. En la barra superior elige el emulador de Android (por ejemplo, Pixel 5 – API 34) y presiona ▶.

Requisito: tener instalada la carga de trabajo **"Desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET"** (MAUI). Si la solución pide instalar algo al abrirla, acepta. También se instala desde *Visual Studio Installer → Modificar*.

## Estructura
- `PoliCanchas.sln` y `PoliCanchas/PoliCanchas.csproj` (net9.0-android)
- `Views/` con las 7 páginas (Login, Registro, Inicio, Disponibilidad, Crear, Editar y Perfil); el diálogo de eliminar es una capa dentro de Inicio
- `Resources/Styles/` con la paleta verde, ocre y terracota (sin azul)
- `Resources/Images/` con los íconos SVG
- `Services/FechaHelper.cs` con la fecha y hora actual
- `AppShell.xaml` con la navegación (barra inferior Inicio / Calendario / Perfil)

## Si hay errores de despliegue
- `ADB1000`: reinicia ADB (`taskkill /F /IM adb.exe`) y haz arranque en frío del emulador.
- Errores raros de compilación: borra las carpetas `bin` y `obj` y haz *Recompilar solución*.
- `XA0129` ya está evitado en el `.csproj` con `EmbedAssembliesIntoApk`.
