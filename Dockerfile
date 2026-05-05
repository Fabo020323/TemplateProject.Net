# Stage 1: Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Stage 2: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution file
COPY ["DConceptos_APK.sln", "./"]

# Copy project files
COPY ["src/DConceptos_APK.Domain/DConceptos_APK.Domain.csproj", "src/DConceptos_APK.Domain/"]
COPY ["src/DConceptos_APK.Application/DConceptos_APK.Application.csproj", "src/DConceptos_APK.Application/"]
COPY ["src/DConceptos_APK.Infrastructure/DConceptos_APK.Infrastructure.csproj", "src/DConceptos_APK.Infrastructure/"]
COPY ["src/DConceptos_APK.WebApi/DConceptos_APK.WebApi.csproj", "src/DConceptos_APK.WebApi/"]

# Restore dependencies
RUN dotnet restore "src/DConceptos_APK.WebApi/DConceptos_APK.WebApi.csproj"

# Copy all source code
COPY . .

# Build the project
WORKDIR "/src/src/DConceptos_APK.WebApi"
RUN dotnet build "DConceptos_APK.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Stage 3: Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "DConceptos_APK.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 4: Final runtime
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DConceptos_APK.WebApi.dll"]
