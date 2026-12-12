using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IPresentationRepositories
{
    public interface IPresentationCreateRepository
    {
        Task<int> CreateAsync(Presentation Model, CancellationToken CancellationToken = default);
    }
}
