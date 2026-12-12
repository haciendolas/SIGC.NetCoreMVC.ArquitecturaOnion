using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IPresentationRepositories
{
    public interface IPresentationVerifyRepository
    {
        Task<string> VerifyAsync(Presentation Model, CancellationToken CancellationToken = default);
    }
}