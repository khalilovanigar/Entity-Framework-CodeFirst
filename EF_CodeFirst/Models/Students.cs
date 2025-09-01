using EF_CodeFirst.Enums;
using EF_CodeFirst.Models.Base;
using EF_CodeFirst.Models;
using EF_CodeFirst.Enums;
using EF_CodeFirst.Models.Base;
namespace EF_CodeFirst.Models;

public class Students : BaseEntity
{
    //public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int SchoolNumber { get; set; }
    public Gender gender { get; set; }
    public DateTime BirthDay { get; set; }
    public string PhoneNumber { get; set; }

    public List<Operations> Operations { get; set; }
}