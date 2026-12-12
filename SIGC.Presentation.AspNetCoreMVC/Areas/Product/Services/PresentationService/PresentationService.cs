using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation;
using SIGC.Presentation.AspNetCoreMVC.Helpers;
using SIGC.Presentation.AspNetCoreMVC.Models;
using SIGC.Presentation.AspNetCoreMVC.Services;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.PresentationService
{
    public class PresentationService : IPresentationService
    {
        private readonly IApiService ApiService;
        private readonly string Controller = "Presentation";

        public PresentationService(IApiServiceFactory ApiServiceFactory)
        {
            this.ApiService = ApiServiceFactory.Create(ConstantsHelper.HttpClientNames.ApiCommerce360);
        }
        public async Task<ApiResponse<object?>> PresentationCreate(PresentationCreateUpdateRequestModel Request)
        {
            return await ApiService.PostAsync<PresentationCreateUpdateRequestModel, ApiResponse<object?>>($"{Controller}/PresentationCreate", Request);
        }
        public async Task<ApiResponse<object?>> PresentationUpdate(PresentationCreateUpdateRequestModel Request)
        {
            return await ApiService.PutAsync<PresentationCreateUpdateRequestModel, ApiResponse<object?>>($"{Controller}/PresentationUpdate", Request);
        }
        public async Task<ApiResponse<object?>> PresentationChangeState(PresentationChangeStateRequestModel Request)
        {
            return await ApiService.PutAsync<PresentationChangeStateRequestModel, ApiResponse<object?>>($"{Controller}/PresentationChangeState", Request);
        }
        public async Task<ApiResponse<PresentationGetResponseModel?>> PresentationGet(int PresentationID)
        {           
            return await ApiService.GetAsync<ApiResponse<PresentationGetResponseModel?>>($"{Controller}/PresentationGet/{PresentationID}");
        }
        public async Task<ApiResponse<List<PresentationListResponseModel>>> PresentationList(int PresentationID)
        {
            return await ApiService.GetAsync<ApiResponse<List<PresentationListResponseModel>>>($"{Controller}/PresentationList/{PresentationID}");
        }
        public async Task<ApiResponse<PaginationResultModel<PresentationPaginationResponseModel>>> PresentationPagination(PresentationPaginationRequestModel Request)
        {
            return await ApiService.PostAsync<string, ApiResponse<PaginationResultModel<PresentationPaginationResponseModel>>>($"{Controller}/PresentationPagination", null, Request);
        }
    }
}