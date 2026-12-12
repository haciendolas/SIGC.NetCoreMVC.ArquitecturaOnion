using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IPresentationRepositories
{
    public interface IPresentationUpdateRepository
    {
        Task<int> UpdateAsync(Presentation Model, CancellationToken CancellationToken = default);
    }
}
