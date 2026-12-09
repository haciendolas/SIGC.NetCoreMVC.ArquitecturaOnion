namespace SIGC.DomainModel.Dtos.UnitMeasure
{
    public sealed record UnitMeasureGetResponseDto
    (
        int UnitMeasureID,
        int CountryID,     
        string UnitMeasureCode,
        string UnitMeasureName,       
        byte RecordStateID    
    );   
}
