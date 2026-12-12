/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            09/12/2026
   Description:            Permite crear un registro en la tabla Product.Presentation
   Execute:	
		  DECLARE @PresentationID INT  
		  EXECUTE Product.uspPresentationCreate		 
			@PresentationID=@PresentationID OUTPUT,	
			@CompanyID=1, 		 
			@UnitMeasureID=1,
			@PresentationName='LITROS',
			@@PresentationEquivalence=1000,		 
			@RecordOriginID=1,
			@RecordStateID=1,
			@PresentationCreatedUserID=1,
			@PresentationCreatedUserName='administrador',
			@PresentationCreatedUserFullName='Joel Castillo',
			@PresentationCreatedDateTime='2025-09-02 11:00'
		  SELECT @PresentationID					   				 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/
ALTER PROCEDURE Product.uspPresentationCreate
(  @PresentationID INT OUTPUT,
   @CompanyID INT,
   @UnitMeasureID INT,
   @PresentationName NVARCHAR(50),   
   @PresentationEquivalence NUMERIC(6,2),
   @RecordOriginID TINYINT,
   @RecordStateID TINYINT,
   @PresentationCreatedUserID INT,
   @PresentationCreatedUserName NVARCHAR(20),
   @PresentationCreatedUserFullName NVARCHAR(80),
   @PresentationCreatedDateTime DATETIME 
)
AS
BEGIN 
  INSERT INTO Product.Presentation(CompanyID,UnitMeasureID,PresentationName,PresentationEquivalence,RecordOriginID,RecordStateID,PresentationCreatedUserID,
         PresentationCreatedUserName,PresentationCreatedUserFullName,PresentationCreatedDateTime
	  )
  VALUES(@CompanyID,@UnitMeasureID,@PresentationName,@PresentationEquivalence,@RecordOriginID,@RecordStateID,@PresentationCreatedUserID,
         @PresentationCreatedUserName,@PresentationCreatedUserFullName, @PresentationCreatedDateTime
	   )
 SET @PresentationID = SCOPE_IDENTITY()
END