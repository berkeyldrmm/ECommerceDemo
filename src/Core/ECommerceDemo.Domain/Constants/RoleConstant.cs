namespace ECommerceDemo.Domain.Constants;

public static class RoleConstant
{
    public static Guid AdminRoleId = Guid.Parse("39072142-619E-47B9-AC99-8144D28B9D2F");
    public const string Admin = "Admin";
    public static string AdminNormalizedName = "ADMIN";
    public static string AdminRoleConcurrencyStamp = "8127BCA7-3C8A-42C2-8981-E1075E075F16";

    public static Guid CustomerRoleId = Guid.Parse("62AB226B-B860-4A3C-B424-2186CF4B3B9F");
    public static string Customer = "Customer";
    public static string CustomerNormalizedName = "CUSTOMER";
    public static string CustomerRoleConcurrencyStamp = "426E878C-4FEF-41D6-B7E2-CEBE66F37F73";
}
