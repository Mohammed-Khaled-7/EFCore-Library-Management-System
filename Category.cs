using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using LMS.Models;
namespace LMS.Models;

public class Category : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
