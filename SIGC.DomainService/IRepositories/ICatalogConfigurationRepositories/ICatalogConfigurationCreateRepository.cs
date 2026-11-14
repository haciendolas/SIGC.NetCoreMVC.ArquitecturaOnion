using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories
{
    public interface ICatalogConfigurationCreateRepository
    {
        Task<int> CreateAsync(CatalogConfiguration Model, CancellationToken CancellationToken = default);
    }
}
