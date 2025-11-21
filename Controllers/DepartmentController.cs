using API_G02.Data.DbContexts;
using API_G02.DTOs;
using API_G02.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_G02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly SocietyDbContext context;

        public DepartmentController(SocietyDbContext context)
        {
            this.context = context;
        }

        // Req(Route)
        // Logic
        // Res(Body + SC)

        // helper method

        // GetAll
        // C# > Json (Serialization)
        // System.text.Json
        // Auto 
        // How ?
        // Issues ?

        // by default 
        // EF not load any NP

        // Loading >> Explicit

        [HttpGet]
        // /api/Department   httpGet
        public IActionResult GetAll()
        {
            List<Department> Depts = context.Departments.Include(D => D.Employees).ToList();
            return Ok(Depts); // 200
        }
        
        // static segment  >>  p a c >> Versioning 
        // Practices when using static segments - Versioning >> self

        [HttpGet("Count")]
        // /api/Department/Count   httpGet
        public IActionResult GetDeptDetails()
        {
            // Req(Route)
            // Logic 
            // Mapping : Resource - Destination - Map
            List<Department> Depts = context.Departments.Include(D => D.Employees).ToList();
            List<DeptWithEmpCountDTO> DeptEmps = new List<DeptWithEmpCountDTO>();
            foreach (var item in Depts)
            {
                DeptWithEmpCountDTO DeptEmp = new DeptWithEmpCountDTO()
                {
                    DeptName = item.Name,
                    DeptEmpCount = item.Employees.Count()
                };
                DeptEmps.Add(DeptEmp);
            }
            // Res (Logic+StatusCode)
            return Ok(DeptEmps);
        }

        // GetByID
        [HttpGet("{id:int}")]
        // /api/Department/id   httpGet
        public IActionResult GetById(int id)
        {
            Department Dept = context.Departments.FirstOrDefault(D => D.Id == id);
            if (Dept != null)
            {
                return Ok(Dept); // 200
            }
            return NotFound();
        }
        // GetByName
        [HttpGet("{Name:alpha}")]
        // /api/Department/Name   httpGet
        public IActionResult GetByName(string Name)
        {
            Department Dept = context.Departments.FirstOrDefault(D => D.Name == Name);
            if (Dept != null)
            {
                return Ok(Dept); // 200
            }
            return NotFound();
        }
        // Add 
        // Json > C# > Deserialization
        // /Api/Department    httpPost
        [HttpPost]
        public IActionResult Add(Department Dept)
        {
            // Req
            // Logic
            context.Add(Dept);
            context.SaveChanges();
            // Res : URL , obj itself
            // return Created();
            return CreatedAtAction(nameof(GetById), new { id = Dept.Id }, Dept);
        }
        // Update
        // /api/Department/id    httpPut
        [HttpPut("{id}")]
        public IActionResult Update(int id, Department NewDept)
        {
            // Req
            // Logic
            Department OldDept = context.Departments.FirstOrDefault(d => d.Id == id);
            if (OldDept != null)
            {
                OldDept.Name = NewDept.Name;
                OldDept.MgrName = NewDept.MgrName;
                context.SaveChanges();
                return NoContent(); // 204  NoBody
            }
            return NotFound();
        }
        // Delete
        // /api/department   httpDelete
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            // Req
            // logic
            Department Dept = context.Departments.FirstOrDefault(D => D.Id == id);
            if (Dept != null)
            {
                context.Remove(Dept);
                context.SaveChanges();
                // Res 
                return NoContent();
            }
            return NotFound();
        }
    }
}
