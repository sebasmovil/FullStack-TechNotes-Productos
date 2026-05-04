# Etapa 1: Build y Restore
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos los archivos de proyecto usando la ruta relativa desde la raíz (FullStack)
COPY ["TechNotes/TechNotes.csproj", "TechNotes/"]
COPY ["TechNotes.Application/TechNotes.Application.csproj", "TechNotes.Application/"]
COPY ["TechNotes.Domain/TechNotes.Domain.csproj", "TechNotes.Domain/"]
COPY ["TechNotes.Infrastructure/TechNotes.Infrastructure.csproj", "TechNotes.Infrastructure/"]

# Restauramos las dependencias
RUN dotnet restore "TechNotes/TechNotes.csproj"

# Copiamos todo el código de todas las carpetas
COPY . .
WORKDIR "/src/TechNotes"

# Compilamos
RUN dotnet publish "TechNotes.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "TechNotes.dll"]