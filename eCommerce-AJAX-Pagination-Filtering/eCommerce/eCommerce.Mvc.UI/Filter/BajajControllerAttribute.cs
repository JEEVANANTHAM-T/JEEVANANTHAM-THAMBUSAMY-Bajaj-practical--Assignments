using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public class BajajControllerAttribute : Attribute, IActionFilter
{
    public void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Controller Level Filter - OnActionExecuted");
     }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Controller Level Filter - OnActionExecuting");
    }
}
