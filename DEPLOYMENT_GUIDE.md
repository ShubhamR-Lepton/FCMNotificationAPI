# Deployment Guide - FCM Notification API

This guide covers deploying your FCM API to various platforms.

## Local Development

### Prerequisites
- .NET 6.0 SDK installed
- service-account.json in project root

### Run Locally
```bash
dotnet run
```
Access at: `https://localhost:5001`

---

## Docker Deployment

### Build Docker Image
```bash
docker build -t fcm-notification-api:latest .
```

### Run Docker Container
```bash
docker run -d \
  --name fcm-api \
  -p 5000:80 \
  -p 5001:443 \
  -v $(pwd)/service-account.json:/app/service-account.json:ro \
  fcm-notification-api:latest
```

### Using Docker Compose (Recommended)
```bash
# Copy service-account.json to project root
cp /path/to/service-account.json ./

# Start services
docker-compose up -d

# View logs
docker-compose logs -f fcm-api

# Stop services
docker-compose down
```

Access at: `http://localhost:5000` or `https://localhost:5001`

---

## Azure App Service Deployment

### Prerequisites
- Azure CLI installed
- Azure subscription
- Resource group created

### Step-by-Step

#### 1. Create App Service Plan
```bash
az appservice plan create \
  --name fcm-api-plan \
  --resource-group myResourceGroup \
  --sku B2
```

#### 2. Create Web App
```bash
az webapp create \
  --resource-group myResourceGroup \
  --plan fcm-api-plan \
  --name fcm-notification-api \
  --runtime "DOTNET|6.0"
```

#### 3. Configure Application Settings
```bash
az webapp config appsettings set \
  --resource-group myResourceGroup \
  --name fcm-notification-api \
  --settings ASPNETCORE_ENVIRONMENT=Production
```

#### 4. Upload Service Account
```bash
az webapp deployment source config-zip \
  --resource-group myResourceGroup \
  --name fcm-notification-api \
  --src deploy.zip
```

#### 5. Deploy Application
```bash
# From project directory
dotnet publish -c Release -o deploy
cd deploy
zip -r ../deploy.zip *
cd ..

az webapp deployment source config-zip \
  --resource-group myResourceGroup \
  --name fcm-notification-api \
  --src deploy.zip
```

**Access at:** `https://fcm-notification-api.azurewebsites.net`

---

## AWS EC2 Deployment

### Prerequisites
- AWS account with EC2 instance
- Ubuntu 20.04 or Amazon Linux 2
- SSH access to instance

### Step-by-Step

#### 1. Connect to EC2 Instance
```bash
ssh -i your-key.pem ec2-user@your-instance-ip
```

#### 2. Install .NET Runtime
```bash
# For Amazon Linux 2
sudo yum install dotnet-runtime-6.0

# For Ubuntu
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version 6.0
```

#### 3. Clone/Upload Project
```bash
git clone your-repo-url
cd FCMNotificationAPI
```

#### 4. Build and Run
```bash
dotnet publish -c Release -o app
cd app
nohup dotnet FCMNotificationAPI.dll > app.log 2>&1 &
```

#### 5. Configure Nginx Reverse Proxy
```bash
sudo yum install nginx
sudo systemctl start nginx
```

Create `/etc/nginx/conf.d/fcm-api.conf`:
```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

Reload nginx:
```bash
sudo nginx -s reload
```

#### 6. Setup SSL with Let's Encrypt
```bash
sudo yum install certbot python3-certbot-nginx
sudo certbot --nginx -d your-domain.com
```

**Access at:** `https://your-domain.com`

---

## AWS ECS (Elastic Container Service)

### Step-by-Step

#### 1. Push to ECR
```bash
# Create ECR repository
aws ecr create-repository --repository-name fcm-api --region us-east-1

# Login to ECR
aws ecr get-login-password --region us-east-1 | \
  docker login --username AWS --password-stdin <account-id>.dkr.ecr.us-east-1.amazonaws.com

# Tag and push image
docker build -t fcm-notification-api .
docker tag fcm-notification-api:latest \
  <account-id>.dkr.ecr.us-east-1.amazonaws.com/fcm-api:latest
docker push <account-id>.dkr.ecr.us-east-1.amazonaws.com/fcm-api:latest
```

#### 2. Create ECS Task Definition
```json
{
  "family": "fcm-api-task",
  "containerDefinitions": [
    {
      "name": "fcm-api",
      "image": "<account-id>.dkr.ecr.us-east-1.amazonaws.com/fcm-api:latest",
      "portMappings": [
        {
          "containerPort": 80,
          "protocol": "tcp"
        }
      ],
      "environment": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        }
      ],
      "memory": 512,
      "cpu": 256,
      "essential": true
    }
  ]
}
```

#### 3. Create ECS Service
```bash
aws ecs create-service \
  --cluster default \
  --service-name fcm-api \
  --task-definition fcm-api-task \
  --desired-count 2 \
  --launch-type FARGATE \
  --network-configuration awsvpcConfiguration={subnets=[subnet-xxx],securityGroups=[sg-xxx],assignPublicIp=ENABLED}
```

---

## DigitalOcean App Platform

### Step-by-Step

#### 1. Push Code to Git Repository
```bash
git init
git add .
git commit -m "Initial commit"
git remote add origin https://github.com/your-repo.git
git push -u origin main
```

#### 2. Create App on DigitalOcean
- Visit DigitalOcean App Platform
- Click "Create App"
- Connect GitHub repository
- Select branch and path
- Set environment: `Production`

#### 3. Configure Environment Variables
```
ASPNETCORE_ENVIRONMENT=Production
Firebase__ServiceAccountPath=/app/service-account.json
```

#### 4. Add Service Account File
- Upload as environment secret
- Reference in deployment

#### 5. Deploy
- Set container port to 80
- Configure HTTP routes
- Enable auto-deploy from Git

**Access at:** `https://your-app.ondigitalocean.app`

---

## Google Cloud Run

### Prerequisites
- Google Cloud Project
- gcloud CLI installed

### Step-by-Step

#### 1. Configure for Cloud Run
Update `Program.cs`:
```csharp
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
```

#### 2. Build and Push Image
```bash
# Set project ID
export PROJECT_ID="your-project-id"

# Build with Cloud Build
gcloud builds submit --tag gcr.io/$PROJECT_ID/fcm-api

# Or build locally and push
docker build -t gcr.io/$PROJECT_ID/fcm-api .
docker push gcr.io/$PROJECT_ID/fcm-api
```

#### 3. Deploy to Cloud Run
```bash
gcloud run deploy fcm-api \
  --image gcr.io/$PROJECT_ID/fcm-api \
  --platform managed \
  --region us-central1 \
  --allow-unauthenticated \
  --set-env-vars ASPNETCORE_ENVIRONMENT=Production
```

#### 4. Setup Secret Management
```bash
# Create secret
echo -n "$(cat service-account.json)" | \
  gcloud secrets create fcm-service-account --data-file=-

# Grant Cloud Run access
gcloud secrets add-iam-policy-binding fcm-service-account \
  --member=serviceAccount:your-project@appspot.gserviceaccount.com \
  --role=roles/secretmanager.secretAccessor
```

**Access at:** `https://fcm-api-xxxxx.a.run.app`

---

## Kubernetes Deployment

### Prerequisites
- Kubernetes cluster (AKS, EKS, GKE, etc.)
- kubectl installed
- Docker image pushed to registry

### Step-by-Step

#### 1. Create Deployment
Create `deployment.yaml`:
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: fcm-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: fcm-api
  template:
    metadata:
      labels:
        app: fcm-api
    spec:
      containers:
      - name: fcm-api
        image: your-registry/fcm-api:latest
        ports:
        - containerPort: 80
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        resources:
          requests:
            memory: "256Mi"
            cpu: "250m"
          limits:
            memory: "512Mi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /api/notification/health
            port: 80
          initialDelaySeconds: 10
          periodSeconds: 20
        readinessProbe:
          httpGet:
            path: /api/notification/health
            port: 80
          initialDelaySeconds: 5
          periodSeconds: 10
```

#### 2. Create Service
Create `service.yaml`:
```yaml
apiVersion: v1
kind: Service
metadata:
  name: fcm-api-service
spec:
  selector:
    app: fcm-api
  ports:
  - protocol: TCP
    port: 80
    targetPort: 80
  type: LoadBalancer
```

#### 3. Deploy
```bash
kubectl apply -f deployment.yaml
kubectl apply -f service.yaml

# Check status
kubectl get pods
kubectl get svc
```

---

## Production Checklist

- [ ] SSL/TLS certificate configured
- [ ] Environment variables properly set
- [ ] service-account.json securely stored
- [ ] CORS policy restricted to allowed origins
- [ ] Authentication/Authorization implemented
- [ ] Rate limiting configured
- [ ] Logging and monitoring enabled
- [ ] Backup strategy in place
- [ ] Auto-scaling configured
- [ ] Health checks configured
- [ ] Database connection pooling optimized
- [ ] Secrets not exposed in logs
- [ ] API documentation updated
- [ ] Incident response plan prepared

---

## Monitoring & Logging

### Application Insights (Azure)
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### CloudWatch (AWS)
Configure in `appsettings.Production.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Google Cloud Logging
```csharp
builder.Logging.AddGoogle();
```

---

## Troubleshooting Deployment

| Issue | Solution |
|-------|----------|
| 502 Bad Gateway | Check app is running and listening on correct port |
| 403 Forbidden | Verify CORS and authentication settings |
| Service account not found | Ensure path is correct in environment |
| High memory usage | Reduce replica count or request limits |
| Slow responses | Check Firebase quota and rate limiting |

---

## Support & Resources

- [Azure App Service Docs](https://docs.microsoft.com/en-us/azure/app-service/)
- [AWS EC2 Docs](https://docs.aws.amazon.com/ec2/)
- [DigitalOcean Docs](https://docs.digitalocean.com/)
- [Google Cloud Run Docs](https://cloud.google.com/run/docs)
- [Kubernetes Docs](https://kubernetes.io/docs/)

