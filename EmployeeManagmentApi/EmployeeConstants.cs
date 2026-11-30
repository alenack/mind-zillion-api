namespace EmployeeManagementApi;

public static class EmployeeConstants
{
    public const string DefaultConnectionStringName = "DefaultConnection";
    public const string EmployeesRoute = "api/employees";
    public const string EmployeeByIdRoute = "{id:int}";

    public const string SelectAllEmployeesSql = """
        SELECT employee_id, first_name, middle_name, last_name, mobile_number, email
        FROM public.sp_get_employees();
        """;

    public const string InsertEmployeeSql = """
        SELECT employee_id, first_name, middle_name, last_name, mobile_number, email
        FROM public.sp_insert_employee(@first_name, @middle_name, @last_name, @mobile_number, @email);
        """;

    public const string UpdateEmployeeSql = """
        SELECT employee_id, first_name, middle_name, last_name, mobile_number, email
        FROM public.sp_update_employee(@employee_id, @first_name, @middle_name, @last_name, @mobile_number, @email);
        """;

    public const string DeleteEmployeeSql = """
        SELECT public.sp_delete_employee(@employee_id);
        """;

    public static class Params
    {
        public const string EmployeeId = "@employee_id";
        public const string FirstName = "@first_name";
        public const string MiddleName = "@middle_name";
        public const string LastName = "@last_name";
        public const string MobileNumber = "@mobile_number";
        public const string Email = "@email";
    }

    public static class Columns
    {
        public const string EmployeeId = "employee_id";
        public const string FirstName = "first_name";
        public const string MiddleName = "middle_name";
        public const string LastName = "last_name";
        public const string MobileNumber = "mobile_number";
        public const string Email = "email";
        public const string IsDelete = "is_delete";
    }
}