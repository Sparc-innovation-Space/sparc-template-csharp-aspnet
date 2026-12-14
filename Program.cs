// A minimal ASP.NET Core app for SPARC Cloud: /healthz for the platform, / for a page.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");

const string page = """
    <!doctype html>
    <html lang="en"><head><meta charset="utf-8"><title>C# on SPARC Cloud</title></head>
    <body><h1>Hello from C# and ASP.NET Core</h1><p>Edit Program.cs, commit, and push to deploy.</p></body></html>
    """;

app.MapGet("/healthz", () => Results.Text("ok\n", "text/plain; charset=utf-8"));
app.MapGet("/", () => Results.Text(page, "text/html; charset=utf-8"));

app.Run();
