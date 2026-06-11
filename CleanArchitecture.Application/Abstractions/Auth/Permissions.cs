namespace CleanArchitecture.Application.Abstractions.Auth;

public static class Permissions
{
    public static List<string> GeneratePermissionsForModule(string module)
    {
        return new List<string>
        {
            $"Permissions.{module}.Get",
            $"Permissions.{module}.Create",
            $"Permissions.{module}.Update",
            $"Permissions.{module}.Delete"
        };
    }

    public static class Users
    {
        public const string Get = "Permissions.Users.Get";
        public const string Create = "Permissions.Users.Create";
        public const string Update = "Permissions.Users.Update";
        public const string Delete = "Permissions.Users.Delete";
    }
}