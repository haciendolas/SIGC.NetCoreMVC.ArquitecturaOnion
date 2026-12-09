using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.IServices;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using SIGC.Infrastructure.ADONET.SQLSERVER.Extensions;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.UnitMeasureRepositories
{
    internal class UnitMeasureGetRepository : IUnitMeasureGetRepository
    {
        private readonly string ConnectionString;   
        private readonly ITransactionAccessor TransactionAccessor;

        public UnitMeasureGetRepository(IOptions<AppDbContext> Options, IJsonSerializerService JsonSerializerService,
            ITransactionAccessor TransactionAccessor)
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;        
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<UnitMeasureGetResponseDto?> GetAsync(int CountryID, int UnitMeasureID, CancellationToken CancellationToken)
        {
            UnitMeasureGetResponseDto? Get = null;
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            var Transaction = TransactionAccessor.CurrentTransaction;
            using (SqlCommand Command = new SqlCommand())
            {
                Command.CommandText = "Product.uspUnitMeasureGet";
                Command.CommandType = CommandType.StoredProcedure;
                Command.Parameters.AddWithValue("@CountryID", CountryID);
                Command.Parameters.AddWithValue("@UnitMeasureID", UnitMeasureID);
                Command.Connection = Connection;
                Command.Transaction = Transaction;
                SqlDataReader DataReader;
                using (DataReader = await Command.ExecuteReaderAsync(CancellationToken))
                {
                    if (DataReader.HasRows)
                    {
                        while (DataReader.Read())
                        {
                            Get = new UnitMeasureGetResponseDto(
                                UnitMeasureID: Validation.SqlDBToInt32(ref DataReader, "UnitMeasureID"),                                
                                UnitMeasureCode: Validation.SqlDBToString(ref DataReader, "UnitMeasureCode"),
                                UnitMeasureName: Validation.SqlDBToString(ref DataReader, "UnitMeasureName"),
                                CountryID: Validation.SqlDBToInt32(ref DataReader, "CountryID"),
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