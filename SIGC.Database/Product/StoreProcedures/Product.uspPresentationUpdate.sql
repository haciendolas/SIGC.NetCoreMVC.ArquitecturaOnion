/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            09/12/2026
   Description:            Permite actualizar un registro en la tabla Product.Presentation
   Execute:

		  EXECUTE Product.uspPresentationUpdate 
		    @CompanyID=1,	
			@PresentationID=1,			
			@UnitMeasureID=1,		  		
			@PresentationName='LITRO',
			@PresentationEquivalence=1000,
		    @RecordStateID=0,
			@PresentationUpdatedUserID=1,
			@PresentationUpdatedUserName='administrador',
			@PresentationUpdatedUserFullName='Joel Castillo Rojas',
			@PresentationUpdatedDateTime='2025-09-02 11:00' 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1 
==============================================================================*/
ALTER PROCEDURE Product.uspPresentationUpdate
(  @CompanyID INT,
   @PresentationID INT,
   @UnitMeasureID INT,  
   @PresentationName NVARCHAR(50),
   @PresentationEquivalence NUMERIC(6,2),
   @RecordStateID TINYINT,    
   @PresentationUpdatedUserID INT,
   @PresentationUpdatedUserName NVARCHAR(20),
   @PresentationUpdatedUserFullName NVARCHAR(80),
   @PresentationUpdatedDateTime DATETIME
)
AS
BEGIN 
  UPDATE Product.Presentation SET 
     UnitMeasureID = @UnitMeasureID,
	 PresentationName = @PresentationName,
	 PresentationEquivalence = @PresentationEquivalence,
	 RecordStateID = @RecordStateID,	 
	 PresentationUpdatedUserID = @PresentationUpdatedUserID,
	 PresentationUpdatedUserName = @PresentationUpdatedUserName,
	 PresentationUpdatedUserFullName = @PresentationUpdatedUserFullName,
	 PresentationUpdatedDateTime =@PresentationUpdatedDateTime
   WHERE PresentationID= @PresentationID AND
         CompanyID=@CompanyID
END