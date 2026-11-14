namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.CatalogConfiguration
{
    public sealed record CatalogConfigurationListResponseModel
    (
        int CatalogConfigurationID,
        int EstablishmentID,
        string EstablishmentName,
        bool CatalogConfigurationIsStockManaged,
        bool CatalogConfigurationIsAffectStock
    );    
}