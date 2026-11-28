using System.Reflection;
using foll_care.Care.Application.Ports;
using foll_care.Care.Domain.Model.Commands;
using foll_care.Care.Domain.Model.Entities;
using foll_care.Care.Domain.Model.Enums;
using foll_care.Care.Domain.Model.Queries;
using foll_care.Care.Domain.Model.ValueObjects;
using foll_care.Care.Domain.Services;
using foll_care.Care.Interfaces.REST;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Sprint.Bdd;

// Tests the actual HTTP routing, JWT, binding, controllers and JSON contracts.
// Application services are strict doubles; business/transaction tests remain in Care.V1.Checks.
public sealed class ServiceFixture : ScenarioFixture
{
    private readonly Mock<IPatientCommandService> _commands = new(MockBehavior.Strict);
    private readonly Mock<IPatientQueryService> _queries = new(MockBehavior.Strict);
    private readonly Mock<IUserInfoGateway> _users = new(MockBehavior.Strict);
    private readonly Mock<IDeviceStatusGateway> _devices = new(MockBehavior.Strict);
    protected override Assembly ControllerAssembly => typeof(PatientsController).Assembly;

    protected override void Register(IServiceCollection services)
    {
        services.AddSingleton(_commands.Object); services.AddSingleton(_queries.Object);
        services.AddSingleton(_users.Object); services.AddSingleton(_devices.Object);
    }

    public override void Prepare(string operation, bool valid)
    {
        Contract = valid ? json => Assert.True(json.TryGetProperty("message", out _))
            : json => Assert.Equal(Rejection, json.GetProperty("message").GetString());
        VerifyDependencies = () => { _commands.VerifyAll(); _queries.VerifyAll(); };
        var birth = new DateOnly(1950, 1, 1);
        switch (operation)
        {
            case "crear-paciente":
                Method = HttpMethod.Post; Path = "/api/care/patients";
                Body = new { dni = "12345678", firstName = "Ana", lastName = "Perez", birthDate = "1950-01-01", relationshipTypeId = 1, bloodType = 0 };
                var create = _commands.Setup(s => s.Handle(It.Is<CreatePatientCommand>(c =>
                    c.ActorUserId == 7 && c.Dni == "12345678" && c.FirstName == "Ana" && c.LastName == "Perez" && c.BirthDate == birth && c.RelationshipTypeId == 1)));
                if (valid)
                {
                    create.ReturnsAsync(25L);
                    _queries.Setup(s => s.Handle(new GetPatientByIdQuery(7, 25))).ReturnsAsync((Patient?)null);
                    Contract = json => Assert.Equal(25, json.GetProperty("patientId").GetInt64());
                }
                else create.ThrowsAsync(new InvalidOperationException(Rejection));
                break;
            case "consultar-paciente":
                Path = "/api/care/patients/25";
                var patient = new Patient("12345678", "Ana", "Perez", birth, 7, BloodType.Unknown, null, null);
                typeof(Patient).GetProperty(nameof(Patient.PatientId))!.SetValue(patient, 25L);
                _queries.Setup(s => s.Handle(new GetPatientByIdQuery(7, 25))).ReturnsAsync(valid ? patient : null);
                if (valid)
                {
                    _users.Setup(g => g.FindByIdAsync(7)).ReturnsAsync((UserInfo?)null);
                    _devices.Setup(g => g.GetByPatientIdAsync(25)).ReturnsAsync((PatientDeviceStatusInfo?)null);
                    Contract = json =>
                    {
                        Assert.Equal(25, json.GetProperty("patientId").GetInt64());
                        Assert.Equal("12345678", json.GetProperty("dni").GetString());
                        Assert.False(json.GetProperty("device").GetProperty("isLinked").GetBoolean());
                    };
                }
                else Contract = json => Assert.True(json.TryGetProperty("message", out _));
                break;
            case "actualizar-paciente":
                Method = HttpMethod.Put; Path = "/api/care/patients/25";
                Body = new { firstName = "Ana", lastName = "Perez", birthDate = "1950-01-01", bloodType = 0 };
                var update = _commands.Setup(s => s.Handle(It.Is<UpdatePatientCommand>(c =>
                    c.ActorUserId == 7 && c.PatientId == 25 && c.FirstName == "Ana" && c.LastName == "Perez" && c.BirthDate == birth)));
                if (valid) update.Returns(Task.CompletedTask); else update.ThrowsAsync(new InvalidOperationException(Rejection));
                break;
            case "asignar-turno":
                Method = HttpMethod.Put; Path = "/api/care/patients/25/guard-shift";
                Body = new { newCurrentGuardianUserId = 8 };
                var shift = _commands.Setup(s => s.Handle(new AssignGuardShiftCommand(7, 25, 8)));
                if (valid) shift.Returns(Task.CompletedTask); else shift.ThrowsAsync(new InvalidOperationException(Rejection));
                break;
            case "eliminar-paciente":
                Method = HttpMethod.Delete; Path = "/api/care/patients/25";
                var delete = _commands.Setup(s => s.Handle(new DeletePatientCommand(7, 25)));
                if (valid) { delete.Returns(Task.CompletedTask); Contract = null; }
                else delete.ThrowsAsync(new UnauthorizedAccessException(Rejection));
                break;
            case "crear-invitacion":
                Method = HttpMethod.Post; Path = "/api/care/patients/12345678/invitations";
                Body = new { relationshipTypeId = 1 };
                var invite = _commands.Setup(s => s.Handle(It.Is<CreateInvitationCommand>(c =>
                    c.ActorUserId == 7 && c.PatientDni == "12345678" && c.RelationshipTypeId == 1 &&
                    c.ExpiresAt > DateTime.UtcNow.AddDays(1) && c.ExpiresAt < DateTime.UtcNow.AddDays(3))));
                if (valid) { invite.ReturnsAsync(41L); Contract = json => Assert.Equal(41, json.GetProperty("invitationId").GetInt64()); }
                else invite.ThrowsAsync(new InvalidOperationException(Rejection));
                break;
            case "aceptar-invitacion":
                Method = HttpMethod.Post; Path = "/api/care/invitations/41/accept";
                var accept = _commands.Setup(s => s.Handle(new AcceptInvitationCommand(7, 41)));
                if (valid) accept.Returns(Task.CompletedTask); else accept.ThrowsAsync(new InvalidOperationException(Rejection));
                break;
            case "rechazar-invitacion":
                Method = HttpMethod.Post; Path = "/api/care/invitations/41/reject";
                var reject = _commands.Setup(s => s.Handle(new RejectInvitationCommand(7, 41)));
                if (valid) reject.Returns(Task.CompletedTask); else reject.ThrowsAsync(new InvalidOperationException(Rejection));
                break;
            default: throw new ArgumentOutOfRangeException(nameof(operation), operation, "Funcionalidad desconocida");
        }
    }
}
