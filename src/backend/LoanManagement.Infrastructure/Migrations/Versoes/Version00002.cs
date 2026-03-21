namespace LoanManagement.Infrastructure.Migrations.Versoes
{
    [FluentMigrator.Migration(DatabaseVersions.TABLE_ORDERS, "Create table orders")]
    public class Version00002 : VersionBase
    {
        public override void Up()
            {
                CreateTable("Orders")
                    .WithColumn("EquipmentId").AsInt64().NotNullable()
                    .WithColumn("Description").AsString(1000).NotNullable()
                    .WithColumn("Priority").AsInt32().NotNullable()
                    .WithColumn("Status").AsInt32().NotNullable()
                    .WithColumn("CompletedAt").AsDateTime().Nullable();
            }
        }
}