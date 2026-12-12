using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SIGC.DomainModel.Dtos.Pagination;
using SIGC.DomainModel.Dtos.Presentation;
using SIGC.DomainService.IRepositories.IPresentationRepositories;
using SIGC.DomainService.Transactions;
using SIGC.Infrastructure.ADONET.SQLSERVER.AppDBContext;
using SIGC.Infrastructure.ADONET.SQLSERVER.Extensions;
using System.Data;

namespace SIGC.Infrastructure.ADONET.SQLSERVER.Repositories.PresentationRepositories
{
    internal class PresentationPaginationRepository : IPresentationPaginationRepository
    {
        private readonly string ConnectionString;
        private readonly ITransactionAccessor TransactionAccessor;
        public PresentationPaginationRepository(IOptions<AppDbContext> Options,
              ITransactionAccessor TransactionAccessor)
        {
            ConnectionString = Options.Value.ConnectionDBCommerce360;
            this.TransactionAccessor = TransactionAccessor;
        }

        public async Task<PaginationResponseDto<PresentationPaginationResponseDto>> PaginationAsync(PresentationPaginationRequestDto PresentationPaginationRequest, CancellationToken CancellationToken = default)
        {          
            var Pagination = new PaginationResponseDto<PresentationPaginationResponseDto>();
        
            var Connection = await TransactionAccessor.GetOrOpenConnectionAsync(ConnectionString, CancellationToken);
            using (SqlCommand Command = new SqlCommand())
                {
                    Command.CommandText = "Product.uspPresentationPagination";
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add("@RecordsTotal", SqlDbType.Int).Direction = ParameterDirection.Output;
                    Command.Parameters.AddWithValue("@CompanyID", PresentationPaginationRequest.CompanyID);
                    Command.Parameters.AddWithValue("@UnitMeasureID", PresentationPaginationRequest.UnitMeasureID.HasValue ? PresentationPaginationRequest.UnitMeasureID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@PresentationName", string.IsNullOrWhiteSpace(PresentationPaginationRequest.Parameters.Search) ? DBNull.Value : PresentationPaginationRequest.Parameters.Search);
                    Command.Parameters.AddWithValue("@RecordStateID", PresentationPaginationRequest.RecordStateID.HasValue ? PresentationPaginationRequest.RecordStateID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@PageNumber", PresentationPaginationRequest.Parameters.PageNumber);
                    Command.Parameters.AddWithValue("@PageSize", PresentationPaginationRequest.Parameters.PageSize);
                    Command.Connection = Connection;

                    SqlDataReader DataReader;
                    using (DataReader = await Command.ExecuteReaderAsync(CancellationToken))
                    {
                        if (DataReader.HasRows)
                        {
                            while (await DataReader.ReadAsync(CancellationToken))
                            {
                                var Get = new PresentationPaginationResponseDto()
                                {
                                    PresentationID = Validation.SqlDBToInt32(ref DataReader, "PresentationID"),                                   
                                    PresentationName = Validation.SqlDBToString(ref DataReader, "PresentationName"),
                                    UnitMeasureCode = Validation.SqlDBToString(ref DataReader, "UnitMeasureCode"),
                                    UnitMeasureName = Validation.SqlDBToString(ref DataReader, "UnitMeasureName"),
                                    PresentationEquivalence = Validation.SqlDBToDecimal(ref DataReader, "PresentationEquivalence"),
                                    RecordStateID = Validation.SqlDBToTinyint(ref DataReader, "RecordStateID"),
                                    PresentationLastUpdatedDateTime = Validation.SqlDBToDateTime(ref DataReader, "PresentationLastUpdatedDateTime"),
                                    PresentationLastUpdatedUserID = Validation.SqlDBToInt32(ref DataReader, "PresentationLastUpdatedUserID"),
                                    PresentationLastUpdatedUserName = Validation.SqlDBToString(ref DataReader, "PresentationLastUpdatedUserName"),
                                    PresentationLastUpdatedUserFullName = Validation.SqlDBToString(ref DataReader, "PresentationLastUpdatedUserFullName"),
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
