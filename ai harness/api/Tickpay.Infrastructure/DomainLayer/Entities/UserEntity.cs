using SqlSugar;

namespace Tickpay.Infrastructure.DomainLayer.Entities
{
    [SugarTable("users")]
    public class UserEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public long UserId { get; set; }

        [SugarColumn( ColumnName = "user_name")]
        public string UserName { get; set; }

        [SugarColumn(ColumnName = "user_pwd")]
        public string UerPwd { get; set; }

        [SugarColumn(ColumnName = "user_email")]
        public string UserEmail { get; set; }

        [SugarColumn(ColumnName = "user_logo")]
        public string UserLogo { get; set; }

        [SugarColumn(ColumnName = "user_identity")]
        public string UserIdentity { get; set; }

        [SugarColumn(ColumnName = "is_owner")]
        public int IsOwner { get; set; }

        [SugarColumn(ColumnName = "is_active")]
        public int IsActive { get; set; }

        [SugarColumn(ColumnName = "is_deleted")]
        public int IsDeleted { get; set; }

        [SugarColumn(ColumnName = "created_at")]
        public DateTime CreatedAt { get; set; }

        [SugarColumn(ColumnName = "created_by")]
        public string CreatedBy { get; set; }

        [SugarColumn(ColumnName = "updated_at")]
        public DateTime UpdatedAt { get; set; }

        [SugarColumn(ColumnName = "updated_by")]
        public string UpdatedBy { get; set; }

        [SugarColumn(ColumnName = "pay_val_link")]
        public string PayValLink { get; set; }

        [SugarColumn(ColumnName = "owner_id")]
        public string OwnerId { get; set; }

    }
}
