using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.CatalogConfiguration;
using SIGC.Presentation.AspNetCoreMVC.Services;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.CatalogConfigurationService
{
    public interface ICatalogConfigurationService
    {      
        Task<ApiResponse<object?>> CatalogConfigurationCreate(CatalogConfigurationCreateUpdateRequestModel Request); 
        Task<ApiResponse<object?>> CatalogConfigurationUpdate(CatalogConfigurationCreateUpdateRequestModel Request);
        Task<ApiResponse<List<CatalogConfigurationListResponseModel>>> CatalogConfigurationList(int CatalogID,int? EstablishmentID);        
    }
}