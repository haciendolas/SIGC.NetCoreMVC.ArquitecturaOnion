using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IUnitMeasureRepositories
{
    public interface IUnitMeasureChangeStateRepository
    {
        Task<int> ChangeStateAsync(UnitMeasure Model, CancellationToken CancellationToken = default);
    }
}