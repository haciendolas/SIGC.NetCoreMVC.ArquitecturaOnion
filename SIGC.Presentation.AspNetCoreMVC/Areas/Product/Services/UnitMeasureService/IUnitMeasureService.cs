using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure;
using SIGC.Presentation.AspNetCoreMVC.Models;
using SIGC.Presentation.AspNetCoreMVC.Services;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.UnitMeasureService
{
    public interface IUnitMeasureService
    {
        Task<ApiResponse<object?>> UnitMeasureCreate(UnitMeasureCreateUpdateRequestModel Request);
        Task<ApiResponse<object?>> UnitMeasureUpdate(UnitMeasureCreateUpdateRequestModel Request);
        Task<ApiResponse<object?>> UnitMeasureChangeState(UnitMeasureChangeStateRequestModel Request);
        Task<ApiResponse<UnitMeasureGetResponseModel?>> UnitMeasureGet(int UnitMeasureID,int CountryID);
        Task<ApiResponse<List<UnitMeasureListResponseModel>>> UnitMeasureList();
        Task<ApiResponse<PaginationResultModel<UnitMeasurePaginationResponseModel>>> UnitMeasurePagination(UnitMeasurePaginationRequestModel Request);
    }
}