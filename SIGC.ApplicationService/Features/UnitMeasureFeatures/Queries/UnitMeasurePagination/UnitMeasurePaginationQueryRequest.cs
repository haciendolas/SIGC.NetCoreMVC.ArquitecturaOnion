using MediatR;
using SIGC.ApplicationService.Commons.Dtos;
using SIGC.DomainModel.Dtos.Pagination;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasurePagination
{ 
    public class UnitMeasurePaginationQueryRequest : PaginationParametersDto, IRequest<MsgResponse<PaginationResultDto<UnitMeasurePaginationQueryResponse>>>
    {
        public int? CountryID { get; set; }
        public byte RecordStateID { get; set; }
    }
}