using Microsoft.Data.SqlClient;
using Tarea_1_Roger_Arias.Models;

namespace Tarea_1_Roger_Arias.DAL
{
    public class EmployeeDAL
    {
        private readonly string _connectionString;

        public EmployeeDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AdventureWorksConnection");
        }

        public List<EmployeeViewModel> GetEmployees(
            string name,
            int? departmentId,
            string jobTitle,
            int? shiftId,
            bool onlyActive)
        {
            List<EmployeeViewModel> employees = new();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                SELECT
                    E.BusinessEntityID,
                    P.FirstName + ' ' + P.LastName AS FullName,
                    E.JobTitle,
                    D.Name AS DepartmentName,
                    S.Name AS ShiftName,
                    CASE
                        WHEN EDH.EndDate IS NULL THEN 1
                        ELSE 0
                    END AS Active
                FROM HumanResources.Employee E
                INNER JOIN Person.Person P
                    ON E.BusinessEntityID = P.BusinessEntityID
                INNER JOIN HumanResources.EmployeeDepartmentHistory EDH
                    ON E.BusinessEntityID = EDH.BusinessEntityID
                INNER JOIN HumanResources.Department D
                    ON EDH.DepartmentID = D.DepartmentID
                INNER JOIN HumanResources.Shift S
                    ON EDH.ShiftID = S.ShiftID
                WHERE 1 = 1";

                if (!string.IsNullOrEmpty(name))
                    query += " AND (P.FirstName + ' ' + P.LastName) LIKE @Name";

                if (departmentId.HasValue)
                    query += " AND D.DepartmentID = @DepartmentID";

                if (!string.IsNullOrEmpty(jobTitle))
                    query += " AND E.JobTitle LIKE @JobTitle";

                if (shiftId.HasValue)
                    query += " AND S.ShiftID = @ShiftID";

                if (onlyActive)
                    query += " AND EDH.EndDate IS NULL";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(name))
                    cmd.Parameters.AddWithValue("@Name", "%" + name + "%");

                if (departmentId.HasValue)
                    cmd.Parameters.AddWithValue("@DepartmentID", departmentId.Value);

                if (!string.IsNullOrEmpty(jobTitle))
                    cmd.Parameters.AddWithValue("@JobTitle", "%" + jobTitle + "%");

                if (shiftId.HasValue)
                    cmd.Parameters.AddWithValue("@ShiftID", shiftId.Value);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new EmployeeViewModel
                    {
                        BusinessEntityID = Convert.ToInt32(reader["BusinessEntityID"]),
                        FullName = reader["FullName"].ToString(),
                        JobTitle = reader["JobTitle"].ToString(),
                        DepartmentName = reader["DepartmentName"].ToString(),
                        ShiftName = reader["ShiftName"].ToString(),
                        Active = Convert.ToBoolean(reader["Active"])
                    });
                }
            }

            return employees;
        }
    }
}