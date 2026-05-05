# 🚀 GUÍA DCONCEPTOS - PARTE 7: DEPLOYMENT Y DEVOPS

> **Sistema de Gestión de Proyectos de Diseño Interior y Construcción - Ecuador**

---

## 📋 ÍNDICE

1. [Introducción a DevOps](#introducción)
2. [Docker y Containerización](#docker)
3. [Docker Compose](#docker-compose)
4. [CI/CD con GitHub Actions](#github-actions)
5. [Deployment a Azure](#azure-deployment)
6. [Deployment a AWS](#aws-deployment)
7. [Monitoring y Logging](#monitoring)
8. [Configuración de Ambientes](#ambientes)

---

## 🎯 INTRODUCCIÓN A DEVOPS

**DevOps** es la práctica de unir desarrollo (Dev) y operaciones (Ops) para acelerar el ciclo de vida del software.

### Beneficios

1. ✅ **Despliegues más rápidos**: Automatización completa
2. ✅ **Mayor confiabilidad**: Tests automáticos antes de deploy
3. ✅ **Escalabilidad**: Contenedores y orquestación
4. ✅ **Rollbacks rápidos**: Versionado de imágenes
5. ✅ **Monitoreo continuo**: Detección temprana de problemas

### Pipeline de Deployment

```
Code → Build → Test → Containerize → Deploy → Monitor
  ↓       ↓       ↓         ↓           ↓         ↓
 Git   dotnet  xUnit   Docker    Azure/AWS   Logs
       build   test     build     deployment  metrics
```

---

## 🐳 DOCKER Y CONTAINERIZACIÓN

### 1. Dockerfile para Web API

**Ubicación:** `src/DConceptos.WebApi/Dockerfile`

```dockerfile
# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["src/DConceptos.WebApi/DConceptos.WebApi.csproj", "DConceptos.WebApi/"]
COPY ["src/DConceptos.Application/DConceptos.Application.csproj", "DConceptos.Application/"]
COPY ["src/DConceptos.Infrastructure/DConceptos.Infrastructure.csproj", "DConceptos.Infrastructure/"]
COPY ["src/DConceptos.Domain/DConceptos.Domain.csproj", "DConceptos.Domain/"]

RUN dotnet restore "DConceptos.WebApi/DConceptos.WebApi.csproj"

# Copiar todo el código fuente
COPY src/ .

# Build de la aplicación
WORKDIR "/src/DConceptos.WebApi"
RUN dotnet build "DConceptos.WebApi.csproj" -c Release -o /app/build

# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish "DConceptos.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Crear usuario no-root para seguridad
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Copiar archivos publicados
COPY --from=publish /app/publish .

# Exponer puerto
EXPOSE 8080

# Variables de entorno
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "DConceptos.WebApi.dll"]
```

### 2. .dockerignore

**Ubicación:** `.dockerignore`

```
# Directorios de build
**/bin/
**/obj/
**/out/

# Tests
**/tests/
**/*.Tests/

# IDE
.vs/
.vscode/
.idea/
*.user
*.suo

# Git
.git/
.gitignore

# Logs
**/logs/
*.log

# Otros
**/node_modules/
**/wwwroot/lib/
**/*.md
LICENSE
```

### 3. Build y Run Local

```bash
# Build de la imagen
docker build -t dconceptos-api:latest -f src/DConceptos.WebApi/Dockerfile .

# Run del contenedor
docker run -d \
  -p 8080:8080 \
  --name dconceptos-api \
  -e ConnectionStrings__DefaultConnection="Host=postgres;Port=5432;Database=DConceptos;Username=postgres;Password=postgres" \
  -e JwtSettings__SecretKey="TU_SECRET_KEY_AQUI" \
  dconceptos-api:latest

# Ver logs
docker logs -f dconceptos-api

# Detener y eliminar
docker stop dconceptos-api
docker rm dconceptos-api
```

---

## 🐋 DOCKER COMPOSE

### 1. docker-compose.yml Completo

**Ubicación:** `docker-compose.yml` (raíz del proyecto)

```yaml
version: "3.8"

services:
  # PostgreSQL Database
  postgres:
    image: postgres:15-alpine
    container_name: dconceptos-postgres
    restart: unless-stopped
    environment:
      POSTGRES_DB: DConceptos
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 10s
      timeout: 5s
      retries: 5

  # RabbitMQ Message Broker
  rabbitmq:
    image: rabbitmq:3-management-alpine
    container_name: dconceptos-rabbitmq
    restart: unless-stopped
    environment:
      RABBITMQ_DEFAULT_USER: guest
      RABBITMQ_DEFAULT_PASS: guest
    ports:
      - "5672:5672" # AMQP protocol
      - "15672:15672" # Management UI
    volumes:
      - rabbitmq_data:/var/lib/rabbitmq
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD", "rabbitmq-diagnostics", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5

  # MinIO Object Storage
  minio:
    image: minio/minio:latest
    container_name: dconceptos-minio
    restart: unless-stopped
    command: server /data --console-address ":9001"
    environment:
      MINIO_ROOT_USER: minioadmin
      MINIO_ROOT_PASSWORD: minioadmin
    ports:
      - "9000:9000" # API
      - "9001:9001" # Console
    volumes:
      - minio_data:/data
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:9000/minio/health/live"]
      interval: 10s
      timeout: 5s
      retries: 5

  # Redis Cache (opcional)
  redis:
    image: redis:7-alpine
    container_name: dconceptos-redis
    restart: unless-stopped
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5

  # DConceptos API
  api:
    build:
      context: .
      dockerfile: src/DConceptos.WebApi/Dockerfile
    container_name: dconceptos-api
    restart: unless-stopped
    depends_on:
      postgres:
        condition: service_healthy
      rabbitmq:
        condition: service_healthy
      minio:
        condition: service_healthy
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:8080
      - ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;Database=DConceptos;Username=postgres;Password=postgres
      - JwtSettings__SecretKey=SuperSecretKeyForJWT_ChangeInProduction_32Characters
      - JwtSettings__Issuer=DConceptos
      - JwtSettings__Audience=DConceptosApp
      - JwtSettings__ExpirationInMinutes=60
      - RabbitMQ__Host=rabbitmq
      - RabbitMQ__Username=guest
      - RabbitMQ__Password=guest
      - Email__SmtpHost=smtp.gmail.com
      - Email__SmtpPort=587
      - Email__FromEmail=noreply@dconceptos.com
    ports:
      - "8080:8080"
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 3s
      retries: 3
      start_period: 40s

  # Nginx Reverse Proxy (opcional)
  nginx:
    image: nginx:alpine
    container_name: dconceptos-nginx
    restart: unless-stopped
    depends_on:
      - api
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./nginx/ssl:/etc/nginx/ssl:ro
    networks:
      - dconceptos-network

networks:
  dconceptos-network:
    driver: bridge

volumes:
  postgres_data:
    driver: local
  rabbitmq_data:
    driver: local
  minio_data:
    driver: local
  redis_data:
    driver: local
```

### 2. docker-compose.override.yml (Desarrollo)

**Ubicación:** `docker-compose.override.yml`

```yaml
version: "3.8"

services:
  api:
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - UseConsoleLogger=true
    volumes:
      - ./logs:/app/logs
    ports:
      - "5000:8080"
      - "5001:8081"
```

### 3. Comandos Docker Compose

```bash
# Iniciar todos los servicios
docker-compose up -d

# Ver logs
docker-compose logs -f

# Ver logs de un servicio específico
docker-compose logs -f api

# Detener todos los servicios
docker-compose down

# Detener y eliminar volúmenes (reset completo)
docker-compose down -v

# Rebuild de la API
docker-compose up -d --build api

# Ver estado de servicios
docker-compose ps

# Ejecutar migraciones
docker-compose exec api dotnet ef database update
```

### 4. Nginx Configuration

**Ubicación:** `nginx/nginx.conf`

```nginx
events {
    worker_connections 1024;
}

http {
    upstream api {
        server api:8080;
    }

    server {
        listen 80;
        server_name dconceptos.com www.dconceptos.com;

        # Redirect to HTTPS
        return 301 https://$server_name$request_uri;
    }

    server {
        listen 443 ssl http2;
        server_name dconceptos.com www.dconceptos.com;

        # SSL Configuration
        ssl_certificate /etc/nginx/ssl/cert.pem;
        ssl_certificate_key /etc/nginx/ssl/key.pem;
        ssl_protocols TLSv1.2 TLSv1.3;
        ssl_ciphers HIGH:!aNULL:!MD5;

        # Security Headers
        add_header Strict-Transport-Security "max-age=31536000; includeSubDomains" always;
        add_header X-Frame-Options "DENY" always;
        add_header X-Content-Type-Options "nosniff" always;
        add_header X-XSS-Protection "1; mode=block" always;

        # Client body size limit
        client_max_body_size 20M;

        # API Proxy
        location /api/ {
            proxy_pass http://api/api/;
            proxy_http_version 1.1;
            proxy_set_header Upgrade $http_upgrade;
            proxy_set_header Connection "upgrade";
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
            proxy_set_header X-Forwarded-Proto $scheme;
            proxy_cache_bypass $http_upgrade;

            # Timeouts
            proxy_connect_timeout 60s;
            proxy_send_timeout 60s;
            proxy_read_timeout 60s;
        }

        # SignalR WebSocket
        location /hubs/ {
            proxy_pass http://api/hubs/;
            proxy_http_version 1.1;
            proxy_set_header Upgrade $http_upgrade;
            proxy_set_header Connection "upgrade";
            proxy_set_header Host $host;
            proxy_cache_bypass $http_upgrade;
        }

        # Swagger UI (remove in production)
        location /swagger {
            proxy_pass http://api/swagger;
            proxy_set_header Host $host;
        }

        # Health Check
        location /health {
            proxy_pass http://api/health;
            access_log off;
        }
    }
}
```

---

## ⚙️ CI/CD CON GITHUB ACTIONS

### 1. Build and Test Workflow

**Ubicación:** `.github/workflows/build-and-test.yml`

```yaml
name: Build and Test

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]

env:
  DOTNET_VERSION: "9.0.x"

jobs:
  build:
    name: Build and Test
    runs-on: ubuntu-latest

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore --configuration Release

      - name: Run Unit Tests
        run: |
          dotnet test tests/DConceptos.Domain.Tests/ \
            --no-build \
            --configuration Release \
            --verbosity normal \
            --collect:"XPlat Code Coverage" \
            --results-directory ./coverage

      - name: Run Application Tests
        run: |
          dotnet test tests/DConceptos.Application.Tests/ \
            --no-build \
            --configuration Release \
            --verbosity normal \
            --collect:"XPlat Code Coverage" \
            --results-directory ./coverage

      - name: Run Architecture Tests
        run: |
          dotnet test tests/DConceptos.ArchitectureTests/ \
            --no-build \
            --configuration Release \
            --verbosity normal

      - name: Generate Coverage Report
        uses: codecov/codecov-action@v3
        with:
          files: ./coverage/**/coverage.cobertura.xml
          fail_ci_if_error: true

      - name: Upload Test Results
        if: always()
        uses: actions/upload-artifact@v4
        with:
          name: test-results
          path: ./coverage

  integration-tests:
    name: Integration Tests
    runs-on: ubuntu-latest

    services:
      postgres:
        image: postgres:15-alpine
        env:
          POSTGRES_DB: DConceptos_Test
          POSTGRES_USER: postgres
          POSTGRES_PASSWORD: postgres
        ports:
          - 5432:5432
        options: >-
          --health-cmd pg_isready
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore --configuration Release

      - name: Run Integration Tests
        run: |
          dotnet test tests/DConceptos.IntegrationTests/ \
            --no-build \
            --configuration Release \
            --verbosity normal
        env:
          ConnectionStrings__DefaultConnection: "Host=localhost;Port=5432;Database=DConceptos_Test;Username=postgres;Password=postgres"
```

### 2. Docker Build and Push Workflow

**Ubicación:** `.github/workflows/docker-build.yml`

```yaml
name: Docker Build and Push

on:
  push:
    branches: [main]
    tags:
      - "v*"

env:
  REGISTRY: ghcr.io
  IMAGE_NAME: ${{ github.repository }}

jobs:
  build-and-push:
    name: Build and Push Docker Image
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write

    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Set up Docker Buildx
        uses: docker/setup-buildx-action@v3

      - name: Log in to Container Registry
        uses: docker/login-action@v3
        with:
          registry: ${{ env.REGISTRY }}
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}

      - name: Extract metadata
        id: meta
        uses: docker/metadata-action@v5
        with:
          images: ${{ env.REGISTRY }}/${{ env.IMAGE_NAME }}
          tags: |
            type=ref,event=branch
            type=ref,event=pr
            type=semver,pattern={{version}}
            type=semver,pattern={{major}}.{{minor}}
            type=sha,prefix={{branch}}-

      - name: Build and push Docker image
        uses: docker/build-push-action@v5
        with:
          context: .
          file: ./src/DConceptos.WebApi/Dockerfile
          push: true
          tags: ${{ steps.meta.outputs.tags }}
          labels: ${{ steps.meta.outputs.labels }}
          cache-from: type=gha
          cache-to: type=gha,mode=max

      - name: Image digest
        run: echo ${{ steps.meta.outputs.digest }}
```

### 3. Deploy to Azure Workflow

**Ubicación:** `.github/workflows/deploy-azure.yml`

```yaml
name: Deploy to Azure

on:
  workflow_dispatch:
    inputs:
      environment:
        description: "Deployment environment"
        required: true
        default: "staging"
        type: choice
        options:
          - staging
          - production

env:
  AZURE_WEBAPP_NAME: dconceptos-api
  DOTNET_VERSION: "9.0.x"

jobs:
  deploy:
    name: Deploy to Azure App Service
    runs-on: ubuntu-latest
    environment: ${{ github.event.inputs.environment }}

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --configuration Release --no-restore

      - name: Publish
        run: dotnet publish src/DConceptos.WebApi/DConceptos.WebApi.csproj -c Release -o ./publish

      - name: Deploy to Azure Web App
        uses: azure/webapps-deploy@v2
        with:
          app-name: ${{ env.AZURE_WEBAPP_NAME }}
          publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
          package: ./publish

      - name: Run Database Migrations
        run: |
          dotnet tool install --global dotnet-ef
          dotnet ef database update --project src/DConceptos.Infrastructure/
        env:
          ConnectionStrings__DefaultConnection: ${{ secrets.AZURE_DATABASE_CONNECTION_STRING }}
```

### 4. Deploy to AWS Workflow

**Ubicación:** `.github/workflows/deploy-aws.yml`

```yaml
name: Deploy to AWS

on:
  workflow_dispatch:
    inputs:
      environment:
        description: "Deployment environment"
        required: true
        default: "staging"
        type: choice
        options:
          - staging
          - production

env:
  AWS_REGION: us-east-1
  ECR_REPOSITORY: dconceptos-api
  ECS_SERVICE: dconceptos-service
  ECS_CLUSTER: dconceptos-cluster
  ECS_TASK_DEFINITION: task-definition.json
  CONTAINER_NAME: dconceptos-api

jobs:
  deploy:
    name: Deploy to AWS ECS
    runs-on: ubuntu-latest
    environment: ${{ github.event.inputs.environment }}

    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Configure AWS credentials
        uses: aws-actions/configure-aws-credentials@v2
        with:
          aws-access-key-id: ${{ secrets.AWS_ACCESS_KEY_ID }}
          aws-secret-access-key: ${{ secrets.AWS_SECRET_ACCESS_KEY }}
          aws-region: ${{ env.AWS_REGION }}

      - name: Login to Amazon ECR
        id: login-ecr
        uses: aws-actions/amazon-ecr-login@v1

      - name: Build, tag, and push image to Amazon ECR
        id: build-image
        env:
          ECR_REGISTRY: ${{ steps.login-ecr.outputs.registry }}
          IMAGE_TAG: ${{ github.sha }}
        run: |
          docker build -t $ECR_REGISTRY/$ECR_REPOSITORY:$IMAGE_TAG -f src/DConceptos.WebApi/Dockerfile .
          docker push $ECR_REGISTRY/$ECR_REPOSITORY:$IMAGE_TAG
          echo "image=$ECR_REGISTRY/$ECR_REPOSITORY:$IMAGE_TAG" >> $GITHUB_OUTPUT

      - name: Fill in the new image ID in the Amazon ECS task definition
        id: task-def
        uses: aws-actions/amazon-ecs-render-task-definition@v1
        with:
          task-definition: ${{ env.ECS_TASK_DEFINITION }}
          container-name: ${{ env.CONTAINER_NAME }}
          image: ${{ steps.build-image.outputs.image }}

      - name: Deploy Amazon ECS task definition
        uses: aws-actions/amazon-ecs-deploy-task-definition@v1
        with:
          task-definition: ${{ steps.task-def.outputs.task-definition }}
          service: ${{ env.ECS_SERVICE }}
          cluster: ${{ env.ECS_CLUSTER }}
          wait-for-service-stability: true

      - name: Run Database Migrations
        run: |
          # Aquí ejecutarías las migraciones contra la base de datos de AWS RDS
          echo "Database migrations will be executed here"
```

---

## ☁️ DEPLOYMENT A AZURE

### 1. Azure App Service (PaaS)

```bash
# Login a Azure
az login

# Crear Resource Group
az group create --name dconceptos-rg --location eastus

# Crear App Service Plan
az appservice plan create \
  --name dconceptos-plan \
  --resource-group dconceptos-rg \
  --sku B1 \
  --is-linux

# Crear Web App
az webapp create \
  --name dconceptos-api \
  --resource-group dconceptos-rg \
  --plan dconceptos-plan \
  --runtime "DOTNET:9.0"

# Configurar variables de entorno
az webapp config appsettings set \
  --name dconceptos-api \
  --resource-group dconceptos-rg \
  --settings \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection="Server=tcp:dconceptos-db.database.windows.net,1433;Database=DConceptos;User ID=admin;Password=SecurePassword123!;"

# Deploy desde GitHub
az webapp deployment source config \
  --name dconceptos-api \
  --resource-group dconceptos-rg \
  --repo-url https://github.com/tu-usuario/dconceptos \
  --branch main \
  --manual-integration
```

### 2. Azure PostgreSQL Database

```bash
# Crear servidor PostgreSQL
az postgres flexible-server create \
  --name dconceptos-db \
  --resource-group dconceptos-rg \
  --location eastus \
  --admin-user adminuser \
  --admin-password "SecurePassword123!" \
  --sku-name Standard_B1ms \
  --tier Burstable \
  --version 15 \
  --storage-size 32

# Crear base de datos
az postgres flexible-server db create \
  --resource-group dconceptos-rg \
  --server-name dconceptos-db \
  --database-name DConceptos

# Configurar firewall para permitir Azure services
az postgres flexible-server firewall-rule create \
  --name dconceptos-db \
  --resource-group dconceptos-rg \
  --rule-name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

### 3. Azure Container Instances (ACI)

```bash
# Crear Container Registry
az acr create \
  --name dconceptosregistry \
  --resource-group dconceptos-rg \
  --sku Basic \
  --admin-enabled true

# Build y push de la imagen
az acr build \
  --registry dconceptosregistry \
  --image dconceptos-api:latest \
  --file src/DConceptos.WebApi/Dockerfile \
  .

# Deploy a Container Instances
az container create \
  --name dconceptos-api \
  --resource-group dconceptos-rg \
  --image dconceptosregistry.azurecr.io/dconceptos-api:latest \
  --cpu 1 \
  --memory 2 \
  --registry-login-server dconceptosregistry.azurecr.io \
  --registry-username $(az acr credential show --name dconceptosregistry --query username -o tsv) \
  --registry-password $(az acr credential show --name dconceptosregistry --query passwords[0].value -o tsv) \
  --dns-name-label dconceptos-api \
  --ports 80 443 \
  --environment-variables \
    ASPNETCORE_ENVIRONMENT=Production
```

---

## 🌩️ DEPLOYMENT A AWS

### 1. AWS ECS (Elastic Container Service)

```bash
# Configurar AWS CLI
aws configure

# Crear ECR Repository
aws ecr create-repository --repository-name dconceptos-api --region us-east-1

# Autenticarse en ECR
aws ecr get-login-password --region us-east-1 | \
  docker login --username AWS --password-stdin \
  123456789012.dkr.ecr.us-east-1.amazonaws.com

# Build y push de la imagen
docker build -t dconceptos-api:latest -f src/DConceptos.WebApi/Dockerfile .
docker tag dconceptos-api:latest 123456789012.dkr.ecr.us-east-1.amazonaws.com/dconceptos-api:latest
docker push 123456789012.dkr.ecr.us-east-1.amazonaws.com/dconceptos-api:latest

# Crear ECS Cluster
aws ecs create-cluster --cluster-name dconceptos-cluster

# Crear Task Definition (ver task-definition.json abajo)
aws ecs register-task-definition --cli-input-json file://task-definition.json

# Crear Service
aws ecs create-service \
  --cluster dconceptos-cluster \
  --service-name dconceptos-service \
  --task-definition dconceptos-task \
  --desired-count 2 \
  --launch-type FARGATE \
  --network-configuration "awsvpcConfiguration={subnets=[subnet-12345],securityGroups=[sg-12345],assignPublicIp=ENABLED}"
```

### 2. task-definition.json

**Ubicación:** `task-definition.json`

```json
{
  "family": "dconceptos-task",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "512",
  "memory": "1024",
  "containerDefinitions": [
    {
      "name": "dconceptos-api",
      "image": "123456789012.dkr.ecr.us-east-1.amazonaws.com/dconceptos-api:latest",
      "portMappings": [
        {
          "containerPort": 8080,
          "protocol": "tcp"
        }
      ],
      "essential": true,
      "environment": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        },
        {
          "name": "ASPNETCORE_URLS",
          "value": "http://+:8080"
        }
      ],
      "secrets": [
        {
          "name": "ConnectionStrings__DefaultConnection",
          "valueFrom": "arn:aws:secretsmanager:us-east-1:123456789012:secret:dconceptos/db-connection"
        },
        {
          "name": "JwtSettings__SecretKey",
          "valueFrom": "arn:aws:secretsmanager:us-east-1:123456789012:secret:dconceptos/jwt-secret"
        }
      ],
      "logConfiguration": {
        "logDriver": "awslogs",
        "options": {
          "awslogs-group": "/ecs/dconceptos-api",
          "awslogs-region": "us-east-1",
          "awslogs-stream-prefix": "ecs"
        }
      },
      "healthCheck": {
        "command": [
          "CMD-SHELL",
          "curl -f http://localhost:8080/health || exit 1"
        ],
        "interval": 30,
        "timeout": 5,
        "retries": 3,
        "startPeriod": 60
      }
    }
  ]
}
```

### 3. AWS RDS PostgreSQL

```bash
# Crear DB Subnet Group
aws rds create-db-subnet-group \
  --db-subnet-group-name dconceptos-db-subnet \
  --db-subnet-group-description "DConceptos DB Subnet Group" \
  --subnet-ids subnet-12345 subnet-67890

# Crear RDS Instance
aws rds create-db-instance \
  --db-instance-identifier dconceptos-db \
  --db-instance-class db.t3.micro \
  --engine postgres \
  --engine-version 15.3 \
  --master-username adminuser \
  --master-user-password SecurePassword123! \
  --allocated-storage 20 \
  --vpc-security-group-ids sg-12345 \
  --db-subnet-group-name dconceptos-db-subnet \
  --backup-retention-period 7 \
  --preferred-backup-window "03:00-04:00" \
  --preferred-maintenance-window "mon:04:00-mon:05:00" \
  --publicly-accessible
```

---

## 📊 MONITORING Y LOGGING

### 1. Serilog Configuration (Enriched)

**Ubicación:** `src/DConceptos.WebApi/Program.cs`

```csharp
// Serilog configuration mejorada
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentName()
    .Enrich.WithProperty("Application", "DConceptos")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/dconceptos-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.Seq(
        serverUrl: builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341",
        apiKey: builder.Configuration["Seq:ApiKey"])
    .CreateLogger();
```

### 2. Application Insights (Azure)

```bash
# Instalar paquete
dotnet add package Microsoft.ApplicationInsights.AspNetCore

# Agregar en Program.cs
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
});
```

**appsettings.json**:

```json
{
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=your-key-here;IngestionEndpoint=https://eastus-8.in.applicationinsights.azure.com/"
  }
}
```

### 3. AWS CloudWatch Logs

```bash
# Instalar paquete
dotnet add package AWS.Logger.AspNetCore

# Configurar en Program.cs
builder.Logging.AddAWSProvider(builder.Configuration.GetAWSLoggingConfigSection());
```

**appsettings.json**:

```json
{
  "AWS.Logging": {
    "Region": "us-east-1",
    "LogGroup": "/dconceptos/api",
    "LogStreamNameSuffix": "api-logs",
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

### 4. Health Checks Dashboard

```bash
# Instalar paquetes
dotnet add package AspNetCore.HealthChecks.UI
dotnet add package AspNetCore.HealthChecks.UI.Client
dotnet add package AspNetCore.HealthChecks.UI.InMemory.Storage
```

**Program.cs**:

```csharp
// Agregar Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!)
    .AddRabbitMQ(builder.Configuration["RabbitMQ:Host"]!)
    .AddUrlGroup(new Uri("https://api.dconceptos.com"), "External API");

// Agregar UI
builder.Services.AddHealthChecksUI(options =>
{
    options.SetEvaluationTimeInSeconds(30);
    options.MaximumHistoryEntriesPerEndpoint(50);
    options.AddHealthCheckEndpoint("DConceptos API", "/health");
})
.AddInMemoryStorage();

// En el pipeline
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecksUI(options =>
{
    options.UIPath = "/health-ui";
});
```

---

## 🔧 CONFIGURACIÓN DE AMBIENTES

### 1. appsettings por Ambiente

**appsettings.Development.json**:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=DConceptos_Dev;Username=postgres;Password=postgres"
  },
  "UseConsoleLogger": true,
  "Seq": {
    "ServerUrl": "http://localhost:5341"
  }
}
```

**appsettings.Staging.json**:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=staging-db.dconceptos.com;Port=5432;Database=DConceptos_Staging;Username=admin;Password=${DB_PASSWORD}"
  }
}
```

**appsettings.Production.json**:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft": "Error"
    }
  },
  "UseConsoleLogger": false
}
```

### 2. Environment Variables Template

**Ubicación:** `.env.example`

```bash
# Database
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=DConceptos;Username=postgres;Password=postgres

# JWT
JwtSettings__SecretKey=YourSuperSecretKeyHere_AtLeast32Characters
JwtSettings__Issuer=DConceptos
JwtSettings__Audience=DConceptosApp
JwtSettings__ExpirationInMinutes=60

# RabbitMQ
RabbitMQ__Host=localhost
RabbitMQ__Username=guest
RabbitMQ__Password=guest

# Email
Email__SmtpHost=smtp.gmail.com
Email__SmtpPort=587
Email__SmtpUser=your-email@gmail.com
Email__SmtpPassword=your-app-password
Email__FromEmail=noreply@dconceptos.com
Email__FromName=DConceptos

# Logging
Serilog__MinimumLevel__Default=Information
Seq__ServerUrl=http://localhost:5341
Seq__ApiKey=

# Azure (opcional)
ApplicationInsights__ConnectionString=

# AWS (opcional)
AWS__Region=us-east-1
AWS__AccessKey=
AWS__SecretKey=
```

### 3. Secrets Management

#### Azure Key Vault

```bash
# Crear Key Vault
az keyvault create \
  --name dconceptos-keyvault \
  --resource-group dconceptos-rg \
  --location eastus

# Agregar secretos
az keyvault secret set \
  --vault-name dconceptos-keyvault \
  --name db-connection \
  --value "Host=db.dconceptos.com;Database=DConceptos;..."

az keyvault secret set \
  --vault-name dconceptos-keyvault \
  --name jwt-secret \
  --value "YourSuperSecretKey"

# Grant access to App Service
az webapp identity assign \
  --name dconceptos-api \
  --resource-group dconceptos-rg

az keyvault set-policy \
  --name dconceptos-keyvault \
  --object-id $(az webapp identity show --name dconceptos-api --resource-group dconceptos-rg --query principalId -o tsv) \
  --secret-permissions get list
```

**Usar en la aplicación**:

```bash
dotnet add package Azure.Extensions.AspNetCore.Configuration.Secrets
```

```csharp
// Program.cs
if (!builder.Environment.IsDevelopment())
{
    var keyVaultEndpoint = new Uri(builder.Configuration["KeyVault:Endpoint"]!);
    builder.Configuration.AddAzureKeyVault(keyVaultEndpoint, new DefaultAzureCredential());
}
```

#### AWS Secrets Manager

```bash
# Crear secret
aws secretsmanager create-secret \
  --name dconceptos/db-connection \
  --secret-string "Host=db.dconceptos.com;Database=DConceptos;..."

aws secretsmanager create-secret \
  --name dconceptos/jwt-secret \
  --secret-string "YourSuperSecretKey"
```

---

## 🎓 RESUMEN FINAL DE LA PARTE 7

### ✅ Lo que Completamos

**1. Docker y Containerización:**

- ✅ Dockerfile multi-stage optimizado
- ✅ .dockerignore para builds eficientes
- ✅ Health checks y security (usuario no-root)

**2. Docker Compose:**

- ✅ Stack completo (API, PostgreSQL, RabbitMQ, MinIO, Redis)
- ✅ override.yml para desarrollo
- ✅ Nginx reverse proxy con SSL
- ✅ Network y volumes configurados

**3. CI/CD con GitHub Actions:**

- ✅ Build and Test workflow
- ✅ Docker Build and Push workflow
- ✅ Deploy to Azure workflow
- ✅ Deploy to AWS workflow
- ✅ Code coverage integration

**4. Deployment Azure:**

- ✅ Azure App Service (PaaS)
- ✅ Azure Container Instances
- ✅ Azure PostgreSQL Flexible Server
- ✅ Azure Container Registry
- ✅ Azure Key Vault

**5. Deployment AWS:**

- ✅ AWS ECS Fargate
- ✅ AWS ECR
- ✅ AWS RDS PostgreSQL
- ✅ Task Definition JSON
- ✅ AWS Secrets Manager

**6. Monitoring y Logging:**

- ✅ Serilog configuration avanzada
- ✅ Application Insights (Azure)
- ✅ CloudWatch Logs (AWS)
- ✅ Health Checks Dashboard
- ✅ Seq integration

**7. Ambientes:**

- ✅ appsettings por ambiente
- ✅ Environment variables template
- ✅ Secrets management (Azure Key Vault, AWS Secrets Manager)

---

## 📦 Archivos Agregados

```
DConceptos/
├── .github/
│   └── workflows/
│       ├── build-and-test.yml ✅
│       ├── docker-build.yml ✅
│       ├── deploy-azure.yml ✅
│       └── deploy-aws.yml ✅
├── nginx/
│   ├── nginx.conf ✅
│   └── ssl/ (certificates)
├── src/DConceptos.WebApi/
│   └── Dockerfile ✅
├── docker-compose.yml ✅
├── docker-compose.override.yml ✅
├── task-definition.json ✅
├── .dockerignore ✅
└── .env.example ✅
```

---

## 🚀 Deployment Checklist

### Pre-Deployment

- [ ] Tests passing (Unit, Integration, Architecture)
- [ ] Code coverage > 80%
- [ ] Security scan completed
- [ ] Database migrations ready
- [ ] Secrets configurados
- [ ] Environment variables verificadas

### Deployment

- [ ] Build Docker image
- [ ] Push to registry (ACR/ECR)
- [ ] Run database migrations
- [ ] Deploy containers
- [ ] Verify health checks
- [ ] Smoke tests passed

### Post-Deployment

- [ ] Monitor logs
- [ ] Check metrics
- [ ] Verify all endpoints
- [ ] Test SignalR connections
- [ ] Backup database
- [ ] Document changes

---

## 🎉 ¡PARTE 7 COMPLETADA!

Has construido la **infraestructura DevOps completa** con:

- ✅ Docker multi-stage optimizado
- ✅ Docker Compose para desarrollo local
- ✅ CI/CD completo con GitHub Actions
- ✅ Deployment a Azure (App Service, ACI)
- ✅ Deployment a AWS (ECS Fargate)
- ✅ Monitoring y logging centralizado
- ✅ Secrets management
- ✅ Múltiples ambientes (dev, staging, prod)

**Total de configuraciones generadas:** ~1,500 líneas de IaC y CI/CD

---

## 📚 PROYECTO DCONCEPTOS - RESUMEN COMPLETO

### Stack Completo

```
┌─────────────────────────────────────────────┐
│          Frontend (Futuro)                  │
│   React/Angular + SignalR Client           │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│          Nginx Reverse Proxy                │
│        SSL/TLS + Load Balancing             │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│           Web API Layer                     │
│   .NET 9 + JWT + SignalR + Swagger         │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│        Application Layer                    │
│   CQRS + MediatR + Behaviors               │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│       Infrastructure Layer                  │
│  EF Core + Repositories + MassTransit      │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│           Domain Layer                      │
│  DDD + Aggregates + Value Objects          │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│          Data & Services                    │
│ PostgreSQL + RabbitMQ + MinIO + Redis      │
└─────────────────────────────────────────────┘
```

### Líneas de Código Totales

- Parte 1: Setup (~200 líneas docs)
- Parte 2: Domain Layer (~3,600 líneas)
- Parte 3: Application Layer (~1,820 líneas)
- Parte 4: Infrastructure Layer (~3,500 líneas)
- Parte 5: Web API Layer (~2,800 líneas)
- Parte 6: Testing (~2,500 líneas)
- Parte 7: DevOps (~1,500 líneas)

**TOTAL: ~15,920 líneas de código producción-ready** 🎊

¡Proyecto DConceptos completo y listo para desplegar! 🚀
