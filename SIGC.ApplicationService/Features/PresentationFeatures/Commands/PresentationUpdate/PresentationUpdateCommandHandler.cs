using MediatR;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.IServices;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationUpdate
{
    internal class PresentationUpdateCommandHandler : IRequestHandler<PresentationUpdateCommandRequest, MsgResponse<object>>
    {
        private readonly IPresentationUpdateRepository PresentationUpdateRepository;
        private readonly IPresentationVerifyRepository PresentationVerifyRepository;
        private readonly IMessageService MessageService;
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IUnitOfWork UnitOfWork; 

        public PresentationUpdateCommandHandler(
            IPresentationUpdateRepository PresentationUpdateRepository,
            IPresentationVerifyRepository PresentationVerifyRepository, 
            IMessageService MessageService,
            ICurrentSessionService CurrentSessionService,
            IUnitOfWork UnitOfWork)
        {
            this.PresentationUpdateRepository = PresentationUpdateRepository;
            this.PresentationVerifyRepository = PresentationVerifyRepository;
            this.MessageService = MessageService;
            this.CurrentSessionService = CurrentSessionService;
            this.UnitOfWork = UnitOfWork;
        }

        public async Task<MsgResponse<object>> Handle(PresentationUpdateCommandRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<object>();     
            try
            {
                var Model = Presentation.Update(
                            CurrentSessionService.CompanyID,
                            Request.PresentationID,
                            Request.UnitMeasureID,
                            Request.PresentationName,  
                            Request.PresentationEquivalence,
                            Request.RecordStateID,
                            DateTime.Now,
                            CurrentSessionService.UserID,
                            CurrentSessionService.UserName,
                            CurrentSessionService.UserFullName
                        );   

                await UnitOfWork.BeginTransactionAsync(CancellationToken);

                var Verify = await PresentationVerifyRepository.VerifyAsync(Model, CancellationToken);
                if (Verify == VerifyRegistryConst.Presentation.OK)
                {
                    int RecordAffected = await PresentationUpdateRepository.UpdateAsync(Model, CancellationToken);
                    if (RecordAffected > 0)
                    {                         
                        await UnitOfWork.CommitTransactionAsync(CancellationToken);

                        MsgResponse.Type = MessageTypeConst.SUCCESS;
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.PROCESS_FULLYCOMPLETED);                 
                    }
                    else {
                        await UnitOfWork.RollbackTransactionAsync(CancellationToken); 
                      
                        MsgResponse.Type = MessageTypeConst.ERROR;
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.ERROR_UPDATE);
                    }
                }
                else{
                    await UnitOfWork.RollbackTransactionAsync(CancellationToken); 

                    MsgResponse.Type = MessageTypeConst.WARNING; 
                    MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.EXIST_PRESENTATION_NAME);
                }
            }
            catch (ArgumentNullException ae)
            {
                MsgResponse.Type = MessageTypeConst.WARNING;
                MsgResponse.Message = ae.Message;
            }
            catch (Exception ex)
            {
                await UnitOfWork.RollbackTransactionAsync(CancellationToken); 
         
                MsgResponse.Type = MessageTypeConst.ERROR;
                MsgResponse.Message = $"{MessageService.GetMessageResult(MessageDescriptionConst.ERROR_OPERATION)}:{ex.Message}";

            }
            return MsgResponse;
        }
    }
}
