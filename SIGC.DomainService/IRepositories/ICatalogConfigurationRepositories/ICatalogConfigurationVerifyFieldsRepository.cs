using SIGC.DomainModel.Models;

namespace SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories
{
    public interface ICatalogConfigurationVerifyFieldsRepository
    {
        Task<string> VerifyFieldsAsync(CatalogConfiguration Model, CancellationToken CancellationToken = default);
    }
}