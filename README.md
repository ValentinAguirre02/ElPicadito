# Sistema de Reservas de Canchas

Sistema fullstack para la gestión de reservas de canchas deportivas de un complejo. Permite a los clientes consultar disponibilidad y reservar turnos de forma autónoma, y al personal del complejo (Admin/Empleado) administrar canchas y reservas.

> 🚧 Proyecto en desarrollo — actualmente en etapa de implementación del backend.

## Problema

Los complejos deportivos que alquilan canchas gestionan sus reservas de forma manual (teléfono, WhatsApp, cuadernos), lo que genera errores de superposición de horarios, pérdida de información y demoras en la atención. Este sistema digitaliza y centraliza esa gestión.

## Roles

| Rol | Descripción |
|---|---|
| **Admin (Dueño)** | Control total: gestión de canchas, reservas y empleados. |
| **Empleado** | Gestiona reservas (crear, editar), no administra canchas. |
| **Cliente** | Consulta disponibilidad, reserva canchas y administra sus propias reservas. |

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Backend / API | C# / ASP.NET Core |
| Arquitectura | Clean Architecture (Domain, Application, Infrastructure, API) |
| ORM | Entity Framework Core |
| Base de datos | SQLite (desarrollo) |
| Autenticación | JWT |
| Frontend | React + Vite |
| Control de versiones | Git / GitHub |

## Estructura del repositorio

```
/backend        → Solución .NET (Clean Architecture)
  /Domain        → Entidades del dominio (Usuario, Cancha, Reserva)
  /Application   → Casos de uso, DTOs, interfaces de repositorios
  /Infrastructure → EF Core, repositorios, servicios externos
  /Api           → Controllers, middlewares, configuración

/frontend       → Aplicación React (Vite)

/docs           → Documentación del proyecto (alcance, modelado, diagramas)
```

## Funcionalidades del MVP

**Cliente**
- Registro / Login
- Listar y filtrar canchas por tamaño (5/6/7/9/11)
- Ver disponibilidad horaria
- Reservar un turno
- Ver y cancelar sus propias reservas

**Admin**
- Gestión de canchas (crear/editar/dar de baja)
- Ver y cancelar todas las reservas del complejo
- Gestión de cuentas de empleados

**Empleado**
- Crear y editar reservas (ej: reservas por teléfono)
- Ver todas las reservas del complejo

## Reglas de negocio clave

- No se permite reservar un turno ya ocupado (validación de solapamiento).
- No se permite reservar fuera del horario de apertura/cierre de la cancha.
- La duración de la reserva debe respetar la duración de turno configurada.
- Un cliente solo puede cancelar sus propias reservas.

## Cómo levantar el proyecto localmente

### Backend
```bash
cd backend
dotnet restore
dotnet ef database update --project Infrastructure --startup-project Api
dotnet run --project Api
```

### Frontend
```bash
cd frontend
npm install
npm run dev
```

## Documentación

El detalle completo de alcance, modelado de dominio, diccionario de datos y diseño de base de datos está en [`/docs`](./docs).

## Autor

Valentin — Tecnicatura Universitaria en Programación, UTN Rosario.
