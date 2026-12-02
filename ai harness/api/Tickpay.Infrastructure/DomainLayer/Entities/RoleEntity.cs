using SqlSugar;
using StackExchange.Redis;

namespace Tickpay.Infrastructure.DomainLayer.Entities
{
    [SugarTable("role")]
    public class RoleEntity
    {

        /// <summary>
        /// 主键ID
        /// </summary>
        [SugarColumn(ColumnName = "id", IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        [SugarColumn(ColumnName = "role_name")]
        public string RoleName { get; set; }

        /// <summary>
        /// 角色拥有者ID
        /// </summary>
        [SugarColumn(ColumnName = "role_owner_id", IsNullable = true)]
        public string RoleOwnerId { get; set; }

        /// <summary>
        /// 角色标识
        /// </summary>
        [SugarColumn(ColumnName = "role_identity", IsNullable = true)]
        public string RoleIdentity { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [SugarColumn(ColumnName = "is_active")]
        public int IsActive { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [SugarColumn(ColumnName = "is_deleted")]
        public int IsDeleted { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "created_at")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [SugarColumn(ColumnName = "created_by", IsNullable = true)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(ColumnName = "updated_at", IsNullable = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [SugarColumn(ColumnName = "updated_by", IsNullable = true)]
        public string UpdatedBy { get; set; }

        [Navigate(
            NavigateType.OneToMany,
            nameof(RolePermissionEntity.RoleId),
            nameof(RoleIdentity)
        )]
        public List<RolePermissionEntity> Permissions { get; set; }


    }
}