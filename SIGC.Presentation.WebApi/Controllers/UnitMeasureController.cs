using Microsoft.AspNetCore.Mvc;
using SIGC.ApplicationService.Commons.Dtos;
using SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureChangeState;
using SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureCreate;
using SIGC.ApplicationService.Features.UnitMeasureFeatures.Commands.UnitMeasureUpdate;
using SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasureGet;
using SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasureList;
using SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasurePagination;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.Infrastructure.CrossCutting.Wrappers;
using Swashbuckle.AspNetCore.Annotations;

namespace SIGC.Presentation.WebApi.Controllers
{   
    public class UnitMeasureController : BaseController
    {  
        [HttpPost("UnitMeasureCreate")]
        [SwaggerOperation(Summary = "Crear una unidad de medida", Description = "Permite crear una unidad de medida.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnitMeasureCreate([FromBody] UnitMeasureCreateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }

        [HttpPut("UnitMeasureUpdate")]
        [SwaggerOperation(Summary = "Editar una unidad de medida", Description = "Permite editar una unidad de medida.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnitMeasureUpdate([FromBody] UnitMeasureUpdateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }

        [HttpPut("UnitMeasureChangeState")]
        [SwaggerOperation(Summary = "Cambiar el estado de la unidad de medida", Description = "Permite cambiar el estado de la unidad de medida.")]
        [ProducesResponseType(typeof(MsgResponse<object?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnitMeasureChangeState([FromBody] UnitMeasureChangeStateCommandRequest Command, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Command, CancellationToken));
        }

        [HttpGet("UnitMeasureList")]
        [SwaggerOperation(Summary = "Listar las unidades de medidas", Description = "Permite listar las unidades de medidas.")]
        [ProducesResponseType(typeof(MsgResponse<List<UnitMeasureListResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnitMeasureList(CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(new UnitMeasureListQueryRequest(), CancellationToken));
        }

        [HttpGet("UnitMeasureGet/{UnitMeasureID}")]
        [SwaggerOperation(Summary = "Obtener una unidad de medida por Id", Description = "Permite obtener una unidad de medida por id.")]
        [ProducesResponseType(typeof(MsgResponse<UnitMeasureGetResponseDto?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnitMeasureGet([FromRoute] int UnitMeasureID, [FromQuery] int CountryID, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(new UnitMeasureGetQueryRequest(CountryID,UnitMeasureID), CancellationToken));
        }

        [HttpPost("UnitMeasurePagination")]
        [SwaggerOperation(Summary = "Paginación de unidad de medida", Description = "Permite la paginación de unidad de medida.")]
        [ProducesResponseType(typeof(MsgResponse<PaginationResultDto<UnitMeasurePaginationQueryResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnitMeasurePagination([FromQuery] UnitMeasurePaginationQueryRequest Query, CancellationToken CancellationToken)
        {
            return Ok(await Mediator.Send(Query, CancellationToken));
        }
    }
}