# FCM Push Notification API (.NET)

A production-ready ASP.NET Core API for sending Firebase Cloud Messaging (FCM) push notifications to Flutter applications. This API integrates with Firebase Admin SDK and provides multiple endpoints for sending notifications to single devices, multiple devices, or topics.

## 🚀 Features

- ✅ Send notifications to single device
- ✅ Send bulk notifications to multiple devices
- ✅ Send notifications to topics
- ✅ Subscribe/Unsubscribe devices to topics
- ✅ Support for custom data payloads
- ✅ Platform-specific configurations (Android, iOS, Web)
- ✅ Comprehensive error handling and logging
- ✅ Swagger/OpenAPI documentation
- ✅ CORS enabled for cross-origin requests
- ✅ Health check endpoint

## 📋 Prerequisites

- .NET 6.0 or higher
- Firebase Project with service account credentials
- Visual Studio 2022 or VS Code (optional)

## 🔧 Setup Instructions

### Step 1: Clone/Create Project Structure

```
FCMNotificationAPI/
├── Controllers/
│   └── NotificationController.cs
├── Models/
│   └── NotificationModels.cs
├── Services/
│   ├── IFCMService.cs
│   └── FCMService.cs
├── Program.cs
├── appsettings.json
├── FCMNotificationAPI.csproj
└── service-account.json (add your Firebase credentials here)
```

### Step 2: Add Firebase Service Account

1. Go to [Firebase Console](https://console.firebase.google.com/)
2. Select your project → Project Settings → Service Accounts
3. Click "Generate New Private Key" to download `service-account.json`
4. Place the `service-account.json` file in the project root directory

### Step 3: Install Dependencies

```bash
dotnet restore
```

### Step 4: Build Project

```bash
dotnet build
```

### Step 5: Run Application

```bash
dotnet run
```

The API will start on `https://localhost:5001` (HTTPS) and `http://localhost:5000` (HTTP)

### Step 6: Access Swagger UI

Navigate to `https://localhost:5001/swagger` to view API documentation and test endpoints

## 📚 API Endpoints

### 1. Send Notification to Single Device

**Endpoint:** `POST /api/notification/send`

**Request Body:**
```json
{
  "deviceToken": "YOUR_DEVICE_TOKEN",
  "title": "Hello",
  "body": "This is a test notification",
  "data": {
    "key1": "value1",
    "key2": "value2"
  },
  "badge": 1,
  "sound": "default",
  "channelId": "default",
  "priority": "high"
}
```

**Response:**
```json
{
  "success": true,
  "messageId": "0:1234567890123:abc123def456",
  "message": "Notification sent successfully",
  "error": null
}
```

### 2. Send Bulk Notifications

**Endpoint:** `POST /api/notification/send-bulk`

**Request Body:**
```json
{
  "deviceTokens": [
    "TOKEN_1",
    "TOKEN_2",
    "TOKEN_3"
  ],
  "title": "Alert",
  "body": "Bulk notification message",
  "data": {
    "action": "update",
    "url": "https://example.com"
  },
  "priority": "high"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Notifications sent to 3 out of 3 devices",
  "successCount": 3,
  "failureCount": 0,
  "failedTokens": null
}
```

### 3. Send Topic Notification

**Endpoint:** `POST /api/notification/send-topic`

**Request Body:**
```json
{
  "topic": "sports",
  "title": "Score Update",
  "body": "Final score: Team A 3 - Team B 1",
  "data": {
    "match_id": "123456",
    "sport": "football"
  },
  "priority": "high"
}
```

**Response:**
```json
{
  "success": true,
  "messageId": "0:1234567890123:abc123def456",
  "message": "Notification sent to topic successfully"
}
```

### 4. Subscribe Device to Topic

**Endpoint:** `POST /api/notification/subscribe-topic`

**Request Body:**
```json
{
  "deviceToken": "YOUR_DEVICE_TOKEN",
  "topic": "sports"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Successfully subscribed to topic 'sports'"
}
```

### 5. Unsubscribe Device from Topic

**Endpoint:** `POST /api/notification/unsubscribe-topic`

**Query Parameters:**
- `deviceToken`: Device token
- `topic`: Topic name

**Example:** `POST /api/notification/unsubscribe-topic?deviceToken=YOUR_TOKEN&topic=sports`

**Response:**
```json
{
  "success": true,
  "message": "Successfully unsubscribed from topic 'sports'"
}
```

### 6. Health Check

**Endpoint:** `GET /api/notification/health`

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2024-01-15T10:30:00Z",
  "version": "1.0.0"
}
```

## 📱 Flutter Integration

### Getting Device Token

```dart
import 'package:firebase_messaging/firebase_messaging.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  initializeFirebase();
  runApp(const MyApp());
}

void initializeFirebase() async {
  await Firebase.initializeApp();
  
  // Get device token
  String? token = await FirebaseMessaging.instance.getToken();
  print('Device Token: $token');
  
  // Listen for token refresh
  FirebaseMessaging.instance.onTokenRefresh.listen((newToken) {
    print('Token Refreshed: $newToken');
    // Send new token to your backend
  });
}
```

### Sending Notification from Flutter

```dart
import 'package:http/http.dart' as http;
import 'dart:convert';

Future<void> sendNotification(String deviceToken, String title, String body) async {
  try {
    final response = await http.post(
      Uri.parse('https://your-api-url/api/notification/send'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'deviceToken': deviceToken,
        'title': title,
        'body': body,
        'data': {'key': 'value'},
        'priority': 'high'
      }),
    );

    if (response.statusCode == 200) {
      print('Notification sent successfully');
    } else {
      print('Failed to send notification: ${response.body}');
    }
  } catch (e) {
    print('Error: $e');
  }
}
```

## 🔐 Security Considerations

1. **Firebase Credentials**: Keep `service-account.json` secure and never commit to version control
2. **API Authentication**: Add authentication middleware for production (JWT, OAuth2, etc.)
3. **CORS**: Update CORS policy in `Program.cs` to allow only trusted domains
4. **HTTPS**: Always use HTTPS in production
5. **Rate Limiting**: Implement rate limiting to prevent abuse
6. **Input Validation**: All inputs are validated before processing

### Example: Add Authentication

Add to `Program.cs`:
```csharp
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = "your-auth-provider";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false
        };
    });

app.UseAuthentication();
app.UseAuthorization();
```

Add to controller:
```csharp
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    // ...
}
```

## 📊 Example Requests (cURL)

### Single Notification
```bash
curl -X POST https://localhost:5001/api/notification/send \
  -H "Content-Type: application/json" \
  -d '{
    "deviceToken": "YOUR_TOKEN",
    "title": "Test",
    "body": "Hello World"
  }'
```

### Bulk Notification
```bash
curl -X POST https://localhost:5001/api/notification/send-bulk \
  -H "Content-Type: application/json" \
  -d '{
    "deviceTokens": ["TOKEN1", "TOKEN2"],
    "title": "Test",
    "body": "Bulk message"
  }'
```

### Topic Notification
```bash
curl -X POST https://localhost:5001/api/notification/send-topic \
  -H "Content-Type: application/json" \
  -d '{
    "topic": "news",
    "title": "Breaking News",
    "body": "Check this out"
  }'
```

## 🐛 Troubleshooting

### Issue: "service-account.json not found"
**Solution**: Place your Firebase service account JSON file in the project root directory

### Issue: "Failed to initialize Firebase"
**Solution**: Verify the service-account.json file is valid and has proper formatting

### Issue: HTTPS certificate warning
**Solution**: For development, ignore the warning or add the certificate to trusted roots. For production, use proper SSL certificates

### Issue: CORS errors
**Solution**: Update the CORS policy in `Program.cs` to match your Flutter app's domain

## 📦 Project Files Structure

```
Program.cs              - Application startup and configuration
appsettings.json        - Configuration settings
Controllers/
  └── NotificationController.cs    - API endpoints
Services/
  ├── IFCMService.cs              - Service interface
  └── FCMService.cs               - FCM implementation
Models/
  └── NotificationModels.cs        - Request/Response models
FCMNotificationAPI.csproj          - Project file with dependencies
```

## 🚀 Deployment

### Docker Deployment

Create `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app/out .
COPY service-account.json .
EXPOSE 80
ENTRYPOINT ["dotnet", "FCMNotificationAPI.dll"]
```

Build and run:
```bash
docker build -t fcm-api .
docker run -p 5000:80 fcm-api
```

### Azure Deployment
```bash
dotnet publish -c Release
# Upload to Azure App Service
```

## 📝 Logging

All operations are logged using ILogger. View logs:

**Development**: Console output
**Production**: Configure to your preferred logging provider (Application Insights, Serilog, etc.)

## 🤝 Contributing

Feel free to extend this project with:
- Database integration for token management
- Advanced notification scheduling
- Analytics and reporting
- Admin dashboard
- Multi-tenant support

## 📄 License

MIT License

## 📞 Support

For issues or questions:
1. Check the troubleshooting section
2. Review Firebase Admin SDK documentation
3. Check FCM best practices guide

## 🔗 Useful Resources

- [Firebase Console](https://console.firebase.google.com/)
- [Firebase Admin SDK .NET](https://firebase.google.com/docs/admin/setup#c_net)
- [FCM Documentation](https://firebase.google.com/docs/cloud-messaging)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
