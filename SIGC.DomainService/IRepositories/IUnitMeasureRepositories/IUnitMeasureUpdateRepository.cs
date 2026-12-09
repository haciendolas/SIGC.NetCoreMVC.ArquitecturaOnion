using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IUnitMeasureRepositories
{
    public interface IUnitMeasureUpdateRepository
    {
        Task<int> UpdateAsync(UnitMeasure Model, CancellationToken CancellationToken = default);
    }
}
