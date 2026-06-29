namespace FCMNotificationAPI.Models;

/// <summary>
/// Request model for sending notifications to single device
/// </summary>
public class SendNotificationRequest
{
    /// <summary>
    /// Device token from Flutter app (from FirebaseMessaging.instance.getToken())
    /// </summary>
    public string DeviceToken { get; set; } = string.Empty;

    /// <summary>
    /// Notification title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification body/message
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Optional: Custom data payload to send with notification
    /// </summary>
    public Dictionary<string, string>? Data { get; set; }

    /// <summary>
    /// Optional: Badge count for iOS
    /// </summary>
    public int? Badge { get; set; }

    /// <summary>
    /// Optional: Sound file name (without extension) for notification
    /// </summary>
    public string? Sound { get; set; }

    /// <summary>
    /// Optional: Channel ID for Android notifications
    /// </summary>
    public string? ChannelId { get; set; } = "default";

    /// <summary>
    /// Optional: Priority level (high, normal)
    /// </summary>
    public string? Priority { get; set; } = "high";
}

/// <summary>
/// Request model for sending notifications to multiple devices
/// </summary>
public class SendBulkNotificationRequest
{
    /// <summary>
    /// List of device tokens
    /// </summary>
    public List<string> DeviceTokens { get; set; } = new();

    /// <summary>
    /// Notification title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification body/message
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Optional: Custom data payload
    /// </summary>
    public Dictionary<string, string>? Data { get; set; }

    /// <summary>
    /// Optional: Badge count
    /// </summary>
    public int? Badge { get; set; }

    /// <summary>
    /// Optional: Sound file name
    /// </summary>
    public string? Sound { get; set; }

    /// <summary>
    /// Optional: Channel ID for Android
    /// </summary>
    public string? ChannelId { get; set; } = "default";

    /// <summary>
    /// Optional: Priority level
    /// </summary>
    public string? Priority { get; set; } = "high";
}

/// <summary>
/// Response model for notification sending
/// </summary>
public class NotificationResponse
{
    /// <summary>
    /// Indicates if notification was sent successfully
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// FCM message ID(s)
    /// </summary>
    public string? MessageId { get; set; }

    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Error details if any
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// Number of successful sends (for bulk operations)
    /// </summary>
    public int? SuccessCount { get; set; }

    /// <summary>
    /// Number of failed sends (for bulk operations)
    /// </summary>
    public int? FailureCount { get; set; }

    /// <summary>
    /// Failed device tokens with reasons (for bulk operations)
    /// </summary>
    public Dictionary<string, string>? FailedTokens { get; set; }
}

/// <summary>
/// Request model for subscribing device to topic
/// </summary>
public class SubscribeToTopicRequest
{
    /// <summary>
    /// Device token
    /// </summary>
    public string DeviceToken { get; set; } = string.Empty;

    /// <summary>
    /// Topic name to subscribe to
    /// </summary>
    public string Topic { get; set; } = string.Empty;
}

/// <summary>
/// Request model for sending topic notifications
/// </summary>
public class SendTopicNotificationRequest
{
    /// <summary>
    /// Topic name
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Notification title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification body
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Optional: Custom data payload
    /// </summary>
    public Dictionary<string, string>? Data { get; set; }

    /// <summary>
    /// Optional: Priority level
    /// </summary>
    public string? Priority { get; set; } = "high";
}
