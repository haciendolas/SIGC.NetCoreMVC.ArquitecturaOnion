using MediatR;
using SIGC.DomainModel.Dtos.CatalogConfiguration;
using SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Queries.CatalogConfigurationList
{
    internal class CatalogConfigurationListQueryHandler : IRequestHandler<CatalogConfigurationListQueryRequest, MsgResponse<List<CatalogConfigurationListResponseDto>>>
    {
        private readonly IMessageService MessageService;
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly ICatalogConfigurationListRepository CatalogConfigurationListRepository;

        public CatalogConfigurationListQueryHandler(
            IMessageService MessageService,
            ICurrentSessionService CurrentSessionService,
            ICatalogConfigurationListRepository CatalogConfigurationListRepository
            ) { 
            this.MessageService = MessageService;
            this.CurrentSessionService = CurrentSessionService;
            this.CatalogConfigurationListRepository = CatalogConfigurationListRepository;        
        }

        public async Task<MsgResponse<List<CatalogConfigurationListResponseDto>>> Handle(CatalogConfigurationListQueryRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<List<CatalogConfigurationListResponseDto>>();
            MsgResponse.Type = MessageTypeConst.QUERY;
            MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_RESULT);
            MsgResponse.Data = await CatalogConfigurationListRepository.ListAsync(CurrentSessionService.CompanyID,Request.CatalogID,Request.EstablishmentID,CancellationToken);
            if (!MsgResponse.Data.Any())
            {
                MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.QUERY_EMPTY);
            }
            return MsgResponse;
        }
    }
}
