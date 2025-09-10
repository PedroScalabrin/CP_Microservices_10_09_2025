using CP_Microservices.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Adiciona o serviço de usuário como Singleton
builder.Services.AddSingleton<UsuarioService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Sempre habilita Swagger, independente do ambiente
app.UseSwagger();
app.UseSwaggerUI();

// Remove endpoint de exemplo se desejar
// app.MapGet("/weatherforecast", ...);

app.MapControllers();

app.Run();
