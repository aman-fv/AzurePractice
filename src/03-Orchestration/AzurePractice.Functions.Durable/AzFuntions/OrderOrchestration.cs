using AzurePractice.Shared.Helpers;
using AzurePractice.Shared.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace AzurePractice.Functions.Durable.AzFuntions;

public class OrderOrchestration
{
    private readonly ILogger<OrderOrchestration> _logger;

    public OrderOrchestration(ILogger<OrderOrchestration> logger)
    {
        _logger = logger;
    }

    [Function("StartOrderOrchestration")]
    public async Task<HttpResponseData> Start([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "orders/start")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        var body = await req.ReadAsStringAsync() ?? string.Empty;
        var order = JsonHelper.Deserialize<OrderMessage>(body) ?? new OrderMessage();

        var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            nameof(RunOrchestrator), order);

        _logger.LogInformation("Started orchestration {InstanceId} for order {OrderId}", instanceId, order.OrderId);

        return await client.CreateCheckStatusResponseAsync(req, instanceId);
    }

    [Function(nameof(RunOrchestrator))]
    public async Task<string> RunOrchestrator([OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var order = context.GetInput<OrderMessage>()!;

        var validated = await context.CallActivityAsync<bool>(nameof(ValidateOrder), order);
        if (!validated)
        {
            return $"Order {order.OrderId} rejected.";
        }

        await context.CallActivityAsync(nameof(ReserveInventory), order);
        await context.CallActivityAsync(nameof(ChargePayment), order);

        return $"Order {order.OrderId} completed.";
    }

    [Function(nameof(ValidateOrder))]
    public bool ValidateOrder([ActivityTrigger] OrderMessage order)
    {
        _logger.LogInformation("Validating order {OrderId}", order.OrderId);
        return order.Amount > 0 && !string.IsNullOrWhiteSpace(order.CustomerId);
    }

    [Function(nameof(ReserveInventory))]
    public void ReserveInventory([ActivityTrigger] OrderMessage order)
    {
        _logger.LogInformation("Reserving inventory for order {OrderId}", order.OrderId);
    }

    [Function(nameof(ChargePayment))]
    public void ChargePayment([ActivityTrigger] OrderMessage order)
    {
        _logger.LogInformation("Charging {Amount} for order {OrderId}", order.Amount, order.OrderId);
    }
}