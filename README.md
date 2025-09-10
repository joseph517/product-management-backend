\# 🛍️ ApiProductManagement



\*\*ApiProductManagement\*\* es una Web API desarrollada en .NET 8 que permite gestionar productos de manera eficiente. Implementa Clean Architecture y proporciona un conjunto completo de operaciones CRUD con paginación y manejo de DTOs.



---



\## 🎯 Características Principales



\- 📦 \*\*CRUD completo de productos\*\* - Crear, listar, actualizar y eliminar productos

\- 📄 \*\*Paginación inteligente\*\* - Listado eficiente con soporte de paginación

\- 🏗️ \*\*Clean Architecture\*\* - Separación clara de responsabilidades por capas

\- 🔄 \*\*AutoMapper\*\* - Mapeo automático entre entidades y DTOs

\- 🗃️ \*\*Repository Pattern\*\* - Abstracción del acceso a datos

\- 📊 \*\*Entity Framework Core\*\* - ORM moderno con soporte de migraciones

\- 🐳 \*\*Docker Ready\*\* - Base de datos SQL Server containerizada



---



\## 🛠️ Tecnologías Usadas



\- \*\*.NET 8\*\* - Framework principal

\- \*\*ASP.NET Core Web API\*\* - Para construcción de APIs REST

\- \*\*Entity Framework Core 9.0.9\*\* - ORM y acceso a datos

\- \*\*Entity Framework Core SQL Server 9.0.9\*\* - Proveedor de base de datos

\- \*\*Entity Framework Core Tools 9.0.9\*\* - Herramientas de migración

\- \*\*AutoMapper 15.0.1\*\* - Mapeo objeto-objeto

\- \*\*Swashbuckle.AspNetCore 6.6.2\*\* - Documentación automática con Swagger

\- \*\*Microsoft SQL Server\*\* - Base de datos relacional

\- \*\*Docker\*\* - Containerización de la base de datos



---



\## ⚙️ Instalación y Ejecución



\### Prerrequisitos

\- \*\*.NET 8 SDK\*\* instalado

\- \*\*Docker\*\* instalado y en ejecución

\- \*\*Git\*\* para clonar el repositorio



\### Pasos de instalación



\#### 1. Clona el repositorio

```bash

git clone https://github.com/tu-usuario/ApiProductManagement.git

cd ApiProductManagement

```



\#### 2. Levanta la base de datos (SQL Server) con Docker

```bash

docker run -e "ACCEPT\_EULA=Y" -e "SA\_PASSWORD=YourPassword123" \\

&nbsp;  -p 1433:1433 --name sqlserver \\

&nbsp;  -d mcr.microsoft.com/mssql/server:2022-latest

```



\#### 3. Configura la cadena de conexión

Asegúrate de que tu `appsettings.json` contenga la siguiente configuración:

```json

{

&nbsp; "ConnectionStrings": {

&nbsp;   "DefaultConnection": "Server=localhost,1433;Database=ProductManagementDB;User Id=sa;Password=YourPassword123;TrustServerCertificate=true;"

&nbsp; }

}

```



\#### 4. Ejecuta las migraciones de Entity Framework

```bash

dotnet ef database update

```



\#### 5. Restaura las dependencias y ejecuta la aplicación

```bash

dotnet restore

dotnet run

```



\#### 6. Accede a la aplicación

\- \*\*API\*\*: https://localhost:7272 (el puerto se mostrará en la consola)

\- \*\*Swagger UI\*\*: https://localhost:7272/swagger



---



\## 📚 Documentación de la API



\### Endpoints disponibles



| Método | Endpoint | Descripción |

|--------|----------|-------------|

| `GET` | `/api/products` | Obtiene lista paginada de productos |

| `GET` | `/api/products/{id}` | Obtiene un producto específico por ID |

| `POST` | `/api/products` | Crea un nuevo producto |

| `PUT` | `/api/products/{id}` | Actualiza un producto existente |

| `DELETE` | `/api/products/{id}` | Elimina un producto |



\### Ejemplo de uso



\#### Obtener productos con paginación

```http

GET /api/products?pageNumber=1\&pageSize=10

```



\#### Crear un nuevo producto

```http

POST /api/products

Content-Type: application/json



{

&nbsp; "name": "Producto Ejemplo",

&nbsp; "description": "Descripción del producto",

&nbsp; "price": 99.99,

&nbsp; "category": "Electrónicos"

}

```



---



\## 🏗️ Arquitectura del Proyecto



El proyecto sigue los principios de \*\*Clean Architecture\*\* con la siguiente estructura:



```

ApiProductManagement/

├── Controllers/          # Controladores de la API

├── DTOs/                # Data Transfer Objects

├── Entities/            # Entidades del dominio

├── Repositories/        # Implementación del Repository Pattern

├── Services/            # Lógica de negocio

├── Data/               # Contexto de Entity Framework

├── Mappings/           # Perfiles de AutoMapper

└── Migrations/         # Migraciones de base de datos

```



---



\## 🗃️ Base de Datos



\### Modelo de datos

La aplicación incluye un \*\*seeding automático\*\* que inserta 10 productos base al inicializar la base de datos.



---





\### Docker Compose (alternativo)

Si prefieres usar Docker Compose, crea un archivo `docker-compose.yml`:

```yaml

version: '3.8'

services:

&nbsp; sqlserver:

&nbsp;   container\_name: apiproductmanagement

&nbsp;   image: mcr.microsoft.com/mssql/server:2022-latest

&nbsp;   ports:

&nbsp;     - "1433:1433"

&nbsp;   environment:

&nbsp;     ACCEPT\_EULA: "Y"

&nbsp;     MSSQL\_SA\_PASSWORD: "TuContraseñaSegura!"

&nbsp;   volumes:

&nbsp;     - sql\_data\_apiproductmanagement:/var/opt/mssql

volumes:

&nbsp; sql\_data\_apiproductmanagement:

&nbsp;   # external: true

&nbsp;   name: sql\_data\_apiproductmanagement



```



Ejecuta con: `docker-compose up -d`





---



\## 📞 Contacto



\*\*Desarrollador\*\*: Alvaro Vergara

\*\*Email\*\*: alvarovergara1993@hotmail.com

\*\*GitHub\*\*: \[joseph517](https://github.com/joseph517)



---



\## 🔄 Changelog



\### v1.0.0

\- ✅ Implementación inicial del CRUD de productos

\- ✅ Paginación en listados

\- ✅ Clean Architecture

\- ✅ AutoMapper integration

\- ✅ Swagger documentation

