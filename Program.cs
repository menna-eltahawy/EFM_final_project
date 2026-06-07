using Microsoft.EntityFrameworkCore;


namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Company Management System ===");
                Console.WriteLine("1. Departments");
                Console.WriteLine("2. Employees");
                Console.WriteLine("3. Projects");
                Console.WriteLine("4. Exit System");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine()!;

                if (choice == "1") ManageDepartments();
                else if (choice == "2") ManageEmployees();
                else if (choice == "3") ManageProjects();
                else if (choice == "4") break;
            }
        }

        static void ManageDepartments()
        {
            using var context = new CompanyDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Departments Menu ---");
                Console.WriteLine("1. Add Department");
                Console.WriteLine("2. Edit Department");
                Console.WriteLine("3. Delete Department");
                Console.WriteLine("4. Display Departments");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()!;

                if (choice == "1")
                {
                    while (true)
                    {
                        Console.Write("Enter department name (or type 'exit' to return): ");
                        string name = Console.ReadLine()!;
                        if (name.ToLower() == "exit") break;

                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            var dept = new Department { DepartmentName = name };
                            context.Departments.Add(dept);
                            context.SaveChanges();
                            Console.WriteLine("Added successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "2")
                {
                    while (true)
                    {
                        var dict = GetDepartmentsList(context);
                        if (dict.Count == 0) break;

                        Console.Write("Enter serial number to edit (or type 'exit' to return): ");
                        string input = Console.ReadLine()!;
                        if (input.ToLower() == "exit") break;

                        if (int.TryParse(input, out int serial) && dict.ContainsKey(serial))
                        {
                            int id = dict[serial];
                            var dept = context.Departments.Find(id)!;

                            Console.WriteLine("Old Name: " + dept.DepartmentName);
                            Console.Write("Enter new name: ");
                            string newName = Console.ReadLine()!;
                            if (!string.IsNullOrEmpty(newName)) dept.DepartmentName = newName;

                            context.SaveChanges();
                            Console.WriteLine("Edited successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "3")
                {
                    while (true)
                    {
                        var dict = GetDepartmentsList(context);
                        if (dict.Count == 0) break;

                        Console.Write("Enter serial number to delete (or type 'exit' to return): ");
                        string input = Console.ReadLine()!;
                        if (input.ToLower() == "exit") break;

                        if (int.TryParse(input, out int serial) && dict.ContainsKey(serial))
                        {
                            int id = dict[serial];
                            var dept = context.Departments.Find(id)!;
                            context.Departments.Remove(dept);
                            context.SaveChanges();
                            Console.WriteLine("Deleted successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "4")
                {
                    Console.Clear();
                    Console.WriteLine("--- All Departments ---");
                    var depts = context.Departments.Include(d => d.Employees).ToList();
                    foreach (var d in depts)
                    {
                        Console.WriteLine("Department: " + d.DepartmentName);
                        foreach (var e in d.Employees)
                        {
                            Console.WriteLine($" - Employee: {e.FirstName} {e.LastName}");
                        }
                    }
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Press Enter to return to Departments Menu...");
                    Console.ReadLine();
                }
                else if (choice == "5") break;
            }
        }

        static void ManageEmployees()
        {
            using var context = new CompanyDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Employees Menu ---");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Edit Employee");
                Console.WriteLine("3. Delete Employee");
                Console.WriteLine("4. Display Employees");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()!;

                if (choice == "1")
                {
                    while (true)
                    {
                        Console.WriteLine("--- Add New Employee ---");
                        Console.Write("Enter First Name (or type 'exit' to return): ");
                        string fName = Console.ReadLine()!;
                        if (fName.ToLower() == "exit") break;

                        Console.Write("Enter Last Name: ");
                        string lName = Console.ReadLine()!;

                        Console.Write("Enter Age: ");
                        int.TryParse(Console.ReadLine(), out int age);

                        Console.Write("Enter Salary: ");
                        decimal.TryParse(Console.ReadLine(), out decimal salary);

                        if (!string.IsNullOrWhiteSpace(fName))
                        {
                            var emp = new Employee
                            {
                                FirstName = fName,
                                LastName = lName,
                                Age = age > 0 ? age : null,
                                Salary = salary > 0 ? salary : null
                            };
                            context.Employees.Add(emp);
                            context.SaveChanges();
                            Console.WriteLine("Added successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "2")
                {
                    while (true)
                    {
                        var dict = GetEmployeesList(context);
                        if (dict.Count == 0) break;

                        Console.Write("Enter serial number to edit (or type 'exit' to return): ");
                        string input = Console.ReadLine()!;
                        if (input.ToLower() == "exit") break;

                        if (int.TryParse(input, out int serial) && dict.ContainsKey(serial))
                        {
                            int id = dict[serial];
                            var emp = context.Employees.Include(e => e.Department).Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == id)!;

                            Console.WriteLine($"\nOld Data -> Name: {emp.FirstName} {emp.LastName} | Age: {emp.Age} | Salary: {emp.Salary}");
                            if (emp.Department != null) Console.WriteLine("Old Department: " + emp.Department.DepartmentName);
                            else Console.WriteLine("Old Department: No Department");

                            Console.WriteLine("\n1. Edit Basic Data (Names, Age, Salary)");
                            Console.WriteLine("2. Assign to Department");
                            Console.WriteLine("3. Assign to Project");
                            Console.WriteLine("4. Remove from Project");
                            Console.Write("Choice: ");
                            string editChoice = Console.ReadLine()!;

                            if (editChoice == "1")
                            {
                                Console.Write("Enter new First Name (or press Enter to skip): ");
                                string fn = Console.ReadLine()!;
                                if (!string.IsNullOrEmpty(fn)) emp.FirstName = fn;

                                Console.Write("Enter new Last Name (or press Enter to skip): ");
                                string ln = Console.ReadLine()!;
                                if (!string.IsNullOrEmpty(ln)) emp.LastName = ln;

                                Console.Write("Enter new Age (or press Enter to skip): ");
                                string ageInput = Console.ReadLine()!;
                                if (int.TryParse(ageInput, out int newAge)) emp.Age = newAge;

                                Console.Write("Enter new Salary (or press Enter to skip): ");
                                string salaryInput = Console.ReadLine()!;
                                if (decimal.TryParse(salaryInput, out decimal newSalary)) emp.Salary = newSalary;
                            }
                            else if (editChoice == "2")
                            {
                                var deptDict = GetDepartmentsList(context);
                                Console.Write("Enter department serial number: ");
                                if (int.TryParse(Console.ReadLine(), out int dSerial) && deptDict.ContainsKey(dSerial))
                                {
                                    emp.DepartmentId = deptDict[dSerial];
                                }
                            }
                            else if (editChoice == "3")
                            {
                                var projDict = GetProjectsList(context);
                                Console.Write("Enter project serial number: ");
                                if (int.TryParse(Console.ReadLine(), out int pSerial) && projDict.ContainsKey(pSerial))
                                {
                                    var proj = context.Projects.Find(projDict[pSerial])!;
                                    if (!emp.Projects.Any(p => p.ProjectId == proj.ProjectId))
                                    {
                                        emp.Projects.Add(proj);
                                    }
                                }
                            }
                            else if (editChoice == "4")
                            {
                                var projects = emp.Projects.ToList();
                                int num = 1;
                                foreach (var p in projects)
                                {
                                    Console.WriteLine(num + ". " + p.ProjectName);
                                    num++;
                                }
                                Console.Write("Enter number to remove: ");
                                if (int.TryParse(Console.ReadLine(), out int pNum) && pNum > 0 && pNum <= projects.Count)
                                {
                                    emp.Projects.Remove(projects[pNum - 1]);
                                }
                            }

                            context.SaveChanges();
                            Console.WriteLine("Edited successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "3")
                {
                    while (true)
                    {
                        var dict = GetEmployeesList(context);
                        if (dict.Count == 0) break;

                        Console.Write("Enter serial number to delete (or type 'exit' to return): ");
                        string input = Console.ReadLine()!;
                        if (input.ToLower() == "exit") break;

                        if (int.TryParse(input, out int serial) && dict.ContainsKey(serial))
                        {
                            int id = dict[serial];
                            var emp = context.Employees.Find(id)!;
                            context.Employees.Remove(emp);
                            context.SaveChanges();
                            Console.WriteLine("Deleted successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "4")
                {
                    Console.Clear();
                    Console.WriteLine("--- All Employees ---");
                    var emps = context.Employees.Include(e => e.Department).Include(e => e.Projects).ToList();
                    foreach (var e in emps)
                    {
                        string deptName = e.Department != null ? e.Department.DepartmentName : "No Department";
                        Console.WriteLine($"Employee: {e.FirstName} {e.LastName} | Age: {e.Age} | Salary: {e.Salary} | Department: {deptName}");
                        foreach (var p in e.Projects)
                        {
                            Console.WriteLine(" - Project: " + p.ProjectName);
                        }
                    }
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Press Enter to return to Employees Menu...");
                    Console.ReadLine();
                }
                else if (choice == "5") break;
            }
        }

        static void ManageProjects()
        {
            using var context = new CompanyDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Projects Menu ---");
                Console.WriteLine("1. Add Project");
                Console.WriteLine("2. Edit Project");
                Console.WriteLine("3. Delete Project");
                Console.WriteLine("4. Display Projects");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()!;

                if (choice == "1")
                {
                    while (true)
                    {
                        Console.Write("Enter project name (or type 'exit' to return): ");
                        string name = Console.ReadLine()!;
                        if (name.ToLower() == "exit") break;

                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            var proj = new Project { ProjectName = name };
                            context.Projects.Add(proj);
                            context.SaveChanges();
                            Console.WriteLine("Added successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "2")
                {
                    while (true)
                    {
                        var dict = GetProjectsList(context);
                        if (dict.Count == 0) break;

                        Console.Write("Enter serial number to edit (or type 'exit' to return): ");
                        string input = Console.ReadLine()!;
                        if (input.ToLower() == "exit") break;

                        if (int.TryParse(input, out int serial) && dict.ContainsKey(serial))
                        {
                            int id = dict[serial];
                            var proj = context.Projects.Include(p => p.Employees).FirstOrDefault(p => p.ProjectId == id)!;

                            Console.WriteLine("Old Name: " + proj.ProjectName);

                            Console.WriteLine("1. Edit Name");
                            Console.WriteLine("2. Assign Employee");
                            Console.Write("Choice: ");
                            string editChoice = Console.ReadLine()!;

                            if (editChoice == "1")
                            {
                                Console.Write("Enter new name: ");
                                string newName = Console.ReadLine()!;
                                if (!string.IsNullOrEmpty(newName)) proj.ProjectName = newName;
                            }
                            else if (editChoice == "2")
                            {
                                var empDict = GetEmployeesList(context);
                                Console.Write("Enter employee serial number: ");
                                if (int.TryParse(Console.ReadLine(), out int eSerial) && empDict.ContainsKey(eSerial))
                                {
                                    var emp = context.Employees.Find(empDict[eSerial])!;
                                    if (!proj.Employees.Any(e => e.EmployeeId == emp.EmployeeId))
                                    {
                                        proj.Employees.Add(emp);
                                    }
                                }
                            }

                            context.SaveChanges();
                            Console.WriteLine("Edited successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "3")
                {
                    while (true)
                    {
                        var dict = GetProjectsList(context);
                        if (dict.Count == 0) break;

                        Console.Write("Enter serial number to delete (or type 'exit' to return): ");
                        string input = Console.ReadLine()!;
                        if (input.ToLower() == "exit") break;

                        if (int.TryParse(input, out int serial) && dict.ContainsKey(serial))
                        {
                            int id = dict[serial];
                            var proj = context.Projects.Find(id)!;
                            context.Projects.Remove(proj);
                            context.SaveChanges();
                            Console.WriteLine("Deleted successfully!");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                }
                else if (choice == "4")
                {
                    Console.Clear();
                    Console.WriteLine("--- All Projects ---");
                    var projs = context.Projects.Include(p => p.Employees).ToList();
                    foreach (var p in projs)
                    {
                        Console.WriteLine("Project: " + p.ProjectName);
                        foreach (var e in p.Employees)
                        {
                            Console.WriteLine($" - Employee: {e.FirstName} {e.LastName}");
                        }
                    }
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Press Enter to return to Projects Menu...");
                    Console.ReadLine();
                }
                else if (choice == "5") break;
            }
        }

        static Dictionary<int, int> GetDepartmentsList(CompanyDbContext context)
        {
            var dict = new Dictionary<int, int>();
            var list = context.Departments.ToList();
            if (list.Count == 0)
            {
                Console.WriteLine("No data available.");
                return dict;
            }
            int num = 1;
            foreach (var item in list)
            {
                dict.Add(num, item.DepartmentId);
                Console.WriteLine(num + ". " + item.DepartmentName);
                num++;
            }
            return dict;
        }

        static Dictionary<int, int> GetEmployeesList(CompanyDbContext context)
        {
            var dict = new Dictionary<int, int>();
            var list = context.Employees.ToList();
            if (list.Count == 0)
            {
                Console.WriteLine("No data available.");
                return dict;
            }
            int num = 1;
            foreach (var item in list)
            {
                dict.Add(num, item.EmployeeId);
                Console.WriteLine($"{num}. {item.FirstName} {item.LastName}");
                num++;
            }
            return dict;
        }

        static Dictionary<int, int> GetProjectsList(CompanyDbContext context)
        {
            var dict = new Dictionary<int, int>();
            var list = context.Projects.ToList();
            if (list.Count == 0)
            {
                Console.WriteLine("No data available.");
                return dict;
            }
            int num = 1;
            foreach (var item in list)
            {
                dict.Add(num, item.ProjectId);
                Console.WriteLine(num + ". " + item.ProjectName);
                num++;
            }
            return dict;
        }
    }
}
