using SIGC.Presentation.AspNetCoreMVC.Helpers;

namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation
{
   public class PresentationPaginationRequestModel : DataTableHelper
    {
        public int? UnitMeasureID { get; set; }
        public string? Search { get; set; }
        public byte RecordStateID { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    } 
}