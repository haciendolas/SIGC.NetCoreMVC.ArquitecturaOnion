using SIGC.DomainModel.Dtos.Presentation;

namespace SIGC.DomainService.IRepositories.IPresentationRepositories
{
   public interface IPresentationGetRepository
    {
        Task<PresentationGetResponseDto?> GetAsync(int CompanyID, int PresentationID, CancellationToken CancellationToken = default);
    }
}