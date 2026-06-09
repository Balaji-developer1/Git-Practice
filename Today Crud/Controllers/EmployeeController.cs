using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Today_Crud.Data;
using Today_Crud.Models;

namespace Today_Crud.Controllers
{
    public class EmployeeController:Controller
    {
        private readonly AppDbContext _Context;

        public EmployeeController(AppDbContext context)
        {
            _Context = context;
        }

        public IActionResult Index()
        {
            var employee=_Context.EmplyeeDb.ToList();
            return View (employee);
        }
     
    }
}
  
