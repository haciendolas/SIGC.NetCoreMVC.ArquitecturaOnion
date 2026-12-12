namespace SIGC.Infrastructure.CrossCutting.Constants
{
    public static class MessageDescriptionConst
    {
        //OPERACIONES DE REGISTROS
        public const string PROCESS_FULLYCOMPLETED = "ProcessSuccessfullyCompleted";        
        public const string PROCESS_INCOMPLETED = "ProcessIncompleted";
        public const string SATISFACTORY_INSERT = "SatisfactoryInsert";
        public const string SATISFACTORY_UPDATE = "SatisfactoryUpdate";
        public const string SATISFACTORY_DELETE = "SatisfactoryDelete";
        public const string SATISFACTORY_CHANGE = "SatisfactoryChange";
        public const string SATISFACTORY_INSERT_PROCESS = "InsertProcessSatisfactory";      
        //VALIDACIONES DE REGISTROS 
        public const string EXIST_INSERT = "ExistInsert";
        public const string EXIST_UPDATE = "ExistUpdate";
        public const string EXIST_INSERT_UPDATE = "ExistInsertUpdate";
        public const string EXIST_APPLICATION_CODE = "ExistApplicationCode";
        public const string EXIST_APPLICATION_NAME = "ExistApplicationName";
        public const string EXIST_COMPANY_DOCUMENTNUMBER = "ExistCompanyDocumentNumber";
        public const string EXIST_COMPANY_SOCIALREASON = "ExistCompanySocialReason";
        public const string EXIST_CATEGORY_CATEGORYNAME = "ExistCategoryCategoryName";
        public const string EXIST_ROLE_ROLENAME = "ExistRoleRoleName";
        public const string EXIST_ROLE_ROLECODE = "ExistRoleRoleCode";
        public const string EXIST_USER_USERNAME = "ExistUserUserName";
        public const string EXIST_USER_USERMAIL = "ExistUserUserMail";
        public const string EXIST_USER_NAME_AND_MAIL = "ExistUserNameAndMail";
        public const string EXIST_ESTABLISHMENT_ESTABLISHMENTNAME = "ExistEstablishmentEstablishmentName";
        public const string EXIST_WAREHOUSE_WAREHOUSENAME = "ExistWarehouseWarehouseName";
        public const string EXIST_CATALOG_CATALOGCODE = "ExistCatalogCatalogCode";
        public const string EXIST_CATALOG_CATALOGNAME = "ExistCatalogCatalogName";
        public const string EXIST_CATALOG_CODE_AND_NAME = "ExistCatalogCodeAndName";
        public const string EXIST_CATALOGVARIANT_SKU = "ExistCatalogVariantSKU";
        public const string EXIST_CATALOGVARIANT_NAME = "ExistCatalogVariantName";
        public const string EXIST_CATALOGVARIANT_SKU_AND_NAME = "ExistCatalogVariantSkuAndName";
        public const string EXIST_CATALOGPRESENTATION_SKU = "ExistCatalogPresentationSku";
        public const string EXIST_CATALOGPRESENTATION_BARCODE = "ExistCatalogPresentationBarcode";
        public const string EXIST_CATALOGPRESENTATION_SKU_AND_BARCODE = "ExistCatalogPresentationSkuAndBarcode"; 
        public const string EXIST_CATALOGPRESENTATION_PRESENTATION = "ExistCatalogPresentationPresentation";
        public const string EXIST_CATALOGPRICE_FIELDS = "ExistCatalogPriceFields";
        public const string EXIST_CATALOGTAX_FIELDS = "ExistCatalogTaxFields";
        public const string EXIST_CATALOGTAXEXEMPTION_FIELDS = "ExistCatalogTaxExemptionFields";
        public const string EXIST_CATALOGSTOCK_VARIANT = "ExistCatalogStockVariant";
        public const string EXIST_CATALOGCONFIGURATION_FIELDS = "ExistCatalogConfigurationFields";
        public const string EXIST_CODE = "ExistCode";
        public const string EXIST_NAME = "ExistName";
        public const string EXIST_CODE_AND_NAME = "ExistCodeAndName";
        public const string EXIST_UNITMEASURE_CODE = "ExistUnitMeasureCode";
        public const string EXIST_UNITMEASURE_NAME = "ExistUnitMeasureName";
        public const string EXIST_UNITMEASURE_CODE_AND_NAME = "ExistUnitMeasureCodeAndName";
        public const string EXIST_PRESENTATION_NAME = "ExistPresentationName";

        //ERRORES DE DE REGISTROS
        public const string ERROR_OBJECT = "ErrorObject";
        public const string ERROR_OPERATION = "ErrorOperation";
        public const string ERROR_INSERT = "ErrorInsert";
        public const string ERROR_UPDATE = "ErrorUpdate";
        public const string ERROR_CHANGE = "ErrorChange";
        public const string ERROR_DELETE = "ErrorDelete";
        public const string ERROR_EXCEPTION = "ErrorException";
        //QUERY RESULTADO
        public const string QUERY_RESULT = "QueryResult";
        public const string QUERY_EMPTY = "QueryEmpty";

        public const string INVALID_CREDENTIAL= "InvalidCredentials";
        public const string VALID_CREDENTIAL = "ValidCredentials";
        public const string INVALID_CREDENTIAL_DESCRIPTION = "El usuario y/o contraseña es incorrecta.";
        public const string VALID_CREDENTIAL_DESCRIPTION = "Credenciales verificadas,bienvenido al sistema.";
        public const string INVALID_JWT_TOKEN = "InvalidJWTToken";
        public const string VALID_JWT_TOKEN = "ValidJWTToken";
        public const string INVALID_RANDOM_TOKEN = "InvalidRandomToken";
    }
}