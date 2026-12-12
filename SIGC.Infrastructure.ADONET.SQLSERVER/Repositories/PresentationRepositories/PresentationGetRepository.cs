using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Dtos.Presentation;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.IServices;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using SIGC.Infrastructure.ADONET.SQLSERVER.Extensions;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.PresentationRepositories
{
    internal class PresentationGetRepository : IPresentationGetRepository
    {
        private readonly string ConnectionString;   
        private readonly ITransactionAccessor TransactionAccessor;

        public PresentationGetRepository(IOptions<AppDbContext> Options, IJsonSerializerService JsonSerializerService,
            ITransactionAccessor TransactionAccessor)
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;        
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<PresentationGetResponseDto?> GetAsync(int CompanyID, int PresentationID, CancellationToken CancellationToken)
        {
            PresentationGetResponseDto? Get = null;
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using (SqlCommand Command = new SqlCommand())
            {
                Command.CommandText = "Product.uspPresentationGet";
                Command.CommandType = CommandType.StoredProcedure;
                Command.Parameters.AddWithValue("@CompanyID", CompanyID);
                Command.Parameters.AddWithValue("@PresentationID", PresentationID);
                Command.Connection = Connection;
                Command.Transaction = Transaction;
                SqlDataReader DataReader;
                using (DataReader = await Command.ExecuteReaderAsync(CancellationToken))
                {
                    if (DataReader.HasRows)
                    {
                        while (DataReader.Read())
                        {
                            Get = new PresentationGetResponseDto(
                                PresentationID: Validation.SqlDBToInt32(ref DataReader, "PresentationID"),                                
                                UnitMeasureID: Validation.SqlDBToInt32(ref DataReader, "UnitMeasureID"),
                                PresentationName: Validation.SqlDBToString(ref DataReader, "PresentationName"),
                                PresentationEquivalence: Validation.SqlDBToDecimal(ref DataReader, "PresentationEquivalence"),
                                RecordStateID : Validation.SqlDBToTinyint(ref DataReader, "RecordStateID")                             
                            );
                        }
                    }
                }
            }
            return Get;
        }
    }
}