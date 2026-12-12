 -- =============================================================================          
-- Author:                 JOEL CASTILLO ROJAS      
-- Create date:            09/12/2026
-- Description:            Permite obtener un registro de la tabla Product.Presentation
-- Update:				   Joel Castillo Rojas    
-- Exec                    Exec Product.uspPresentationGet @CompanyID=1 ,@PresentationID=1
-- ============================================================================== 
ALTER PROCEDURE Product.uspPresentationGet(
   @CompanyID INT,
   @PresentationID INT 
)
AS
BEGIN
	SET NOCOUNT ON
		SELECT P.PresentationID,P.UnitMeasureID,P.PresentationName,P.PresentationEquivalence, P.RecordStateID		 
		FROM Product.Presentation P WITH(NOLOCK)		 
		WHERE P.CompanyID = @CompanyID AND P.PresentationID=@PresentationID AND P.RecordStateID<>2
	SET NOCOUNT OFF
END