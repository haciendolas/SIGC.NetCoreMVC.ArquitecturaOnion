namespace SIGC.DomainModel.Dtos.Presentation
{
    public sealed record PresentationGetResponseDto
    (
        int PresentationID,
        int UnitMeasureID,     
        string PresentationName,
        decimal PresentationEquivalence,       
        byte RecordStateID    
    );   
}
