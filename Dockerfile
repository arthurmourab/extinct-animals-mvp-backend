# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos .csproj e restaurar dependências (cache layer)
COPY ["extinct-animals-mvp-api/extinct-animals-mvp-api.csproj", "extinct-animals-mvp-api/"]
COPY ["Services/Services.csproj", "Services/"]
COPY ["Shared/Shared.csproj", "Shared/"]

RUN dotnet restore "extinct-animals-mvp-api/extinct-animals-mvp-api.csproj"

# Copiar todo o código fonte
COPY . .

# Build do projeto
WORKDIR "/src/extinct-animals-mvp-api"
RUN dotnet build "extinct-animals-mvp-api.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "extinct-animals-mvp-api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copiar arquivos publicados
COPY --from=publish /app/publish .

# Expor portas
EXPOSE 8080
EXPOSE 8081

# Variáveis de ambiente padrão
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Entrada do aplicativo
ENTRYPOINT ["dotnet", "extinct-animals-mvp-api.dll"]