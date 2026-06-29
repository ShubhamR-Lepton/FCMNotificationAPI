using Microsoft.AspNetCore.Mvc;
using FCMNotificationAPI.Models;
using FCMNotificationAPI.Services;

namespace FCMNotificationAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly IFCMService _fcmService;
    private readonly ILogger<NotificationController> _logger;

    public NotificationController(IFCMService fcmService, ILogger<NotificationController> logger)
    {
        _fcmService = fcmService;
        _logger = logger;
    }

    /// <summary>
    /// Send notification to a single device
    /// </summary>
    /// <param name="request">Notification details</param>
    /// <returns>Notification response with status</returns>
    [HttpPost("send")]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NotificationResponse>> SendNotification([FromBody] SendNotificationRequest request)
    {
        _logger.LogInformation($"Received request to send notification to device: {request.DeviceToken}");

        if (!ModelState.IsValid)
        {
            return BadRequest(new NotificationResponse
            {
                Success = false,
                Error = "Invalid request model",
                Message = "Please check your request parameters"
            });
        }

        var response = await _fcmService.SendNotificationAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Send notification to multiple devices
    /// </summary>
    /// <param name="request">Bulk notification details with multiple device tokens</param>
    /// <returns>Notification response with success/failure counts</returns>
    [HttpPost("send-bulk")]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NotificationResponse>> SendBulkNotification([FromBody] SendBulkNotificationRequest request)
    {
        _logger.LogInformation($"Received request to send bulk notification to {request.DeviceTokens?.Count} devices");

        if (!ModelState.IsValid || request.DeviceTokens?.Count == 0)
        {
            return BadRequest(new NotificationResponse
            {
                Success = false,
                Error = "Invalid request model",
                Message = "Please provide at least one device token"
            });
        }

        var response = await _fcmService.SendBulkNotificationAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Send notification to all devices subscribed to a topic
    /// </summary>
    /// <param name="request">Topic notification details</param>
    /// <returns>Notification response with message ID</returns>
    [HttpPost("send-topic")]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NotificationResponse>> SendTopicNotification([FromBody] SendTopicNotificationRequest request)
    {
        _logger.LogInformation($"Received request to send notification to topic: {request.Topic}");

        if (!ModelState.IsValid)
        {
            return BadRequest(new NotificationResponse
            {
                Success = false,
                Error = "Invalid request model",
                Message = "Please check your request parameters"
            });
        }

        var response = await _fcmService.SendTopicNotificationAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Subscribe a device to a topic
    /// </summary>
    /// <param name="request">Device token and topic name</param>
    /// <returns>Subscription response</returns>
    [HttpPost("subscribe-topic")]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NotificationResponse>> SubscribeToTopic([FromBody] SubscribeToTopicRequest request)
    {
        _logger.LogInformation($"Received request to subscribe device {request.DeviceToken} to topic {request.Topic}");

        if (!ModelState.IsValid)
        {
            return BadRequest(new NotificationResponse
            {
                Success = false,
                Error = "Invalid request model",
                Message = "Please provide device token and topic"
            });
        }

        var response = await _fcmService.SubscribeToTopicAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Unsubscribe a device from a topic
    /// </summary>
    /// <param name="deviceToken">Device token</param>
    /// <param name="topic">Topic name</param>
    /// <returns>Unsubscription response</returns>
    [HttpPost("unsubscribe-topic")]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NotificationResponse>> UnsubscribeFromTopic([FromQuery] string deviceToken, [FromQuery] string topic)
    {
        _logger.LogInformation($"Received request to unsubscribe device {deviceToken} from topic {topic}");

        if (string.IsNullOrWhiteSpace(deviceToken) || string.IsNullOrWhiteSpace(topic))
        {
            return BadRequest(new NotificationResponse
            {
                Success = false,
                Error = "Invalid parameters",
                Message = "Device token and topic are required"
            });
        }

        var response = await _fcmService.UnsubscribeFromTopicAsync(deviceToken, topic);
        return Ok(response);
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    public ActionResult<object> HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }
}
