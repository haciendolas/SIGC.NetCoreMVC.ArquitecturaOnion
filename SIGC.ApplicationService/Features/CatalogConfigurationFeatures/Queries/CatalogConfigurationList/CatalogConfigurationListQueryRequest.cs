using MediatR;
using SIGC.DomainModel.Dtos.CatalogConfiguration;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Queries.CatalogConfigurationList
{
    public sealed record CatalogConfigurationListQueryRequest(
        int CatalogID,
        int? EstablishmentID
    ) :IRequest<MsgResponse<List<CatalogConfigurationListResponseDto>>>;
}