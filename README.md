# DientesLimpios

Sistema de gestión para consultorio dental desarrollado con **ASP.NET Core** siguiendo principios de **Arquitectura Limpia** y **SOLID**.

## Tecnologías

- **C# / .NET** — Backend
- **ASP.NET Core Web API** — Capa de presentación
- **Entity Framework Core** — ORM
- **SQL Server** — Base de datos
- **JWT** — Autenticación y autorización
- **MediatR** — Patrón CQRS
- **xUnit / MSTest** — Pruebas unitarias

## Arquitectura

```
DientesLimpios/
├── DientesLimpios.API          # Controladores, DTOs, Middlewares
├── DientesLimpios.Aplicacion   # Casos de uso, Contratos, CQRS
├── DientesLimpios.Dominio      # Entidades, Objetos de Valor, Enums
├── DientesLimpios.Persistencia # Repositorios, Migraciones, DbContext
├── DientesLimpios.Identidad    # Autenticación JWT, Gestión de usuarios
├── DientesLimpios.Infrestructura # Servicios externos (Email)
└── DientesLimpios.Pruebas      # Pruebas unitarias
```

## Funcionalidades

- Gestión de pacientes
- Gestión de dentistas y consultorios
- Agendamiento de citas
- Autenticación y autorización con JWT
- Notificaciones por email
- Pruebas unitarias

## Configuración

1. Clona el repositorio
2. Crea `appsettings.Development.json` con tu cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DientesLimpiosConnectionString": "Server=localhost\\SQLEXPRESS;Database=DientesLimpiosDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

3. Ejecuta las migraciones:

```bash
dotnet ef database update
```

4. Corre el proyecto:

```bash
dotnet run --project DientesLimpios.API
```

## Autor

**Angel Morales Ventura** — Estudiante de TI | Backend Developer  
[LinkedIn](https://www.linkedin.com/in/angelmorales-ventura-7a120a33) · [GitHub](https://github.com/originalangelmvv)
