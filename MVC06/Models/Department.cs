namespace MVC06.Models
{
    public class Department
    {

        public class Department1
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public List<Partial_View_Employee> Employees { get; set; }
        }
    }
}
