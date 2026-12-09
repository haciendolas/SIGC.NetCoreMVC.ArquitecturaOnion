using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.IServices;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureChangeState
{
    internal class UnitMeasureChangeStateCommandHandler : IRequestHandler<UnitMeasureChangeStateCommandRequest, MsgResponse<object?>>
    {
        private readonly IMessageService MessageService;
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IUnitMeasureChangeStateRepository UnitMeasureChangeStateRepository;
 
        public UnitMeasureChangeStateCommandHandler(
            ICurrentSessionService CurrentSessionService,
            IMessageService MessageService, 
            IUnitMeasureChangeStateRepository UnitMeasureChangeStateRepository   
        )
        {            
            this.MessageService = MessageService;      
            this.CurrentSessionService = CurrentSessionService;
            this.UnitMeasureChangeStateRepository = UnitMeasureChangeStateRepository;       
        }

        public async Task<MsgResponse<object?>> Handle(UnitMeasureChangeStateCommandRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<object?>();
            try
            {
                var Model = UnitMeasure.ChangeState(
                    Request.CountryID,
                    Request.UnitMeasureID,
                    Request.RecordStateID,
                    DateTime.Now,
                    CurrentSessionService.UserID,
                    CurrentSessionService.UserName,
                    CurrentSessionService.UserFullName
                    );

                var RecordAffected = await UnitMeasureChangeStateRepository.ChangeStateAsync(Model, CancellationToken);
                if (RecordAffected > 0)
                {
                    MsgResponse.Type = MessageTypeConst.SUCCESS;
                    if (Request.RecordStateID == RecordStateEnum.Deleted)
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.SATISFACTORY_DELETE);
                    else
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.SATISFACTORY_CHANGE);
                }
                else
                {
                    MsgResponse.Type = MessageTypeConst.ERROR;
                    MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.ERROR_CHANGE);
                }
            }
            catch(Exception ex)
            {
                MsgResponse.Type = MessageTypeConst.ERROR;
                MsgResponse.Message = $"{MessageService.GetMessageResult(MessageDescriptionConst.ERROR_OPERATION)}:{ex.Message}";
            }
            return MsgResponse;
        }
    }
}