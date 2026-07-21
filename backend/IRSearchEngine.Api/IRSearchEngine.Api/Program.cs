using IRSearchEngine.Api.Configuration;
using IRSearchEngine.Api.Interfaces;
using IRSearchEngine.Api.Messaging;
using IRSearchEngine.Api.Messaging.Interfaces;
using IRSearchEngine.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.Configure<RabbitMQSettings>(
    builder.Configuration.GetSection("RabbitMq"));

// Register RabbitMQ services as singletons for connection reuse
builder.Services.AddSingleton<RabbitMQConnection>();
builder.Services.AddSingleton<IRabbitMQPublisher, RabbitMQPublisher>();
builder.Services.AddSingleton<RabbitMQConsumer>();

// Register background consumer service
builder.Services.AddHostedService<RabbitMQConsumerService>();

// Register SearchService as scoped (new instance per request)
builder.Services.AddScoped<ISearchService, SearchService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("ReactPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
