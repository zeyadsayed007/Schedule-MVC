using Diamond.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using University.Models;

namespace University.Controllers
{
    public class StudentsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext ();

        //public string GreetVisitor()
        //{
        //    return "Welcome to Helwan University!";
        //}
        //public string CalculateAge(string name, int birthYear)
        //{
        //    return $"Hi, {name}. You are {DateTime.Now.Year - birthYear}year old";
        //}

        [HttpGet]
        public IActionResult GetIndexView(string? search)
        {
            ViewBag.CurrentSearch = search;

            if (string.IsNullOrEmpty(search) == true)
            {
                return View("Index", context.students.ToList());
            }
            else
            {
                return View("Index", context.students.Where(e => e.FullName.Contains(search) ||
                                                               e.Department.Contains(search)).ToList());
            }
        }

        [HttpGet]
        public IActionResult Index() 
        {
            return View(context.students.ToList());
        }
        [HttpGet]
        public IActionResult GetDetailsView(int id)
        {
            Student student = context.students.Include(s => s.Subject).FirstOrDefault(s =>s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View("Details", student);
        }
        [HttpGet]
        public IActionResult Details(int id) 
        {
            Student student = context.students.Include(s => s.Subject).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpGet]
        public IActionResult GetCreateView()
        {
            ViewBag.AllSubjects = new SelectList(context.Subjects,"Id","Description");
            context.Subjects.ToList();
            return View("Create");
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AllSubjects = new SelectList(context.Subjects, "Id", "Description");
            return View();
        }
        [HttpPost]
        public IActionResult AddNew(Student student)
        {
            if (student.DateOfBirth.AddYears(18) > DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError(nameof(student.DateOfBirth),
                                            "Illegal Hiring Age (Under 18 years old)");
            }
            if (ModelState.IsValid == true)
            {
                context.students.Add(student);
                context.SaveChanges();
                return RedirectToAction(nameof(GetIndexView));
            }
            else
            {
                ViewBag.AllSubjects = new SelectList(context.Subjects, "Id", "Description");
                return View("Create", student);
            }
         }
        [HttpGet]

        public IActionResult GetEditView(int id)
        {
            Student student = context.students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            ViewBag.AllSubjects = new SelectList(context.Subjects, "Id", "Description");
            return View("Edit", student);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student student = context.students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            ViewBag.AllSubjects = new SelectList(context.Subjects, "Id", "Description");
            return View(student);
        }
        [HttpPost]
        public IActionResult EditCurrent(Student student)
        {
            if (student.DateOfBirth.AddYears(18) > DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError(nameof(student.DateOfBirth),
                                            "Illegal Hiring Age (Under 18 years old)");

            }
            if (ModelState.IsValid == true)
            {
                context.students.Update(student);
                context.SaveChanges();
                return RedirectToAction(nameof(GetIndexView));
            }
            else
            {
                ViewBag.AllSubjects = new SelectList(context.Subjects, "Id", "Description");
                return View("Edit",student);
            }
        }
        [HttpGet]
        public IActionResult GetDeleteView(int id)
        {
            Student student = context.students.Include(s => s.Subject).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View("Delete", student);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student student = context.students.Include(s => s.Subject).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult DeleteCurrent(int id)
        {
            Student student = context.students.Include(s => s.Subject).FirstOrDefault(s => s.Id == id);
            context.students.Remove(student);
            context.SaveChanges();
            return RedirectToAction(nameof(GetIndexView));
        }






        //    public IActionResult Index()

        //        ApplicationDbContext context = new ApplicationDbContext();

        //    [HttpGet]
        //    public IActionResult GetIndexView(string? search)
        //    {
        //        ViewBag.CurrentSearch = search;

        //        if (string.IsNullOrEmpty(search) == true)
        //        {
        //            return View("Index", context.Employee.ToList());
        //        }
        //        else
        //        {
        //            return View("Index", context.Employee.Where(e => e.FullName.Contains(search) ||
        //                                                           e.Position.Contains(search)).ToList());
        //        }
        //    }
        //    [HttpGet]
        //    public IActionResult Index()
        //    {
        //        return View(context.Employee.ToList());
        //    }
        //    [HttpGet]
        //    public IActionResult GetDetailsView(int id)
        //    {
        //        Employee emp = context.Employee.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
        //        if (emp == null)
        //            return NotFound();
        //        return View("Details", emp);
        //    }
        //    [HttpGet]
        //    public IActionResult Details(int id)
        //    {
        //        Employee emp = context.Employee.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
        //        if (emp == null)
        //            return NotFound();
        //        return View(emp);
        //    }
        //    [HttpGet]
        //    public IActionResult GetCreateView()
        //    {
        //        ViewBag.AllDepartments = new SelectList(context.Departments, "Id", "Description");
        //        return View("Create");
        //    }
        //    [HttpGet]
        //    public IActionResult Create()
        //    {
        //        ViewBag.AllDepartments = new SelectList(context.Departments, "Id", "Description");
        //        return View();
        //    }
        //    [HttpPost]
        //    public IActionResult AddNew(Employee employee)
        //    {
        //        //DateTime currentDateTIme = DateTime.Now;
        //        //DateOnly currentOnly = new DateOnly(currentDateTIme.Year, currentDateTIme.Month, currentDateTIme.Day);


        //        if (employee.DateOfBirth.AddYears(18) > DateOnly.FromDateTime(DateTime.Now))
        //        {
        //            ModelState.AddModelError(nameof(employee.DateOfBirth),
        //                                        "Illegal Hiring Age (Under 18 years old)");

        //        }

        //        if (ModelState.IsValid == true)
        //        {
        //            context.Employee.Add(employee);
        //            context.SaveChanges();
        //            return RedirectToAction(nameof(GetIndexView));
        //        }
        //        else
        //        {
        //            ViewBag.AllDepartments = new SelectList(context.Departments, "Id", "Description");
        //            return View("Create", employee);
        //        }
        //    }
        //    [HttpGet]
        //    public IActionResult GetEditView(int id)
        //    {
        //        Employee emp = context.Employee.FirstOrDefault(e => e.Id == id);

        //        if (emp == null) return NotFound();
        //        ViewBag.AllDepartments = new SelectList(context.Departments, "Id", "Description");
        //        return View("Edit", emp);
        //    }
        //    [HttpGet]
        //    public IActionResult Edit(int id)
        //    {
        //        Employee emp = context.Employee.FirstOrDefault(e => e.Id == id);

        //        if (emp == null) return NotFound();
        //        ViewBag.AllDepartments = new SelectList(context.Departments, "Id", "Description");
        //        return View(emp);
        //    }

        //    [HttpGet]
        //    public IActionResult GetDeleteView(int id)
        //    {
        //        Employee emp = context.Employee.Include(e => e.Department).FirstOrDefault(e => e.Id == id);

        //        if (emp == null) return NotFound();
        //        return View("Delete", emp);
        //    }
        //    [HttpGet]
        //    public IActionResult Delete(int id)
        //    {
        //        Employee emp = context.Employee.Include(e => e.Department).FirstOrDefault(e => e.Id == id);

        //        if (emp == null) return NotFound();
        //        return View(emp);
        //    }
        //    [HttpPost]
        //    public IActionResult DeleteCurrent(int id)
        //    {
        //        Employee employee = context.Employee.FirstOrDefault(x => x.Id == id);
        //        context.Employee.Remove(employee);
        //        context.SaveChanges();
        //        return RedirectToAction(nameof(GetIndexView));
        //    }

        //    [HttpPost]
        //    public IActionResult EditCurrent(Employee employee)
        //    {
        //        //DateTime currentDateTIme = DateTime.Now;
        //        //DateOnly currentOnly = new DateOnly(currentDateTIme.Year, currentDateTIme.Month, currentDateTIme.Day);
        //        if (employee.DateOfBirth.AddYears(18) > DateOnly.FromDateTime(DateTime.Now))
        //        {
        //            ModelState.AddModelError(nameof(employee.DateOfBirth),
        //                                        "Illegal Hiring Age (Under 18 years old)");

        //        }

        //        if (ModelState.IsValid == true)
        //        {
        //            context.Employee.Update(employee);
        //            context.SaveChanges();
        //            return RedirectToAction(nameof(GetIndexView));
        //        }
        //        else
        //        {
        //            ViewBag.AllDepartments = new SelectList(context.Departments, "Id", "Description");
        //            return View("Edit", employee);
        //        }
        //    }

    }
}
