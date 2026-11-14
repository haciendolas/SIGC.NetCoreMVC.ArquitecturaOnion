using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.ICatalogConfigurationRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.CatalogConfigurationRepositories
{
   internal class CatalogConfigurationCreateRepository : ICatalogConfigurationCreateRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;

        public CatalogConfigurationCreateRepository(IOptions<AppDbContext> Options,
            ITransactionAccessor TransactionAccessor
            )
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<int> CreateAsync(CatalogConfiguration Model, CancellationToken CancellationToken)
        {
            int RecordAffected = 0;
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using (SqlCommand Command = new SqlCommand())
            {
                Command.CommandText = "Product.uspCatalogConfigurationCreate";
                Command.CommandType = CommandType.StoredProcedure;
                Command.Parameters.Add("@CatalogConfigurationID", SqlDbType.Int);
                Command.Parameters["@CatalogConfigurationID"].Direction = ParameterDirection.Output;
                Command.Parameters.AddWithValue("@CompanyID", Model.CompanyID);
                Command.Parameters.AddWithValue("@EstablishmentID", Model.EstablishmentID);
                Command.Parameters.AddWithValue("@CatalogID ", Model.CatalogID);
                Command.Parameters.AddWithValue("@CatalogConfigurationIsStockManaged", Model.CatalogConfigurationIsStockManaged);
                Command.Parameters.AddWithValue("@CatalogConfigurationIsAffectStock ", Model.CatalogConfigurationIsAffectStock);
                Command.Parameters.AddWithValue("@RecordOriginID", Model.RecordOriginID);
                Command.Parameters.AddWithValue("@RecordStateID", Model.RecordStateID);
                Command.Parameters.AddWithValue("@CatalogConfigurationCreatedUserID", Model.CreatedById);
                Command.Parameters.AddWithValue("@CatalogConfigurationCreatedUserName", Model.CreatedByName);
                Command.Parameters.AddWithValue("@CatalogConfigurationCreatedUserFullName", Model.CreatedByFullName);
                Command.Parameters.AddWithValue("@CatalogConfigurationCreatedDateTime", Model.CreatedDate);
                Command.Connection = Connection;
                Command.Transaction = Transaction;
                RecordAffected = await Command.ExecuteNonQueryAsync(CancellationToken);
                Model.CatalogConfigurationID = Convert.ToInt32(Command.Parameters["@CatalogConfigurationID"].Value);
            }            
            return RecordAffected;
        } 
    }
}