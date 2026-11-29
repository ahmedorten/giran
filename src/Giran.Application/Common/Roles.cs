namespace Giran.Application.Common;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Resident = "Resident";

    public static readonly string[] All = { Admin, Manager, Resident };
}
