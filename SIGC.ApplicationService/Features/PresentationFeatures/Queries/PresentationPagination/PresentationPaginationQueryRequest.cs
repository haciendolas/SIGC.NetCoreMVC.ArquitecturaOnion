using MediatR;
using SIGC.ApplicationService.Commons.Dtos;
using SIGC.DomainModel.Dtos.Pagination;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationPagination
{ 
    public class PresentationPaginationQueryRequest : PaginationParametersDto, IRequest<MsgResponse<PaginationResultDto<PresentationPaginationQueryResponse>>>
    {
        public int? UnitMeasureID { get; set; }
        public byte RecordStateID { get; set; }
    }
}