namespace Beacon.DevServer.Commands;

/// <summary>
/// Builds, without starting, the server of the published game: the files of <c>webRoot</c>, and <c>/world</c>, the zip of
/// <see cref="PackWorld"/> or the reason it could not be made. Nothing is to be cached, so a republish or a saved map is
/// always seen.
/// </summary>
public sealed class BuildDevServer(PackWorld packWorld)
{
    public WebApplication Execute(string webRoot, string contentFolder, string url)
    {
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { WebRootPath = webRoot });
        builder.WebHost.UseUrls(url);
        var app = builder.Build();

        app.Use((context, next) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return next(context);
        });
        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions { ServeUnknownFileTypes = true });
        app.MapGet(pattern: "/world", handler: () => SendWorld(contentFolder));
        return app;
    }

    private IResult SendWorld(string contentFolder)
    {
        try
        {
            return Results.Bytes(contents: packWorld.Execute(contentFolder), contentType: "application/zip");
        }
        catch (Exception exception) when (exception is
            FormatException or ArgumentException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(exception.Message);
            return Results.Text(content: exception.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
