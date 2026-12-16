using SqlSugar;

namespace Tickpay.Infrastructure.DomainLayer.Entities
{
    [SugarTable("error_log")]
    public class ErrorLogEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
        public long Id { get; set; }

        [SugarColumn(ColumnName = "create_at")]
        public DateTime CreateAt { get; set; }

        [SugarColumn(ColumnName = "level")]
        public string Level { get; set; } = "";

        [SugarColumn(ColumnName = "message")]
        public string? Message { get; set; }

        [SugarColumn(ColumnName = "exception")]
        public string? Exception { get; set; }

        [SugarColumn(ColumnName = "tracing_id")]
        public string? TracingId { get; set; }

        [SugarColumn(ColumnName = "url")]
        public string? Url { get; set; }

        [SugarColumn(ColumnName = "method")]
        public string? Method { get; set; }
    }
}
