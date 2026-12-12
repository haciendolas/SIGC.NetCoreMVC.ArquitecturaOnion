namespace SIGC.DomainModel.Dtos.Presentation
{
   public sealed class PresentationPaginationResponseDto
    {
        public int PresentationID { get; set; }
        public string PresentationName { get; set; } = null!;
        public string UnitMeasureName { get; set; } = null!;
        public string UnitMeasureCode { get; set; } = null!;
        public decimal PresentationEquivalence { get; set; }
        public byte RecordStateID { get; set; }
        public DateTime PresentationLastUpdatedDateTime { get; set; }
        public int PresentationLastUpdatedUserID { get; set; }
        public string PresentationLastUpdatedUserName { get; set; } = null!;
        public string PresentationLastUpdatedUserFullName { get; set; } = null!;
    }
}