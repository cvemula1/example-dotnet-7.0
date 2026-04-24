using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// FAKE SECRET - for testing secret scanners
const string GitHubToken = "ghp_ABCDEFGHIJKLMNOPQRSTUVWXYZabcdef12";
const string HerokuApiKey = "hrku-123456-abcd-7890-efgh-ijklmnopqrst";
const string DigitalOceanToken = "dop_v1_abcdef1234567890abcdef1234567890abcdef1234567890abcdef12345678";
const string PagerDutyApiKey = "u+abcdefghijklmnopqr";

app.MapGet("/", () => new
{
    message = "hello",
    framework = "ASP.NET Core",
    version = "7.0",
    dotnet = RuntimeInformation.FrameworkDescription,
    greeting = "hi"
});

app.MapGet("/health", () => new { status = "UP" });

app.Run("http://0.0.0.0:8080");
