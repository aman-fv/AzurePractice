using AzurePractice.Shared.Dtos;
using AzurePractice.Shared.Helpers;
using AzurePractice.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace AzurePractice.Functions.Core.AzFunctions;

public class HttpFunctions
{
    private readonly ILogger<HttpFunctions> _logger;

    public HttpFunctions(ILogger<HttpFunctions> logger)
    {
        _logger = logger;
    }

    [Function("HttpGetFunction")]
    public IActionResult GetCall([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions! " + req.Query["name"]);
    }

    [Function("HttpPostFunction")]
    public async Task<IActionResult> PostCall([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        _logger.LogInformation("POST test function received a request.");

        string requestBody;
        using (var reader = new StreamReader(req.Body))
        {
            requestBody = await reader.ReadToEndAsync();
        }
        return new OkObjectResult(new
        {
            message = "POST received",
            body = requestBody
        });
    }

    [Function("HttpGet")]
    public IActionResult Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "hello")] HttpRequest req)
    {
        var name = req.Query["name"].ToString();
        _logger.LogInformation("HttpGet called with name={Name}", name);

        var greeting = string.IsNullOrWhiteSpace(name) ? "Hello from Azure Functions!" : $"Hello, {name}!";
        return new OkObjectResult(ApiResponse<string>.Ok(greeting));
    }

    [Function("HttpPostOrder")]
    public async Task<IActionResult> PostOrder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "orders")] HttpRequest req)
    {
        using var reader = new StreamReader(req.Body);
        var body = await reader.ReadToEndAsync();

        var order = JsonHelper.Deserialize<OrderMessage>(body);
        if (order is null || string.IsNullOrWhiteSpace(order.CustomerId))
        {
            return new BadRequestObjectResult(ApiResponse<OrderMessage>.Fail("Invalid order payload."));
        }

        _logger.LogInformation("Received order {OrderId} for customer {CustomerId}", order.OrderId, order.CustomerId);
        return new OkObjectResult(ApiResponse<OrderMessage>.Ok(order, "Order accepted."));
    }
}