/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            22/11/2026
   Description:            Permite crear un registro en la tabla Product.UnitMeasure
   Execute:	
		  DECLARE @UnitMeasureID INT  
		  EXECUTE Product.uspUnitMeasureCreate		 
			@UnitMeasureID=@UnitMeasureID OUTPUT,	
			@CountryID = 1, 		 
			@UnitMeasureCode='LTR',
			@UnitMeasureName = 'LITROS,		 
			@RecordOriginID = 1,
			@RecordStateID=1,
			@UnitMeasureCreatedUserID= 1,
			@UnitMeasureCreatedUserName = 'administrador',
			@UnitMeasureCreatedUserFullName = 'Joel Castillo',
			@UnitMeasureCreatedDateTime = '2025-09-02 11:00'
		  SELECT @UnitMeasureID					   				 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/
ALTER PROCEDURE Product.uspUnitMeasureCreate
(  @UnitMeasureID INT OUTPUT,
   @CountryID INT,
   @UnitMeasureCode VARCHAR(10),
   @UnitMeasureName NVARCHAR(50),   
   @RecordOriginID TINYINT,
   @RecordStateID TINYINT,
   @UnitMeasureCreatedUserID INT,
   @UnitMeasureCreatedUserName NVARCHAR(20),
   @UnitMeasureCreatedUserFullName NVARCHAR(80),
   @UnitMeasureCreatedDateTime DATETIME 
)
AS
BEGIN 
  INSERT INTO Product.UnitMeasure(CountryID,UnitMeasureCode,UnitMeasureName,RecordOriginID,RecordStateID,UnitMeasureCreatedUserID,
         UnitMeasureCreatedUserName,UnitMeasureCreatedUserFullName,UnitMeasureCreatedDateTime
	  )
  VALUES(@CountryID,@UnitMeasureCode,@UnitMeasureName,@RecordOriginID,@RecordStateID,@UnitMeasureCreatedUserID,
         @UnitMeasureCreatedUserName,@UnitMeasureCreatedUserFullName, @UnitMeasureCreatedDateTime
	   )
 SET @UnitMeasureID = SCOPE_IDENTITY()
END