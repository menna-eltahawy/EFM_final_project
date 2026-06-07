using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int? Age { get; set; }
        public decimal? Salary { get; set; }
        // "علاقة الموظف بالقسم "الموظف تابع لقسم واحد
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
        // (علاقة الموظف بالمشاريع (الموظف بيشتغل في اكتر من مشروع
        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
