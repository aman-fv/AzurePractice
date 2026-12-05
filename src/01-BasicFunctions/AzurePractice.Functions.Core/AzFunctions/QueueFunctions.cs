using Azure.Storage.Queues.Models;
using AzurePractice.Shared.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzurePractice.Functions.Core.AzFunctions;

public class QueueFunctions
{
    private readonly ILogger<QueueFunctions> _logger;

    public QueueFunctions(ILogger<QueueFunctions> logger)
    {
        _logger = logger;
    }

    [Function(nameof(QueueFunctions))]
    public void Run([QueueTrigger("orders", Connection = "AzureWebJobsStorage")] QueueMessage message)
    {
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);
    }

    [Function("ProcessOrderQueue")]
    public void Run([QueueTrigger("orders", Connection = "AzureWebJobsStorage")] OrderMessage order)
    {
        _logger.LogInformation("Processing order {OrderId} for {CustomerId}, amount {Amount}",
            order.OrderId, order.CustomerId, order.Amount);
    }
}