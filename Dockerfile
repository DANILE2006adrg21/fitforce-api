# =========================================================================
# Dockerfile para FitForce API
# Framework: ASP.NET Core 8
# Optimizado para despliegue en Render.com
# =========================================================================

# Etapa 1: Build - Compilar y publicar la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar el archivo de proyecto primero para aprovechar la caché de Docker
COPY ["FitForceAPI.csproj", "./"]

# Restaurar las dependencias NuGet
RUN dotnet restore "FitForceAPI.csproj"

# Copiar el resto del código fuente
COPY . .

# Publicar la aplicación optimizada para producción (sin paso de build separado)
RUN dotnet publish "FitForceAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# =========================================================================
# Etapa 2: Runtime - Imagen final ligera para ejecución
# =========================================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copiar los archivos publicados desde la etapa anterior
COPY --from=build /app/publish .

# Configurar las variables de entorno para Render
# Render asigna el puerto dinámicamente con la variable PORT
ENV ASPNETCORE_ENVIRONMENT=Production

# Exponer puerto (Render usa la variable PORT, típicamente 10000)
EXPOSE 10000

# Punto de entrada de la aplicación
ENTRYPOINT ["dotnet", "FitForceAPI.dll"]
