
namespace SigAguia.Application.Cargos.CriarCargo
{
    public record CriarCargoCommand(
        string Nome,
        string? Descricao
    );
}
