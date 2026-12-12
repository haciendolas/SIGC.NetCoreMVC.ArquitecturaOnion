namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation
{
    public sealed record PresentationGetResponseModel
    (
        int PresentationID,
        int UnitMeasureID,
        string PresentationName,
        decimal PresentationEquivalence,
        byte RecordStateID
    );    
}