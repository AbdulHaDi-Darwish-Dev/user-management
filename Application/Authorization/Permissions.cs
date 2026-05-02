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
        public const string Users_Delete_Own = "Users.Delete.Own";
        public const string Users_AssignRole = "Users.AssignRole";
        public const string Users_RemoveRole = "Users.RemoveRole";

        // Roles
        public const string Roles_Read_All = "Roles.Read.All";
        public const string Roles_Create = "Roles.Create";
        public const string Roles_AssignPermission = "Roles.AssignPermission";
        public const string Roles_RemovePermission = "Roles.RemovePermission";

        // Permissions
        public const string Permissions_Read_All = "Permissions.Read.All";
    }
}