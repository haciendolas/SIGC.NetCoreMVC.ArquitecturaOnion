using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureChangeState
{
    public sealed record UnitMeasureChangeStateCommandRequest
    (
      int CountryID,
      int UnitMeasureID,
      RecordStateEnum RecordStateID
    ) :IRequest<MsgResponse<object?>>;    
}