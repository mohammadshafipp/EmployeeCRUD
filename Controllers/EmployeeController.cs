using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeeCRUD.Data;
using EmployeeCRUD.Models;

namespace EmployeeCRUD.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Fixed department list for employees
        private readonly List<string> FixedDepartments = new List<string>
        {
            "Software Development",
            "Quality Assurance",
            "Human Resources",
            "Technical Support",
            "Cyber Security"
        };

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get filtered employee details
        public async Task<IActionResult> Index(string searchString)
        {
            // Get search string from search box
            ViewData["CurrentFilter"] = searchString;
            List<Employee> employees;

            // Only filter if searchString has a value
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                employees = await _context.Employees.Where(e => EF.Functions.Like(e.Name, $"%{searchString}%")).ToListAsync();
            }
            // Get all employees if searchString is empty or null
            else
            {
                employees = await _context.Employees.ToListAsync();
            }

            return View(employees);
        }

        // Get Employee Details by id
        public async Task<IActionResult> Details(int? id)
        {
            // Validation for make sure Id is exist
            if (id == null) return NotFound();

            // Finding the employee details
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // Get a new employee create view
        public IActionResult Create()
        {
            // Appending the Department into combobox
            ViewData["Departments"] = new SelectList(FixedDepartments);
            return View();
        }

        // Create a new employee with validation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            // Checking the Email uniqueness from DB
            if (await _context.Employees.AnyAsync(e => e.Email == employee.Email))
            {
                ModelState.AddModelError("Email", "This email address is already in use.");
            }

            // Checking model valiation
            if (!ModelState.IsValid)
            {
                ViewData["Departments"] = new SelectList(FixedDepartments, employee.Department);
                return View(employee);
            }

            // Saving and redirecting to Index page
            _context.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Get employee details by id for edit view
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // Finding employee details by Id
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            // Appending matching option in department combobox
            ViewData["Departments"] = new SelectList(FixedDepartments, employee.Department);
            return View(employee);
        }

        // Updating existing employee details
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.Id) return NotFound();

            // Checking the Email & Id uniqueness from DB
            if (await _context.Employees.AnyAsync(e => e.Email == employee.Email && e.Id != employee.Id))
            {
                ModelState.AddModelError("Email", "This email address is already in use.");
            }

            // Checking model validation
            if (!ModelState.IsValid)
            {
                ViewData["Departments"] = new SelectList(FixedDepartments, employee.Department);
                return View(employee);
            }

            // Updating employee details with the concurrency validation
            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.Id == employee.Id)) return NotFound();
                throw;
            }

            // Redirecting to Index page
            return RedirectToAction(nameof(Index));
        }

        // Get employee details by id for delete view 
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // Deleting employee details by id
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Finding matching employee by Id
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
                _context.Employees.Remove(employee);

            // Saving the changes and redirecting to Index page
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}