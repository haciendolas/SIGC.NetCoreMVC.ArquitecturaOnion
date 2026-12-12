using MediatR;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.IServices;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationCreate
{
    internal class PresentationCreateCommandHandler : IRequestHandler<PresentationCreateCommandRequest, MsgResponse<object>>
    {
        private readonly IPresentationCreateRepository PresentationCreateRepository;
        private readonly IPresentationVerifyRepository PresentationVerifyRepository;
        private readonly IMessageService MessageService;
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IUnitOfWork UnitOfWork; 

        public PresentationCreateCommandHandler(
            IPresentationCreateRepository PresentationCreateRepository,
            IPresentationVerifyRepository PresentationVerifyRepository, 
            IMessageService MessageService,
            ICurrentSessionService CurrentSessionService,
            IUnitOfWork UnitOfWork)
        {
            this.PresentationCreateRepository = PresentationCreateRepository;
            this.PresentationVerifyRepository = PresentationVerifyRepository;
            this.MessageService = MessageService;
            this.CurrentSessionService = CurrentSessionService;
            this.UnitOfWork = UnitOfWork;
        }

        public async Task<MsgResponse<object>> Handle(PresentationCreateCommandRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<object>();     
            try
            {
                var Model = Presentation.Create(
                            CurrentSessionService.CompanyID,
                            Request.UnitMeasureID,
                            Request.PresentationName,   
                            Request.PresentationEquivalence,
                            Request.RecordOriginID,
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
                    int RecordAffected = await PresentationCreateRepository.CreateAsync(Model, CancellationToken);
                    if (RecordAffected > 0)
                    {                         
                        await UnitOfWork.CommitTransactionAsync(CancellationToken);

                        MsgResponse.Type = MessageTypeConst.SUCCESS;
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.PROCESS_FULLYCOMPLETED);                       
                    }
                    else
                    {
                        await UnitOfWork.RollbackTransactionAsync(CancellationToken); 
                      
                        MsgResponse.Type = MessageTypeConst.ERROR;
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.ERROR_INSERT);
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
