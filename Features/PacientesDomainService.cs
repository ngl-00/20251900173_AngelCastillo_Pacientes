using AngelCastillo20251900173.Entities;

namespace AngelCastillo20251900173.Features.Pacientes;

public class PacientesDomainService : IPacientesDomainService
{
    public void Validar(Paciente paciente)
    {
        if (paciente is null) throw new ArgumentNullException(nameof(paciente));

        if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
            throw new ArgumentException("NombreCompleto no puede estar vacío.");

        if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad))
            throw new ArgumentException("NumeroIdentidad no puede estar vacío.");

        var identidad = paciente.NumeroIdentidad.Trim();
        if (identidad.Length != 13)
            throw new ArgumentException("NumeroIdentidad debe tener 13 caracteres.");

        if (!identidad.All(char.IsDigit))
            throw new ArgumentException("NumeroIdentidad debe contener solo dígitos.");

        if (string.IsNullOrWhiteSpace(paciente.Telefono))
            throw new ArgumentException("Telefono no puede estar vacío.");

        var telDigits = new string(paciente.Telefono.Where(char.IsDigit).ToArray());
        if (telDigits.Length < 8)
            throw new ArgumentException("Telefono debe tener al menos 8 dígitos.");

        if (paciente.FechaNacimiento.Date > DateTime.UtcNow.Date)
            throw new ArgumentException("FechaNacimiento no puede ser mayor a la actual.");
    }
}
