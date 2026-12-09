/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            28/11/2026
   Description:            Permite actualizar un registro en la tabla Product.UnitMeasure
   Execute:

		  EXECUTE Product.uspUnitMeasureUpdate 
			@UnitMeasureID=1,
			@CountryID=1,	
			@UnitMeasureCode='LT',		  		
			@UnitMeasureName='LITRO',
		    @RecordStateID=0,
			@UnitMeasureUpdatedUserID=1,
			@UnitMeasureUpdatedUserName='administrador',
			@UnitMeasureUpdatedUserFullName='Joel Castillo Rojas',
			@UnitMeasureUpdatedDateTime='2025-09-02 11:00' 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1 
==============================================================================*/
ALTER PROCEDURE Product.uspUnitMeasureUpdate
(  @UnitMeasureID INT,
   @CountryID INT,
   @UnitMeasureCode VARCHAR(10),
   @UnitMeasureName NVARCHAR(50),
   @RecordStateID TINYINT,    
   @UnitMeasureUpdatedUserID INT,
   @UnitMeasureUpdatedUserName NVARCHAR(20),
   @UnitMeasureUpdatedUserFullName NVARCHAR(80),
   @UnitMeasureUpdatedDateTime DATETIME
)
AS
BEGIN 
  UPDATE Product.UnitMeasure SET 
     CountryID = @CountryID,
	 UnitMeasureCode = @UnitMeasureCode,
	 UnitMeasureName = @UnitMeasureName,
	 RecordStateID = @RecordStateID,	 
	 UnitMeasureUpdatedUserID = @UnitMeasureUpdatedUserID,
	 UnitMeasureUpdatedUserName = @UnitMeasureUpdatedUserName,
	 UnitMeasureUpdatedUserFullName = @UnitMeasureUpdatedUserFullName,
	 UnitMeasureUpdatedDateTime =@UnitMeasureUpdatedDateTime
   WHERE UnitMeasureID= @UnitMeasureID 
END