using Microsoft.AspNetCore.Mvc.Filters;

namespace BookStore.Filters
{
    public class LoggingActionFilter
        : ActionFilterAttribute
    {
        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            Console.WriteLine(
                $"Action Started: " +
                $"{context.ActionDescriptor.DisplayName}");

            base.OnActionExecuting(context);
        }

        public override void OnActionExecuted(
            ActionExecutedContext context)
        {
            Console.WriteLine(
                $"Action Finished: " +
                $"{context.ActionDescriptor.DisplayName}");

            base.OnActionExecuted(context);
        }
    }
}
