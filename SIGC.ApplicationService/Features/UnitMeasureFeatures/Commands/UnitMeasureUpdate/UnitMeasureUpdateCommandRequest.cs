using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureUpdate
{
    public sealed record UnitMeasureUpdateCommandRequest
    (   int UnitMeasureID,
        int CountryID,
        string UnitMeasureCode,
        string UnitMeasureName,
        RecordStateEnum RecordStateID 
    ):IRequest<MsgResponse<object>>;
}
