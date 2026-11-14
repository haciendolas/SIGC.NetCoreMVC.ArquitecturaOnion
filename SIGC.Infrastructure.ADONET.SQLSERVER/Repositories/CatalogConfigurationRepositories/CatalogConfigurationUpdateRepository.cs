using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.CatalogConfigurationRepositories
{
   internal class CatalogConfigurationUpdateRepository : ICatalogConfigurationUpdateRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;

        public CatalogConfigurationUpdateRepository(IOptions<AppDbContext> Options,
            ITransactionAccessor TransactionAccessor
            )
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<int> UpdateAsync(CatalogConfiguration Model, CancellationToken CancellationToken)
        {           
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using SqlCommand Command = new SqlCommand()
            {
                CommandText = "Product.uspCatalogConfigurationUpdate",
                CommandType = CommandType.StoredProcedure,
                Connection = Connection,
                Transaction = Transaction
            };
            Command.Parameters.AddWithValue("@CatalogConfigurationID", Model.CatalogConfigurationID);
            Command.Parameters.AddWithValue("@CompanyID", Model.CompanyID);
            Command.Parameters.AddWithValue("@EstablishmentID", Model.EstablishmentID);
            Command.Parameters.AddWithValue("@CatalogID", Model.CatalogID);
            Command.Parameters.AddWithValue("@CatalogConfigurationIsStockManaged", Model.CatalogConfigurationIsStockManaged);
            Command.Parameters.AddWithValue("@CatalogConfigurationIsAffectStock ", Model.CatalogConfigurationIsAffectStock);  
            Command.Parameters.AddWithValue("@CatalogConfigurationUpdatedUserID", Model.CreatedById);
            Command.Parameters.AddWithValue("@CatalogConfigurationUpdatedUserName", Model.CreatedByName);
            Command.Parameters.AddWithValue("@CatalogConfigurationUpdatedUserFullName", Model.CreatedByFullName);
            Command.Parameters.AddWithValue("@CatalogConfigurationUpdatedDateTime", Model.CreatedDate);
            return await Command.ExecuteNonQueryAsync(CancellationToken);
        } 
    }
}