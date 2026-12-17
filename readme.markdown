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
4. **Instalar `dotnet-ef --version 9.0.0` (si no lo tienes instalado)**
   Comprueba si está disponible:

   ```bash
   dotnet ef --version
   ```

   Si no existe, instálalo de forma global:

   ```bash
   dotnet tool install --global dotnet-ef --version 9.0.0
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
| **Policies** | `POST`   | `/api/polizas/emitir` | Emite una nueva póliza calculando la prima total | `201`, `400`, `404`, `409`, `422` |
| **Policies** | `GET`    | `/api/polizas`        | Lista todas las pólizas                          | `200`, `404`, `422`, `500`        |
| **Policies** | `GET`    | `/api/polizas/{id}`   | Obtiene una póliza por su ID                     | `200`, `404`, `422`, `500`        |
| **Policies** | `DELETE` | `/api/polizas/{id}`   | Cancela una póliza (`IsActive = false`)          | `200`, `400`, `404`, `422`, `500` |
| **Customer** | `POST`   | `/api/clientes`       | Crea un nuevo cliente                             | `201`, `400`, `500`               |
| **Customer** | `GET`    | `/api/clientes`       | Lista todos los clientes                          | `200`, `404`, `500`               |
| **Customer** | `GET`    | `/api/clientes/{id}`  | Obtiene un cliente por su ID                      | `200`, `400`, `404`, `500`        |
| **Customer** | `DELETE` | `/api/clientes/{id}`  | Elimina un cliente por su ID                      | `204`, `400`, `404`, `409`, `500` |
| **Vehicle**  | `POST`   | `/api/vehiculos`      | Registra un nuevo vehículo                       | `201`, `400`, `500`               |
| **Vehicle**  | `GET`    | `/api/vehiculos`      | Lista todos los vehículos                        | `200`, `404`, `500`               |
| **Vehicle**  | `GET`    | `/api/vehiculos/{id}` | Obtiene un vehículo por su ID                    | `200`, `400`, `404`, `500`        |
| **Vehicle**  | `DELETE` | `/api/vehiculos/{id}` | Elimina un vehículo por su ID                    | `204`, `400`, `404`, `409`, `500` |
| **Coverage** | `POST`   | `/api/coberturas`     | Crea una nueva cobertura                          | `201`, `400`, `500`               |
| **Coverage** | `GET`    | `/api/coberturas`     | Lista todas las coberturas                        | `200`, `404`, `500`               |
| **Coverage** | `GET`    | `/api/coberturas/{id}`| Obtiene una cobertura por su ID                   | `200`, `400`, `404`, `500`        |
| **Coverage** | `DELETE` | `/api/coberturas/{id}`| Elimina una cobertura por su ID                   | `204`, `400`, `404`, `409`, `500` |

---

### Tabla de parámetros

#### 1. Parámetros de ruta (`Route`)


| Endpoint                                                  | Parámetro | Ubicación | Tipo  | Obligatorio | Descripción                         |
| :-------------------------------------------------------- | :--------- | :--------- | :---- | :---------- | :----------------------------------- |
| `GET /api/polizas/{id}`<br>`DELETE /api/polizas/{id}`     | `id`       | Path       | `int` | Sí         | Identificador único de la póliza   |
| `GET /api/clientes/{id}`<br>`DELETE /api/clientes/{id}`   | `id`       | Path       | `int` | Sí         | Identificador único del cliente     |
| `GET /api/vehiculos/{id}`<br>`DELETE /api/vehiculos/{id}` | `id`       | Path       | `int` | Sí         | Identificador único del vehículo   |
| `GET /api/coberturas/{id}`<br>`DELETE /api/coberturas/{id}`| `id`      | Path       | `int` | Sí         | Identificador único de la cobertura |

#### 2. Parámetros de cuerpo (`Body` JSON)

##### `POST /api/polizas/emitir` (`CreatePolicyRequest`)


| Campo                     | Tipo      | Obligatorio | Descripción                                         |
| :------------------------ | :-------- | :---------- | :--------------------------------------------------- |
| `customerId`              | `int`     | Sí         | ID del cliente existente al que se emite la póliza  |
| `vehicle`                 | `object`  | Sí         | Datos del vehículo a asegurar (ver subcampos abajo) |
| `vehicle.plate`           | `string`  | Sí         | Placa del vehículo (máx. 128 caracteres)           |
| `vehicle.brand`           | `string`  | Sí         | Marca del vehículo (máx. 128 caracteres)           |
| `vehicle.model`           | `string`  | Sí         | Modelo del vehículo (máx. 128 caracteres)          |
| `vehicle.year`            | `string`  | Sí         | Año del vehículo (máx. 4 caracteres)              |
| `vehicle.commercialValue` | `decimal` | Sí         | Valor comercial del vehículo (`>= 0`)               |
| `coverageIds`             | `int[]`   | Sí         | Lista de IDs de coberturas a incluir en la póliza   |
| `sumInsured`              | `decimal` | Sí         | Suma asegurada de la póliza (`>= 0`)                |

##### `POST /api/clientes` (`CreateCustomerRequest`)


| Campo            | Tipo     | Obligatorio | Descripción                                           |
| :--------------- | :------- | :---------- | :----------------------------------------------------- |
| `name`           | `string` | Sí         | Nombre completo del cliente (máx. 100 caracteres)     |
| `identification` | `string` | Sí         | Documento de identificación (máx. 30 caracteres)     |
| `email`          | `string` | Sí         | Correo electrónico del cliente (máx. 100 caracteres) |

##### `POST /api/vehiculos` (`CreateVehicleRequest`)


| Campo             | Tipo      | Obligatorio | Descripción                                |
| :---------------- | :-------- | :---------- | :------------------------------------------ |
| `plate`           | `string`  | Sí         | Placa del vehículo (máx. 128 caracteres)  |
| `brand`           | `string`  | Sí         | Marca del vehículo (máx. 128 caracteres)  |
| `model`           | `string`  | Sí         | Modelo del vehículo (máx. 128 caracteres) |
| `year`            | `string`  | Sí         | Año del vehículo (máx. 4 caracteres)     |
| `commercialValue` | `decimal` | Sí         | Valor comercial del vehículo (`>= 0`)      |

##### `POST /api/coberturas` (`CreateCoverageRequest`)


| Campo         | Tipo      | Obligatorio | Descripción                                        |
| :------------ | :-------- | :---------- | :-------------------------------------------------- |
| `name`        | `string`  | Sí         | Nombre de la cobertura (máx. 50 caracteres)        |
| `description` | `string`  | Sí         | Descripción de la cobertura (máx. 200 caracteres) |
| `ammount`     | `decimal` | Sí         | Monto o costo de la cobertura (`>= 0`)              |

---

## Pruebas de Endpoints (Swagger y Postman)

### Swagger UI

La API incluye **Swagger / OpenAPI** habilitado automáticamente en los entornos `Development` y `Docker`, permitiendo explorar los esquemas y probar todos los endpoints directamente desde el navegador:

- **Swagger UI (Docker)**: `http://localhost:8080/`
- **Swagger UI (Manual .NET CLI)**: `http://localhost:5000/` o `https://localhost:7000/`
- **Especificación OpenAPI JSON**: `/swagger/v1/swagger.json`

### Colección de Postman

Puedes descargar e importar la colección de Postman directamente desde el repositorio:

- **[AutoInsuranceIssuance.postman_collection.json](Docs/Postman/AutoInsuranceIssuance.postman_collection.json)**

Una vez importada en Postman, configura la variable `{{baseUrl}}` según tu entorno de ejecución (por ejemplo, `http://localhost:8080` en Docker o `http://localhost:5000` en ejecución manual).

#### Métodos incluidos en la colección

| Recurso      | Método   | Ruta                       | Descripción                        |
| :----------- | :------- | :------------------------- | :--------------------------------- |
| **Coverage** | `GET`    | `/api/coberturas`          | Lista todas las coberturas         |
| **Coverage** | `GET`    | `/api/coberturas/:id`      | Obtiene una cobertura por su ID    |
| **Coverage** | `POST`   | `/api/coberturas`          | Crea una nueva cobertura           |
| **Coverage** | `DELETE` | `/api/coberturas/:id`      | Elimina una cobertura por su ID    |
| **Customer** | `GET`    | `/api/clientes`            | Lista todos los clientes           |
| **Customer** | `GET`    | `/api/clientes/:id`        | Obtiene un cliente por su ID       |
| **Customer** | `POST`   | `/api/clientes`            | Crea un nuevo cliente              |
| **Customer** | `DELETE` | `/api/clientes/:id`        | Elimina un cliente por su ID       |
| **Policies** | `POST`   | `/api/polizas/emitir`      | Emite una nueva póliza             |
| **Policies** | `GET`    | `/api/polizas`             | Lista todas las pólizas            |
| **Policies** | `GET`    | `/api/polizas/:id`         | Obtiene una póliza por su ID       |
| **Policies** | `DELETE` | `/api/polizas/:id`         | Cancela una póliza por su ID       |
| **Vehicle**  | `GET`    | `/api/vehiculos`           | Lista todos los vehículos          |
| **Vehicle**  | `GET`    | `/api/vehiculos/:id`       | Obtiene un vehículo por su ID      |
| **Vehicle**  | `POST`   | `/api/vehiculos`           | Registra un nuevo vehículo         |
| **Vehicle**  | `DELETE` | `/api/vehiculos/:id`       | Elimina un vehículo por su ID      |

---


## Diagramas (PlantUML)

### Diagrama de Componentes y Despliegue
![Diagrama de Componentes y Despliegue](Docs/Resource/DiagramComponents.png)

### Diagrama Entidad-Relación (ER)
![Diagrama de clases](Docs/Resource/DiagramClass.png)
