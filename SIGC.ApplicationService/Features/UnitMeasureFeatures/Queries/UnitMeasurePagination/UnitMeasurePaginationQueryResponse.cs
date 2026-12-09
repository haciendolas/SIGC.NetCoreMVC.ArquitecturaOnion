namespace SIGC.ApplicationService.Features.UnitMeasureFeatures.Queries.UnitMeasurePagination
{
   public class UnitMeasurePaginationQueryResponse
    {
        public int UnitMeasureID { get; set; }
        public string UnitMeasureName { get; set; } = null!;
        public string UnitMeasureCode { get; set; } = null!;
        public byte RecordStateID { get; set; }
        public int CountryID { get; set; }
        public string CountryName { get; set; } = null!;
        public DateTime UnitMeasureLastUpdatedDateTime { get; set; } 
        public string UnitMeasureLastUpdatedUserName { get; set; } = null!;     
    }
}