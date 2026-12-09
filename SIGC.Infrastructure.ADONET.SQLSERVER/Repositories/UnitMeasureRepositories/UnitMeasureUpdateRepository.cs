using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.UnitMeasureRepositories
{
   internal class UnitMeasureUpdateRepository : IUnitMeasureUpdateRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;

        public UnitMeasureUpdateRepository(IOptions<AppDbContext> Options,
            ITransactionAccessor TransactionAccessor
            )
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<int> UpdateAsync(UnitMeasure Model, CancellationToken CancellationToken)
        {           
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using SqlCommand Command = new SqlCommand()
            {
                CommandText = "Product.uspUnitMeasureUpdate",
                CommandType = CommandType.StoredProcedure,
                Connection = Connection,
                Transaction = Transaction
            };
            Command.Parameters.AddWithValue("@UnitMeasureID", Model.UnitMeasureID);
            Command.Parameters.AddWithValue("@CountryID", Model.CountryID);
            Command.Parameters.AddWithValue("@UnitMeasureCode", Model.UnitMeasureCode);
            Command.Parameters.AddWithValue("@UnitMeasureName", Model.UnitMeasureName);        
            Command.Parameters.AddWithValue("@RecordStateID", Model.RecordStateID);
            Command.Parameters.AddWithValue("@UnitMeasureUpdatedUserID", Model.CreatedById);
            Command.Parameters.AddWithValue("@UnitMeasureUpdatedUserName", Model.CreatedByName);
            Command.Parameters.AddWithValue("@UnitMeasureUpdatedUserFullName", Model.CreatedByFullName);
            Command.Parameters.AddWithValue("@UnitMeasureUpdatedDateTime", Model.CreatedDate);
            return await Command.ExecuteNonQueryAsync(CancellationToken);
        } 
    }
}