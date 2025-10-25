using StrategyPatternAPI.Services;
using StrategyPatternAPI.Strategys;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IFinalizarAnaliseStrategy, AnaliseDocumental>();
builder.Services.AddScoped<IFinalizarAnaliseStrategy, AnalisePreVenda>();
builder.Services.AddScoped<IFinalizarAnaliseStrategy, AnaliseChamadaDeVideo>();
builder.Services.AddScoped<IAnaliseService, AnaliseService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
