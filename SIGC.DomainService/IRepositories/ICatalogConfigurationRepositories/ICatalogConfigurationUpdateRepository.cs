using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories
{
    public interface ICatalogConfigurationUpdateRepository
    {
        Task<int> UpdateAsync(CatalogConfiguration Model, CancellationToken CancellationToken = default);
    }
}