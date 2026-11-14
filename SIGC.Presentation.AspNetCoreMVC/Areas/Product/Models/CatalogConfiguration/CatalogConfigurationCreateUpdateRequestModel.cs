namespace SIGC.Presentation.AspNetCoreMVC.Areas.Product.Models.CatalogConfiguration
{
    public sealed class CatalogConfigurationCreateUpdateRequestModel
    {
        public int CatalogConfigurationID { get; set; }
        public int EstablishmentID { get; set; }
        public int CatalogID { get; set; }
        public  bool CatalogConfigurationIsStockManaged { get; set; }
        public bool CatalogConfigurationIsAffectStock { get; set; } 
        public byte RecordOriginID { get; set; }
        public byte RecordStateID { get; set; }  
    } 
}