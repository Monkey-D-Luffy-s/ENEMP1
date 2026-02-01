using ENEMP1.Models.Dto;
using ENEMP1.RepoContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ENEMP1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly IEmpRepo _empRepo;
        public EmployeeController(ILogger<EmployeeController> logger, IEmpRepo empRepo)
        {
            _logger = logger;
            _empRepo = empRepo;
        }
        // GET: EmployeeController
        public async Task<ActionResult> Index()
        {
            List<EmployeeDto> employees = await _empRepo.GetAllEmployeesAsync();
            return View(employees);
        }

        // GET: EmployeeController/Details/5
        public async Task<ActionResult> Details(string employeeId)
        {
            EmployeeDto? employee = await _empRepo.GetEmployeeByIdAsync(employeeId);
            return View(employee);
        }

        // GET: EmployeeController/Create
        public async Task<ActionResult> Create()
        {

            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(EmployeeDto employee)
        {
            try
            {
                EmployeeDto createdEmployee = await _empRepo.AddEmployeeAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Edit/5
        public async Task<ActionResult> Edit(string employeeId)
        {
            EmployeeDto? employee = await _empRepo.GetEmployeeByIdAsync(employeeId);
            return View(employee);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(EmployeeDto employee)
        {
            try
            {
                EmployeeDto? updatedEmployee = await _empRepo.UpdateEmployeeAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

       

        // Get: EmployeeController/Delete/5
        [HttpGet]
        public async Task<ActionResult> Delete(string employeeId)
        {
            try
            {
                bool isDeleted = await _empRepo.DeleteEmployeeAsync(employeeId);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
