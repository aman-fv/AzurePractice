using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzurePractice.Functions.Blobs.AzFunctions;

public class BlobFunctions
{
    private readonly ILogger<BlobFunctions> _logger;

    public BlobFunctions(ILogger<BlobFunctions> logger)
    {
        _logger = logger;
    }

    [Function(nameof(BlobFunctions))]
    public async Task Run([BlobTrigger("uploads/{name}", Connection = "AzureWebJobsStorage")] Stream stream, string name)
    {
        using var blobStreamReader = new StreamReader(stream);
        var content = await blobStreamReader.ReadToEndAsync();
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name, content);
    }
}