/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            12/10/2026
   Description:            Permite verificar un registro de las columnas en la tabla Product.CatalogConfiguration
   Execute:	
		  DECLARE @RetMsg VARCHAR(20)  
		  EXECUTE Product.uspCatalogConfigurationVerifyFields
		    @CatalogConfigurationID=0,
			@CompanyID = 1,
			@EstablishmentID=1,			
			@CatalogID = 1,		 	  
		    @RetMsg=@RetMsg OUTPUT										 
		  SELECT @RetMsg AS 'Message'						   				 
		
   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/ 
 ALTER PROCEDURE Product.uspCatalogConfigurationVerifyFields
   @CatalogConfigurationID INT, 
   @CompanyID INT,  
   @EstablishmentID INT,
   @CatalogID INT, 
   @RetMsg VARCHAR(20) OUTPUT
AS
BEGIN   
  SET NOCOUNT ON;
     SET @RetMsg='OK'  
    
	 IF EXISTS(SELECT 1 FROM Product.CatalogConfiguration CC WHERE CC.CompanyID = @CompanyID AND
				  CC.EstablishmentID=@EstablishmentID AND 
				  CC.CatalogID=@CatalogID AND 
				  CC.CatalogConfigurationID<>@CatalogConfigurationID AND
				  CC.RecordStateID<>2
	  )
	   BEGIN 
		SET @RetMsg = 'FIELDS_EXISTS'
	   END
  SET NOCOUNT OFF
END