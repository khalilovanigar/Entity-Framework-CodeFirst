using EF_CodeFirst.Models.Base;
using EF_CodeFirst.Enums;
using EF_CodeFirst.Models.Base;
using System.Reflection.Metadata;
namespace EF_CodeFirst.Models;

public class Authors : BaseEntity
{
    //public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public List<Books> Books { get; set; }

}