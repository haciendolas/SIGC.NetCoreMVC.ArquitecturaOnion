using SIGC.DomainModel.Dtos.Pagination;

namespace SIGC.DomainModel.Dtos.UnitMeasure
{
    public sealed record UnitMeasurePaginationRequestDto
    (
        int? CountryID,      
        byte? RecordStateID,
        PaginationParametersDto Parameters
    );
}