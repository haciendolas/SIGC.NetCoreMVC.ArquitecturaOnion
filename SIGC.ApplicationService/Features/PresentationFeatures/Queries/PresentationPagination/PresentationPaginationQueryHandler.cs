using MediatR;
using SIGC.ApplicationService.Commons.Dtos;
using SIGC.DomainModel.Dtos.Pagination;
using SIGC.DomainModel.Dtos.Presentation;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationPagination
{
    internal class PresentationPaginationQueryHandler : IRequestHandler<PresentationPaginationQueryRequest, MsgResponse<PaginationResultDto<PresentationPaginationQueryResponse>>>
    {
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IMessageService MessageService;       
        private readonly IPresentationPaginationRepository PresentationPaginationRepository;

        public PresentationPaginationQueryHandler(
            ICurrentSessionService CurrentSessionService,
            IMessageService MessageService,          
            IPresentationPaginationRepository PresentationPaginationRepository)
        {
            this.CurrentSessionService = CurrentSessionService;
            this.MessageService = MessageService;            
            this.PresentationPaginationRepository = PresentationPaginationRepository;
        }

        public async Task<MsgResponse<PaginationResultDto<PresentationPaginationQueryResponse>>> Handle(PresentationPaginationQueryRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<PaginationResultDto<PresentationPaginationQueryResponse>>();
            MsgResponse.Type = MessageTypeConst.QUERY;
            MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_RESULT);
            var Response = await PresentationPaginationRepository.PaginationAsync(new PresentationPaginationRequestDto
            (
                CompanyID: CurrentSessionService.CompanyID,  
                UnitMeasureID: Request.UnitMeasureID,
                RecordStateID: Request.RecordStateID,
                Parameters: new PaginationParametersDto()
                {
                    Search = Request.Search ?? "",
                    PageNumber = Request.PageNumber,
                    PageSize = Request.PageSize
                }
            ), CancellationToken);

            if (!Response.Entities.Any()) MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_EMPTY);

            MsgResponse.Data = new PaginationResultDto<PresentationPaginationQueryResponse>();
            MsgResponse.Data.Items = Response.Entities.Select(s => new PresentationPaginationQueryResponse
            {
                PresentationID = s.PresentationID,            
                PresentationName = s.PresentationName,
                UnitMeasureCode = s.UnitMeasureCode,
                UnitMeasureName = s.UnitMeasureName,
                PresentationEquivalence = s.PresentationEquivalence,
                RecordStateID = s.RecordStateID,               
                PresentationLastUpdatedDateTime = s.PresentationLastUpdatedDateTime,          
                PresentationLastUpdatedUserName = s.PresentationLastUpdatedUserName              
            }).ToList();
            MsgResponse.Data.TotalRecords = Response.Total;
            MsgResponse.Data.RecordsFiltered = Response.Filtered;
            return MsgResponse;
        }
    }
}
