using EF_CodeFirst.Models.Base;
using EF_CodeFirst.Models;
using EF_CodeFirst.Enums;
using EF_CodeFirst.Models.Base;
namespace EF_CodeFirst.Models;

public class Books : BaseEntity
{
    //public int Id { get; set; }
    public string Name { get; set; }
    public int PageCount { get; set; }


    public int AuthorId { get; set; }
    public Authors Author { get; set; }

    public int BookTypeId { get; set; }
    public BookTypes BookType { get; set; }

    public List<Operations> Operations { get; set; }
}