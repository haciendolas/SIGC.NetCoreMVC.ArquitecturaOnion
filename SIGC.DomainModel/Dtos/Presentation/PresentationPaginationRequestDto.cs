using SIGC.DomainModel.Dtos.Pagination;

namespace SIGC.DomainModel.Dtos.Presentation
{
    public sealed record PresentationPaginationRequestDto
    (
        int CompanyID,      
        int? UnitMeasureID,      
        byte? RecordStateID,
        PaginationParametersDto Parameters
    );
}