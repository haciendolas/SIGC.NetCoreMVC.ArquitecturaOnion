using Microsoft.AspNetCore.Mvc;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.PresentationService;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.UnitMeasureService;
using SIGC.Presentation.AspNetCoreMVC.Controllers;
using SIGC.Presentation.AspNetCoreMVC.Helpers;
using SIGC.Presentation.AspNetCoreMVC.Models;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Controllers
{
    [Area("Product")]
    public class PresentationController : BaseController
    {
        private readonly IUnitMeasureService UnitMeasureService;
        private readonly IPresentationService PresentationService;
        public PresentationController(IPresentationService PresentationService,
            IUnitMeasureService UnitMeasureService
        )
        {
            this.UnitMeasureService = UnitMeasureService;
            this.PresentationService = PresentationService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.UnitMeasureList = (await UnitMeasureService.UnitMeasureList()).Data;
            return View("PresentationIndex");
        }

        [HttpPost]
        public async Task<IActionResult> PresentationCreate([FromBody] PresentationCreateUpdateRequestModel Request)
        {
            Request.RecordOriginID = (byte)EnumsHelper.RecordOrigin.WebForm;
            return Json(await PresentationService.PresentationCreate(Request));
        }

        [HttpPut]
        public async Task<IActionResult> PresentationUpdate([FromBody] PresentationCreateUpdateRequestModel Request)
        {
            return Json(await PresentationService.PresentationUpdate(Request));
        }

        [HttpPut]
        public async Task<IActionResult> PresentationChangeState([FromBody] PresentationChangeStateRequestModel Request)
        {
            return Json(await PresentationService.PresentationChangeState(Request));
        }

        [HttpGet]
        public async Task<IActionResult> PresentationGet([FromRoute(Name = "id")] int PresentationID)
        {
            return Json(await PresentationService.PresentationGet(PresentationID));
        }

        [HttpGet]
        public async Task<IActionResult> PresentationList([FromRoute(Name = "id")] int PresentationID)
        {
            return Json(await PresentationService.PresentationList(PresentationID));
        }

        [HttpPost]
        public async Task<IActionResult> PresentationDataTable(PresentationPaginationRequestModel DataTable)
        {
            DataTable.PageNumber = (DataTable.iDisplayStart / DataTable.iDisplayLength) + 1;
            DataTable.PageSize = DataTable.iDisplayLength;
            var ApiResponse = await PresentationService.PresentationPagination(DataTable);
            var Lista = ApiResponse.Data;
            var result = from sql in ApiResponse.Data.Items
                         select new[]{                                 
                                 sql.PresentationID.ToString(),                                 
                                 sql.PresentationName,
                                 sql.PresentationEquivalence.ToString("N"),
                                 sql.UnitMeasureCode + "-" +sql.UnitMeasureName,
                                 SpanStateType(sql.RecordStateID),
                                 sql.PresentationLastUpdatedDateTime.ToString("dd/MM/yyyy hh:mm:ss"),
                                 sql.PresentationLastUpdatedUserName,
                                 sql.RecordStateID==(short)EnumsHelper.StateType.Active ? LinkHRef(new ControlModel{Value=PermissionModel.AccUpdate }):"&nbsp;",
                                 sql.RecordStateID==(short)EnumsHelper.StateType.Active ? LinkHRef(new ControlModel{Value=PermissionModel.AccUnchange}):LinkHRef(new ControlModel{Value=PermissionModel.AccChange})

             };
            return Json(new { sEcho = Convert.ToInt32(DataTable.sEcho), iTotalRecords = ApiResponse.Data.TotalRecords, iTotalDisplayRecords = ApiResponse.Data.RecordsFiltered, aaData = result });
        }
    }
}
