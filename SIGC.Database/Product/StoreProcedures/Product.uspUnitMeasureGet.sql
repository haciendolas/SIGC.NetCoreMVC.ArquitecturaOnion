 -- =============================================================================          
-- Author:                 JOEL CASTILLO ROJAS      
-- Create date:            08/02/2026
-- Description:            Permite obtener una unidad mediada de la tabla Product.UnitMeasure
-- Update:				   Joel Castillo Rojas    
-- Exec                    Exec Product.uspUnitMeasureGet  @CountryID=38 ,@UnitMeasureID=20
-- ============================================================================== 
ALTER PROCEDURE Product.uspUnitMeasureGet(
   @CountryID INT,
   @UnitMeasureID INT 
)
AS
BEGIN
	SET NOCOUNT ON
		SELECT UM.UnitMeasureID,UM.UnitMeasureCode,UM.UnitMeasureName,UM.CountryID,UM.RecordStateID		 
		FROM Product.UnitMeasure UM WITH(NOLOCK)		 
		WHERE UM.CountryID = @CountryID AND UM.UnitMeasureID=@UnitMeasureID AND UM.RecordStateID<>2
	SET NOCOUNT OFF
END