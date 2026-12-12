 -- =============================================================================          
-- Author:                 JOEL CASTILLO ROJAS      
-- Create date:            28/11/2026
-- Description:            Permite obtener listado paginado de tabla Product.UnitMeasure
-- Update:				   Joel Castillo Rojas    
-- Execute                   
/* 
    DECLARE @RecordsTotal INT 
    Exec Product.uspUnitMeasurePagination 
	 @CountryID=38, 
	 @UnitMeasureName=NULL,
	 @RecordStateID=10,
	 @PageNumber=1,
	 @PageSize=100,
	 @RecordsTotal=@RecordsTotal OUTPUT

	SELECT @RecordsTotal AS RecordsTotal

*/
-- ============================================================================== 
ALTER PROCEDURE Product.uspUnitMeasurePagination(
   @CountryID INT = 38,  
   @UnitMeasureName VARCHAR(50)='',    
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

    SET @RecordsTotal = (SELECT COUNT(UM.UnitMeasureID) FROM Product.UnitMeasure UM WITH(NOLOCK) 
                          INNER JOIN [Security].Ubigeo Country WITH(NOLOCK) ON UM.CountryID=Country.UbigeoID AND Country.UbigeoClass=92 AND Country.StateID<>2
	                                  WHERE UM.RecordStateID<>2 
									    	AND (@CountryID IS NULL OR @CountryID=0 OR UM.CountryID=@CountryID)  
						)
	                                         
    SELECT UM.UnitMeasureID,UM.UnitMeasureCode,UM.UnitMeasureName,UM.CountryID,Country.UbigeoName AS CountryName,UM.RecordStateID,
	       ISNULL(UM.UnitMeasureUpdatedDateTime,UM.UnitMeasureCreatedDateTime) AS UnitMeasureLastUpdatedDateTime,
		   ISNULL(UM.UnitMeasureUpdatedUserID,UM.UnitMeasureCreatedUserID) AS UnitMeasureLastUpdatedUserID,
		   ISNULL(UM.UnitMeasureUpdatedUserName,UM.UnitMeasureCreatedUserName) AS UnitMeasureLastUpdatedUserName,
		   ISNULL(UM.UnitMeasureUpdatedUserFullName,UM.UnitMeasureCreatedUserFullName) AS UnitMeasureLastUpdatedUserFullName,
	       COUNT(*) OVER() AS RecordsFiltered
	 FROM Product.UnitMeasure UM WITH(NOLOCK) 
	      INNER JOIN [Security].Ubigeo Country WITH(NOLOCK) ON UM.CountryID=Country.UbigeoID AND Country.UbigeoClass=92 AND Country.StateID<>2
	  WHERE UM.RecordStateID<>2	      
		   AND ((@RecordStateID IS NULL OR @RecordStateID=10) OR UM.RecordStateID=@RecordStateID)	      
		   AND (@CountryID IS NULL OR @CountryID=0 OR UM.CountryID=@CountryID)  
	       AND ((@UnitMeasureName IS NULL OR @UnitMeasureName='') OR UM.UnitMeasureName LIKE '%'+@UnitMeasureName+'%')
	 ORDER BY UM.UnitMeasureID DESC OFFSET ((@PageNumber-1)*@PageSize) ROWS FETCH NEXT @PageSize ROWS ONLY 

	SET NOCOUNT OFF 
END