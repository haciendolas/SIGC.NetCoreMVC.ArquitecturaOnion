namespace SIGC.DomainModel.Dtos.UnitMeasure
{
   public class UnitMeasurePaginationResponseDto
    {
        public int UnitMeasureID { get; set; }
        public string UnitMeasureName { get; set; } = null!;
        public string UnitMeasureCode { get; set; } = null!;
        public int CountryID { get; set; }
        public string CountryName { get; set; } = null!;
        public byte RecordStateID { get; set; }
        public DateTime UnitMeasureLastUpdatedDateTime { get; set; }
        public int UnitMeasureLastUpdatedUserID { get; set; }
        public string UnitMeasureLastUpdatedUserName { get; set; } = null!;
        public string UnitMeasureLastUpdatedUserFullName { get; set; } = null!;
    }
}