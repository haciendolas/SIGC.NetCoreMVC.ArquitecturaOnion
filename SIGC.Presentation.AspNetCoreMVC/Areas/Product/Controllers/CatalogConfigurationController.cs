using Microsoft.AspNetCore.Mvc;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.CatalogConfiguration;
using SIGC.Presentation.AspNetCoreMVC.Areas.Product.Services.CatalogConfigurationService;
using SIGC.Presentation.AspNetCoreMVC.Helpers;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Controllers
{
    [Area("Product")]
    public class CatalogConfigurationController : Controller
    {
        private readonly ICatalogConfigurationService CatalogConfigurationService;
        public CatalogConfigurationController(ICatalogConfigurationService CatalogConfigurationService)
        {
            this.CatalogConfigurationService = CatalogConfigurationService;
        }
     
        [HttpPost]
        public async Task<IActionResult> CatalogConfigurationCreate([FromBody] CatalogConfigurationCreateUpdateRequestModel Request)
        {
            Request.RecordOriginID = (byte)EnumsHelper.RecordOrigin.WebForm;    
            return Json(await CatalogConfigurationService.CatalogConfigurationCreate(Request));
        }
      
        [HttpPut]
        public async Task<IActionResult> CatalogConfigurationUpdate([FromBody] CatalogConfigurationCreateUpdateRequestModel Request)
        { 
             return Json(await CatalogConfigurationService.CatalogConfigurationUpdate(Request));
        } 
        
        [HttpGet]
        public async Task<IActionResult> CatalogConfigurationList([FromRoute(Name = "id")] int CatalogID,[FromQuery] int? EstablishmentID)
        {
            return Json(await CatalogConfigurationService.CatalogConfigurationList(CatalogID, EstablishmentID));
        }     
    }
}
