# FCM API - Complete Examples & Response Codes

## 1. Send Notification to Single Device

### Request
```http
POST /api/notification/send HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "deviceToken": "c4w6ygkPb0g1YGVAZ_7Sg7:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3X",
  "title": "Welcome Back",
  "body": "Welcome to our app! Check out new features.",
  "data": {
    "screen": "home",
    "user_id": "12345",
    "promo_code": "WELCOME20"
  },
  "badge": 1,
  "sound": "default",
  "channelId": "default",
  "priority": "high"
}
```

### Success Response (200 OK)
```json
{
  "success": true,
  "messageId": "0:1705308600123:abc123def456ghi789jkl012",
  "message": "Notification sent successfully",
  "error": null,
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

### Error Response (400 Bad Request)
```json
{
  "success": false,
  "messageId": null,
  "message": "Failed to send notification",
  "error": "Invalid registration token provided",
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

---

## 2. Send Bulk Notifications

### Request
```http
POST /api/notification/send-bulk HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "deviceTokens": [
    "c4w6ygkPb0g1YGVAZ_7Sg7:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3X",
    "d5x7zhkPb0g1YGVAZ_7Sg8:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3Y",
    "e6y8zhkPb0g1YGVAZ_7Sg9:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3Z"
  ],
  "title": "Flash Sale",
  "body": "50% off on all products. Offer ends in 24 hours!",
  "data": {
    "campaign_id": "flash_sale_2024_01",
    "discount_percentage": "50",
    "end_time": "2024-01-16T10:00:00Z"
  },
  "priority": "high"
}
```

### Success Response (200 OK)
```json
{
  "success": true,
  "messageId": null,
  "message": "Notifications sent to 3 out of 3 devices",
  "error": null,
  "successCount": 3,
  "failureCount": 0,
  "failedTokens": null
}
```

### Partial Failure Response (200 OK)
```json
{
  "success": false,
  "messageId": null,
  "message": "Notifications sent to 2 out of 3 devices",
  "error": null,
  "successCount": 2,
  "failureCount": 1,
  "failedTokens": {
    "d5x7zhkPb0g1YGVAZ_7Sg8:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3Y": "Invalid registration token provided"
  }
}
```

---

## 3. Send Topic Notification

### Request
```http
POST /api/notification/send-topic HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "topic": "breaking_news",
  "title": "Breaking News",
  "body": "Major update on climate change accord",
  "data": {
    "news_id": "news_2024_001",
    "category": "environment",
    "priority_level": "critical",
    "link": "https://example.com/news/climate-accord"
  },
  "priority": "high"
}
```

### Success Response (200 OK)
```json
{
  "success": true,
  "messageId": "0:1705308600200:xyz789abc456def123ghi890",
  "message": "Notification sent to topic successfully",
  "error": null,
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

### Error Response - Invalid Topic (200 OK)
```json
{
  "success": false,
  "messageId": null,
  "message": "Failed to send topic notification",
  "error": "Topic name must not contain /, %, or newline characters",
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

---

## 4. Subscribe Device to Topic

### Request
```http
POST /api/notification/subscribe-topic HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "deviceToken": "c4w6ygkPb0g1YGVAZ_7Sg7:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3X",
  "topic": "breaking_news"
}
```

### Success Response (200 OK)
```json
{
  "success": true,
  "messageId": null,
  "message": "Successfully subscribed to topic 'breaking_news'",
  "error": null,
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

### Error Response (200 OK)
```json
{
  "success": false,
  "messageId": null,
  "message": "Failed to subscribe",
  "error": "Device token and topic are required",
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

---

## 5. Unsubscribe Device from Topic

### Request
```http
POST /api/notification/unsubscribe-topic?deviceToken=c4w6ygkPb0g1YGVAZ_7Sg7:APA91bF2x8W5k_zV9pK3mL8n5O2q9R4s7T8u1V2w3X&topic=breaking_news HTTP/1.1
Host: localhost:5001
Content-Type: application/json
```

### Success Response (200 OK)
```json
{
  "success": true,
  "messageId": null,
  "message": "Successfully unsubscribed from topic 'breaking_news'",
  "error": null,
  "successCount": null,
  "failureCount": null,
  "failedTokens": null
}
```

---

## 6. Health Check

### Request
```http
GET /api/notification/health HTTP/1.1
Host: localhost:5001
```

### Response (200 OK)
```json
{
  "status": "healthy",
  "timestamp": "2024-01-15T10:30:45Z",
  "version": "1.0.0"
}
```

---

## HTTP Status Codes

| Status Code | Meaning | Example |
|---|---|---|
| 200 OK | Request processed successfully | Notification sent or queued |
| 400 Bad Request | Invalid request parameters | Missing required fields |
| 500 Internal Server Error | Server error | Firebase initialization failed |

**Note:** Even with status 200, check the `success` field in response to confirm if operation succeeded.

---

## Common Error Messages

### Invalid Device Token
```json
{
  "success": false,
  "error": "Invalid registration token provided",
  "message": "Failed to send notification"
}
```
**Fix:** Verify device token is correct and hasn't been revoked

### Firebase Not Initialized
```json
{
  "success": false,
  "error": "Failed to initialize Firebase",
  "message": "An unexpected error occurred"
}
```
**Fix:** Ensure `service-account.json` exists and is valid

### Device Token and Topic Required
```json
{
  "success": false,
  "error": "Device token and topic are required",
  "message": "Failed to subscribe"
}
```
**Fix:** Include both `deviceToken` and `topic` in request

### Invalid Topic Name
```json
{
  "success": false,
  "error": "Topic name must not contain /, %, or newline characters",
  "message": "Failed to send topic notification"
}
```
**Fix:** Use valid topic names (alphanumeric, underscore, hyphen only)

---

## Request Size Limits

- **Device Token**: Up to 200+ characters
- **Title**: Maximum 65 characters
- **Body**: Maximum 240 characters
- **Data Payload**: Maximum 4KB
- **Bulk Tokens**: Up to 500 tokens per request

---

## Response Time

- **Single Notification**: ~100-500ms
- **Bulk Notification**: ~500ms-5s (depending on token count)
- **Topic Notification**: ~100-500ms

---

## Best Practices

### Do's ✅
- Always validate device tokens before sending
- Include meaningful data payloads
- Use high priority only for time-sensitive messages
- Implement retry logic for failed requests
- Monitor API health endpoint regularly

### Don'ts ❌
- Don't expose API endpoints publicly without authentication
- Don't send excessive notifications to same device
- Don't ignore failed device tokens
- Don't commit `service-account.json` to version control
- Don't include sensitive information in notification data

---

## cURL Examples

### Send Single Notification
```bash
curl -X POST https://localhost:5001/api/notification/send \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "deviceToken": "YOUR_TOKEN",
    "title": "Hello",
    "body": "This is a test",
    "priority": "high"
  }'
```

### Send Bulk Notifications
```bash
curl -X POST https://localhost:5001/api/notification/send-bulk \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "deviceTokens": ["TOKEN1", "TOKEN2"],
    "title": "Alert",
    "body": "Bulk message",
    "priority": "high"
  }'
```

### Send Topic Notification
```bash
curl -X POST https://localhost:5001/api/notification/send-topic \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "topic": "news",
    "title": "News Alert",
    "body": "Check this out",
    "priority": "high"
  }'
```

### Subscribe to Topic
```bash
curl -X POST https://localhost:5001/api/notification/subscribe-topic \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "deviceToken": "YOUR_TOKEN",
    "topic": "news"
  }'
```

### Health Check
```bash
curl -X GET https://localhost:5001/api/notification/health -k
```

---

## Troubleshooting Response Issues

| Symptom | Possible Cause | Solution |
|---------|---|---|
| All requests fail with 500 | Firebase not initialized | Check service-account.json location |
| Partial failures in bulk | Some tokens invalid | Remove failed tokens from your DB |
| Notification appears delayed | FCM queue backup | Wait or retry later |
| Notification never arrives | Wrong device token | Verify token with Firebase Console |
| CORS error | Wrong domain origin | Update CORS policy in code |

