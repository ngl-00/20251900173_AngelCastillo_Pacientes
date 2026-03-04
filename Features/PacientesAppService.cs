using AngelCastillo20251900173.Entities;
using AngelCastillo20251900173.Features.Pacientes;

namespace AngelCastillo20251900173.Features.Pacientes;

public class PacientesAppService : IPacientesAppService
{
    private readonly IPacientesDomainService _domain;
    private readonly List<Paciente> _pacientes;
    private int _nextId;
    private readonly object _lock = new();

    public PacientesAppService(IPacientesDomainService domain)
    {
        _domain = domain;

        _pacientes = new List<Paciente>
        {
            new()
            {
                Id = 1,
                NombreCompleto = "Francisco Caceres",
                NumeroIdentidad = "030100710800",
                FechaNacimiento = new DateTime(2007, 4, 7),
                Telefono = "2312-1239",
                Activo = true
            },
            new()
            {
                Id = 2,
                NombreCompleto = "Miguel Cardona",
                NumeroIdentidad = "78945612301",
                FechaNacimiento = new DateTime(2006, 4, 21),
                Telefono = "2912-1292",
                Activo = true
            },
            new()
            {
                Id = 3,
                NombreCompleto = "Tamara Tam",
                NumeroIdentidad = "12345678925",
                FechaNacimiento = new DateTime(2001, 9, 10),
                Telefono = "2903-2932",
                Activo = false
            }
        };

        _nextId = 4;
    }

    public IReadOnlyList<Paciente> GetAll()
    {
        lock (_lock)
        {
            return _pacientes.Select(Clone).ToList();
        }
    }

    public Paciente? GetById(int id)
    {
        lock (_lock)
        {
            var p = _pacientes.FirstOrDefault(x => x.Id == id);
            return p is null ? null : Clone(p);
        }
    }

    public Paciente Create(Paciente paciente)
    {
        _domain.Validar(paciente);

        lock (_lock)
        {
            paciente.Id = _nextId++;
            _pacientes.Add(Clone(paciente));
            return Clone(paciente);
        }
    }

    public bool Update(int id, Paciente paciente)
    {
        _domain.Validar(paciente);

        lock (_lock)
        {
            var index = _pacientes.FindIndex(x => x.Id == id);
            if (index < 0) return false;

            paciente.Id = id;
            _pacientes[index] = Clone(paciente);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var p = _pacientes.FirstOrDefault(x => x.Id == id);
            if (p is null) return false;

            _pacientes.Remove(p);
            return true;
        }
    }

    private static Paciente Clone(Paciente p) => new()
    {
        Id = p.Id,
        NombreCompleto = p.NombreCompleto,
        NumeroIdentidad = p.NumeroIdentidad,
        FechaNacimiento = p.FechaNacimiento,
        Telefono = p.Telefono,
        Activo = p.Activo
    };
}
