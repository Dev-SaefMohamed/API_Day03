using System.Text.Json.Serialization;

namespace API_G02.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? MgrName { get; set; }

        //[JsonIgnore] // Serialization or deserialization 
        // Serilalizer options
        // .Net core 3.0 > Pkges
        public List<Employee>? Employees { get; set; }
    }
}
