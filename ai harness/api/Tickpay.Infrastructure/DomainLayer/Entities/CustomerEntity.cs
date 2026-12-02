using SqlSugar;

namespace Tickpay.Infrastructure.DomainLayer.Entities
{
    [SugarTable("customer")]
    public class CustomerEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [SugarColumn(ColumnName = "customer_name", Length = 2000, IsNullable = false)]
        public string CustomerName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [SugarColumn(ColumnName = "email", Length = 200, IsNullable = true)]
        public string? Email { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        [SugarColumn(ColumnName = "phone", Length = 100, IsNullable = true)]
        public string? Phone { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [SugarColumn(ColumnName = "address", Length = 1000, IsNullable = true)]
        public string? Address { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [SugarColumn(ColumnName = "description", ColumnDataType = "varchar(max)", IsNullable = true)]
        public string? Description { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [SugarColumn(ColumnName = "is_active", IsNullable = false)]
        public int IsActive { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [SugarColumn(ColumnName = "is_deleted", IsNullable = false)]
        public int IsDeleted { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "created_at", IsNullable = false)]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [SugarColumn(ColumnName = "created_by", Length = 100, IsNullable = true)]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(ColumnName = "updated_at", IsNullable = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [SugarColumn(ColumnName = "updated_by", Length = 100, IsNullable = true)]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// 身份标识
        /// </summary>
        [SugarColumn(ColumnName = "customer_identity", Length = 100, IsNullable = true)]
        public string? CustomerIdentity { get; set; }

        /// <summary>
        /// OwnerId
        /// </summary>
        [SugarColumn(ColumnName = "owner_id", Length = 100, IsNullable = true)]
        public string? OwnerId { get; set; }
    }
}