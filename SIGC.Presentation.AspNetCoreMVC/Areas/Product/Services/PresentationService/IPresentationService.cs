using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation;
using SIGC.Presentation.AspNetCoreMVC.Models;
using SIGC.Presentation.AspNetCoreMVC.Services;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.PresentationService
{
    public interface IPresentationService
    {
        Task<ApiResponse<object?>> PresentationCreate(PresentationCreateUpdateRequestModel Request);
        Task<ApiResponse<object?>> PresentationUpdate(PresentationCreateUpdateRequestModel Request);
        Task<ApiResponse<object?>> PresentationChangeState(PresentationChangeStateRequestModel Request);
        Task<ApiResponse<PresentationGetResponseModel?>> PresentationGet(int PresentationID);
        Task<ApiResponse<List<PresentationListResponseModel>>> PresentationList(int PresentationID);
        Task<ApiResponse<PaginationResultModel<PresentationPaginationResponseModel>>> PresentationPagination(PresentationPaginationRequestModel Request);
    }
}