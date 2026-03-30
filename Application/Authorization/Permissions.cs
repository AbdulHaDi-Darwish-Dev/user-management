namespace Application.Authorization
{
    public static class Permissions
    {
        // Users
        public const string Users_Read_All = "Users.Read.All";
        public const string Users_Read_Own = "Users.Read.Own";
        public const string Users_Create = "Users.Create";
        public const string Users_Update_Own = "Users.Update.Own";
        public const string Users_Delete = "Users.Delete";

        // Roles
        public const string Roles_Read_All = "Roles.Read.All";
        public const string Roles_Create = "Roles.Create";
    }
}