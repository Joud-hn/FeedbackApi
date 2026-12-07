using FeedbackManagement.Core.Common;
using FeedbackManagement.Core.Repository;
using FeedbackManagement.Core.Services;
using FeedbackManagement.Infra.Common;
using FeedbackManagement.Infra.Repository;
using FeedbackManagement.Infra.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency injection: interface (Core) -> implementation (Infra)
builder.Services.AddScoped<IDbContext, DbContext>();
builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();

builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// No UseHttpsRedirection: ngrok forwards to the http port (ngrok http 5071)
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
