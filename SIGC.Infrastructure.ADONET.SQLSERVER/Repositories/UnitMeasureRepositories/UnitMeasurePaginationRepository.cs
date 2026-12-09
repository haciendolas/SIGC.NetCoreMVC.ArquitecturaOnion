using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Dtos.Pagination;
using SIGC.DomainModel.Dtos.UnitMeasure;
using SIGC.DomainService.IRepositories.IUnitMeasureRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using SIGC.Infrastructure.ADONET.SQLSERVER.Extensions;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.UnitMeasureRepositories
{
    internal class UnitMeasurePaginationRepository : IUnitMeasurePaginationRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;
        public UnitMeasurePaginationRepository(IOptions<AppDbContext> Options,
              ITransactionAccessor TransactionAccessor)
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<PaginationResponseDto<UnitMeasurePaginationResponseDto>> PaginationAsync(UnitMeasurePaginationRequestDto UnitMeasurePaginationRequest, CancellationToken CancellationToken = default)
        {          
            var Pagination = new PaginationResponseDto<UnitMeasurePaginationResponseDto>();
        
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            using (SqlCommand Command = new SqlCommand())
                {
                    Command.CommandText = "Product.uspUnitMeasurePagination";
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add("@RecordsTotal", SqlDbType.Int).Direction = ParameterDirection.Output;
                    Command.Parameters.AddWithValue("@CountryID", UnitMeasurePaginationRequest.CountryID.HasValue ? UnitMeasurePaginationRequest.CountryID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@UnitMeasureName", string.IsNullOrWhiteSpace(UnitMeasurePaginationRequest.Parameters.Search) ? DBNull.Value : UnitMeasurePaginationRequest.Parameters.Search);
                    Command.Parameters.AddWithValue("@RecordStateID", UnitMeasurePaginationRequest.RecordStateID.HasValue ? UnitMeasurePaginationRequest.RecordStateID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@PageNumber", UnitMeasurePaginationRequest.Parameters.PageNumber);
                    Command.Parameters.AddWithValue("@PageSize", UnitMeasurePaginationRequest.Parameters.PageSize);
                    Command.Connection = Connection;

                    SqlDataReader DataReader;
                    using (DataReader = await Command.ExecuteReaderAsync(CancellationToken))
                    {
                        if (DataReader.HasRows)
                        {
                            while (await DataReader.ReadAsync(CancellationToken))
                            {
                                var Get = new UnitMeasurePaginationResponseDto()
                                {
                                    UnitMeasureID = Validation.SqlDBToInt32(ref DataReader, "UnitMeasureID"),
                                    UnitMeasureCode = Validation.SqlDBToString(ref DataReader, "UnitMeasureCode"),
                                    UnitMeasureName = Validation.SqlDBToString(ref DataReader, "UnitMeasureName"),
                                    CountryID = Validation.SqlDBToInt32(ref DataReader, "CountryID"),
                                    CountryName = Validation.SqlDBToString(ref DataReader, "CountryName"),
                                    RecordStateID = Validation.SqlDBToTinyint(ref DataReader, "RecordStateID"),
                                    UnitMeasureLastUpdatedDateTime = Validation.SqlDBToDateTime(ref DataReader, "UnitMeasureLastUpdatedDateTime"),
                                    UnitMeasureLastUpdatedUserID = Validation.SqlDBToInt32(ref DataReader, "UnitMeasureLastUpdatedUserID"),
                                    UnitMeasureLastUpdatedUserName = Validation.SqlDBToString(ref DataReader, "UnitMeasureLastUpdatedUserName"),
                                    UnitMeasureLastUpdatedUserFullName = Validation.SqlDBToString(ref DataReader, "UnitMeasureLastUpdatedUserFullName"),
                                };
                                Pagination.Entities.Add(Get);
                                Pagination.Filtered = Validation.SqlDBToInt32(ref DataReader, "RecordsFiltered");
                            }
                        }
                    }
                    Pagination.Total = Convert.ToInt32(Command.Parameters["@RecordsTotal"].Value);
                }   
            return Pagination;
        } 
    }
}
