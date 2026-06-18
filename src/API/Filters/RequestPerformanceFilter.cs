using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace API.Filters
{
    public class RequestPerformanceFilter : ActionFilterAttribute
    {
        private Stopwatch? _stopwatch;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch?.Stop();
            var elapsedMilliseconds = _stopwatch?.ElapsedMilliseconds ?? 0;

            if (elapsedMilliseconds > 500)
            {
                var actionName = context.ActionDescriptor.DisplayName;
                System.Console.WriteLine($"[PERFORMANCE WARNING] Long running request: {actionName} took {elapsedMilliseconds}ms");
            }
        }
    }
}
