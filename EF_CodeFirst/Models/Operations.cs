using EF_CodeFirst.Models.Base;
using EF_CodeFirst.Enums;
using EF_CodeFirst.Models.Base;
namespace EF_CodeFirst.Models;

public class Operations : BaseEntity
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // FK
    public int StudentId { get; set; }
    public Students Student { get; set; }

    public int BookId { get; set; }
    public Books Book { get; set; }

}