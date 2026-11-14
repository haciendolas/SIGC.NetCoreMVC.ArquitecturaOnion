using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.CatalogConfiguration;
using SIGC.Presentation.AspNetCoreMVC.Helpers;
using SIGC.Presentation.AspNetCoreMVC.Services;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.CatalogConfigurationService
{
    public class CatalogConfigurationService : ICatalogConfigurationService
    {
        private readonly IApiService ApiService;
        private readonly string Controller = "CatalogConfiguration";

        public CatalogConfigurationService(IApiServiceFactory ApiServiceFactory)
        {
            ApiService = ApiServiceFactory.Create(ConstantsHelper.HttpClientNames.ApiCommerce360);
        }
       
        public async Task<ApiResponse<object?>> CatalogConfigurationCreate(CatalogConfigurationCreateUpdateRequestModel Request)
        {
            return await ApiService.PostAsync<CatalogConfigurationCreateUpdateRequestModel, ApiResponse<object?>>($"{Controller}/CatalogConfigurationCreate", Request);
        }      
        public async Task<ApiResponse<object?>> CatalogConfigurationUpdate(CatalogConfigurationCreateUpdateRequestModel Request)
        {
            return await ApiService.PutAsync<CatalogConfigurationCreateUpdateRequestModel, ApiResponse<object?>>($"{Controller}/CatalogConfigurationUpdate", Request);
        }       
        public async Task<ApiResponse<List<CatalogConfigurationListResponseModel>>> CatalogConfigurationList(int CatalogID, int? EstablishmentID)
        {
            var queryParams = EstablishmentID.HasValue ? new { EstablishmentID = EstablishmentID }: null;
            return await ApiService.GetAsync<ApiResponse<List<CatalogConfigurationListResponseModel>>>($"{Controller}/CatalogConfigurationList/{CatalogID}", queryParams);
        }       
    }
}