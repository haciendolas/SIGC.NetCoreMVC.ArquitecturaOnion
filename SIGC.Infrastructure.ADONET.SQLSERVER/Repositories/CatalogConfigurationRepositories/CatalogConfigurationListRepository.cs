using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Dtos.CatalogConfiguration;
using SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using SIGC.Infrastructure.ADONET.SQLSERVER.Extensions;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.CatalogConfigurationRepositories
{
    internal class CatalogConfigurationListRepository : ICatalogConfigurationListRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;

        public CatalogConfigurationListRepository(IOptions<AppDbContext> Options,
              ITransactionAccessor TransactionAccessor)
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<List<CatalogConfigurationListResponseDto>> ListAsync(int CompanyID,int CatalogID, int? EstablishmentID, CancellationToken CancellationToken = default)
        {
            var List = new List<CatalogConfigurationListResponseDto>();
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            using (SqlCommand Command = new SqlCommand())
            {
                Command.CommandText = "Product.uspCatalogConfigurationList";
                Command.Parameters.AddWithValue("@CompanyID", CompanyID);
                Command.Parameters.AddWithValue("@CatalogID", CatalogID);
                Command.Parameters.AddWithValue("@EstablishmentID", EstablishmentID.HasValue ? EstablishmentID :DBNull.Value);
                Command.CommandType = CommandType.StoredProcedure;           
                Command.Connection = Connection;
                SqlDataReader DataReader;
                using (DataReader = await Command.ExecuteReaderAsync(CancellationToken))
                {
                    if (DataReader.HasRows)
                    {
                        while (await DataReader.ReadAsync(CancellationToken))
                        {
                            var Get = new CatalogConfigurationListResponseDto(
                                   CatalogConfigurationID: Validation.SqlDBToInt32(ref DataReader, "CatalogConfigurationID"),
                                   EstablishmentID: Validation.SqlDBToInt32(ref DataReader, "EstablishmentID"),                                 
                                   EstablishmentName: Validation.SqlDBToString(ref DataReader, "EstablishmentName"),                             
                                   CatalogConfigurationIsStockManaged: Validation.SqlDBToBoolean(ref DataReader, "CatalogConfigurationIsStockManaged"),
                                   CatalogConfigurationIsAffectStock: Validation.SqlDBToBoolean(ref DataReader, "CatalogConfigurationIsAffectStock")                                                
                                );                          
                            List.Add(Get);
                        }
                    }
                }
            }
            return List;
        }
    }
}
