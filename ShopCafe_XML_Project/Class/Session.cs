namespace ShopCafeXML.Class
{
    public static class Session
    {
        public static int AccountId { get; set; }
        public static string UserName { get; set; }
        public static string DisplayName { get; set; }
        public static string Role { get; set; }
        public static int? EmployeeId { get; set; }
        public static bool IsAdmin { get { return Role == "ADMIN"; } }
        public static bool IsManager { get { return Role == "QUANLY"; } }
        public static bool IsStaff { get { return Role == "NHANVIEN"; } }
        public static void Clear() { AccountId = 0; UserName = DisplayName = Role = null; EmployeeId = null; }
    }
}
