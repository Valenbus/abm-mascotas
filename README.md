# ABM Mascotas · Programación I

> Resolución de un modelo de parcial de **Programación I** · Tecnicatura Universitaria en Programación, UTN FRC.
>
> **Trabajo individual.**

Aplicación de escritorio para registrar el alta de mascotas en el sistema de una veterinaria.

## Funcionalidades

- Lista de mascotas, con código y nombre, que se carga al abrir el formulario.
- Alta de mascotas, con el combo de especies cargado desde la base de datos.
- Validación de campos y tipos según la definición de las tablas; no se registran mascotas de más de 10 años.
- Confirmación antes de cerrar el formulario.

## Tecnologías

| Capa | Stack |
|---|---|
| Aplicación | C#, Windows Forms (.NET Framework 4.7.2) |
| Base de datos | SQL Server, ADO.NET |

## Cómo ejecutarlo

1. Crear la base de datos con `scriptVeterinariaBD.sql` en una instancia local de SQL Server.
2. Revisar la cadena `cadenaConexion` en `Properties/Resources.resx` (por defecto apunta a `.\SQLEXPRESS`).
3. Abrir `ABMMascotas.sln` en Visual Studio y ejecutar.

La consigna completa está en `EnunciadoMascotas.pdf`.
