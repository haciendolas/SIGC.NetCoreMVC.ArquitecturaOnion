using MediatR;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasureGet
{
    internal class UnitMeasureGetQueryHandler : IRequestHandler<UnitMeasureGetQueryRequest, MsgResponse<UnitMeasureGetResponseDto?>>
    {            
        private readonly IMessageService MessageService; 
        private readonly IUnitMeasureGetRepository UnitMeasureGetRepository;

        public UnitMeasureGetQueryHandler(
            IMessageService MessageService,
            IUnitMeasureGetRepository UnitMeasureGetRepository
        )
        {
            this.MessageService = MessageService;      
            this.UnitMeasureGetRepository = UnitMeasureGetRepository;
        }
        public async Task<MsgResponse<UnitMeasureGetResponseDto?>> Handle(UnitMeasureGetQueryRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<UnitMeasureGetResponseDto?>();
            MsgResponse.Type = MessageTypeConst.QUERY;
            var UnitMeasureGet = await UnitMeasureGetRepository.GetAsync(Request.CountryID, Request.UnitMeasureID, CancellationToken);
            if (UnitMeasureGet is null)
                MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_EMPTY);
            else
            {
                MsgResponse.Data = UnitMeasureGet;
                MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_RESULT);
            }
            return MsgResponse;
        }
    }
}
