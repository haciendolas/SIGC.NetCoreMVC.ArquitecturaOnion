using MediatR;
using SIGC.DomainModel.Dtos.Presentation;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationGet
{
    internal class PresentationGetQueryHandler : IRequestHandler<PresentationGetQueryRequest, MsgResponse<PresentationGetResponseDto?>>
    {
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IMessageService MessageService; 
        private readonly IPresentationGetRepository PresentationGetRepository;

        public PresentationGetQueryHandler(
            ICurrentSessionService CurrentSessionService,
            IMessageService MessageService,
            IPresentationGetRepository PresentationGetRepository
        )
        {
            this.CurrentSessionService = CurrentSessionService;
            this.MessageService = MessageService;      
            this.PresentationGetRepository = PresentationGetRepository;
        }
        public async Task<MsgResponse<PresentationGetResponseDto?>> Handle(PresentationGetQueryRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<PresentationGetResponseDto?>();
            MsgResponse.Type = MessageTypeConst.QUERY;
            var PresentationGet = await PresentationGetRepository.GetAsync(CurrentSessionService.CompanyID, Request.PresentationID, CancellationToken);
            if (PresentationGet is null)
                MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_EMPTY);
            else
            {
                MsgResponse.Data = PresentationGet;
                MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_RESULT);
            }
            return MsgResponse;
        }
    }
}