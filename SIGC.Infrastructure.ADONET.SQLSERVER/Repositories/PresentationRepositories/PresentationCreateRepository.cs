using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Models;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.PresentationRepositories
{
   internal class PresentationCreateRepository : IPresentationCreateRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;

        public PresentationCreateRepository(IOptions<AppDbContext> Options,
            ITransactionAccessor TransactionAccessor
            )
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<int> CreateAsync(Presentation Model, CancellationToken CancellationToken)
        {
            int RecordAffected = 0;
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using (SqlCommand Command = new SqlCommand())
            {
                Command.CommandText = "Product.uspPresentationCreate";
                Command.CommandType = CommandType.StoredProcedure;
                Command.Parameters.Add("@PresentationID", SqlDbType.Int);
                Command.Parameters["@PresentationID"].Direction = ParameterDirection.Output;
                Command.Parameters.AddWithValue("@CompanyID", Model.CompanyID);
                Command.Parameters.AddWithValue("@UnitMeasureID", Model.UnitMeasureID);
                Command.Parameters.AddWithValue("@PresentationName", Model.PresentationName);
                Command.Parameters.AddWithValue("@PresentationEquivalence", Model.PresentationEquivalence);
                Command.Parameters.AddWithValue("@RecordOriginID", Model.RecordOriginID);
                Command.Parameters.AddWithValue("@RecordStateID", Model.RecordStateID);
                Command.Parameters.AddWithValue("@PresentationCreatedUserID", Model.CreatedById);
                Command.Parameters.AddWithValue("@PresentationCreatedUserName", Model.CreatedByName);
                Command.Parameters.AddWithValue("@PresentationCreatedUserFullName", Model.CreatedByFullName);
                Command.Parameters.AddWithValue("@PresentationCreatedDateTime", Model.CreatedDate);
                Command.Connection = Connection;
                Command.Transaction = Transaction;
                RecordAffected = await Command.ExecuteNonQueryAsync(CancellationToken);
                Model.PresentationID = Convert.ToInt32(Command.Parameters["@PresentationID"].Value);
            }            
            return RecordAffected;
        } 
    }
}