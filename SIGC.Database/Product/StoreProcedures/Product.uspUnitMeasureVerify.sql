
/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            29/12/2025
   Description:            Permite verificar registro en la tabla Product.UnitMeasure
   Execute:	
		  DECLARE @RetMsg VARCHAR(20)  
		  EXECUTE Product.uspUnitMeasureVerify
		    @CountryID = 38,
			@UnitMeasureID=2,
			@UnitMeasureCode='LTR',
			@UnitMeasureName='LITROS',		  
		    @RetMsg=@RetMsg OUTPUT							 
		  SELECT @RetMsg AS 'Message'						   				 
		
   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/ 
 ALTER PROCEDURE Product.uspUnitMeasureVerify
   @CountryID INT,
   @UnitMeasureID INT,   
   @UnitMeasureCode VARCHAR(10),
   @UnitMeasureName NVARCHAR(50),
   @RetMsg VARCHAR(20) OUTPUT
AS
BEGIN   
  SET NOCOUNT ON;
    SET @RetMsg='OK'
	IF EXISTS(SELECT 1 FROM Product.UnitMeasure UM WHERE UM.UnitMeasureCode=@UnitMeasureCode AND UM.CountryID=@CountryID
	     AND UM.UnitMeasureID<>@UnitMeasureID AND UM.RecordStateID<>2
	)
	BEGIN	  
	  SET @RetMsg = 'CODE_EXISTS'
	END	 

	IF EXISTS(SELECT 1 FROM Product.UnitMeasure UM WHERE UM.UnitMeasureName=@UnitMeasureName AND UM.CountryID=@CountryID
	     AND UM.UnitMeasureID<>@UnitMeasureID AND UM.RecordStateID<>2
	)
	BEGIN	  
	   IF(@RetMsg = 'CODE_EXISTS')
	      SET @RetMsg = 'CODE_AND_NAME_EXISTS'
	   ELSE 
	      SET @RetMsg = 'NAME_EXISTS'
	END	 
  SET NOCOUNT OFF;
END