using SIGC.DomainModel.Dtos.Pagination;
using SIGC.DomainModel.Dtos.UnitMeasure;

namespace SIGC.DomainService.IRepositories.IUnitMeasureRepositories
{
    public interface IUnitMeasurePaginationRepository
    {
        Task<PaginationResponseDto<UnitMeasurePaginationResponseDto>> PaginationAsync(UnitMeasurePaginationRequestDto UnitMeasurePaginationRequest, CancellationToken CancellationToken = default);
    }
}