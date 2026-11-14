using SIGC.DomainModel.Dtos.CatalogConfiguration;

namespace SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories
{
    public interface ICatalogConfigurationListRepository
    {
        Task<List<CatalogConfigurationListResponseDto>> ListAsync(int CompanyID,int CatalogID,int? EstablishmentID, CancellationToken CancellationToken = default);
    }
}