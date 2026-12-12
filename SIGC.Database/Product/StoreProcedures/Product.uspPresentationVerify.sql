
/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            09/12/2025
   Description:            Permite verificar registro en la tabla Product.Presentation
   Execute:	
		  DECLARE @RetMsg VARCHAR(15)  
		  EXECUTE Product.uspPresentationVerify
		    @CompanyID = 1,
			@PresentationID=2,
			@UnitMeasureID=1,
			@PresentationName='PRESENTACION 1',		  
		    @RetMsg=@RetMsg OUTPUT							 
		  SELECT @RetMsg AS 'Message'						   				 
		
   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/ 
 ALTER PROCEDURE Product.uspPresentationVerify
   @CompanyID INT,
   @PresentationID INT,   
   @UnitMeasureID INT,
   @PresentationName NVARCHAR(50),
   @RetMsg VARCHAR(15) OUTPUT
AS
BEGIN   
  SET NOCOUNT ON;
    SET @RetMsg='OK'
	IF EXISTS(SELECT 1 FROM Product.Presentation P WHERE P.PresentationName=@PresentationName 
		 AND P.CompanyID=@CompanyID
	     AND P.UnitMeasureID=@UnitMeasureID 
		 AND P.PresentationID<>@PresentationID 
		 AND P.RecordStateID<>2
	)
	BEGIN 
	    SET @RetMsg = 'NAME_EXISTS'
	END	 
  SET NOCOUNT OFF;
END