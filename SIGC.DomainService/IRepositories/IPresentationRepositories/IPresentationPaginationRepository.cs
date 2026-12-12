using SIGC.DomainModel.Dtos.Pagination;
using SIGC.DomainModel.Dtos.Presentation;

namespace SIGC.DomainService.IRepositories.IPresentationRepositories
{
    public interface IPresentationPaginationRepository
    {
        Task<PaginationResponseDto<PresentationPaginationResponseDto>> PaginationAsync(PresentationPaginationRequestDto PresentationPaginationRequest, CancellationToken CancellationToken = default);
    }
}