using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;

        // "علاقة القسم بالموظفين "القسم فيه اكتر من موظف
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
