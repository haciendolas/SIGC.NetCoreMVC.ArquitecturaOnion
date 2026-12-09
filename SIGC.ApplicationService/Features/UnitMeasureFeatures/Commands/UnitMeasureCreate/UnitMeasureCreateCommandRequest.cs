using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureCreate
{
    public sealed record UnitMeasureCreateCommandRequest
    (
        int CountryID,
        string UnitMeasureCode,
        string UnitMeasureName, 
        RecordOriginEnum RecordOriginID ,
        RecordStateEnum RecordStateID 
    ):IRequest<MsgResponse<object>>;
}
