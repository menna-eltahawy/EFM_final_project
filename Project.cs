using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = null!;

        // (علاقة المشروع بالموظفين (المشروع بيشتغل فيه اكتر من موظف
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
