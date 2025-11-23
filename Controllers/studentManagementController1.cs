using CreateOparation.Data;
using CreateOparation.DataModel;
using CreateOparation.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace CreateOparation.Controllers
{
    public class studentManagementController1 : Controller
    {
        private readonly ApplicationDbContext _dbcontext;

        public studentManagementController1(ApplicationDbContext dbcontext)
        {

            _dbcontext = dbcontext;
        }
        [HttpGet]
        public IActionResult Create()

        {
            //  studentManagement/Create

            return View();
        }
        [HttpPost]
        public IActionResult Create(StudentViewModel viewmodel)

        {

            if (viewmodel == null)
            {
                ModelState.AddModelError("", "Invalid From Submission");
                return View(viewmodel);
            }

            if (string.IsNullOrWhiteSpace(viewmodel.Name))
                ModelState.AddModelError("Name", "Name is required");

            if (string.IsNullOrWhiteSpace(viewmodel.Email))
                ModelState.AddModelError("Email", "Email is required");

            if (string.IsNullOrWhiteSpace(viewmodel.Gender))
                ModelState.AddModelError("Gender", "Gender is required");

            if (string.IsNullOrWhiteSpace(viewmodel.PhoneNumber))
                ModelState.AddModelError("PhoneNumber", "PhoneNumber is required");

            if (viewmodel.DOB == default)
                ModelState.AddModelError("DOB", "DOB is required");


            if (ModelState.IsValid)
            {



                var dataModel = new Student();

                dataModel.Name = viewmodel.Name;
                dataModel.RollNumber = viewmodel.RollNumber;
                dataModel.Gender = viewmodel.Gender;
                dataModel.PhoneNumber = viewmodel.PhoneNumber;
                dataModel.DOB = viewmodel.DOB;
                dataModel.Email = viewmodel.Email;


                _dbcontext.Students.Add(dataModel);
                _dbcontext.SaveChanges();

            }



            return View(viewmodel);
        }


        [HttpGet]
        public IActionResult StudentList()
        {

            var dataList = _dbcontext.Students
                .Select(x => new StudentViewModel
                {
                    StudentId = x.StudentId,
                    Name = x.Name,
                    Gender = x.Gender,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    DOB = x.DOB,
                    RollNumber = x.RollNumber,
                    AdmissionDate = x.AdmissionDate

                })

                .ToList();


            return View(dataList);
        }

        [HttpPost]
        public IActionResult StudentDelete(int id)
        {
            if (id == 0)
            
                return Json("Student not valid");
                var checkdata = _dbcontext.Students
                .Where(x => x.StudentId == id)
                .FirstOrDefault();
            if(checkdata!=null)
            {
                _dbcontext.Remove(checkdata);
                _dbcontext.SaveChanges();
                return Ok();
            }



            return BadRequest();
        }

        [HttpGet]
        public IActionResult StudentDetails(int id)
        {
            var data= _dbcontext.Students
                .Where(x=>x.StudentId == id)
                .Select(x=> new StudentViewModel{

                StudentId = x.StudentId,
                    Name = x.Name,
                    Gender = x.Gender,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    DOB = x.DOB,
                    RollNumber = x.RollNumber,
                    AdmissionDate = x.AdmissionDate
            }).FirstOrDefault();
                 
            if(data==null)
                return NotFound(); 
              
        return View(data);

        }

    }
}
