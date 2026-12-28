namespace SjcEBooking.DomainService.Share
{
    public class SjcEBookingConsts
    {
        public const string LocalizationSourceName = "SjcEBooking";

        public const string ConnectionStringName = "Default";
        // public const string DefaultConnectionString = "Server=.;Database=EastrongDb;User ID=sa;Password=123456;TrustServerCertificate=True;Pooling=True;Max Pool Size=1024;";
        // eBooking 主业务库；更换目标环境时请同步修改此处。
        public const string DefaultConnectionString = "Server=43.228.125.82,1433;Database=EastrongDb;User ID=sa;Password=MTm72Q6u27D@sxfd;TrustServerCertificate=True;Pooling=True;Max Pool Size=1024;";
        public const string EmailBookingSourceConnectionString = "Server=43.228.125.82,1433;Database=booking_extractor;User ID=sa;Password=MTm72Q6u27D@sxfd;TrustServerCertificate=True;Pooling=True;Max Pool Size=1024;";
        // public const string SqlServerConnectionStringName = "SqlServer";
        public const string MySqlConnectionStringName = "MySql";

        public const bool MultiTenancyEnabled = true;

        public const string DebounceCacheName = "Debounce";
        public const int TenantId = 2;


    }

    public static class SjcEBookingClaimTypes
    {
        public static string ORG_HEADER_PK = "https://www.sjc.com/identity/claims/org-header-pk";
    }
}
