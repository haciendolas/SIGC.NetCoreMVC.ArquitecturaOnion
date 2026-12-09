using SIGC.DomainModel.Enums;

namespace SIGC.DomainModel.Models
{
   public class UnitMeasure
   {
        public int UnitMeasureID { get; set; }
        public int CountryID { get; set; }        
        public string UnitMeasureCode { get; private set; }
        public string UnitMeasureName { get; private set; }      
        public RecordOriginEnum RecordOriginID { get; private set; }
        public RecordStateEnum RecordStateID { get; private set; }
        public int CreatedById { get; private set; }
        public string CreatedByName { get; private set; }
        public string CreatedByFullName { get; private set; }
        public DateTime CreatedDate { get; private set; }

        protected UnitMeasure() { }

        public static UnitMeasure Create(
           int CountryID,
           string UnitMeasureCode,
           string UnitMeasureName, 
           RecordOriginEnum RecordOriginID,
           RecordStateEnum RecordStateID,
           DateTime CreatedDate,
           int CreatedById,
           string CreatedByName,
           string CreatedByFullName
           )
        {
            Validate(CountryID, CreatedDate, CreatedById);
            return new UnitMeasure()
            {
                CountryID = CountryID,
                UnitMeasureCode = UnitMeasureCode,
                UnitMeasureName = UnitMeasureName,      
                RecordOriginID = RecordOriginID,
                RecordStateID = RecordStateID,
                CreatedDate = CreatedDate,
                CreatedById = CreatedById,
                CreatedByName = CreatedByName,
                CreatedByFullName = CreatedByFullName
            };
        }

        public static UnitMeasure Update(          
           int CountryID,
           int UnitMeasureID,
           string UnitMeasureCode,
           string UnitMeasureName,   
           RecordStateEnum RecordStateID,
           DateTime UpdatedDate,
           int UpdatedById,
           string UpdatedByName,
           string UpdatedByFullName)
        {
            Validate(CountryID, UpdatedDate, UpdatedById);
            return new UnitMeasure()
            {
                UnitMeasureID = UnitMeasureID,
                CountryID = CountryID,
                UnitMeasureCode = UnitMeasureCode,
                UnitMeasureName = UnitMeasureName,     
                RecordStateID = RecordStateID,
                CreatedDate = UpdatedDate,
                CreatedById = UpdatedById,
                CreatedByName = UpdatedByName,
                CreatedByFullName = UpdatedByFullName
            };
        }


        public static UnitMeasure ChangeState(int CountryID, int UnitMeasureID, RecordStateEnum RecordStateID, DateTime UpdatedDate, int UpdatedById, string UpdatedByName, string UpdatedByFullName)
        {
            return new UnitMeasure
            {
                CountryID = CountryID,
                UnitMeasureID = UnitMeasureID,
                RecordStateID = RecordStateID,
                CreatedDate = UpdatedDate,
                CreatedById = UpdatedById,
                CreatedByName = UpdatedByName,
                CreatedByFullName = UpdatedByFullName
            };
        }

        private static void Validate(int CountryID, DateTime CreatedDate, int CreatedById)
        {
            if (CountryID == 0) throw new ArgumentNullException("El código del país debe ser mayor a cero" + nameof(CountryID));
            if (CreatedDate.AddMinutes(1) < DateTime.Now) throw new ArgumentNullException($"La fecha de creación de ser mayor a {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}");
            if (CreatedById == 0) throw new ArgumentNullException("El código del usuario debe ser mayor a cero");
        }
    }
}
