using MediatR;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasureList
{
    internal class UnitMeasureListQueryHandler : IRequestHandler<UnitMeasureListQueryRequest, MsgResponse<List<UnitMeasureListResponseDto>>>
    {
        private readonly IMessageService MessageService;
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IUnitMeasureListRepository UnitMeasureListRepository;

        public UnitMeasureListQueryHandler(
            ICurrentSessionService CurrentSessionService,
            IMessageService MessageService,   
            IUnitMeasureListRepository UnitMeasureListRepository
            ) {
            this.CurrentSessionService = CurrentSessionService;
            this.MessageService = MessageService;        
            this.UnitMeasureListRepository = UnitMeasureListRepository;        
        }

        public async Task<MsgResponse<List<UnitMeasureListResponseDto>>> Handle(UnitMeasureListQueryRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<List<UnitMeasureListResponseDto>>();
            MsgResponse.Type = MessageTypeConst.QUERY;
            MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_RESULT);
            MsgResponse.Data = await UnitMeasureListRepository.ListAsync(CurrentSessionService.CompanyCountryID, CancellationToken);
            if (!MsgResponse.Data.Any())
            {
                MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_EMPTY);
            }
            return MsgResponse;
        }
    }
}
