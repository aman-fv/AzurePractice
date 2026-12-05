using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzurePractice.Functions.Core.AzFunctions;

public class TimerFunctions
{
    private readonly ILogger _logger;

    public TimerFunctions(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<TimerFunctions>();
    }

    [Function("TimerFunctions")]
    public void Run([TimerTrigger("*/10 * * * * *")] TimerInfo myTimer) // 10 Seconds
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }

    //[Function("EveryMinuteTimer")]
    //public void EveryMinuteTimer([TimerTrigger("0 */1 * * * *")] TimerInfo timer)
    //{
    //    _logger.LogInformation("Timer executed at {Now:O}. Next run: {Next:O}",
    //        DateTimeOffset.UtcNow, timer.ScheduleStatus?.Next);
    //}
}