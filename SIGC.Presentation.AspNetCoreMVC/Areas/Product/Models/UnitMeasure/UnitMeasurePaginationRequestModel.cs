using SIGC.Presentation.AspNetCoreMVC.Helpers;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure
{
   public class UnitMeasurePaginationRequestModel : DataTableHelper
    {
        public int? CountryID { get; set; }
        public string? Search { get; set; }
        public byte RecordStateID { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    } 
}