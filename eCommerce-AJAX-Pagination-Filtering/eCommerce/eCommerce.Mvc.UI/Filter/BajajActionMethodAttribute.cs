using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public class BajajActionMethodAttribute : Attribute, IActionFilter
{
    public void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Action Level Filter - OnActionExecuted-After");
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Action Level Filter - OnActionExecuting-Before");
    }
}
