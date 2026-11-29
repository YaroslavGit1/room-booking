using System.Text;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using RoomBooking.Data;

Console.OutputEncoding = Encoding.UTF8;
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

if (string.IsNullOrWhiteSpace(builder.Configuration["urls"])
    && string.IsNullOrWhiteSpace(builder.Configuration["http_ports"])
    && string.IsNullOrWhiteSpace(builder.Configuration["https_ports"])
    && !builder.Configuration.GetSection("Kestrel:Endpoints").GetChildren().Any())
{
    builder.WebHost.UseUrls("http://127.0.0.1:0");
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<RoomRepository>();
builder.Services.AddScoped<BookingRepository>();

await using var app = builder.Build();
app.Services.GetRequiredService<Database>().Initialize();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new
    {
        message = "Не удалось выполнить действие. Попробуйте ещё раз."
    });
}));
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapControllers();

await app.StartAsync();
var server = app.Services.GetRequiredService<IServer>();
var addresses = server.Features.Get<IServerAddressesFeature>()?.Addresses ?? app.Urls;
foreach (var address in addresses)
{
    var local = new UriBuilder(address.Replace("://*:", "://127.0.0.1:")
        .Replace("://+:", "://127.0.0.1:"));
    if (local.Host == "0.0.0.0") local.Host = "127.0.0.1";
    if (local.Host.Trim('[', ']') == "::") local.Host = "::1";
    Console.WriteLine($"\nSwagger: {new Uri(local.Uri, "swagger")}");
}
await app.WaitForShutdownAsync();
