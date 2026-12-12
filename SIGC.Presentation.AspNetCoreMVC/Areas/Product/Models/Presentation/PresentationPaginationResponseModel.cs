namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation
{
   public class PresentationPaginationResponseModel
    {
        public int PresentationID { get; set; }
        public string PresentationName { get; set; } = null!;
        public decimal PresentationEquivalence { get; set; }
        public string UnitMeasureCode { get; set; } = null!;
        public string UnitMeasureName { get; set; } = null!;
        public byte RecordStateID { get; set; } 
        public DateTime PresentationLastUpdatedDateTime { get; set; }
        public string PresentationLastUpdatedUserName { get; set; } = null!;
    }
}