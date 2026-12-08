
using SigAguia.Application.Cargos.Repositories;

namespace SigAguia.Application.Cargos.AtualizarCargo
{
    public record AtualizarCargoCommand(
        string Nome,
        string? Descricao);

    public class AtualizarCargoHandler
    {
        private readonly ICargoRepository _cargoRepository;

        public AtualizarCargoHandler(
            ICargoRepository cargoRepository)
        {
            _cargoRepository = cargoRepository;
        }

        public async Task<bool> ExecutarAsync(
            Guid id,
            AtualizarCargoCommand command,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Nome))
                throw new ArgumentException(
                    "O nome do cargo é obrigatório.");

            var cargo = await _cargoRepository.BuscarPorIdAsync(
                id, cancellationToken);

            if (cargo is null)
                return false;

            var novoNome = command.Nome.Trim();

            if (!string.Equals(
                cargo.Nome,
                novoNome,
                StringComparison.OrdinalIgnoreCase))
            {
                var existe = await _cargoRepository.ExistePorNomeAsync(
                    novoNome, cancellationToken);

                if (existe)
                    throw new InvalidOperationException(
                        "Já existe um cargo com esse nome.");
            }

            cargo.Nome = novoNome;
            cargo.Descricao = command.Descricao;
            cargo.AtualizadoEm = DateTimeOffset.UtcNow;

            await _cargoRepository.AtualizarAsync(
                cargo, cancellationToken);

            return true;
        }
    }
}
