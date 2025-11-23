using System.ComponentModel.DataAnnotations;

namespace CreateOparation.DataModel
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = default!;
        public string Email { get; set; } = null!; 
     
        public string? PhoneNumber { get; set; }

        public DateTime DOB { get; set; }
        public int RollNumber { get; set; }

        public DateTime AdmissionDate { get; set; }= DateTime.Now;



    }
}
