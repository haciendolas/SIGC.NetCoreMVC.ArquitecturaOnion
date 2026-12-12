namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.Presentation
{
    public sealed record PresentationChangeStateRequestModel
    ( 
       int PresentationID,
       byte RecordStateID
    );    
}