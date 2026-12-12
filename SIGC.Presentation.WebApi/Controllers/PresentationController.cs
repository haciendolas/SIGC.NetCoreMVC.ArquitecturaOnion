using Microsoft.AspNetCore.Mvc;
using SIGC.ApplicationService.Commons.Dtos;
using SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationChangeState;
using SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationCreate;
using SIGC.ApplicationService.Features.PresentationFeatures.Commands.PresentationUpdate;
using SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationGet;
using SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationList;
using SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationPagination;
using SIGC.DomainModel.Dtos.Presentation; 
using SIGC.Infrastructure.CrossCutting.Wrappers;
using Swashbuckle.AspNetCore.Annotations;

namespace SIGC.Presentation.WebApi.Controllers
{   
    public class PresentationController : BaseController
    {
        [HttpPost("PresentationCreate")]
        [SwaggerOperation(Summary = "Crear una presentación", Description = "Permite crear una presentación.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PresentationCreate([FromBody] PresentationCreateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }

        [HttpPut("PresentationUpdate")]
        [SwaggerOperation(Summary = "Editar una presentación", Description = "Permite editar una presentación.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PresentationUpdate([FromBody] PresentationUpdateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }

        [HttpPut("PresentationChangeState")]
        [SwaggerOperation(Summary = "Cambiar el estado de la presentación", Description = "Permite cambiar el estado de la presentación.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PresentationChangeState([FromBody] PresentationChangeStateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }

        [HttpGet("PresentationList/{PresentationID}")]
        [SwaggerOperation(Summary = "Listar las presentaciones por unidad de medida", Description = "Permite listar las presentaciones por unidad de medida.")]
        [ProducesResponseType(typeof(MsgResponse<List<PresentationListResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PresentationList([FromRoute] int PresentationID, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(new PresentationListQueryRequest(PresentationID), CancellationToken));
        }

        [HttpGet("PresentationGet/{PresentationID}")]
        [SwaggerOperation(Summary = "Obtener una presentación por Id", Description = "Permite obtener una presentación por id.")]
        [ProducesResponseType(typeof(MsgResponse<PresentationGetResponseDto?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PresentationGet([FromRoute] int PresentationID, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(new PresentationGetQueryRequest(PresentationID), CancellationToken));
        }

        [HttpPost("PresentationPagination")]
        [SwaggerOperation(Summary = "Paginación de presentación", Description = "Permite la paginación de presentación.")]
        [ProducesResponseType(typeof(MsgResponse<PaginationResultDto<PresentationPaginationQueryResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PresentationPagination([FromQuery] PresentationPaginationQueryRequest Query, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Query, CancellationToken));
        }
    }
}