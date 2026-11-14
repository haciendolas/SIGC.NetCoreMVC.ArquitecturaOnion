 -- =============================================================================          
-- Author:                 JOEL CASTILLO ROJAS      
-- Create date:            12/10/2026
-- Description:            Permite listar impuesto por catalog de la tabla Product.CatalogConfiguration
-- Update:				   Joel Castillo Rojas    
-- Exec                    Exec Product.uspCatalogConfigurationList @CompanyID=1,@CatalogID=1,@EstablishmentID=NULL
-- ============================================================================== 
ALTER PROCEDURE Product.uspCatalogConfigurationList(
 @CompanyID INT,
 @CatalogID INT,
 @EstablishmentID INT
)
AS
BEGIN
	SET NOCOUNT ON
		SELECT CC.CatalogConfigurationID,E.EstablishmentID,E.EstablishmentName,	 
		CC.CatalogConfigurationIsStockManaged,CC.CatalogConfigurationIsAffectStock
	    FROM Product.CatalogConfiguration CC  WITH(NOLOCK)  
		INNER JOIN Organization.Establishment E WITH(NOLOCK) ON CC.EstablishmentID=E.EstablishmentID AND CC.CompanyID=E.CompanyID AND E.RecordStateID<>2	 
		WHERE CC.CompanyID=@CompanyID 
		AND CC.CatalogID=@CatalogID
		AND (@EstablishmentID IS NULL OR @EstablishmentID=0 OR E.EstablishmentID=@EstablishmentID)
		AND CC.RecordStateID<>2	
		ORDER BY CC.CatalogConfigurationID DESC
	SET NOCOUNT OFF
END