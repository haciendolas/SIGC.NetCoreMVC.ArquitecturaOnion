namespace SIGC.DomainModel.Dtos.CatalogConfiguration
{
    public sealed record CatalogConfigurationListResponseDto
    (
        int CatalogConfigurationID,   
        int EstablishmentID,
        string EstablishmentName,        
        bool CatalogConfigurationIsStockManaged,
        bool CatalogConfigurationIsAffectStock        
    );   
}