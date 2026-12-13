# Sistema de Reservas - Gimnasio (C# WinForms + SQL Server)

## 1. Ejecutar el proyecto (10 minutos)

1. **Base de datos:** abre `SQL/GimnasioReservas.sql` en SSMS y ejecútalo completo (F5). Crea la BD `GimnasioReservas`, tablas, procedimientos y datos de prueba.
2. **Cadena de conexión:** en `GymReservas/App.config` cambia `Server=.\SQLEXPRESS` si tu instancia se llama distinto (`.`, `(localdb)\MSSQLLocalDB`, `NOMBRE-PC\SQLEXPRESS`...).
3. **Abrir:** doble clic en `GymReservas/GymReservas.csproj` (Visual Studio 2022; requiere el SDK de .NET 8 con la carga de trabajo "Desarrollo de escritorio con .NET"). Visual Studio restaurará los paquetes NuGet solo (necesita internet la primera vez). Si usas Visual Studio 2019, cambia `net8.0-windows` por `net6.0-windows` en el .csproj... o instala VS 2022.
4. **Correo:** en `App.config` pon las credenciales SMTP. Lo más rápido: cuenta gratis en **Mailtrap** (Email Testing → SMTP Settings) y copia usuario/clave. Si no configuras el correo, la app igual funciona y avisa "la reserva se guardó, pero no se pudo enviar el correo".
5. Presiona **F5**.

## 2. Usuarios de prueba

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | admin@gym.com | Admin123 |
| Cliente | cliente@gym.com | Cliente123 |

## 3. Qué cumple cada requisito

| Requisito | Dónde está |
|---|---|
| Capa de Presentación sin SQL | `UI/Frm*.cs` |
| Capa de Negocio (reglas, roles, correo) | `BL/` |
| Capa de Datos solo con SP y `SqlParameter` tipados | `DAL/Db.cs`, `DAL/Repositorios.cs` |
| Entidades POCO + sesión | `Entities/` |
| Patrón **Repository** | `IUsuarioRepository`, `IServicioRepository`, `IReservaRepository` y sus clases |
| Patrón **Factory** | `RepositoryFactory` |
| Patrón **Singleton** | `Sesion.Instancia` (no mantiene conexión abierta) |
| Hash de contraseñas | `BL/Seguridad.cs` (SHA-256) |
| Roles Administrador / Cliente | `FrmPrincipal` (menú) + verificación en cada BL |
| Sin choques de horario | `sp_RegistrarReserva` / `sp_ModificarReserva` (traslape + `UPDLOCK, HOLDLOCK`) |
| Cancelar = cambiar estado | `sp_ModificarReserva` (no borra el registro) |
| Servicio inactivo no se reserva | `sp_RegistrarReserva` y combo solo con activos |
| No reservar en el pasado | BL y SP |
| Correo al confirmar/reprogramar/cancelar | `BL/CorreoBL.cs` |
| Reportes + indicadores + gráfico | `FrmReportes` + `UI/BarChart.cs` |

Nota: los nombres de columnas van sin tildes (`Contrasena`, `Duracion`, `Descripcion`) para evitar problemas de codificación del archivo .sql.

## 4. IMPORTANTE antes de entregar

Este código se escribió **sin poder compilarlo** (no había .NET disponible). Antes de grabar el video:
1. Presiona **F5** y corrige cualquier error de compilación que aparezca (si aparece alguno, copia el mensaje exacto y se arregla en un minuto).
2. Prueba: login admin, crear servicio, reservar, intentar reservar el mismo horario (debe rechazar), reprogramar, cancelar, ver reportes, login cliente.
3. Al crear el .zip, **borra las carpetas `bin` y `obj`** de `GymReservas/`.

## 5. Guion del video (5 a 7 minutos)

**0:00 – Introducción (30 s)**
"Hola profesor, soy [nombre y matrícula]. Este es mi sistema de reservas para un gimnasio, hecho en C# con Windows Forms y SQL Server."

**0:30 – Arquitectura y base de datos (1 min 30 s)** *(muestra el Explorador de Soluciones y SSMS)*
"El proyecto está dividido en capas: Entidades, Datos, Negocio y Presentación. Los formularios no tienen SQL; llaman a la capa de negocio, y esta a los repositorios, que solo ejecutan procedimientos almacenados con parámetros tipados. Implementé tres patrones: Repository, Factory para crear los repositorios, y Singleton para la sesión del usuario. En la base de datos tengo tres tablas: Usuarios, Servicios y Reservas, con llaves, UNIQUE en el correo y CHECK en rol, estado, precio y duración. Los procedimientos principales son sp_RegistrarReserva, sp_ModificarReserva y sp_ReporteReservas."

**2:00 – Login y rol Administrador (1 min)**
"Entro como administrador. Las contraseñas se guardan con hash SHA-256. El administrador ve todos los módulos." *(recorre Servicios y Usuarios; crea un servicio y un usuario)*

**3:00 – Reservas y validaciones (2 min)**
"Selecciono servicio, cliente, fecha y hora, y reservo. Me confirma y llega el correo." *(muestra Mailtrap)* "Si intento reservar el mismo servicio en un horario que se cruza, el procedimiento almacenado lo rechaza. Tampoco deja reservar en una fecha pasada ni en un servicio inactivo." *(prueba uno de cada)* "Puedo reprogramar y cancelar; cancelar cambia el estado a Cancelada y libera el horario, sin borrar el registro."

**5:00 – Reportes (1 min)**
"En Reportes filtro por fechas, usuario y estado. Veo el total de reservas, las cancelaciones con su porcentaje, los ingresos estimados y el gráfico de barras, que puedo cambiar entre reservas por servicio y por estado."

**6:00 – Rol Cliente y cierre (1 min)**
"Cierro sesión e ingreso como cliente. Solo ve Reservas, solo sus propias reservas y solo los servicios activos. Con esto cumplo los requisitos del proyecto. Muchas gracias."
