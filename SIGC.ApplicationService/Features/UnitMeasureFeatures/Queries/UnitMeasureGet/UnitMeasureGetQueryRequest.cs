using MediatR;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasureGet
{
   public sealed record UnitMeasureGetQueryRequest
   (    int CountryID,
        int UnitMeasureID
   ) :IRequest<MsgResponse<UnitMeasureGetResponseDto?>>;
}