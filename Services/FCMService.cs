using FirebaseAdmin.Messaging;
using FCMNotificationAPI.Models;

namespace FCMNotificationAPI.Services;

public class FCMService : IFCMService
{
    private readonly ILogger<FCMService> _logger;

    public FCMService(ILogger<FCMService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Send notification to a single device
    /// </summary>
    public async Task<NotificationResponse> SendNotificationAsync(SendNotificationRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.DeviceToken))
            {
                return new NotificationResponse
                {
                    Success = false,
                    Error = "Device token is required",
                    Message = "Failed to send notification"
                };
            }

            var message = BuildMessage(request.DeviceToken, request.Title, request.Body, 
                request.Data, request.Badge, request.Sound, request.ChannelId, request.Priority);

            var messageId = await FirebaseMessaging.DefaultInstance.SendAsync(message);

            _logger.LogInformation($"Notification sent successfully to {request.DeviceToken}. Message ID: {messageId}");

            return new NotificationResponse
            {
                Success = true,
                MessageId = messageId,
                Message = "Notification sent successfully"
            };
        }
        catch (FirebaseMessagingException ex)
        {
            _logger.LogError($"Firebase Messaging error: {ex.Message}");
            return new NotificationResponse
            {
                Success = false,
                Error = ex.Message,
                Message = "Failed to send notification"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending notification: {ex.Message}");
            return new NotificationResponse
            {
                Success = false,
                Error = ex.Message,
                Message = "An unexpected error occurred"
            };
        }
    }

    /// <summary>
    /// Send notification to multiple devices
    /// </summary>
    public async Task<NotificationResponse> SendBulkNotificationAsync(SendBulkNotificationRequest request)
    {
        try
        {
            if (request.DeviceTokens == null || request.DeviceTokens.Count == 0)
            {
                return new NotificationResponse
                {
                    Success = false,
                    Error = "At least one device token is required",
                    Message = "Failed to send notifications"
                };
            }

            var tasks = request.DeviceTokens
                .Select(token => SendNotificationAsync(new SendNotificationRequest
                {
                    DeviceToken = token,
                    Title = request.Title,
                    Body = request.Body,
                    Data = request.Data,
                    Badge = request.Badge,
                    Sound = request.Sound,
                    ChannelId = request.ChannelId,
                    Priority = request.Priority
                }))
                .ToList();

            var results = await Task.WhenAll(tasks);

            var successCount = results.Count(r => r.Success);
            var failureCount = results.Count(r => !r.Success);
            var failedTokens = new Dictionary<string, string>();

            for (int i = 0; i < results.Length; i++)
            {
                if (!results[i].Success)
                {
                    failedTokens[request.DeviceTokens[i]] = results[i].Error ?? "Unknown error";
                }
            }

            _logger.LogInformation($"Bulk notification sent. Success: {successCount}, Failure: {failureCount}");

            return new NotificationResponse
            {
                Success = failureCount == 0,
                Message = $"Notifications sent to {successCount} out of {request.DeviceTokens.Count} devices",
                SuccessCount = successCount,
                FailureCount = failureCount,
                FailedTokens = failureCount > 0 ? failedTokens : null
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error in bulk notification: {ex.Message}");
            return new NotificationResponse
            {
                Success = false,
                Error = ex.Message,
                Message = "An unexpected error occurred during bulk send"
            };
        }
    }

    /// <summary>
    /// Send notification to a topic
    /// </summary>
    public async Task<NotificationResponse> SendTopicNotificationAsync(SendTopicNotificationRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Topic))
            {
                return new NotificationResponse
                {
                    Success = false,
                    Error = "Topic is required",
                    Message = "Failed to send notification"
                };
            }

            var message = new Message
            {
                Topic = request.Topic,
                Notification = new Notification
                {
                    Title = request.Title,
                    Body = request.Body
                },
                Data = request.Data ?? new Dictionary<string, string>(),
                Android = new AndroidConfig
                {
                    Priority = request.Priority == "high" ? Priority.High : Priority.Normal,
                    Notification = new AndroidNotification
                    {
                        Title = request.Title,
                        Body = request.Body,
                        ChannelId = "default"
                    }
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps
                    {
                        Alert = new ApsAlert
                        {
                            Title = request.Title,
                            Body = request.Body
                        },
                        Sound = "default"
                    }
                }
            };

            var messageId = await FirebaseMessaging.DefaultInstance.SendAsync(message);

            _logger.LogInformation($"Topic notification sent successfully to topic '{request.Topic}'. Message ID: {messageId}");

            return new NotificationResponse
            {
                Success = true,
                MessageId = messageId,
                Message = "Notification sent to topic successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending topic notification: {ex.Message}");
            return new NotificationResponse
            {
                Success = false,
                Error = ex.Message,
                Message = "Failed to send topic notification"
            };
        }
    }

    /// <summary>
    /// Subscribe device to topic
    /// </summary>
    public async Task<NotificationResponse> SubscribeToTopicAsync(SubscribeToTopicRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.DeviceToken) || string.IsNullOrWhiteSpace(request.Topic))
            {
                return new NotificationResponse
                {
                    Success = false,
                    Error = "Device token and topic are required",
                    Message = "Failed to subscribe"
                };
            }

            var result = await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(
                new List<string> { request.DeviceToken },
                request.Topic);

            _logger.LogInformation($"Device {request.DeviceToken} subscribed to topic '{request.Topic}'");

            return new NotificationResponse
            {
                Success = true,
                Message = $"Successfully subscribed to topic '{request.Topic}'"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error subscribing to topic: {ex.Message}");
            return new NotificationResponse
            {
                Success = false,
                Error = ex.Message,
                Message = "Failed to subscribe to topic"
            };
        }
    }

    /// <summary>
    /// Unsubscribe device from topic
    /// </summary>
    public async Task<NotificationResponse> UnsubscribeFromTopicAsync(string deviceToken, string topic)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(deviceToken) || string.IsNullOrWhiteSpace(topic))
            {
                return new NotificationResponse
                {
                    Success = false,
                    Error = "Device token and topic are required",
                    Message = "Failed to unsubscribe"
                };
            }

            var result = await FirebaseMessaging.DefaultInstance.UnsubscribeFromTopicAsync(
                new List<string> { deviceToken },
                topic);

            _logger.LogInformation($"Device {deviceToken} unsubscribed from topic '{topic}'");

            return new NotificationResponse
            {
                Success = true,
                Message = $"Successfully unsubscribed from topic '{topic}'"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error unsubscribing from topic: {ex.Message}");
            return new NotificationResponse
            {
                Success = false,
                Error = ex.Message,
                Message = "Failed to unsubscribe from topic"
            };
        }
    }

    /// <summary>
    /// Build a Message object for FCM
    /// </summary>
    private static Message BuildMessage(string deviceToken, string title, string body,
        Dictionary<string, string>? data, int? badge, string? sound, string? channelId, string? priority)
    {
        var androidPriority = priority == "high" ? Priority.High : Priority.Normal;

        var message = new Message
        {
            Token = deviceToken,
            Notification = new Notification
            {
                Title = title,
                Body = body
            },
            Data = data ?? new Dictionary<string, string>(),
            Android = new AndroidConfig
            {
                Priority = androidPriority,
                Notification = new AndroidNotification
                {
                    Title = title,
                    Body = body,
                    ChannelId = channelId ?? "default",
                    Sound = sound ?? "default"
                }
            },
            Apns = new ApnsConfig
            {
                Aps = new Aps
                {
                    Alert = new ApsAlert
                    {
                        Title = title,
                        Body = body
                    },
                    Badge = badge,
                    Sound = sound ?? "default"
                }
            },
            Webpush = new WebpushConfig
            {
                Notification = new WebpushNotification
                {
                    Title = title,
                    Body = body
                }
            }
        };

        return message;
    }
}
