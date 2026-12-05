using AzurePractice.Shared.Helpers;
using AzurePractice.Shared.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzurePractice.Functions.EventHubs.AzFuntions;
public class EventHubFunctions
{
    private readonly ILogger<EventHubFunctions> _logger;

    public EventHubFunctions(ILogger<EventHubFunctions> logger)
    {
        _logger = logger;
    }

    [Function("OnOrderEvents")]
    public void Run([EventHubTrigger("orders", Connection = "EventHubConnection")] string[] events)
    {
        foreach (var payload in events)
        {
            var order = JsonHelper.Deserialize<OrderMessage>(payload);
            _logger.LogInformation("Event received for order {OrderId}", order?.OrderId ?? "<unknown>");
        }
    }
}