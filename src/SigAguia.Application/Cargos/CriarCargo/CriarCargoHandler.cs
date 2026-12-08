
using SigAguia.Application.Cargos.Repositories;
using SigAguia.Domain.Cargos;

namespace SigAguia.Application.Cargos.CriarCargo
{
    public class CriarCargoHandler
    {
        private readonly ICargoRepository _cargoRepository;

        public CriarCargoHandler(ICargoRepository cargoRepository)
        {
            _cargoRepository = cargoRepository;
        }

        public async Task<Guid> ExecutarAsync(
            CriarCargoCommand command,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Nome))
            {
                throw new ArgumentException(
                    "O nome do cargo é obrigatório.");
            }


            var nome = command.Nome.Trim();

            var jaExiste = await _cargoRepository.ExistePorNomeAsync(
                nome,
                cancellationToken);

            if (jaExiste)
            {
                throw new InvalidOperationException(
                    "Já existe um cargo com esse nome.");
            }
            var cargo = new Cargo

            {
                Nome = nome,
                Descricao = command.Descricao
            };

            await _cargoRepository.AdicionarAsync(
                cargo,
                cancellationToken);

            return cargo.Id;
        }

    }
}
