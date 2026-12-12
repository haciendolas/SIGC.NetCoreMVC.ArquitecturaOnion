using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.IPresentationRepositories
{
    public interface IPresentationChangeStateRepository
    {
        Task<int> ChangeStateAsync(Presentation Model, CancellationToken CancellationToken = default);
    }
}