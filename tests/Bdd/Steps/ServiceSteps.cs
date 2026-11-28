using Reqnroll;
using Xunit;

namespace Sprint.Bdd;

[Binding]
public sealed class ServiceSteps : IDisposable
{
    private readonly ServiceFixture _fixture = new();
    private static readonly Dictionary<(string Operation, string Context), bool> Conditions = new()
    {
        [("crear-paciente", "aplicacion acepta crear paciente")] = true,
        [("crear-paciente", "aplicacion rechaza crear paciente")] = false,
        [("consultar-paciente", "paciente existente")] = true,
        [("consultar-paciente", "paciente inexistente")] = false,
        [("actualizar-paciente", "aplicacion acepta actualizar paciente")] = true,
        [("actualizar-paciente", "aplicacion rechaza actualizar paciente")] = false,
        [("asignar-turno", "aplicacion acepta asignar turno")] = true,
        [("asignar-turno", "aplicacion rechaza asignar turno")] = false,
        [("eliminar-paciente", "aplicacion autoriza eliminar paciente")] = true,
        [("eliminar-paciente", "aplicacion deniega eliminar paciente")] = false,
        [("crear-invitacion", "aplicacion acepta crear invitacion")] = true,
        [("crear-invitacion", "aplicacion rechaza crear invitacion")] = false,
        [("aceptar-invitacion", "aplicacion acepta invitacion")] = true,
        [("aceptar-invitacion", "aplicacion rechaza aceptacion")] = false,
        [("rechazar-invitacion", "aplicacion permite rechazar invitacion")] = true,
        [("rechazar-invitacion", "aplicacion deniega rechazar invitacion")] = false,
    };

    [Given(@"la funcionalidad ""([^""]*)"" en el contexto ""([^""]*)""")]
    public void Prepare(string operation, string context)
    {
        Assert.True(Conditions.TryGetValue((operation, context), out var valid),
            $"Contexto desconocido: {operation} / {context}");
        _fixture.Prepare(operation, valid);
    }

    [When("ejecuto la funcionalidad")]
    public Task Execute() => _fixture.ExecuteAsync();

    [Then(@"el resultado es ""([^""]*)""")]
    public void Result(string expected) => Assert.Equal(expected, _fixture.Result);

    [Then("se verifica el contrato y las interacciones")]
    public Task Verify() => _fixture.VerifyAsync();

    public void Dispose() => _fixture.Dispose();
}

