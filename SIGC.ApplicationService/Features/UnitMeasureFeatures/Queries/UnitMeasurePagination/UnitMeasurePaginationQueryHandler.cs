using MediatR;
using SIGC.ApplicationService.Commons.Dtos;
using SIGC.DomainModel.Dtos.Pagination;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasurePagination
{
    internal class UnitMeasurePaginationQueryHandler : IRequestHandler<UnitMeasurePaginationQueryRequest, MsgResponse<PaginationResultDto<UnitMeasurePaginationQueryResponse>>>
    {
        private readonly IMessageService MessageService;       
        private readonly IUnitMeasurePaginationRepository UnitMeasurePaginationRepository;

        public UnitMeasurePaginationQueryHandler(
            IMessageService MessageService,          
            IUnitMeasurePaginationRepository UnitMeasurePaginationRepository)
        {
            this.MessageService = MessageService;            
            this.UnitMeasurePaginationRepository = UnitMeasurePaginationRepository;
        }

        public async Task<MsgResponse<PaginationResultDto<UnitMeasurePaginationQueryResponse>>> Handle(UnitMeasurePaginationQueryRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<PaginationResultDto<UnitMeasurePaginationQueryResponse>>();
            MsgResponse.Type = MessageTypeConst.QUERY;
            MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_RESULT);
            var Response = await UnitMeasurePaginationRepository.PaginationAsync(new UnitMeasurePaginationRequestDto
            (
                CountryID: Request.CountryID,        
                RecordStateID: Request.RecordStateID,
                Parameters: new PaginationParametersDto()
                {
                    Search = Request.Search ?? "",
                    PageNumber = Request.PageNumber,
                    PageSize = Request.PageSize
                }
            ), CancellationToken);

            if (!Response.Entities.Any()) MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_EMPTY);

            MsgResponse.Data = new PaginationResultDto<UnitMeasurePaginationQueryResponse>();
            MsgResponse.Data.Items = Response.Entities.Select(s => new UnitMeasurePaginationQueryResponse
            {
                UnitMeasureID = s.UnitMeasureID,
                UnitMeasureCode = s.UnitMeasureCode,
                UnitMeasureName = s.UnitMeasureName,             
                RecordStateID = s.RecordStateID,
                CountryID  = s.CountryID,
                CountryName = s.CountryName,
                UnitMeasureLastUpdatedDateTime = s.UnitMeasureLastUpdatedDateTime,          
                UnitMeasureLastUpdatedUserName = s.UnitMeasureLastUpdatedUserName              
            }).ToList();
            MsgResponse.Data.TotalRecords = Response.Total;
            MsgResponse.Data.RecordsFiltered = Response.Filtered;
            return MsgResponse;
        }
    }
}
