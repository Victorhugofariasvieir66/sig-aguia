
using SigAguia.Domain.Cargos;

namespace SigAguia.Application.Cargos.Repositories
{
    public interface ICargoRepository
    {
        Task AdicionarAsync(
            Cargo cargo,
            CancellationToken cancellationToken = default);

        Task<bool> ExistePorNomeAsync(
            string nome,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Cargo>> ListarAsync(
            CancellationToken cancellationToken = default);

        Task<Cargo?> BuscarPorIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task AtualizarAsync(
            Cargo cargo,
            CancellationToken cancellationToken = default);
    }
}
