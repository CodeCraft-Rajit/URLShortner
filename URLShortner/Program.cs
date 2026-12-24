using URLShortner;
using URLShortner.Security;
using Azure.Storage.Blobs;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using URLShortner.Core.Services;
using Microsoft.EntityFrameworkCore;
using URLShortner.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.Configure<URLSettings>(builder.Configuration.GetSection("URLConfiguration"));

builder.Services.AddDbContext<UrlDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Azure SDK Client Registrations
builder.Services.AddSingleton(sp =>
{
    var settings = sp.GetRequiredService<IOptions<URLSettings>>().Value;
    return new BlobServiceClient(settings.BlobStorageConnectionString);
});

if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton(sp =>
    {
        var settings = sp.GetRequiredService<IOptions<URLSettings>>().Value;
        return new ServiceBusClient(settings.ServiceBusConnectionString);
    });
}

// Custom Service Registrations (The DAL/Service Layer)
// NOT creating an object. You are telling the .NET DI Container: "Hey, I'm giving you a blueprint. If anyone ever asks you for an IBlobService, please create an instance of AzureBlobService for them."
builder.Services.AddSingleton<IBlobService, AzureBlobService>();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IMessageQueueService, LocalMessageQueueService>();
}
else
{
    builder.Services.AddSingleton<IMessageQueueService, AzureServiceBusService>();
}


builder.Services.AddScoped<URLStore>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure database is created on startup (for development)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<UrlDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<URLShortnerMiddleware>();
app.MapControllers();

app.Run();
