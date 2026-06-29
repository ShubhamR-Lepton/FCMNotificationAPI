using FCMNotificationAPI.Models;

namespace FCMNotificationAPI.Services;

public interface IFCMService
{
    /// <summary>
    /// Send notification to a single device
    /// </summary>
    Task<NotificationResponse> SendNotificationAsync(SendNotificationRequest request);

    /// <summary>
    /// Send notification to multiple devices
    /// </summary>
    Task<NotificationResponse> SendBulkNotificationAsync(SendBulkNotificationRequest request);

    /// <summary>
    /// Send notification to a topic
    /// </summary>
    Task<NotificationResponse> SendTopicNotificationAsync(SendTopicNotificationRequest request);

    /// <summary>
    /// Subscribe device to topic
    /// </summary>
    Task<NotificationResponse> SubscribeToTopicAsync(SubscribeToTopicRequest request);

    /// <summary>
    /// Unsubscribe device from topic
    /// </summary>
    Task<NotificationResponse> UnsubscribeFromTopicAsync(string deviceToken, string topic);
}
