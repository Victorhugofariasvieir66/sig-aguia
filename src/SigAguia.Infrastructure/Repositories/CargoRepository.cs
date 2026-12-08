
using Microsoft.EntityFrameworkCore;
using SigAguia.Application.Cargos.Repositories;
using SigAguia.Domain.Cargos;
using SigAguia.Infrastructure.Persistence;

namespace SigAguia.Infrastructure.Repositories
{
    public class CargoRepository : ICargoRepository
    {
        private readonly SigAguiaDbContext _dbContext;

        public CargoRepository(SigAguiaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AdicionarAsync(
            Cargo cargo,
            CancellationToken cancellationToken = default)
        {
            await _dbContext.Cargos.AddAsync(
                cargo,
                cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistePorNomeAsync(
            string nome,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Cargos.AnyAsync(
                cargo => cargo.Nome == nome,
                cancellationToken);
        }

        public async Task<IReadOnlyList<Cargo>> ListarAsync(
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Cargos
                .AsNoTracking()
                .OrderBy(cargo => cargo.Nome)
                .ToListAsync(cancellationToken);
        }

        public async Task<Cargo?> BuscarPorIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Cargos
                .FirstOrDefaultAsync(
                    cargo => cargo.Id == id,
                    cancellationToken);
        }

        public async Task AtualizarAsync(
            Cargo cargo,
            CancellationToken cancellationToken = default)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }


    }
}
