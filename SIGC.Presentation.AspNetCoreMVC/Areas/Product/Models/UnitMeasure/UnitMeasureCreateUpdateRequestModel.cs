namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure
{
    public sealed class UnitMeasureCreateUpdateRequestModel
    {
        public int UnitMeasureID { get; set; }
        public int CountryID { get; set; }      
        public string UnitMeasureCode { get; set; } = null!;
        public string UnitMeasureName { get; set; } = null!;       
        public byte RecordOriginID { get; set; }
        public byte RecordStateID { get; set; }
    }
}