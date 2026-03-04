using AngelCastillo20251900173.Entities;

namespace AngelCastillo20251900173.Features.Pacientes;

public interface IPacientesAppService
{
    IReadOnlyList<Paciente> GetAll();
    Paciente? GetById(int id);
    Paciente Create(Paciente paciente);
    bool Update(int id, Paciente paciente);
    bool Delete(int id);
}
