# Quick Start Guide - FCM Notification API

## 5-Minute Setup

### 1. Download/Clone Files
Copy all the files provided into a new folder:
```
FCMNotificationAPI/
```

### 2. Add Firebase Credentials
1. Go to Firebase Console → Your Project → Settings → Service Accounts
2. Click "Generate New Private Key" 
3. Save as `service-account.json` in the project root folder

### 3. Run the Project
```bash
# Open terminal in project folder
dotnet restore
dotnet run
```

Your API is now running at: **https://localhost:5001**

### 4. Test Endpoints
Open browser and visit: **https://localhost:5001/swagger**

You'll see all available endpoints with a test interface.

## API Quick Reference

### Send Notification (Single Device)
```
POST https://localhost:5001/api/notification/send

Body:
{
  "deviceToken": "YOUR_DEVICE_TOKEN",
  "title": "Hello",
  "body": "This is a test"
}
```

### Send to Multiple Devices
```
POST https://localhost:5001/api/notification/send-bulk

Body:
{
  "deviceTokens": ["TOKEN_1", "TOKEN_2"],
  "title": "Alert",
  "body": "Bulk message"
}
```

### Send to Topic
```
POST https://localhost:5001/api/notification/send-topic

Body:
{
  "topic": "news",
  "title": "News Alert",
  "body": "Breaking news here"
}
```

### Subscribe Device to Topic
```
POST https://localhost:5001/api/notification/subscribe-topic

Body:
{
  "deviceToken": "YOUR_TOKEN",
  "topic": "news"
}
```

## Getting Device Token from Flutter

```dart
String? token = await FirebaseMessaging.instance.getToken();
print('Device Token: $token');
```

## Common Issues

| Issue | Solution |
|-------|----------|
| service-account.json not found | Place it in project root folder |
| Localhost certificate error | It's normal in development, ignore it |
| Cannot access https://localhost:5001 | Make sure app is running with `dotnet run` |
| CORS errors | Check your Flutter app origin matches CORS settings |
| Notification not received | Verify device token is correct and app has notification permissions |

## File Structure
```
├── Program.cs                          (Main configuration)
├── appsettings.json                    (Settings)
├── Controllers/NotificationController  (API endpoints)
├── Services/FCMService                 (Push logic)
├── Services/IFCMService               (Interface)
├── Models/NotificationModels           (Data models)
└── FCMNotificationAPI.csproj          (Project file)
```

## Next Steps

1. ✅ Get device token from your Flutter app
2. ✅ Test the API using Swagger
3. ✅ Integrate into your Flutter app
4. ✅ Deploy to production (Azure, AWS, etc.)

## Support

- See `README.md` for detailed documentation
- Check troubleshooting section in README for common issues
- Visit Firebase docs: https://firebase.google.com/docs/cloud-messaging

---

**You're all set!** 🚀 Your FCM API is ready to send push notifications!
