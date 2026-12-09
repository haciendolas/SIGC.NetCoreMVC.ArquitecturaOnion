using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IUnitMeasureRepositories
{
    public interface IUnitMeasureCreateRepository
    {
        Task<int> CreateAsync(UnitMeasure Model, CancellationToken CancellationToken = default);
    }
}
