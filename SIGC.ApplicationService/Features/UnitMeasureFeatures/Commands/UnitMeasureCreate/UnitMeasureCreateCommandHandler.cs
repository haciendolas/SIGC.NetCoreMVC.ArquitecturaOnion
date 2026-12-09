using MediatR;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.IServices;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.CrossCutting.Constants;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureCreate
{
    internal class UnitMeasureCreateCommandHandler : IRequestHandler<UnitMeasureCreateCommandRequest, MsgResponse<object>>
    {
        private readonly IUnitMeasureCreateRepository UnitMeasureCreateRepository;
        private readonly IUnitMeasureVerifyRepository UnitMeasureVerifyRepository;
        private readonly IMessageService MessageService;
        private readonly ICurrentSessionService CurrentSessionService;
        private readonly IUnitOfWork UnitOfWork; 

        public UnitMeasureCreateCommandHandler(
            IUnitMeasureCreateRepository UnitMeasureCreateRepository,
            IUnitMeasureVerifyRepository UnitMeasureVerifyRepository, 
            IMessageService MessageService,
            ICurrentSessionService CurrentSessionService,
            IUnitOfWork UnitOfWork)
        {
            this.UnitMeasureCreateRepository = UnitMeasureCreateRepository;
            this.UnitMeasureVerifyRepository = UnitMeasureVerifyRepository;
            this.MessageService = MessageService;
            this.CurrentSessionService = CurrentSessionService;
            this.UnitOfWork = UnitOfWork;
        }

        public async Task<MsgResponse<object>> Handle(UnitMeasureCreateCommandRequest Request, CancellationToken CancellationToken)
        {
            var MsgResponse = new MsgResponse<object>();     
            try
            {
                var Model = UnitMeasure.Create(
                            Request.CountryID,
                            Request.UnitMeasureCode,
                            Request.UnitMeasureName,                          
                            Request.RecordOriginID,
                            Request.RecordStateID,
                            DateTime.Now,
                            CurrentSessionService.UserID,
                            CurrentSessionService.UserName,
                            CurrentSessionService.UserFullName
                        );

                await UnitOfWork.BeginTransactionAsync(CancellationToken);

                var Verify = await UnitMeasureVerifyRepository.VerifyAsync(Model, CancellationToken);
                if (Verify == VerifyRegistryConst.UnitMeasure.OK)
                {
                    int RecordAffected = await UnitMeasureCreateRepository.CreateAsync(Model, CancellationToken);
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

                    if (Verify == VerifyRegistryConst.UnitMeasure.CODE_EXISTS) {                      
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.EXIST_UNITMEASURE_CODE);
                    }
                    else if(Verify == VerifyRegistryConst.UnitMeasure.NAME_EXISTS){                        
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.EXIST_UNITMEASURE_NAME);
                    }                            
                    else{                      
                        MsgResponse.Message = MessageService.GetMessageResult(MessageDescriptionConst.EXIST_UNITMEASURE_CODE_AND_NAME);
                    }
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
