# TaskTrackPro

Sistema de gestión de proyectos y recursos desarrollado con .NET 8 y  Blazor Server, creado por Luca Bafico, Juan Martín López y Ian Matteo en la materia Diseño de Aplicaciones I. Permite la administración de proyectos, tareas, usuarios y recursos con un sistema de roles y notificaciones.

## Características principales

- Gestión de usuarios con autenticación segura (BCrypt)
- Administración de proyectos con sistema de roles (Manager, Líder, Miembros)
- Gestión de tareas y asignación de recursos
- Sistema de notificaciones en tiempo real
- Detección y gestión de conflictos de recursos
- Interfaz web interactiva con Blazor Server

## Tecnologías utilizadas

### Backend
- **.NET 8.0**: Framework principal de desarrollo
- **C#**: Lenguaje de programación
- **Entity Framework Core**: ORM para acceso a datos
- **SQL Server**: Base de datos relacional (Azure SQL Edge en Docker)
- **BCrypt.Net**: Hashing seguro de contraseñas

### Frontend
- **Blazor Server**: Framework para aplicaciones web interactivas
- **Razor Components**: Componentes de UI reutilizables

### Testing
- **xUnit / MSTest**: Framework de testing unitario
- **Entity Framework Core InMemory**: Base de datos en memoria para tests

## Arquitectura del proyecto

El proyecto sigue una **arquitectura en capas** (Clean Architecture) con separación de responsabilidades:

```
Sistema/
├── Dominio/              # Entidades del negocio y lógica de dominio
│   ├── Usuario.cs
│   ├── Proyecto.cs
│   ├── Tarea.cs
│   ├── Recurso.cs
│   ├── AsignacionRecurso.cs
│   ├── Notificacion.cs
│   └── Roles.cs
│
├── Logica/               # Servicios de lógica de negocio
│   ├── UsuarioServicio.cs
│   ├── ProyectoServicio.cs
│   ├── TareaServicio.cs
│   ├── RecursoServicio.cs
│   ├── GestionRecursoServicio.cs
│   ├── NotificacionServicio.cs
│   └── SistemaServicio.cs
│
├── Repositorio/          # Capa de acceso a datos
│   ├── SqlContext.cs
│   ├── UsuarioMemoria.cs
│   ├── ProyectoMemoria.cs
│   ├── RecursoMemoria.cs
│   ├── NotificacionMemoria.cs
│   └── AsignacionRecursoMemoria.cs
│
├── Ejecutable/           # Aplicación web Blazor Server
│   ├── Program.cs
│   └── Components/
│
├── DominioTest/          # Tests del dominio
├── LogicaTest/           # Tests de la lógica
└── RepositorioTest(s)/   # Tests del repositorio
```

### Capas del sistema

1. **Dominio**: Contiene las entidades del negocio con validaciones y reglas de dominio
2. **Lógica**: Implementa los casos de uso y orquesta las operaciones de negocio
3. **Repositorio**: Maneja la persistencia de datos usando Entity Framework Core
4. **Ejecutable**: Capa de presentación con Blazor Server

## Prerrequisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/products/docker-desktop) (para SQL Server)
- [Git](https://git-scm.com/downloads)

## Guía de instalación

### 1. Clonar el repositorio

```bash
git clone https://github.com/luquib02/TaskTrackPro.git
cd TaskTrackPro
```

### 2. Levantar la base de datos con Docker

El proyecto incluye un archivo `docker-compose.yml` para ejecutar SQL Server en un contenedor:

```bash
docker-compose up -d
```

Esto iniciará un contenedor de SQL Server (Azure SQL Edge) con las siguientes credenciales:
- **Server**: localhost:1433
- **Usuario**: sa
- **Contraseña**: Passw1rd
- **Base de datos**: Blazor2

### 3. Restaurar dependencias

```bash
dotnet restore
```

### 4. Aplicar migraciones de base de datos

```bash
cd Ejecutable
dotnet ef database update
```

Si `dotnet ef` no está instalado, instalarlo con:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Ejecutar la aplicación

```bash
cd Ejecutable
dotnet run
```

La aplicación estará disponible en:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001

## Guía de prueba

### Ejecutar tests unitarios

Para ejecutar todos los tests del proyecto:

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests de una capa específica
dotnet test DominioTest/DominioTest.csproj
dotnet test LogicaTest/LogicaTest.csproj
dotnet test RepositorioTest/RepositorioTest.csproj
```

### Verificar la cobertura de tests

```bash
dotnet test /p:CollectCoverage=true
```

## Configuración

### Cadena de conexión

La configuración de la base de datos se encuentra en `Ejecutable/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=Blazor2;User Id=sa;Password=Passw1rd;TrustServerCertificate=true;"
  }
}
```

### Variables de entorno

Para cambiar la configuración en diferentes entornos, editar:
- `appsettings.json` - Configuración general
- `appsettings.Development.json` - Configuración de desarrollo

## Modelo de datos

### Entidades principales

- **Usuario**: Gestión de usuarios con autenticación y roles de sistema
- **Proyecto**: Proyectos con fechas, descripción y sistema de roles
- **Tarea**: Tareas asociadas a proyectos
- **Recurso**: Recursos disponibles para asignar a proyectos
- **AsignacionRecurso**: Asignación de recursos a proyectos con fechas
- **Notificacion**: Sistema de notificaciones para usuarios
- **Roles**: Roles dentro de un proyecto (Manager, Líder, Miembros)

### Sistema de roles

El sistema implementa dos niveles de autorización:
1. **Roles de sistema**: Admin / Usuario regular
2. **Roles de proyecto**: Manager, Líder, Miembros

## Comandos útiles

### Base de datos

```bash
# Crear nueva migración
dotnet ef migrations add NombreMigracion --project Ejecutable

# Actualizar base de datos
dotnet ef database update --project Ejecutable

# Eliminar última migración
dotnet ef migrations remove --project Ejecutable

# Ver migraciones aplicadas
dotnet ef migrations list --project Ejecutable
```

### Docker

```bash
# Iniciar contenedor de SQL Server
docker-compose up -d

# Detener contenedor
docker-compose down

# Ver logs del contenedor
docker-compose logs -f

# Reiniciar contenedor
docker-compose restart
```

### Compilación y publicación

```bash
# Compilar en modo Release
dotnet build --configuration Release

# Publicar aplicación
dotnet publish --configuration Release --output ./publish

# Ejecutar aplicación publicada
cd publish
dotnet Ejecutable.dll
```

## Solución de problemas

### Error de conexión a la base de datos

1. Verificar que el contenedor Docker esté ejecutándose:
   ```bash
   docker ps
   ```

2. Verificar la cadena de conexión en `appsettings.json`

3. Intentar conectar manualmente con SQL Server Management Studio o Azure Data Studio

### Error de migraciones

Si las migraciones no se aplican correctamente:

```bash
# Eliminar la base de datos y recrearla
dotnet ef database drop --project Ejecutable
dotnet ef database update --project Ejecutable
```

### Puerto en uso

Si el puerto 5000 o 5001 está en uso, cambiar el puerto en `Ejecutable/Properties/launchSettings.json`

## Contribuir

1. Crear una rama para tu feature: `git checkout -b feature/NuevaFuncionalidad`
2. Commit de cambios: `git commit -m 'Agregar nueva funcionalidad'`
3. Push a la rama: `git push origin feature/NuevaFuncionalidad`
4. Abrir un Pull Request

## Licencia

Este proyecto es parte de un trabajo académico.

