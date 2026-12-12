using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationChangeState
{
    public sealed record PresentationChangeStateCommandRequest
    (       
      int PresentationID,
      RecordStateEnum RecordStateID
    ) :IRequest<MsgResponse<object?>>;    
}