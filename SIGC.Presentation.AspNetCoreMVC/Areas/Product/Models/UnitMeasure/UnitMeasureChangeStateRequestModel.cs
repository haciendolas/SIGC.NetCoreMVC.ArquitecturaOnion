namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure
{
    public sealed record UnitMeasureChangeStateRequestModel
    (  int CountryID,
       int UnitMeasureID,
       byte RecordStateID
    );    
}