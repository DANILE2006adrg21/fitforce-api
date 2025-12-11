# FitForce API 🏋️‍♂️

API REST para la aplicación móvil de rutinas de ejercicio FitForce.

## 🛠️ Tecnologías

- **Framework**: ASP.NET Core 8 Web API
- **Lenguaje**: C#
- **ORM**: Entity Framework Core 8
- **Base de Datos**: SQL Server (FreeASPHosting)
- **Documentación**: Swagger / Swashbuckle
- **Seguridad**: BCrypt para hashing de contraseñas
- **Despliegue**: Docker + Render.com

## 📁 Estructura del Proyecto

```
FitForceAPI/
├── Controllers/           # Controladores de la API
│   ├── AuthController.cs        # Registro, Login y consulta de usuarios
│   ├── RutinasController.cs     # CRUD de rutinas
│   └── CatalogosController.cs   # Catálogos del sistema
├── Data/                  # Contexto de base de datos
│   └── FitForceDbContext.cs
├── DTOs/                  # Data Transfer Objects
│   ├── AuthDtos.cs              # DTOs para autenticación
│   ├── RutinaDtos.cs            # DTOs para rutinas
│   └── CatalogoDtos.cs          # DTOs para catálogos
├── Models/                # Entidades EF Core
│   ├── UsoUsuario.cs            # Usuario del sistema
│   ├── FitRutina.cs             # Rutina de ejercicio
│   └── CatNivelRutina.cs        # Catálogo de niveles
├── Program.cs             # Configuración principal
├── appsettings.json       # Configuración de la app
├── Dockerfile             # Configuración para Docker
├── .dockerignore          # Archivos a excluir en Docker
└── render.yaml            # Configuración para Render
```

## 🚀 Endpoints Disponibles

### Autenticación (`/api/auth`)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/auth/register` | Registrar nuevo usuario |
| POST | `/api/auth/login` | Iniciar sesión |
| GET | `/api/auth/usuarios` | Listar todos los usuarios |
| GET | `/api/auth/usuarios/{id}` | Obtener usuario por ID |
| GET | `/api/auth/usuarios/buscar/{username}` | Buscar por nombre de usuario |

### Rutinas (`/api/rutinas`)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/rutinas/usuario/{idUsuario}` | Obtener rutinas de un usuario |
| GET | `/api/rutinas/{id}` | Obtener rutina por ID |
| POST | `/api/rutinas` | Crear nueva rutina |
| PUT | `/api/rutinas/{id}` | Actualizar rutina |
| DELETE | `/api/rutinas/{id}` | Eliminar rutina |

### Catálogos (`/api/catalogos`)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/catalogos/niveles-rutina` | Obtener niveles de rutina |

### Health Check

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/health` | Verificar estado de la API |

## 💻 Ejecución Local

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Acceso a servidor SQL Server remoto

### Pasos

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd FitForceAPI
   ```

2. **Verificar la cadena de conexión** en `appsettings.json`

3. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

4. **Ejecutar la API**
   ```bash
   dotnet run
   ```

5. **Abrir Swagger**: `https://localhost:7238/`

## ☁️ Despliegue en Render.com

### Opción 1: Despliegue Manual (Recomendado)

1. **Sube el código a GitHub**
   ```bash
   git init
   git add .
   git commit -m "Initial commit"
   git remote add origin <tu-repo-github>
   git push -u origin main
   ```

2. **Crear nuevo Web Service en Render**
   - Ve a [Render Dashboard](https://dashboard.render.com/)
   - Click en **New +** → **Web Service**
   - Conecta tu repositorio de GitHub
   - Configura:
     - **Name**: `fitforce-api`
     - **Environment**: `Docker`
     - **Branch**: `main`
     - **Root Directory**: (dejar vacío o poner la ruta al Dockerfile)

3. **Configurar Variable de Entorno** (MUY IMPORTANTE)
   
   En la sección **Environment Variables** agrega:
   
   | Key | Value |
   |-----|-------|
   | `ConnectionStrings__DefaultConnection` | `Server=sql.bsite.net\MSSQL2016;Database=danileadrg21_FitForceDB;User Id=danileadrg21_FitForceDB;Password=TU_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=True;` |
   
   ⚠️ **IMPORTANTE**: En Render, usa solo UNA barra invertida `\` (no doble `\\`)

4. **Desplegar**
   - Click en **Create Web Service**
   - Espera a que el build termine (puede tomar 5-10 minutos)

5. **Probar la API**
   - Una vez desplegada, Render te dará una URL como: `https://fitforce-api.onrender.com`
   - Abre esa URL para ver Swagger

### Opción 2: Usando render.yaml (Blueprint)

El proyecto incluye un archivo `render.yaml` preconfigurado. Solo necesitas:

1. Subir el código a GitHub
2. En Render, ir a **Blueprints** → **New Blueprint Instance**
3. Seleccionar el repositorio
4. Configurar la variable de entorno `ConnectionStrings__DefaultConnection`

## 🐳 Docker Local

### Construir la imagen

```bash
docker build -t fitforce-api .
```

### Ejecutar el contenedor

```bash
docker run -p 8080:8080 \
  -e "PORT=8080" \
  -e "ConnectionStrings__DefaultConnection=Server=sql.bsite.net\MSSQL2016;Database=danileadrg21_FitForceDB;User Id=danileadrg21_FitForceDB;Password=TU_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=True;" \
  fitforce-api
```

La API estará disponible en: `http://localhost:8080`

## 📋 Ejemplos de Peticiones

### Registrar Usuario

```http
POST /api/auth/register
Content-Type: application/json

{
  "nombreCompleto": "Juan Pérez",
  "correo": "juan@ejemplo.com",
  "usuario": "juanperez",
  "contrasena": "password123",
  "confirmarContrasena": "password123",
  "edad": 25,
  "alturaCm": 175,
  "pesoKg": 70.5
}
```

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "usuarioOCorreo": "juanperez",
  "contrasena": "password123"
}
```

### Crear Rutina

```http
POST /api/rutinas
Content-Type: application/json

{
  "strTitulo": "Rutina de Pecho",
  "strDescripcion": "Ejercicios para fortalecer pectorales",
  "strNivel": "Intermedio",
  "intDuracionMin": 45,
  "idUsoUsuario": 1,
  "idNivelRutina": 2
}
```

## 🔐 Seguridad

- Las contraseñas se almacenan encriptadas usando BCrypt
- Los endpoints GET de usuarios NO devuelven la contraseña
- CORS configurado para permitir llamadas desde cualquier origen

## ⚠️ Notas Importantes

1. **Base de datos**: Ya existe en el servidor remoto. La API NO ejecuta migraciones.

2. **Render Free Tier**: El servicio puede "dormirse" después de 15 minutos de inactividad. La primera petición después de dormir puede tardar ~30 segundos.

3. **Cadena de conexión en Render**: Usar UNA barra invertida `\`, no doble.

## 👨‍🎓 Proyecto Escolar

Este proyecto fue desarrollado como parte de un trabajo escolar para demostrar el desarrollo de APIs REST con ASP.NET Core.

---

**FitForce API** - Tu compañero de entrenamiento 💪
