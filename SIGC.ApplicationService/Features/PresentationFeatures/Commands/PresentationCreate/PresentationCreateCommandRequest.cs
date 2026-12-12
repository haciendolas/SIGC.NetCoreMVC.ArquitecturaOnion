using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationCreate
{
    public sealed record PresentationCreateCommandRequest
    (        
        int UnitMeasureID,
        string PresentationName, 
        decimal PresentationEquivalence,
        RecordOriginEnum RecordOriginID ,
        RecordStateEnum RecordStateID 
    ):IRequest<MsgResponse<object>>;
}
