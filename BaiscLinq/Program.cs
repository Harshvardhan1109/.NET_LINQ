using System;
using System.Collections;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace BaiscLinq
{
    class Program
    {
        #region Variables Definition
        static Int32[] numberArray = new Int32[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 1, 2, 4, 5 };
        static ArrayList arrayList = new ArrayList() { "Hello", "World", "How", "Are", "You", -1, 2, 3, 4, -0.555, 0, 7 };
        static String[] namesArray = new String[] { "Anupam", "Harshvardhan", "Bibhudutta", "Arshad", "Robert", "William", "Zee", "Zee" };
        static List<Employee> employees1 = new List<Employee>()
         {new Employee { Id = 1,DepartmentId=3, Department = "Dev", FirstName = "Harshvardhan", LastName="Sakhare", Salary = 120000,Technologies=new List<Technology>()
         {
            new Technology{ Name="C#"},
            new Technology{ Name="Angular"},
            new Technology{ Name="UX/UI"},
            new Technology{ Name="SQL"},
         }
         },
         new Employee { Id = 2,DepartmentId=3, Department = "Dev", FirstName = "Devraj",LastName="Redkar", Salary = 120000,Technologies=new List<Technology>()
         {
            new Technology{ Name="SQL"},
            new Technology{ Name="R"},
            new Technology{ Name="Oracle"},
            new Technology{ Name="C#"}
         } },
         new Employee { Id = 3,DepartmentId=5, Department = "Tester", FirstName = "Riddhi",LastName="Bonapatra", Salary = 80000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Java"},
            new Technology{ Name="Python"}
         } },
         new Employee { Id = 4,DepartmentId=1, Department = "Manager", FirstName = "Amit",LastName="Keni", Salary = 200000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Oracle"},
            new Technology{ Name="SQL"},
            new Technology{ Name="JIRA"},
            new Technology{ Name="PostGres"},
            new Technology{ Name="Java"}
         } },
         new Employee { Id = 5,DepartmentId=1, Department = "Manager", FirstName = "Alok",LastName="Alhuwalia", Salary = 200000,Technologies=new List<Technology>()
         {
            new Technology{ Name="C#"},
            new Technology{ Name="Angular"},
            new Technology{ Name="UX/UI"},
            new Technology{ Name="SQL"},
            new Technology{ Name="Java"},
            new Technology{ Name="Python"},
            new Technology{ Name="Excel"}
         } },
         new Employee { Id = 6,DepartmentId=6, Department = "Bench", FirstName = "Amit", LastName="Mishra", Salary = 20000,Technologies=new List<Technology>()
         },
          new Employee { Id = 7,DepartmentId=4, Department = "Senior Tester", FirstName = "Siddhi",LastName="Varma", Salary = 100000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Java"},
            new Technology{ Name="Python"}
         } },
         new Employee { Id = 8,DepartmentId=2, Department = "Product Manager", FirstName = "Shubham",LastName="Surya", Salary = 150000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Oracle"},
            new Technology{ Name="SQL"},
            new Technology{ Name="JIRA"},
            new Technology{ Name="PostGres"},
            new Technology{ Name="Java"}
         } },
         new Employee { Id = 9,DepartmentId=7, Department = "HR", FirstName = "Shubhna",LastName="Agarwal", Salary = 70000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Excel"},
            new Technology{ Name="Darwinbox"}
         } },
         new Employee { Id = 10,DepartmentId=7, Department = "HR", FirstName = "Disha",LastName="Rai", Salary = 70000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Excel"},
            new Technology{ Name="Darwinbox"}
         } }
         };

        static List<Employee> employees2 = new List<Employee>()
         {
         new Employee { Id = 1,DepartmentId=4, Department = "Senior Tester", FirstName = "Riddhi",LastName="Bonapatra", Salary = 100000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Java"},
            new Technology{ Name="Python"}
         } },
         new Employee { Id = 2,DepartmentId=2, Department = "Product Manager", FirstName = "Amit",LastName="Keni", Salary = 150000,Technologies=new List<Technology>()
         {
            new Technology{ Name="Oracle"},
            new Technology{ Name="SQL"},
            new Technology{ Name="JIRA"},
            new Technology{ Name="PostGres"},
            new Technology{ Name="Java"}
         } },
         new Employee { Id = 3,DepartmentId=1, Department = "Manager", FirstName = "Alok",LastName="Alhuwalia", Salary = 200000,Technologies=new List<Technology>()
         {
            new Technology{ Name="C#"},
            new Technology{ Name="Angular"},
            new Technology{ Name="UX/UI"},
            new Technology{ Name="SQL"},
            new Technology{ Name="Java"},
            new Technology{ Name="Python"},
            new Technology{ Name="Excel"}
         } },
         new Employee { Id = 4,DepartmentId=1, Department = "Manager", FirstName = "Chetan",LastName="Sharma", Salary = 190000,Technologies=new List<Technology>()
         {
            new Technology{ Name="C#"},
            new Technology{ Name="Angular"},
            new Technology{ Name="UX/UI"},
            new Technology{ Name="SQL"},
            new Technology{ Name="Java"},
            new Technology{ Name="Python"},
            new Technology{ Name="Excel"}
         } },
         new Employee { Id = 5,DepartmentId=6, Department = "Bench", FirstName = "Amit", LastName="Mishra", Salary = 20000,Technologies=new List<Technology>()
         }
         };

        static List<Department> departments = new List<Department>()
        {
            new Department{Id=1,Name="Manager"},
            new Department{Id=2,Name="Product Manager"},
            new Department{Id=3,Name="Dev"},
            new Department{Id=4,Name="Senior Tester"},
            new Department{Id=5,Name="Tester"},
            new Department{Id=6,Name="Bench"}
        };

        static List<Salary> salaries = new List<Salary>() {
        new Salary{TSalary=200000,SalaryCategory="Manager", SalaryCategoryId=1 },
        new Salary{TSalary=150000,SalaryCategory="Product Manager", SalaryCategoryId=2 },
        new Salary{TSalary=120000,SalaryCategory="Dev", SalaryCategoryId=3 },
        new Salary{TSalary=100000,SalaryCategory="Senior Tester", SalaryCategoryId=4 },
        new Salary{TSalary=80000,SalaryCategory="Tester", SalaryCategoryId=5 },
        new Salary{TSalary=70000,SalaryCategory="HR", SalaryCategoryId=6 },
        new Salary{TSalary=20000,SalaryCategory="Bench", SalaryCategoryId=7 }
        };        
        #endregion

        static void Main(string[] args)
        {            
            //***** BASIC LINQ PRATICES *****//
            #region Select()

            Console.WriteLine("Linq: Select() Statement");

            StatementSpacing();

            var number_Select = numberArray.AsQueryable().Select(x => x).ToList();
            foreach (int val in number_Select)
            {
                Console.WriteLine(val);
            }

            var object_Select = employees1.AsQueryable().Select(x => new { Name = x.FirstName, Department = x.Department }).ToList();

            StatementSpacing();

            foreach (var val in object_Select)
            {
                Console.WriteLine($"Name: {val.Name} and Department: {val.Department}");
            }
            LinqSpacing();
            #endregion

            #region SelectMany()
            Console.WriteLine("Linq: SelectMany() Statement");

            Console.WriteLine("NOTE: 1. Does not work with Number Array");
            Console.WriteLine("      2. Does not work take into consideration blank Lists");
            StatementSpacing();


            var names_SelectMany = namesArray.SelectMany(x => x).ToList();
            foreach (var val in names_SelectMany)
            {
                Console.WriteLine("Ascii Value: " + Convert.ToInt32(val) + " and String Value: " + val);
            }

            var object_SelectMany = employees1.SelectMany(x => x.Technologies).ToList();

            StatementSpacing();

            foreach (var val in object_SelectMany)
            {
                Console.WriteLine($"Technologies: {val.Name}");
            }
            LinqSpacing();
            #endregion

            #region Where()
            Console.WriteLine("Linq: Where() Statement");

            StatementSpacing();

            var mumbers_Where = numberArray.Where(x => x > 5).ToList();
            foreach (var val in mumbers_Where)
            {
                Console.WriteLine("Numbers: " + val);
            }

            StatementSpacing();

            var names_Where = namesArray.Where(x => x.Length <= 5).ToList();
            foreach (var val in names_Where)
            {
                Console.WriteLine("Names: " + val);
            }

            var object_Where = employees1.Where(x => x.Salary <= 100000 || x.Salary > 180000);

            StatementSpacing();

            foreach (var val in object_Where)
            {
                Console.WriteLine($"Names: {val.FirstName}");
            }
            LinqSpacing();
            #endregion

            #region OfType<T>()
            Console.WriteLine("Linq: OfType<T>() Statement");
            Console.WriteLine("NOTE: 1. Does not take in any Predicate");
            StatementSpacing();

            var arrayList_OfTypeString = arrayList.OfType<String>().ToList();
            foreach (var val in arrayList_OfTypeString)
            {
                Console.WriteLine("String Values: " + val);
            }

            StatementSpacing();

            var arrayList_OfTypeInt32 = arrayList.OfType<Int32>().ToList();
            foreach (var val in arrayList_OfTypeInt32)
            {
                Console.WriteLine("Intergers: " + val);
            }

            StatementSpacing();

            var arrayList_OfTypeDouble = arrayList.OfType<Double>().ToList();
            foreach (var val in arrayList_OfTypeDouble)
            {
                Console.WriteLine("Double: " + val);
            }

            LinqSpacing();
            #endregion

            #region Sorting Linqs: OrderBy, OrederByDescending(), ThenBy() and ThenBy Descending()
            Console.WriteLine("Sorting Linqs: OrderBy(), OrderByDescending(), ThenBy() and ThenBy Descending() Statement");
            Console.WriteLine("NOTE: 1. The latest sorting command of OrderBy() / OrderByDescending() in the Statement takes the precedence always, also over ThenBy() / ThenByDescending()");
            Console.WriteLine("      2. You can write OrderBy and OrderByDescending both in one Linq Statement");
            Console.WriteLine("      3. ThenBy() and ThenByDescending() only makes sense if one of the values in OrderBy/OrderByDescending output is the same");
            
            StatementSpacing();

            var employees1_Sorting = employees1.
                OrderBy(x => x.FirstName).
                ThenBy(x => x.LastName);


            foreach (var val in employees1_Sorting)
            {
                Console.WriteLine($"FirstName: {val.FirstName}, Last Name: {val.LastName}, Salary:{val.Salary} and " +
                    $"Department: {val.Department}");
            }


            LinqSpacing();
            #endregion

            #region Quantifier Linqs: All() // RETRUNS BOOL VALUE

            Console.WriteLine("Quantifier Linq: All() Statement");

            StatementSpacing();

            var number_All = numberArray.All(x => x > 0);
            Console.WriteLine(number_All);

            StatementSpacing();

            var name_All = namesArray.All(x => x.Length >= 5);
            Console.WriteLine(name_All);

            StatementSpacing();

            var object_All = employees1.AsQueryable().Where(x => x.Department != "Bench").All(x => x.Technologies.Count > 0);

            Console.WriteLine(object_All);
            LinqSpacing();

            #endregion

            #region Quantifier Linqs: Any()

            Console.WriteLine("Quantifier Linq: Any() Statement");

            StatementSpacing();

            var number_Any = numberArray.Any(x => x > 10 && x < 9);
            Console.WriteLine(number_All);

            StatementSpacing();

            var name_Any = namesArray.Any(x => x.Length >= 12 && x != "Harshvardhan");
            Console.WriteLine(name_Any);

            StatementSpacing();

            var object_Any = employees1.AsQueryable().Any(x => x.Technologies.Count == 0);

            Console.WriteLine(object_Any);
            LinqSpacing();

            #endregion

            #region Quantifier Linqs: Contains()

            Console.WriteLine("Quantifier Linq: Contains() Statement");
            Console.WriteLine("NOTE: 1. Does not have any predicate");
            StatementSpacing();

            var number_Contains = numberArray.Contains(10);
            Console.WriteLine(number_Contains);

            StatementSpacing();

            var name_Contains = namesArray.Contains("Harshvaardhan");
            Console.WriteLine(name_Contains);

            StatementSpacing();

            var object_Contains = employees1[0].Technologies[0].Name.Contains("Python");

            Console.WriteLine(object_Contains);
            LinqSpacing();

            #endregion

            #region Set Operations Linqs: Distinct()

            Console.WriteLine("Set Operations Linq: Distinct() Statement");
            Console.WriteLine("NOTE: 1. Does not have any predicate");
            Console.WriteLine("      2. ArrayList is not supported in Distinct");
            StatementSpacing();

            var number_Distinct = numberArray.Distinct();
            foreach (var val in number_Distinct)
            {
                Console.WriteLine(val);
            }
            StatementSpacing();

            var name_Distinct = namesArray.Distinct();
            foreach (var val in name_Distinct)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var object_Distinct = employees1.Select(x => new { Name = x.FirstName }).Distinct().ToList();

            foreach (var val in object_Distinct)
            {
                Console.WriteLine(val.Name);
            }
            LinqSpacing();

            #endregion

            #region *** Data Sources  for  Set Operations ***
            String[] dataSource1 = new String[] { "A", "B", "C", "D", "G", "H", "I" };
            String[] dataSource2 = new String[] { "A", "C", "D", "E", "X", "Y", "Z" };
            #endregion

            #region Set Operations Linqs: Except()
            Console.WriteLine("Set Operations Linq: Except() Statement");
            Console.WriteLine("NOTE: 1. Get everything from Datasource 1 and which is not common in Datasource 2");
            StatementSpacing();

            var dataSource_Except = dataSource1.Except(dataSource2);

            foreach (var val in dataSource_Except)
            {
                Console.WriteLine(val);
            }
            LinqSpacing();

            #endregion

            #region Set Operations Linqs: Intersect()
            Console.WriteLine("Set Operations Linq: Intersect() Statement");
            Console.WriteLine("NOTE: 1. Get common values from Datasource 1 and Datasource 2");
            StatementSpacing();

            var dataSource_Intersect = dataSource1.Intersect(dataSource2);

            foreach (var val in dataSource_Intersect)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var object_Intersect = employees1.
                Select(x => new { Dept = x.Department, Name = x.FirstName }).
                Intersect(employees2.Select(x => new { Dept = x.Department, Name = x.FirstName }));

            foreach (var val in object_Intersect)
            {
                Console.WriteLine($"Department: {val.Dept} and Name: {val.Name}");
            }

            LinqSpacing();

            #endregion

            #region Set Operations Linqs: Union()
            Console.WriteLine("Set Operations Linq: Union() Statement");
            Console.WriteLine("NOTE: 1. Gets union from Datasource 1 and Datasource 2, and REMOVES THE DUPLICATES");
            StatementSpacing();

            var dataSource_Union = dataSource1.Union(dataSource2);

            foreach (var val in dataSource_Union)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var object_Union = employees1.
                Select(x => new { Dept = x.Department, Name = x.FirstName }).
                Union(employees2.Select(x => new { Dept = x.Department, Name = x.FirstName }));

            foreach (var val in object_Union)
            {
                Console.WriteLine($"Department: {val.Dept} and Name: {val.Name}");
            }

            LinqSpacing();

            #endregion

            #region Partitioning Operations Linqs: Take(), can be used with WHERE() LINQ
            Console.WriteLine("Partitioning Operations Linq: Take() Statement");
            Console.WriteLine("NOTE: 1. Takes the number of values from the given input and based on the filters");

            StatementSpacing();

            var number_Take = numberArray.Where(x => x > 5).Take(5).ToList();
            foreach (int val in number_Take)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var names_Take = namesArray.Where(x => x.Length > 5).Take(5).ToList();
            foreach (string val in names_Take)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var object_Take = employees1.AsQueryable().Where(x => x.Salary > 100000).Take(10).ToList();

            foreach (var val in object_Take)
            {
                Console.WriteLine($"Name: {val.FirstName} and Department: {val.Department}");
            }
            LinqSpacing();

            #endregion

            #region Partitioning Operations Linqs: TakeWhile()
            Console.WriteLine("Partitioning Operations Linq: TakeWhile() Statement");
            Console.WriteLine("NOTE: 1. Takes the values until the TakeWhile() condition is satisfied and then stops. Where() condition keeps on checking the entire array even if the condition fails");

            StatementSpacing();
            Console.WriteLine("Take While (x=>x<=5)");
            var number_TakeWhile = numberArray.TakeWhile(x => x <= 5).ToList();
            foreach (int val in number_TakeWhile)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            Console.WriteLine("Where (x=>x<=5)");
            var number_Where = numberArray.Where(x => x <= 5).ToList();
            foreach (int val in number_Where)
            {
                Console.WriteLine(val);
            }


            LinqSpacing();

            #endregion

            #region Partitioning Operations Linqs: Skip()
            Console.WriteLine("Partitioning Operations Linq: Skip() Statement");
            Console.WriteLine("NOTE: 1. Skip the number of values from the given input and based on the filters");

            StatementSpacing();

            var number_Skip = numberArray.Skip(2).ToList();
            foreach (int val in number_Skip)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var names_Skip = namesArray.Where(x => x.Length > 3).Skip(2).ToList();
            foreach (string val in names_Skip)
            {
                Console.WriteLine(val);
            }

            LinqSpacing();

            #endregion

            #region Partitioning Operations Linqs: SkipWhile()
            Console.WriteLine("Partitioning Operations Linq: SkipWhile() Statement");
            Console.WriteLine("NOTE: 1. Skip the values until the SkipWhile condition is satisfied and loops through the entire array");

            StatementSpacing();
            var number_SkipWhile = numberArray.SkipWhile(x => x < 5).ToList();
            foreach (int val in number_SkipWhile)
            {
                Console.WriteLine(val);
            }

            StatementSpacing();

            var number_SkipWhile2 = numberArray.Where(x => x <= 5).SkipWhile(x => x < 2).ToList();
            foreach (int val in number_SkipWhile2)
            {
                Console.WriteLine(val);
            }


            LinqSpacing();

            #endregion

            #region PAGING: USING SKIP() & TAKE()
            Console.WriteLine("PAGING USING SKIP() & TAKE()");
            StatementSpacing();
            Console.WriteLine("Where : 'n' is Total number of records per page.");
            Console.WriteLine("Where : 't' is Total number of pages.");
            StatementSpacing();
            Console.WriteLine("FORMULAS: 1. Index Approach : skip(index * n).take(n)");
            Console.WriteLine("          2. Page Approach : skip((pageNumber - 1)* n).take(n)");

            LinqSpacing();

            #endregion

            #region JOINS: Inner Join. Instead of == we make use of equals.
            Console.WriteLine("Linq: Inner Join");
            StatementSpacing();

            var employeesDept_InnerJoin = (from emp in employees1
                                           join dept in departments
                                           on emp.DepartmentId equals dept.Id
                                           join sal in salaries
                                           on emp.Salary equals sal.TSalary
                                           select new
                                           {
                                               Name = emp.FirstName,
                                               EmpId = emp.Id,
                                               Department_ = dept.Name,
                                               Salary = sal.TSalary,
                                               SalaryCategory = sal.SalaryCategory
                                           }).ToList();
            foreach (var value in employeesDept_InnerJoin)
            {
                Console.WriteLine($"Employee Id: {value.EmpId}, Name:{value.Name}, Department: {value.Department_}, " +
                    $"Salary: {value.Salary} and Salary Category: {value.SalaryCategory}");
            }

            LinqSpacing();

            #endregion

            #region JOINS: Group Join
            Console.WriteLine("Linq: GroupJoin");
            StatementSpacing();
            Console.WriteLine("NOTE: 1. The difference between Inner and Group Join is the keyword 'into'");
            StatementSpacing();


            var employeesDept_GroupJoin = (from dept in departments
                                           join emp in employees1
                                           on dept.Id equals emp.DepartmentId
                                           into empDept
                                           select new
                                           {
                                               dept,
                                               empDept
                                           }).ToList();
            foreach (var value in employeesDept_GroupJoin)
            {
                Console.WriteLine($"Department Id: {value.dept.Id} Department Name: {value.dept.Name} MaxSalary: {value.empDept.Max(x => x.Salary)}");
                Console.WriteLine("===================================================================" + Environment.NewLine);
                foreach (var empDetails in value.empDept)
                {
                    Console.WriteLine(empDetails.FirstName,empDetails);
                }
                Console.WriteLine(Environment.NewLine);
            }

            LinqSpacing();

            #endregion

            #region JOINS: Left Join/Left Outter Join
            Console.WriteLine("Linq: Left/Left Outter Join");
            StatementSpacing();
            Console.WriteLine("NOTE: 1. The Left and Left Outter Join are the same thing!");
            Console.WriteLine("      2. Also, The difference between Inner and Group Join is the keyword 'into'");
            StatementSpacing();


            var employeesDept_LeftJoin = (from emp in employees1
                                          join dept in departments
                                          on emp.DepartmentId equals dept.Id
                                          into empDept
                                          from eD in empDept.DefaultIfEmpty()
                                          select new
                                          {
                                              EmployeeName = emp.FirstName + " " + emp.LastName,
                                              Department = eD != null ? eD.Name : "NA" // This check is added to prevent null exception
                                          }).ToList();
            foreach (var value in employeesDept_LeftJoin)
            {
                Console.WriteLine($"Employee Name: {value.EmployeeName} and Department Name: {value.Department}");
            }

            LinqSpacing();

            #endregion

            #region GROUPBY()
            Console.WriteLine("Linq: GroupBy()");
            StatementSpacing();

            var employeesDept_GroupBy = employees2.
                GroupBy(x => x.Department).OrderBy(x => x.Key);

            foreach (var value in employeesDept_GroupBy)
            {
                Console.WriteLine($"Department: {value.Key} and MaxSalary: {value.Max(x => x.Salary)}");
            }

            LinqSpacing();

            #endregion

            Console.ReadLine();
        }

        static void StatementSpacing()
        {
            Console.WriteLine(Environment.NewLine);
        }

        static void LinqSpacing()
        {
            Console.WriteLine(Environment.NewLine + "=========================================================" + Environment.NewLine);
        }
    }

    class Employee
    {
        public Int32 Id { get; set; }
        public String FirstName { get; set; }
        public String LastName { get; set; }
        public Int32 Salary { get; set; }
        public Int32 DepartmentId { get; set; }
        public String Department { get; set; }
        public List<Technology> Technologies { get; set; }
    }


    class Technology
    {
        public String Name { get; set; }
    }

    class Department
    {
        public Int32 Id { get; set; }
        public String Name { get; set; }

    }

    class Salary
    {
        public Int32 TSalary { get; set; }
        public String SalaryCategory { get; set; }
        public Int32 SalaryCategoryId { get; set; }

    }
}