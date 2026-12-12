namespace SIGC.ApplicationService.Features.PresentationFeatures.Queries.PresentationPagination
{
   public class PresentationPaginationQueryResponse
    {
        public int PresentationID { get; set; }
        public string PresentationName { get; set; } = null!;
        public string UnitMeasureCode { get; set; } = null!;
        public string UnitMeasureName { get; set; } = null!;
        public decimal PresentationEquivalence { get; set; }
        public byte RecordStateID { get; set; }       
        public DateTime PresentationLastUpdatedDateTime { get; set; } 
        public string PresentationLastUpdatedUserName { get; set; } = null!;     
    }
}