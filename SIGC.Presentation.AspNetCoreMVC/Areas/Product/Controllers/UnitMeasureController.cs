using Microsoft.AspNetCore.Mvc;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.UnitMeasureService;
using SIGC.Presentation.AspNetCoreMVC.Areas.Security.Models.Ubigeo;
using SIGC.Presentation.AspNetCoreMVC.Areas.Security.Services.UbigeoService;
using SIGC.Presentation.AspNetCoreMVC.Controllers;
using SIGC.Presentation.AspNetCoreMVC.Helpers;
using SIGC.Presentation.AspNetCoreMVC.Models;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Controllers
{
    [Area("Product")]
    public class UnitMeasureController : BaseController
    {
        private readonly IUbigeoService UbigeoService;
        private readonly IUnitMeasureService UnitMeasureService;
        public UnitMeasureController(IUbigeoService UbigeoService, IUnitMeasureService UnitMeasureService)
        {
            this.UbigeoService = UbigeoService;
            this.UnitMeasureService = UnitMeasureService;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.CountryList = (await UbigeoService.UbigeoListByClassAndCodeAndLenCode(new UbigeoListByClassAndCodeAndLenCodeRequestModel
            {
                UbigeoClass = ConstantsHelper.UbigeoKeys.UbigeoClassAmerica,
                UbigeoCode = ConstantsHelper.UbigeoKeys.UbigeoClassAmerica.ToString(),
                LenUbigeoCode = 4
            })).Data;

            return View("UnitMeasureIndex");
        }

        [HttpPost]
        public async Task<IActionResult> UnitMeasureCreate([FromBody] UnitMeasureCreateUpdateRequestModel Request)
        {
            Request.RecordOriginID = (byte)EnumsHelper.RecordOrigin.WebForm;
            return Json(await UnitMeasureService.UnitMeasureCreate(Request));
        }

        [HttpPut]
        public async Task<IActionResult> UnitMeasureUpdate([FromBody] UnitMeasureCreateUpdateRequestModel Request)
        {
            return Json(await UnitMeasureService.UnitMeasureUpdate(Request));
        }

        [HttpPut]
        public async Task<IActionResult> UnitMeasureChangeState([FromBody] UnitMeasureChangeStateRequestModel Request)
        {
            return Json(await UnitMeasureService.UnitMeasureChangeState(Request));
        }

        [HttpGet]
        public async Task<IActionResult> UnitMeasureGet([FromRoute(Name = "id")] int UnitMeasureID, [FromQuery] int CountryID)
        {
            return Json(await UnitMeasureService.UnitMeasureGet(UnitMeasureID, CountryID));
        }

        [HttpGet]
        public async Task<IActionResult> UnitMeasureList()
        {
            return Json(await UnitMeasureService.UnitMeasureList());
        }

        [HttpPost]
        public async Task<IActionResult> UnitMeasureDataTable(UnitMeasurePaginationRequestModel DataTable)
        {
            DataTable.PageNumber = (DataTable.iDisplayStart / DataTable.iDisplayLength) + 1;
            DataTable.PageSize = DataTable.iDisplayLength;
            var ApiResponse = await UnitMeasureService.UnitMeasurePagination(DataTable);
            var Lista = ApiResponse.Data;
            var result = from sql in ApiResponse.Data.Items
                         select new[]{
                                 sql.CountryName,
                                 sql.UnitMeasureID.ToString(),
                                 sql.UnitMeasureCode,
                                 sql.UnitMeasureName,
                                 SpanStateType(sql.RecordStateID),
                                 sql.UnitMeasureLastUpdatedDateTime.ToString("dd/MM/yyyy hh:mm:ss"),
                                 sql.UnitMeasureLastUpdatedUserName,
                                 sql.RecordStateID==(short)EnumsHelper.StateType.Active ? LinkHRef(new ControlModel{Value=PermissionModel.AccUpdate,Property="countryid="+sql.CountryID}):"&nbsp;",
                                 sql.RecordStateID==(short)EnumsHelper.StateType.Active ? LinkHRef(new ControlModel{Value=PermissionModel.AccUnchange,Property="countryid="+sql.CountryID}):LinkHRef(new ControlModel{Value=PermissionModel.AccChange,Property="countryid="+sql.CountryID})

             };
            return Json(new { sEcho = Convert.ToInt32(DataTable.sEcho), iTotalRecords = ApiResponse.Data.TotalRecords, iTotalDisplayRecords = ApiResponse.Data.RecordsFiltered, aaData = result });
        }
    }
}
