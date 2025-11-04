# PersonAPI .NET

API de gestión de personas desarrollada con ASP.NET Core 7.0 y SQL Server.

## 🚀 Requisitos Previos

- Docker Desktop (o Docker Engine + Docker Compose)
- .NET SDK 7.0 (solo para desarrollo local sin Docker)

## 📦 Despliegue con Docker Compose

El proyecto está configurado para desplegarse fácilmente usando Docker Compose. Esto incluye:
- SQL Server 2022
- Base de datos `arq_per_db` inicializada automáticamente
- Aplicación ASP.NET Core

### Comandos Principales

#### 1. Iniciar todos los servicios

```bash
cd personapi-dotnet
docker-compose up -d
```

Este comando:
- Construye la imagen de la aplicación web
- Inicia el contenedor de SQL Server
- Inicializa la base de datos automáticamente
- Inicia la aplicación web

#### 2. Ver los logs de los servicios

```bash
# Ver todos los logs
docker-compose logs -f

# Ver logs de un servicio específico
docker-compose logs -f webapp
docker-compose logs -f sqlserver
docker-compose logs -f db-init
```

#### 3. Verificar el estado de los contenedores

```bash
docker-compose ps
```

#### 4. Detener los servicios

```bash
docker-compose stop
```

#### 5. Detener y eliminar contenedores (mantiene volúmenes)

```bash
docker-compose down
```

#### 6. Detener y eliminar todo (incluyendo volúmenes de base de datos)

```bash
docker-compose down -v
```

⚠️ **Advertencia**: Este comando eliminará todos los datos de la base de datos.

#### 7. Reconstruir la aplicación después de cambios

```bash
docker-compose up -d --build
```

#### 8. Reiniciar un servicio específico

```bash
docker-compose restart webapp
docker-compose restart sqlserver
```

## 🌐 Acceso a la Aplicación

Una vez que los servicios estén corriendo:

- **Aplicación Web**: http://localhost:8080
- **Swagger UI**: http://localhost:8080/swagger
- **SQL Server**: localhost:1433

### Credenciales de SQL Server

- **Usuario**: `sa`
- **Contraseña**: `Password123!`
- **Base de datos**: `arq_per_db`

## 🔧 Desarrollo Local (sin Docker)

Si prefieres desarrollar sin Docker:

1. Asegúrate de tener SQL Server instalado localmente
2. Actualiza la cadena de conexión en `appsettings.json`
3. Ejecuta las migraciones o el script de inicialización manualmente
4. Ejecuta la aplicación:

```bash
cd personapi-dotnet/personapi-dotnet
dotnet run
```

## 📁 Estructura del Proyecto

```
personapi-dotnet/
├── docker-compose.yml          # Configuración de servicios Docker
├── personapi-dotnet/
│   ├── dockerfile              # Imagen de la aplicación
│   ├── Controllers/            # Controladores MVC
│   ├── Models/                 # Modelos y entidades
│   └── Views/                  # Vistas Razor
└── sql-init/
    └── init.sql                # Script de inicialización de BD
```

## 🗄️ Base de Datos

La base de datos se inicializa automáticamente con las siguientes tablas:

- `persona`: Información de personas
- `profesion`: Catálogo de profesiones
- `estudios`: Relación entre personas y profesiones
- `telefono`: Teléfonos asociados a personas

## 🐛 Solución de Problemas

### Los contenedores no inician

```bash
# Verificar logs detallados
docker-compose logs

# Verificar estado de salud de SQL Server
docker inspect sqlserver --format='{{json .State.Health}}'
```

### La aplicación no puede conectar a la base de datos

1. Verifica que SQL Server esté saludable:
```bash
docker-compose ps
```

2. Verifica los logs de inicialización:
```bash
docker-compose logs db-init
```

3. Verifica la cadena de conexión en las variables de entorno:
```bash
docker exec personapi env | grep ConnectionStrings
```

### Reconstruir desde cero

```bash
# Detener y eliminar todo
docker-compose down -v

# Eliminar imágenes
docker rmi personapi-dotnet-webapp

# Reiniciar
docker-compose up -d --build
```

## 📝 Notas

- El puerto 8080 puede estar en uso. Si es necesario, cámbialo en `docker-compose.yml`
- Los datos de la base de datos persisten en un volumen Docker llamado `sql_data`
- El script `init.sql` se ejecuta automáticamente la primera vez que se crea la base de datos
