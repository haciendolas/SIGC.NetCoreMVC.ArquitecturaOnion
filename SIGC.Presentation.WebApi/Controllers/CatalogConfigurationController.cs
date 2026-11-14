using Microsoft.AspNetCore.Mvc; 
using SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Commands.CatalogConfigurationCreate;
using SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Commands.CatalogConfigurationUpdate;
using SIGC.ApplicationService.Features.CatalogConfigurationFeatures.Queries.CatalogConfigurationList;
using SIGC.DomainModel.Dtos.CatalogConfiguration;
using SIGC.Infrastructure.CrossCutting.Wrappers;
using Swashbuckle.AspNetCore.Annotations;

namespace SIGC.Presentation.WebApi.Controllers
{   
    public class CatalogConfigurationController : BaseController
    {       
        [HttpPost("CatalogConfigurationCreate")]
        [SwaggerOperation(Summary = "Crear configuración inventario", Description = "Permite crear configuración inventario.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CatalogConfigurationCreate([FromBody] CatalogConfigurationCreateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }
       
        [HttpPut("CatalogConfigurationUpdate")]
        [SwaggerOperation(Summary = "Editar configuración inventario", Description = "Permite editar configuración inventario.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CatalogConfigurationUpdate([FromBody] CatalogConfigurationUpdateCommandRequest Command, CancellationToken CancellationToken)
        {
              return Ok(await Mediator.Send(Command, CancellationToken));
        }
       
        [HttpGet("CatalogConfigurationList/{CatalogID}")]
        [SwaggerOperation(Summary = "Listar configuración inventario por catálogo", Description = "Permite listar configuración inventario por catálogo.")]
        [ProducesResponseType(typeof(MsgResponse<List<CatalogConfigurationListResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CatalogConfigurationList([FromRoute] int CatalogID, [FromQuery] int? EstablishmentID, CancellationToken CancellationToken)
        {
           return Ok(await Mediator.Send(new CatalogConfigurationListQueryRequest(CatalogID, EstablishmentID), CancellationToken));
        }     
    }
}