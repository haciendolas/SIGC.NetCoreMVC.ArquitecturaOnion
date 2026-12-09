/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            28/11/2026
   Description:            Permite cambiar el estado un registro de la tabla Product.UnitMeasure
   Execute:                
         EXECUTE Product.uspUnitMeasureChangeState 
				 @UnitMeasureID=2,
				 @CountryID= 38,
				 @RecordStateID=0,
				 @UnitMeasureUpdatedUserID=1, 
				 @UnitMeasureUpdatedUserName='administrador',
				 @UnitMeasureUpdatedUserFullName='Joel Castillo Rojas',
				 @UnitMeasureUpdatedDateTime='2025-09-02 11:00' 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/
ALTER PROCEDURE Product.uspUnitMeasureChangeState
( 
   @UnitMeasureID INT,
   @CountryID INT,
   @RecordStateID TINYINT,
   @UnitMeasureUpdatedUserID INT, 
   @UnitMeasureUpdatedUserName NVARCHAR(20),
   @UnitMeasureUpdatedUserFullName NVARCHAR(80),
   @UnitMeasureUpdatedDateTime DATETIME
)
AS
BEGIN 
    UPDATE Product.UnitMeasure 
	     SET RecordStateID = @RecordStateID,
	        UnitMeasureUpdatedUserID = @UnitMeasureUpdatedUserID,   
			UnitMeasureUpdatedUserName = @UnitMeasureUpdatedUserName,  
			UnitMeasureUpdatedUserFullName = @UnitMeasureUpdatedUserFullName,
			UnitMeasureUpdatedDateTime = @UnitMeasureUpdatedDateTime                    
	       WHERE UnitMeasureID = @UnitMeasureID AND CountryID = @CountryID
END