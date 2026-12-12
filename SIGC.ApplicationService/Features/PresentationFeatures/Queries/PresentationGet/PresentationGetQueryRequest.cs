using MediatR;
using SIGC.DomainModel.Dtos.Presentation;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationGet
{
   public sealed record PresentationGetQueryRequest
   (    
      int PresentationID
   ) :IRequest<MsgResponse<PresentationGetResponseDto?>>;
}