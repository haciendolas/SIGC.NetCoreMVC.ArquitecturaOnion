 -- =============================================================================          
-- Author:                 JOEL CASTILLO ROJAS      
-- Create date:            30/08/2025
-- Description:            Permite obtener un usuario apartir de su UserID y @companyID tabla Security.[User]
-- Update:				   Joel Castillo Rojas    
-- Exec                    Exec Security.uspAuthGet  @UserID=2, @companyID=3
-- ============================================================================== 
ALTER PROCEDURE Security.uspAuthGet(
   @UserID INT,
   @companyID INT
)
AS
BEGIN
	SET NOCOUNT ON
		SELECT U.UserID,u.UserName,U.UserFirstName,U.UserLastName,U.UserMail,
		C.CompanyID,c.CompanyDocumentNumber,C.CompanyTradeName,C.CompanySocialReason,C.CountryID AS CompanyCountryID,
		'UserRoleCodes' = STUFF((SELECT ','+ R.RoleCode FROM [Security].UserRole UR WITH(NOLOCK)
				  INNER JOIN [Security].[Role] R WITH(NOLOCK) ON UR.RoleID=R.RoleID AND UR.CompanyID=R.CompanyID
				  WHERE UR.UserID=U.UserID AND R.StateID=1 FOR XML PATH('')),1,1,''
		)
		FROM Security.[User] U	
		INNER JOIN Security.UserCompany UC ON U.UserID=UC.UserID AND UC.StateID=1 
		INNER JOIN Security.Company C ON C.CompanyID=UC.CompanyID AND C.StateID=1	 
		WHERE C.CompanyID=@companyID
		AND U.UserID=@UserID  
		AND U.StateID = 1
	SET NOCOUNT OFF
END