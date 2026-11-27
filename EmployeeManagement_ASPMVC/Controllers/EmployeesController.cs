using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement_ASPMVC.Data;
using EmployeeManagement_ASPMVC.Models.Entity;

namespace EmployeeManagement_ASPMVC.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        // Constructor Injection
        public EmployeesController(ApplicationDbContext context)
        {
            dbcontext = context;
        }

        // 1. Add Employee View
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 2. Add Employee Button Click Event
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.id = Guid.NewGuid();

                dbcontext.Employees.Add(employee);

                await dbcontext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // 3. READ - Display all employees
        public async Task<IActionResult> Index()
        {
            var employees = await dbcontext.Employees.ToListAsync();

            return View(employees);
        }

        // 4. DELETE - Delete an employee
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var employee = await dbcontext.Employees.FindAsync(id);

            if (employee != null)
            {
                dbcontext.Employees.Remove(employee);
                await dbcontext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // 5. UPDATE - Edit an employee
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var employee = await dbcontext.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // 6. UPDATE - Save edited employee
        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, Employee employee)
        {
            if (id != employee.id)
                return NotFound();

            if (ModelState.IsValid)
            {
                dbcontext.Employees.Update(employee);

                await dbcontext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }
    }
}
