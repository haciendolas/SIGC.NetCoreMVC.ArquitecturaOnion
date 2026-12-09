using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure;
using SIGC.Presentation.AspNetCoreMVC.Helpers;
using SIGC.Presentation.AspNetCoreMVC.Models;
using SIGC.Presentation.AspNetCoreMVC.Services;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.UnitMeasureService
{
    public class UnitMeasureService : IUnitMeasureService
    {
        private readonly IApiService ApiService;
        private readonly string Controller = "UnitMeasure";

        public UnitMeasureService(IApiServiceFactory ApiServiceFactory)
        {
            this.ApiService = ApiServiceFactory.Create(ConstantsHelper.HttpClientNames.ApiCommerce360);
        }
        public async Task<ApiResponse<object?>> UnitMeasureCreate(UnitMeasureCreateUpdateRequestModel Request)
        {
            return await ApiService.PostAsync<UnitMeasureCreateUpdateRequestModel, ApiResponse<object?>>($"{Controller}/UnitMeasureCreate", Request);
        }
        public async Task<ApiResponse<object?>> UnitMeasureUpdate(UnitMeasureCreateUpdateRequestModel Request)
        {
            return await ApiService.PutAsync<UnitMeasureCreateUpdateRequestModel, ApiResponse<object?>>($"{Controller}/UnitMeasureUpdate", Request);
        }
        public async Task<ApiResponse<object?>> UnitMeasureChangeState(UnitMeasureChangeStateRequestModel Request)
        {
            return await ApiService.PutAsync<UnitMeasureChangeStateRequestModel, ApiResponse<object?>>($"{Controller}/UnitMeasureChangeState", Request);
        }
        public async Task<ApiResponse<UnitMeasureGetResponseModel?>> UnitMeasureGet(int UnitMeasureID,int CountryID)
        {
            var queryParams = new { CountryID = CountryID };
            return await ApiService.GetAsync<ApiResponse<UnitMeasureGetResponseModel?>>($"{Controller}/UnitMeasureGet/{UnitMeasureID}", queryParams);
        }
        public async Task<ApiResponse<List<UnitMeasureListResponseModel>>> UnitMeasureList()
        {
            return await ApiService.GetAsync<ApiResponse<List<UnitMeasureListResponseModel>>>($"{Controller}/UnitMeasureList");
        }
        public async Task<ApiResponse<PaginationResultModel<UnitMeasurePaginationResponseModel>>> UnitMeasurePagination(UnitMeasurePaginationRequestModel Request)
        {
            return await ApiService.PostAsync<string, ApiResponse<PaginationResultModel<UnitMeasurePaginationResponseModel>>>($"{Controller}/UnitMeasurePagination", null, Request);
        }
    }
}