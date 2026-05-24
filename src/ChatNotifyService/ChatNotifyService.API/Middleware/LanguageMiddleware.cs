using ChatNotifyService.BLL.Localization;

namespace ChatNotifyService.API.Middleware;

public class LanguageMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ILanguageContext langCtx)
    {
        var header = context.Request.Headers.AcceptLanguage.FirstOrDefault() ?? "en";
        langCtx.Lang = header.StartsWith("uk", StringComparison.OrdinalIgnoreCase) ? "uk" : "en";
        await next(context);
    }
}
