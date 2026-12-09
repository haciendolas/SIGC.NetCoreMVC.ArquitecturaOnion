using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.UnitMeasureRepositories
{
   internal class UnitMeasureCreateRepository : IUnitMeasureCreateRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;

        public UnitMeasureCreateRepository(IOptions<AppDbContext> Options,
            ITransactionAccessor TransactionAccessor
            )
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<int> CreateAsync(UnitMeasure Model, CancellationToken CancellationToken)
        {
            int RecordAffected = 0;
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using (SqlCommand Command = new SqlCommand())
            {
                Command.CommandText = "Product.uspUnitMeasureCreate";
                Command.CommandType = CommandType.StoredProcedure;
                Command.Parameters.Add("@UnitMeasureID", SqlDbType.Int);
                Command.Parameters["@UnitMeasureID"].Direction = ParameterDirection.Output;
                Command.Parameters.AddWithValue("@CountryID", Model.CountryID);      
                Command.Parameters.AddWithValue("@UnitMeasureCode", Model.UnitMeasureCode);
                Command.Parameters.AddWithValue("@UnitMeasureName", Model.UnitMeasureName);
                Command.Parameters.AddWithValue("@RecordOriginID", Model.RecordOriginID);
                Command.Parameters.AddWithValue("@RecordStateID", Model.RecordStateID);
                Command.Parameters.AddWithValue("@UnitMeasureCreatedUserID", Model.CreatedById);
                Command.Parameters.AddWithValue("@UnitMeasureCreatedUserName", Model.CreatedByName);
                Command.Parameters.AddWithValue("@UnitMeasureCreatedUserFullName", Model.CreatedByFullName);
                Command.Parameters.AddWithValue("@UnitMeasureCreatedDateTime", Model.CreatedDate);
                Command.Connection = Connection;
                Command.Transaction = Transaction;
                RecordAffected = await Command.ExecuteNonQueryAsync(CancellationToken);
                Model.UnitMeasureID = Convert.ToInt32(Command.Parameters["@UnitMeasureID"].Value);
            }            
            return RecordAffected;
        } 
    }
}