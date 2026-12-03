namespace eCommerce.Mvc.UI.CustomMiddlewares;

public class LoginMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"Before class: {context.Request.Path}");
        await next(context);
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"After class: {context.Response.StatusCode}");

    }

}
