/*=============================================================================          
   Author:                 JOEL CASTILLO ROJAS      
   Create date:            09/12/2026
   Description:            Permite cambiar el estado un registro de la tabla Product.Presentation
   Execute:                
         EXECUTE Product.uspPresentationChangeState 
				 @PresentationID=2,
				 @CompanyID= 1,
				 @RecordStateID=1,
				 @PresentationUpdatedUserID=1, 
				 @PresentationUpdatedUserName='administrador',
				 @PresentationUpdatedUserFullName='Joel Castillo Rojas',
				 @PresentationUpdatedDateTime='2025-09-02 11:00' 

   Identifcador:		   Date Update  |   User Update   |  Description Update  
     @1
==============================================================================*/
CREATE PROCEDURE Product.uspPresentationChangeState
(  @CompanyID INT,
   @PresentationID INT,  
   @RecordStateID TINYINT,
   @PresentationUpdatedUserID INT, 
   @PresentationUpdatedUserName NVARCHAR(20),
   @PresentationUpdatedUserFullName NVARCHAR(80),
   @PresentationUpdatedDateTime DATETIME
)
AS
BEGIN 
    UPDATE Product.Presentation 
	     SET RecordStateID = @RecordStateID,
	        PresentationUpdatedUserID = @PresentationUpdatedUserID,   
			PresentationUpdatedUserName = @PresentationUpdatedUserName,  
			PresentationUpdatedUserFullName = @PresentationUpdatedUserFullName,
			PresentationUpdatedDateTime = @PresentationUpdatedDateTime                    
	       WHERE PresentationID = @PresentationID AND CompanyID = @CompanyID
END