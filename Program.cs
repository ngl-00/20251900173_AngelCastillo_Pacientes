// Nombre: Angel Castillo
// Numero de Cuenta: 20251900173

using AngelCastillo20251900173.Features.Pacientes;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




builder.Services.AddSingleton<IPacientesDomainService, PacientesDomainService>();
builder.Services.AddSingleton<IPacientesAppService, PacientesAppService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
