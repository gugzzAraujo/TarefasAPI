using TarefaAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrando Controllers e Swagger
builder.Services.AddControllers();                 // <- adiciona suporte a Controllers
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrando seu Service
builder.Services.AddSingleton<TarefaService>();

var app = builder.Build();

// Configuração do Swagger (apenas no desenvolvimento)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapeando Controllers
app.MapControllers();   // <- ESSENCIAL para que os endpoints da sua API apareçam

// Mantendo WeatherForecast como exemplo (pode remover se quiser)
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
