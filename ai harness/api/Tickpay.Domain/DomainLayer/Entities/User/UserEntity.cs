using SqlSugar;

namespace Tickpay.Domain.Entities.User
{
    [SugarTable("User")]
    public class UserEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public long UserId { get; set; }

        [SugarColumn( ColumnName = "UserName")]
        public string UserName { get; set; }

        [SugarColumn(ColumnName = "UserPwd")]
        public string UerPwd { get; set; }

        [SugarColumn(ColumnName = "UserEmail")]
        public string UserEmail { get; set; }

        [SugarColumn(ColumnName = "UserLogo")]
        public string UserLogo { get; set; }

        [SugarColumn(ColumnName = "UserIdentity")]
        public string UserIdentity { get; set; }

        [SugarColumn(ColumnName = "IsOwner")]
        public int IsOwner { get; set; }

        [SugarColumn(ColumnName = "IsActive")]
        public int IsActive { get; set; }

        [SugarColumn(ColumnName = "IsDeleted")]
        public int IsDeleted { get; set; }

        [SugarColumn(ColumnName = "CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [SugarColumn(ColumnName = "CreatedBy")]
        public string CreatedBy { get; set; }

        [SugarColumn(ColumnName = "UpdatedAt")]
        public DateTime UpdatedAt { get; set; }

        [SugarColumn(ColumnName = "UpdatedBy")]
        public string UpdatedBy { get; set; }

        [SugarColumn(ColumnName = "PayValLink")]
        public string PayValLink { get; set; }

        [SugarColumn(ColumnName = "OwnerId")]
        public long OwnerId { get; set; }

    }
}
