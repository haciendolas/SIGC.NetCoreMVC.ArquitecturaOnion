/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            21/07/2026
   Description:            Permite actualizar un registro en la tabla Product.CatalogConfiguration
   Execute:	  
		  
		  EXECUTE Product.uspCatalogConfigurationUpdate 
			@CatalogConfigurationID=1,
			@CompanyID=1,
		    @EstablishmentID=1,
			@CatalogID=1,		
			@CatalogConfigurationIsStockManaged=1,
			@CatalogConfigurationIsAffectStock=0,
			@CatalogConfigurationUpdatedUserID=1,
			@CatalogConfigurationUpdatedUserName='administrador',
			@CatalogConfigurationUpdatedUserFullName='Joel Castillo Rojas',
			@CatalogConfigurationUpdatedDateTime='2025-09-02 11:00' 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/
ALTER PROCEDURE Product.uspCatalogConfigurationUpdate
(  @CatalogConfigurationID INT,
   @CompanyID INT,
   @EstablishmentID INT, 
   @CatalogID INT,  
   @CatalogConfigurationIsStockManaged BIT,
   @CatalogConfigurationIsAffectStock BIT,   
   @CatalogConfigurationUpdatedUserID INT,
   @CatalogConfigurationUpdatedUserName NVARCHAR(20),
   @CatalogConfigurationUpdatedUserFullName NVARCHAR(80),
   @CatalogConfigurationUpdatedDateTime DATETIME
)
AS
BEGIN 
  UPDATE Product.CatalogConfiguration SET
     EstablishmentID=@EstablishmentID,
	 CatalogID=@CatalogID,
	 CatalogConfigurationIsStockManaged=@CatalogConfigurationIsStockManaged,
	 CatalogConfigurationIsAffectStock=@CatalogConfigurationIsAffectStock,     
	 CatalogConfigurationUpdatedUserID=@CatalogConfigurationUpdatedUserID,
	 CatalogConfigurationUpdatedUserName=@CatalogConfigurationUpdatedUserName,
	 CatalogConfigurationUpdatedUserFullName=@CatalogConfigurationUpdatedUserFullName,
	 CatalogConfigurationUpdatedDateTime=@CatalogConfigurationUpdatedDateTime
  WHERE CompanyID = @CompanyID AND
	    CatalogConfigurationID=@CatalogConfigurationID	 
END