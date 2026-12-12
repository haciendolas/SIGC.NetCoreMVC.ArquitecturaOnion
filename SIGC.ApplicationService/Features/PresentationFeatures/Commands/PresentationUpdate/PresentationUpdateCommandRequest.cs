using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationUpdate
{
    public sealed record PresentationUpdateCommandRequest
    (   int PresentationID,
        int UnitMeasureID,
        string PresentationName,
        decimal PresentationEquivalence,
        RecordStateEnum RecordStateID 
    ):IRequest<MsgResponse<object>>;
}
