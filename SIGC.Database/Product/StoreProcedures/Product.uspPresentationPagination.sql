 -- =============================================================================          
-- Author:                 JOEL CASTILLO ROJAS      
-- Create date:            09/12/2026
-- Description:            Permite obtener listado paginado de tabla Product.Presentation
-- Update:				   Joel Castillo Rojas    
-- Execute                   
/* 
    DECLARE @RecordsTotal INT 
    Exec Product.uspPresentationPagination 
	 @CompanyID=1, 
	 @UnitMeasureID=null,
	 @PresentationName=NULL,
	 @RecordStateID=10,
	 @PageNumber=1,
	 @PageSize=100,
	 @RecordsTotal=@RecordsTotal OUTPUT

	SELECT @RecordsTotal AS RecordsTotal

*/
-- ============================================================================== 
ALTER PROCEDURE Product.uspPresentationPagination(
   @CompanyID INT ,  
   @UnitMeasureID INT,
   @PresentationName VARCHAR(50)='',    
   @RecordStateID TINYINT = 10,
   @PageNumber INT= 1,
   @PageSize INT = 10,
   @RecordsTotal INT OUTPUT
)
AS
BEGIN
  SET NOCOUNT ON
    
	IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize <= 0 SET @PageSize = 10;

    SET @RecordsTotal = (SELECT COUNT(P.PresentationID) FROM Product.Presentation P WITH(NOLOCK) 
	                     WHERE P.RecordStateID<>2 AND P.CompanyID=@CompanyID
						)
	                                         
    SELECT P.PresentationID,P.PresentationName,P.PresentationEquivalence,UM.UnitMeasureCode,UM.UnitMeasureName,P.RecordStateID,
	       ISNULL(P.PresentationUpdatedDateTime,P.PresentationCreatedDateTime) AS PresentationLastUpdatedDateTime,
		   ISNULL(P.PresentationUpdatedUserID,P.PresentationCreatedUserID) AS PresentationLastUpdatedUserID,
		   ISNULL(P.PresentationUpdatedUserName,P.PresentationCreatedUserName) AS PresentationLastUpdatedUserName,
		   ISNULL(P.PresentationUpdatedUserFullName,P.PresentationCreatedUserFullName) AS PresentationLastUpdatedUserFullName,
	       COUNT(*) OVER() AS RecordsFiltered
	 FROM Product.Presentation P WITH(NOLOCK) 
	      INNER JOIN Product.UnitMeasure UM WITH(NOLOCK) ON P.UnitMeasureID=UM.UnitMeasureID AND UM.RecordStateID<>2
	  WHERE P.RecordStateID<>2	 
	       AND P.CompanyID=@CompanyID   
		   AND ((@RecordStateID IS NULL OR @RecordStateID=10) OR P.RecordStateID=@RecordStateID)  
		   AND (@UnitMeasureID IS NULL OR @UnitMeasureID=0 OR P.UnitMeasureID=@UnitMeasureID)  
	       AND ((@PresentationName IS NULL OR @PresentationName='') OR P.PresentationName LIKE '%'+@PresentationName+'%')
	 ORDER BY P.PresentationID DESC OFFSET ((@PageNumber-1)*@PageSize) ROWS FETCH NEXT @PageSize ROWS ONLY 

	SET NOCOUNT OFF 
END