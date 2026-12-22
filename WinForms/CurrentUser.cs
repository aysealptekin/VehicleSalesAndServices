namespace AracSatisServis
{
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static int? EmployeeID { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }
        public static bool CanRead { get; set; }
        public static bool CanInsert { get; set; }
        public static bool CanUpdate { get; set; }
        public static bool CanDelete { get; set; }

        public static bool IsAdmin => string.Equals(Role, "Admin", System.StringComparison.OrdinalIgnoreCase);

        public static void Clear()
        {
            UserID = 0;
            EmployeeID = null;
            Username = null;
            Role = null;
            CanRead = false;
            CanInsert = false;
            CanUpdate = false;
            CanDelete = false;
        }
    }
}
