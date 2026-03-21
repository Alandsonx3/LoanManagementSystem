namespace LoanManagement.Infrastructure.Migrations.Versoes
{
    [FluentMigrator.Migration(DatabaseVersions.TABLE_EQUIPMENT, "Create table equipment")]
    public class Version00001 : VersionBase
    {
        public override void Up()
        {
                 CreateTable("Equipments")
                    .WithColumn("Name").AsString(250).NotNullable()
                    .WithColumn("SerialNumber").AsString(200).NotNullable()
                    .WithColumn("Location").AsString(300).NotNullable();
        }
    }
}
