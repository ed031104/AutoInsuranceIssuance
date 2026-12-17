# AutoInsuranceIssuance

API REST en **ASP.NET Core (.NET 9)** para gestionar la emisión y administración de pólizas de seguro automotriz, clientes, vehículos y coberturas. La solución sigue una arquitectura limpia separada por responsabilidades:

- **`AutoInsuranceIssuance/`**: Capa de entrada HTTP (Controllers, Swagger/OpenAPI, configuración y registro de dependencias).
- **`AutoInsuranceIssuance.Application/`**: Casos de uso (`Policies`, `Customer`, `Vehicle`, `Coverage`), DTOs y abstracciones de persistencia.
- **`AutoInsuranceIssuance.Domain/`**: Entidades de negocio (`Policy`, `Customer`, `Vehicle`, `Coverage`) y excepciones de dominio.
- **`AutoInsuranceIssuance.Infrastructure/`**: Persistencia con Entity Framework Core, `AutoInsuranceIssuanceDbContext`, repositorios, configuraciones de tablas y migraciones para **SQL Server**.

---

## Requisitos previos

Dependiendo de cómo decidas ejecutar la API, necesitarás:

- **SQL Server** (obligatorio para ambas modalidades):
  - En modo **Docker**, `compose.yaml` levanta automáticamente una instancia de **SQL Server 2022** (`mcr.microsoft.com/mssql/server:2022-latest`).
  - En modo **Manual**, debes contar con una instancia de **SQL Server** accesible (instalada localmente, en contenedor Docker independiente o remota) y su cadena de conexión configurada.
- **Para ejecución con Docker**: Docker y Docker Compose.
- **Para ejecución manual**:
  - [.NET SDK 9.0](https://dotnet.microsoft.com/) (definido en `global.json`).
  - Herramienta global `dotnet-ef` (para aplicar migraciones manualmente).

---

## Formas de ejecutar la API

### Opción 1: Ejecutar con Docker (Recomendado)

Esta opción levanta tanto la base de datos **SQL Server 2022** como la **API** en contenedores, y **aplica automáticamente las migraciones de Entity Framework Core** al iniciar el contenedor (`ASPNETCORE_ENVIRONMENT=Docker`).

#### Pasos a seguir

1. **Configurar la contraseña de SQL Server en `.env`**
   En la raíz del repositorio, asegúrate de tener un archivo `.env` con la variable `SA_PASSWORD` cumpliendo la política de contraseñas seguras de SQL Server (mínimo 8 caracteres, mayúsculas, minúsculas, números y símbolos):

   ```env
   SA_PASSWORD=TuPasswordSegura@2026
   ```
2. **Construir y levantar los contenedores**
   Desde la raíz del repositorio ejecuta:

   ```bash
   docker compose up --build
   ```

   *(Opcional: agrega `-d` si deseas ejecutarlo en segundo plano).*

   Docker Compose realizará lo siguiente:

   - Levantará `autoinsurance-sqlserver` en el puerto `1433` con el volumen persistente `sqlserver_data` y esperará a que pase el `healthcheck`.
   - Construirá y levantará `autoinsurance-api` en el puerto `8080`, conectándose a `sqlserver,1433` y ejecutando `dbContext.Database.MigrateAsync()` automáticamente.
3. **Verificar que la API está corriendo**Abre tu navegador en Swagger UI (disponible en la ruta raíz):

   - **Swagger UI**: `http://localhost:8080/`
4. **Detener los contenedores**

   ```bash
   docker compose down
   ```

   *(Usa `docker compose down -v` solo si deseas eliminar también el volumen de datos de SQL Server).*

---

### Opción 2: Ejecutar de manera manual (.NET CLI)

Esta opción ejecuta la API directamente en tu máquina usando el SDK de .NET 9 y requiere que tengas **SQL Server** disponible y en ejecución previamente.

#### Pasos a seguir

1. **Asegurar una instancia de SQL Server en ejecución**
   Puedes usar una instalación local de SQL Server, SQL Server Express, o levantar únicamente el contenedor de SQL Server:

   ```bash
   docker compose up -d sqlserver
   ```
2. **Configurar la cadena de conexión**
   Verifica o actualiza `ConnectionStrings:DefaultConnection` en `AutoInsuranceIssuance/appsettings.Development.json` (o mediante variables de entorno / User Secrets) para que apunte a tu instancia de SQL Server:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost,1433;Database=AutoInsuranceIssuanceDb;User Id=sa;Password=TuPasswordSegura@2026;TrustServerCertificate=True;"
   }
   ```
3. **Restaurar dependencias y compilar la solución**
   Desde la raíz del repositorio:

   ```bash
   dotnet restore AutoInsuranceIssuance.sln
   dotnet build AutoInsuranceIssuance.sln
   ```
4. **Instalar `dotnet-ef` (si no lo tienes instalado)**
   Comprueba si está disponible:

   ```bash
   dotnet ef --version
   ```

   Si no existe, instálalo de forma global:

   ```bash
   dotnet tool install --global dotnet-ef
   ```
5. **Aplicar las migraciones a SQL Server**
   En modo manual las migraciones no se ejecutan automáticamente al arrancar, por lo que debes aplicarlas antes de iniciar la API:

   ```bash
   dotnet ef database update --project AutoInsuranceIssuance.Infrastructure/AutoInsuranceIssuance.Infrastructure.csproj --startup-project AutoInsuranceIssuance/AutoInsuranceIssuance.csproj
   ```
6. **Ejecutar la API**

   ```bash
   dotnet run --project AutoInsuranceIssuance/AutoInsuranceIssuance.csproj
   ```

   Según `AutoInsuranceIssuance/Properties/launchSettings.json`, la API quedará disponible en:

   - **HTTP**: `http://localhost:5000/` (Swagger UI en la raíz `/`)
   - **HTTPS** (perfil `https`): `https://localhost:7000/` y `http://localhost:5000/`

   *(Para crear nuevas migraciones en el futuro, ejecuta desde la raíz):*

   ```bash
   dotnet ef migrations add NombreMigracion --project AutoInsuranceIssuance.Infrastructure/AutoInsuranceIssuance.Infrastructure.csproj --startup-project AutoInsuranceIssuance/AutoInsuranceIssuance.csproj --output-dir Persistence/Migrations
   ```

---

## Topología de Endpoints

La API expone sus recursos en formato `application/json`. En caso de error, devuelve respuestas estándar `ProblemDetails` (`400`, `404`, `409`, `422`, `500`).

### Resumen de rutas


| Recurso      | Método  | Ruta                  | Descripción                                      | Códigos de respuesta             |
| :----------- | :------- | :-------------------- | :------------------------------------------------ | :-------------------------------- |
| **Policies** | `POST`   | `/api/policies/issue` | Emite una nueva póliza calculando la prima total | `201`, `400`, `404`, `409`, `422` |
| **Policies** | `GET`    | `/api/Policies`       | Lista todas las pólizas                          | `200`, `404`, `422`, `500`        |
| **Policies** | `GET`    | `/api/Policies/{id}`  | Obtiene una póliza por su ID                     | `200`, `404`, `422`, `500`        |
| **Policies** | `DELETE` | `/api/Policies/{id}`  | Cancela una póliza (`IsActive = false`)          | `200`, `400`, `404`, `422`, `500` |
| **Customer** | `POST`   | `/api/Customer`       | Crea un nuevo cliente                             | `201`, `400`, `500`               |
| **Customer** | `GET`    | `/api/Customer`       | Lista todos los clientes                          | `200`, `404`, `500`               |
| **Customer** | `GET`    | `/api/Customer/{id}`  | Obtiene un cliente por su ID                      | `200`, `400`, `404`, `500`        |
| **Customer** | `DELETE` | `/api/Customer/{id}`  | Elimina un cliente por su ID                      | `204`, `400`, `404`, `500`        |
| **Vehicle**  | `POST`   | `/api/Vehicle`        | Registra un nuevo vehículo                       | `201`, `400`, `500`               |
| **Vehicle**  | `GET`    | `/api/Vehicle`        | Lista todos los vehículos                        | `200`, `404`, `500`               |
| **Vehicle**  | `GET`    | `/api/Vehicle/{id}`   | Obtiene un vehículo por su ID                    | `200`, `400`, `404`, `500`        |
| **Vehicle**  | `DELETE` | `/api/Vehicle/{id}`   | Elimina un vehículo por su ID                    | `204`, `400`, `404`, `500`        |
| **Coverage** | `POST`   | `/api/Coverage`       | Crea una nueva cobertura                          | `201`, `400`, `500`               |
| **Coverage** | `GET`    | `/api/Coverage`       | Lista todas las coberturas                        | `200`, `404`, `500`               |
| **Coverage** | `GET`    | `/api/Coverage/{id}`  | Obtiene una cobertura por su ID                   | `200`, `400`, `404`, `500`        |
| **Coverage** | `DELETE` | `/api/Coverage/{id}`  | Elimina una cobertura por su ID                   | `204`, `400`, `404`, `500`        |

> **Nota**: En `PoliciesController`, el endpoint de emisión usa `[Route("/issue")]`, por lo que su ruta absoluta es `/issue` y no `/api/Policies/issue`.

---

### Tabla de parámetros

#### 1. Parámetros de ruta (`Route`)


| Endpoint                                                | Parámetro | Ubicación | Tipo  | Obligatorio | Descripción                         |
| :------------------------------------------------------ | :--------- | :--------- | :---- | :---------- | :----------------------------------- |
| `GET /api/Policies/{id}`<br>`DELETE /api/Policies/{id}` | `id`       | Path       | `int` | Sí         | Identificador único de la póliza   |
| `GET /api/Customer/{id}`<br>`DELETE /api/Customer/{id}` | `id`       | Path       | `int` | Sí         | Identificador único del cliente     |
| `GET /api/Vehicle/{id}`<br>`DELETE /api/Vehicle/{id}`   | `id`       | Path       | `int` | Sí         | Identificador único del vehículo   |
| `GET /api/Coverage/{id}`<br>`DELETE /api/Coverage/{id}` | `id`       | Path       | `int` | Sí         | Identificador único de la cobertura |

#### 2. Parámetros de cuerpo (`Body` JSON)

##### `POST /issue` (`CreatePolicyRequest`)


| Campo                     | Tipo      | Obligatorio | Descripción                                         |
| :------------------------ | :-------- | :---------- | :--------------------------------------------------- |
| `customerId`              | `int`     | Sí         | ID del cliente existente al que se emite la póliza  |
| `vehicle`                 | `object`  | Sí         | Datos del vehículo a asegurar (ver subcampos abajo) |
| `vehicle.plate`           | `string`  | Sí         | Placa del vehículo (máx. 128 caracteres)           |
| `vehicle.model`           | `string`  | Sí         | Modelo del vehículo (máx. 128 caracteres)          |
| `vehicle.year`            | `string`  | Sí         | Año del vehículo (máx. 4 caracteres)              |
| `vehicle.commercialValue` | `decimal` | Sí         | Valor comercial del vehículo (`>= 0`)               |
| `coverageIds`             | `int[]`   | Sí         | Lista de IDs de coberturas a incluir en la póliza   |
| `sumInsured`              | `decimal` | Sí         | Suma asegurada de la póliza (`>= 0`)                |

##### `POST /api/Customer` (`CreateCustomerRequest`)


| Campo            | Tipo     | Obligatorio | Descripción                                           |
| :--------------- | :------- | :---------- | :----------------------------------------------------- |
| `name`           | `string` | Sí         | Nombre completo del cliente (máx. 100 caracteres)     |
| `identification` | `string` | Sí         | Documento de identificación (máx. 30 caracteres)     |
| `email`          | `string` | Sí         | Correo electrónico del cliente (máx. 100 caracteres) |

##### `POST /api/Vehicle` (`CreateVehicleRequest`)


| Campo             | Tipo      | Obligatorio | Descripción                                |
| :---------------- | :-------- | :---------- | :------------------------------------------ |
| `plate`           | `string`  | Sí         | Placa del vehículo (máx. 128 caracteres)  |
| `model`           | `string`  | Sí         | Modelo del vehículo (máx. 128 caracteres) |
| `year`            | `string`  | Sí         | Año del vehículo (máx. 4 caracteres)     |
| `commercialValue` | `decimal` | Sí         | Valor comercial del vehículo (`>= 0`)      |

##### `POST /api/Coverage` (`CreateCoverageRequest`)


| Campo         | Tipo      | Obligatorio | Descripción                                        |
| :------------ | :-------- | :---------- | :-------------------------------------------------- |
| `name`        | `string`  | Sí         | Nombre de la cobertura (máx. 50 caracteres)        |
| `description` | `string`  | Sí         | Descripción de la cobertura (máx. 200 caracteres) |
| `ammount`     | `decimal` | Sí         | Monto o costo de la cobertura (`>= 0`)              |

---

## Diagramas (PlantUML)

### Diagrama de Componentes y Despliegue

```plantuml
@startuml
title Arquitectura de Componentes y Despliegue - AutoInsuranceIssuance

skinparam componentStyle rectangle
skinparam shadowing false

actor "Cliente HTTP / Swagger UI" as Client

node "Contenedor: autoinsurance-api\n(.NET 9 / ASP.NET Core - Puerto 8080)" as ApiNode {

    package "AutoInsuranceIssuance (Web API)" {
        [PoliciesController]
        [CustomerController]
        [VehicleController]
        [CoverageController]
        [Swagger / OpenAPI]
        [ResultExtensions]
    }

    package "AutoInsuranceIssuance.Application" {
        [Policy UseCases & Services\n(Create, Cancel, Get, GetAll)]
        [Customer UseCases\n(Create, Delete, Get, GetAll)]
        [Vehicle UseCases\n(Create, Delete, Get, GetAll)]
        [Coverage UseCases\n(Create, Delete, Get, GetAll)]
        interface "IPolicyRepository" as IPolicyRepo
        interface "IGenericRespository<T>" as IGenRepo
    }

    package "AutoInsuranceIssuance.Domain" {
        [Entities\n(Policy, Customer, Vehicle, Coverage)]
        [Domain Exceptions]
    }

    package "AutoInsuranceIssuance.Infrastructure" {
        [AutoInsuranceIssuanceDbContext\n(IDbContextFactory + Migraciones EF Core)]
        [PolicyRepository]
        [GenericRespository<T>]
        [ConnectionStrings Options]
    }
}

node "Contenedor / Servidor: autoinsurance-sqlserver\n(SQL Server 2022 - Puerto 1433)" as DbNode {
    database "AutoInsuranceIssuanceDb" as DB
    storage "Volumen: sqlserver_data" as Vol
}

Client --> [PoliciesController] : HTTP/JSON
Client --> [CustomerController] : HTTP/JSON
Client --> [VehicleController] : HTTP/JSON
Client --> [CoverageController] : HTTP/JSON
Client --> [Swagger / OpenAPI] : GET /

[PoliciesController] --> [Policy UseCases & Services\n(Create, Cancel, Get, GetAll)]
[CustomerController] --> [Customer UseCases\n(Create, Delete, Get, GetAll)]
[VehicleController] --> [Vehicle UseCases\n(Create, Delete, Get, GetAll)]
[CoverageController] --> [Coverage UseCases\n(Create, Delete, Get, GetAll)]

[Policy UseCases & Services\n(Create, Cancel, Get, GetAll)] --> IPolicyRepo
[Policy UseCases & Services\n(Create, Cancel, Get, GetAll)] --> IGenRepo
[Customer UseCases\n(Create, Delete, Get, GetAll)] --> IGenRepo
[Vehicle UseCases\n(Create, Delete, Get, GetAll)] --> IGenRepo
[Coverage UseCases\n(Create, Delete, Get, GetAll)] --> IGenRepo

[Policy UseCases & Services\n(Create, Cancel, Get, GetAll)] --> [Entities\n(Policy, Customer, Vehicle, Coverage)]
[Customer UseCases\n(Create, Delete, Get, GetAll)] --> [Entities\n(Policy, Customer, Vehicle, Coverage)]
[Vehicle UseCases\n(Create, Delete, Get, GetAll)] --> [Entities\n(Policy, Customer, Vehicle, Coverage)]
[Coverage UseCases\n(Create, Delete, Get, GetAll)] --> [Entities\n(Policy, Customer, Vehicle, Coverage)]

[PolicyRepository] ..|> IPolicyRepo
[GenericRespository<T>] ..|> IGenRepo

[PolicyRepository] --> [AutoInsuranceIssuanceDbContext\n(IDbContextFactory + Migraciones EF Core)]
[GenericRespository<T>] --> [AutoInsuranceIssuanceDbContext\n(IDbContextFactory + Migraciones EF Core)]

[AutoInsuranceIssuanceDbContext\n(IDbContextFactory + Migraciones EF Core)] --> DB : TCP 1433 (EF Core / SqlClient)
DB -- Vol

@enduml
```

### Diagrama Entidad-Relación (ER)

```plantuml
@startuml
title Diagrama Entidad-Relación - AutoInsuranceIssuanceDb

hide circle
skinparam linetype ortho
skinparam shadowing false

entity "dbo.Customers" as Customers {
  * **CustomerId** : int <<PK>>
  --
  * CustomerName : nvarchar(100)
  * CustomerIdentification : nvarchar(30)
  * CustomerEmail : nvarchar(100)
  * CustomerIsActive : bit
}

entity "dbo.Vehicles" as Vehicles {
  * **VehicleId** : int <<PK>>
  --
  * VehiclePlate : nvarchar(128)
  * VehicleModel : nvarchar(128)
    VehicleYear : nvarchar(4)
    VehicleCommercialValue : decimal(18,2)
  * VehicleIsActive : bit
}

entity "dbo.Policies" as Policies {
  * **PolicyId** : int <<PK>>
  --
  * PolicyNumber : nvarchar <<UK>>
  * PolicyDateOfIssue : datetime
  * PolicySumInsured : decimal(18,2)
  * PolicyTotalPremium : decimal(18,2)
  * PolicyIsActive : bit
  * CustomerId : int <<FK>>
  * VehicleId : int <<FK>>
}

entity "dbo.Coverages" as Coverages {
  * **CoverageId** : int <<PK>>
  --
  * CoverageName : nvarchar(50)
  * CoverageDescription : nvarchar(200)
  * CoverageAmount : decimal(18,2)
  * CoverageIsActive : bit
}

entity "dbo.PolicyCoverages" as PolicyCoverages {
  * **PoliciesId** : int <<PK, FK>>
  * **CoveragesId** : int <<PK, FK>>
}

Customers ||--o{ Policies : "tiene (Restrict)"
Vehicles ||--o{ Policies : "asegura (Restrict)"
Policies ||--o{ PolicyCoverages : "incluye"
Coverages ||--o{ PolicyCoverages : "aplicada en"

@enduml
```
