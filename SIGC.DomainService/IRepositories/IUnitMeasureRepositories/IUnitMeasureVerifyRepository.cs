using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IUnitMeasureRepositories
{
    public interface IUnitMeasureVerifyRepository
    {
        Task<string> VerifyAsync(UnitMeasure Model, CancellationToken CancellationToken = default);
    }
}