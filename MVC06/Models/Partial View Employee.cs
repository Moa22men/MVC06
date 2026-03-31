namespace MVC06.Models
{
    #region Create Model Partial_View

    public class Partial_View_Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }

        public int DepartmentId { get; set; }
        public Department Department1 { get; set; }
    }

    #endregion

}
