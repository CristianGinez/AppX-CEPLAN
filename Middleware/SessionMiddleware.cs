using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace AppX.Middleware;

public class SessionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly int _timeoutMinutes;

    private static readonly string[] PublicPrefixes =
    [
        "/account/",
        "/css/", "/js/", "/lib/", "/uploads/", "/favicon"
    ];

    public SessionMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _timeoutMinutes = config.GetValue<int>("AppSettings:SessionTimeoutMinutes", 20);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "/";

        if (IsPublicPath(path))
        {
            await _next(context);
            return;
        }

        var usuarioId = context.Session.GetInt32("UsuarioId");

        if (usuarioId == null)
        {
            // No session — individual filters will redirect; just continue
            await _next(context);
            return;
        }

        // Check server-side inactivity
        var lastStr = context.Session.GetString("LastActivity");
        if (lastStr != null &&
            DateTime.TryParse(lastStr, null,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out var lastActivity) &&
            (DateTime.UtcNow - lastActivity).TotalMinutes >= _timeoutMinutes)
        {
            context.Session.Clear();

            var tempData = context.RequestServices
                .GetRequiredService<ITempDataDictionaryFactory>()
                .GetTempData(context);
            tempData["Info"] = "Su sesi\u00f3n expir\u00f3 por inactividad. Ingrese nuevamente.";

            context.Response.Redirect("/Account/Login");
            return;
        }

        // Refresh LastActivity on every authenticated page request
        context.Session.SetString("LastActivity", DateTime.UtcNow.ToString("o"));

        await _next(context);
    }

    private static bool IsPublicPath(string path)
    {
        foreach (var prefix in PublicPrefixes)
        {
            if (path.StartsWith(prefix, StringComparison.Ordinal))
                return true;
        }
        return path == "/";
    }
}
