namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation
{
    public sealed class PresentationCreateUpdateRequestModel
    {
        public int PresentationID { get; set; }
        public int UnitMeasureID { get; set; }      
        public string PresentationName { get; set; } = null!;
        public decimal PresentationEquivalence { get; set; }  
        public byte RecordOriginID { get; set; }
        public byte RecordStateID { get; set; }
    }
}