using CarLectureDemo.Agents;
using CarLectureDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);
// ═══════════════════════════════════════════════════════════
// MVC Setup
// ═══════════════════════════════════════════════════════════
builder.Services.AddControllersWithViews();
// ═══════════════════════════════════════════════════════════
// Database (Entity Framework) DI Setup
// ═══════════════════════════════════════════════════════════
builder.Services.AddDbContext<CarContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LocalDbCS")));
// ═══════════════════════════════════════════════════════════
// AI Agent Setup
// ═══════════════════════════════════════════════════════════
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
builder.Services.AddChatClient(sp =>
    new OpenAIClient(apiKey).GetChatClient("gpt-4o").AsIChatClient());

builder.Services.AddHttpClient("CarsApi", client =>
    client.BaseAddress = new Uri("https://localhost:7270"));

builder.Services.AddScoped<CarGuruAgent>();


builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.AppendTrailingSlash = true;
});
// ═══════════════════════════════════════════════════════════
// BUILD & RUN
// ═══════════════════════════════════════════════════════════
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cars}/{action=Index}/{id?}/{slug?}"
    );
app.Run();
