using MediatR;
using SIGC.DomainModel.Enums;
using SIGC.Infrastructure.CrossCutting.Wrappers;

namespace SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Commands.CatalogConfigurationCreate
{
    public sealed record CatalogConfigurationCreateCommandRequest
    (
        int EstablishmentID,
        int CatalogID,
        bool CatalogConfigurationIsStockManaged,
        bool CatalogConfigurationIsAffectStock, 
        RecordOriginEnum RecordOriginID,
        RecordStateEnum RecordStateID 
    ):IRequest<MsgResponse<object>>;
}
