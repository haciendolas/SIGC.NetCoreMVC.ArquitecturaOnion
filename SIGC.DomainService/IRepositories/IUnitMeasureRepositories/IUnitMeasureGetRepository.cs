using SIGC.DomainModel.Dtos.UnitMeasure;

namespace SIGC.DomainService.IRepositories.IUnitMeasureRepositories
{
   public interface IUnitMeasureGetRepository
    {
        Task<UnitMeasureGetResponseDto?> GetAsync(int CountryID, int UnitMeasureID, CancellationToken CancellationToken = default);
    }
}