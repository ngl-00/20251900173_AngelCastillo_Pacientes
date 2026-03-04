namespace AngelCastillo20251900173.Features.Pacientes.Dtos;

public class PacienteCreateDto
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string NumeroIdentidad { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string Telefono { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
