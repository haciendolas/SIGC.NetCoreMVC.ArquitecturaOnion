using SIGC.DomainModel.Enums;

namespace SIGC.DomainModel.Models
{
   public class Presentation
    {
        public int CompanyID { get; set; }
        public int PresentationID { get; set; }          
        public int UnitMeasureID { get; private set; }
        public string PresentationName { get; private set; }
        public decimal PresentationEquivalence { get; set; }
        public RecordOriginEnum RecordOriginID { get; private set; }
        public RecordStateEnum RecordStateID { get; private set; }
        public int CreatedById { get; private set; }
        public string CreatedByName { get; private set; }
        public string CreatedByFullName { get; private set; }
        public DateTime CreatedDate { get; private set; }

        protected Presentation() { }

        public static Presentation Create(
           int CompanyID,
           int UnitMeasureID,
           string PresentationName, 
           decimal PresentationEquivalence,
           RecordOriginEnum RecordOriginID,
           RecordStateEnum RecordStateID,
           DateTime CreatedDate,
           int CreatedById,
           string CreatedByName,
           string CreatedByFullName
           )
        {
            Validate(UnitMeasureID, CreatedDate, CreatedById);
            return new Presentation()
            {
                CompanyID = CompanyID,
                UnitMeasureID = UnitMeasureID,
                PresentationName = PresentationName,
                PresentationEquivalence = PresentationEquivalence,
                RecordOriginID = RecordOriginID,
                RecordStateID = RecordStateID,
                CreatedDate = CreatedDate,
                CreatedById = CreatedById,
                CreatedByName = CreatedByName,
                CreatedByFullName = CreatedByFullName
            };
        }

        public static Presentation Update(          
           int CompanyID,
           int PresentationID,
           int UnitMeasureID,
           string PresentationName,   
           decimal PresentationEquivalence,
           RecordStateEnum RecordStateID,
           DateTime UpdatedDate,
           int UpdatedById,
           string UpdatedByName,
           string UpdatedByFullName)
        {
            Validate(UnitMeasureID, UpdatedDate, UpdatedById);
            return new Presentation()
            {   CompanyID = CompanyID,
                PresentationID = PresentationID,
                UnitMeasureID = UnitMeasureID,               
                PresentationName = PresentationName,
                PresentationEquivalence = PresentationEquivalence,
                RecordStateID = RecordStateID,
                CreatedDate = UpdatedDate,
                CreatedById = UpdatedById,
                CreatedByName = UpdatedByName,
                CreatedByFullName = UpdatedByFullName
            };
        }

        public static Presentation ChangeState(int CompanyID, int PresentationID, RecordStateEnum RecordStateID, DateTime UpdatedDate, int UpdatedById, string UpdatedByName, string UpdatedByFullName)
        {
            return new Presentation
            {
                CompanyID = CompanyID,
                PresentationID = PresentationID,
                RecordStateID = RecordStateID,
                CreatedDate = UpdatedDate,
                CreatedById = UpdatedById,
                CreatedByName = UpdatedByName,
                CreatedByFullName = UpdatedByFullName
            };
        }

        private static void Validate(int UnitMeasureID, DateTime CreatedDate, int CreatedById)
        {
            if (UnitMeasureID == 0) throw new ArgumentNullException("El código de la unidad medida debe ser mayor a cero" + nameof(UnitMeasureID));
            if (CreatedDate.AddMinutes(1) < DateTime.Now) throw new ArgumentNullException($"La fecha de creación de ser mayor a {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}");
            if (CreatedById == 0) throw new ArgumentNullException("El código del usuario debe ser mayor a cero");
        }
    }
}
