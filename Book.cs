using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using LMS.Models;
namespace LMS.Models;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int PublicationYear { get; set; }

    public int AvailableCopies { get; set; }

    public int TotalCopies { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}


