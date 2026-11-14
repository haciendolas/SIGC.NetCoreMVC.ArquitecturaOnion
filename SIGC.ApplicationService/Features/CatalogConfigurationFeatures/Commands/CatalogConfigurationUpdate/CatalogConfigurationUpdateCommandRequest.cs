using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Commands.CatalogConfigurationUpdate
{
    public sealed record CatalogConfigurationUpdateCommandRequest
    (   int CatalogConfigurationID,        
        int EstablishmentID,
        int CatalogID,
        bool CatalogConfigurationIsStockManaged,
        bool CatalogConfigurationIsAffectStock
    ) :IRequest<MsgResponse<object>>;
}
