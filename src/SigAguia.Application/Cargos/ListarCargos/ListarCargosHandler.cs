
using SigAguia.Application.Cargos.Repositories;

namespace SigAguia.Application.Cargos.ListarCargos
{
    public class ListarCargosHandler
    {
        private readonly ICargoRepository _cargoRepository;

        public ListarCargosHandler(ICargoRepository cargoRepository)
        {
            _cargoRepository = cargoRepository;
        }

        public async Task<IReadOnlyList<CargoDto>> HandleAsync(
            CancellationToken cancellationToken = default)
        {
            var cargos = await _cargoRepository.ListarAsync(
                cancellationToken);

            return cargos.Select(cargo => new CargoDto
            {
                Id = cargo.Id,
                Nome = cargo.Nome,
                Descricao = cargo.Descricao ?? string.Empty
            }).ToList();
        }
    }
}
