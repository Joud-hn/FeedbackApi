using FeedbackApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();               // needs the Swashbuckle.AspNetCore package
builder.Services.AddScoped<FeedbackRepository>();

builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// No UseHttpsRedirection: ngrok forwards to the http port (ngrok http 5224)
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
