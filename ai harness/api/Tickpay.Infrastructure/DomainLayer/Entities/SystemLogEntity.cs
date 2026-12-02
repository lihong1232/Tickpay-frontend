using SqlSugar;

namespace Tickpay.Infrastructure.DomainLayer.Entities
{
    [SugarTable("system_log")]
    public class SystemLogEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public long Id { get; set; }

        [SugarColumn(ColumnName = "tracing_id")]
        public string? TracingId { get; set; }

        [SugarColumn(ColumnName = "user_id")]
        public long UserId { get; set; }

        [SugarColumn(ColumnName = "module_id")]
        public int ModuleId { get; set; }

        [SugarColumn(ColumnName = "text")]
        public string? Text { get; set; }

        [SugarColumn(ColumnName = "create_at")]
        public DateTime? CreateAt { get; set; }

        [SugarColumn(ColumnName = "type")]
        public int? Type { get; set; }

        [SugarColumn(ColumnName = "user_identity")]
        public string? UserIdentity { get; set; }
        
    }
}
