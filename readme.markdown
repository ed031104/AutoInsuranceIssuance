# AutoInsuranceIssuance

API para gestionar la emisión de seguros de automóvil. La solución está separada en proyectos por responsabilidad: dominio, casos de uso, infraestructura y punto de entrada HTTP.

## Estructura

- **AutoInsuranceIssuance/**: aplicación ASP.NET Core. `Program.cs` configura y arranca la API; `appsettings*.json` contiene la configuración; `Utils/DependecyInjection.cs` agrupa el registro de dependencias de la aplicación web.
- **AutoInsuranceIssuance.Domain/**: modelo central del negocio. `Entities/` contiene entidades como `Customer`, `Vehicle`, `Policy` y `Coverage`; también aloja excepciones de dominio.
- **AutoInsuranceIssuance.Application/**: funcionalidades y casos de uso, organizados por áreas (`Customer`, `Policies`, `Vehicle`), además de abstracciones para servicios y persistencia.
- **AutoInsuranceIssuance.Infrastructure/**: implementaciones técnicas, como persistencia, servicios y opciones de configuración. Aquí se configura la integración con la base de datos.
- **AutoInsuranceIssuance.sln**: solución que reúne los proyectos.

## Requisitos

- El SDK de .NET indicado por `global.json`.
- Una instancia de base de datos compatible con la configuración del proyecto.
- La cadena de conexión configurada en `AutoInsuranceIssuance/appsettings.Development.json` o mediante configuración de entorno. (para modo de prueba se deja apuntando al localhost por defecto, en otros ambientes se considera usar secrets).

## Ejecutar

Desde la raíz del repositorio:

```bash
dotnet restore AutoInsuranceIssuance.sln
dotnet build AutoInsuranceIssuance.sln
dotnet run --project AutoInsuranceIssuance/AutoInsuranceIssuance.csproj

La URL y el perfil de lanzamiento se definen en `AutoInsuranceIssuance/Properties/launchSettings.json`; al arrancar, la consola también muestra las direcciones activas. La API puede probarse con Swagger si está habilitado en el entorno o con `AutoInsuranceIssuance/AutoInsuranceIssuance.http`.

## Base de datos y migraciones

Antes de usar la API, configura la cadena de conexión y aplica las migraciones de Entity Framework Core para crear o actualizar el esquema. Las migraciones deben ejecutarse desde la raíz de la solución. Si todavía no hay una migración inicial, créala primero:

```bash
dotnet ef migrations add InitialCreate --project AutoInsuranceIssuance.Infrastructure/AutoInsuranceIssuance.Infrastructure.csproj --startup-project AutoInsuranceIssuance/AutoInsuranceIssuance.csproj
```

Aplica las migraciones a la base de datos:

```bash
dotnet ef database update --project AutoInsuranceIssuance.Infrastructure/AutoInsuranceIssuance.Infrastructure.csproj --startup-project AutoInsuranceIssuance/AutoInsuranceIssuance.csproj
```

### Instalar `dotnet-ef` si no está disponible

Comprueba primero si está instalado:

```bash
dotnet ef --version
```

Si el comando no existe, instala la herramienta global:

```bash
dotnet tool install --global dotnet-ef
```

Si ya estaba instalada, actualízala:

```bash
dotnet tool update --global dotnet-ef
```

Después, abre una terminal nueva (o actualiza el `PATH` para incluir `~/.dotnet/tools` en Linux), verifica de nuevo con `dotnet ef --version` y ejecuta los comandos de migración anteriores. Conviene usar una versión de `dotnet-ef` compatible con la versión de Entity Framework Core referenciada por los proyectos.
```

### Crear migraciones adicionales
```bash
dotnet ef migrations add InitialCreate --project AutoInsuranceIssuance.Infrastructure.csproj --startup-project ../AutoInsuranceIssuance/AutoInsuranceIssuance.csproj --output-dir Persistence/Migrations
```

ejecuta la migración:

```bash
dotnet ef database update --project AutoInsuranceIssuance.Infrastructure.csproj --startup-project ../AutoInsuranceIssuance/AutoInsuranceIssuance.csproj
```