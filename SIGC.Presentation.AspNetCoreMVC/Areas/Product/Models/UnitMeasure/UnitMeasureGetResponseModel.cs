namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.UnitMeasure
{
    public sealed record UnitMeasureGetResponseModel
    (
        int UnitMeasureID,
        int CountryID,
        string UnitMeasureCode,
        string UnitMeasureName,
        byte RecordStateID
    );    
}