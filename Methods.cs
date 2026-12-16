using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using LMS.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS
{
    public class Methods
    {
        public AppDbContext context { get; set; }
        public Methods(AppDbContext Context)
        {
            context = Context;
        }
        public static int TakeInput(Predicate<int> condition)
        {
            bool valid;
            int x;
            do
            {
                valid = int.TryParse(Console.ReadLine(), out x);
                if (!valid || !condition(x))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Input");
                    Console.ForegroundColor = ConsoleColor.White;

                }
            } while (!valid || !condition(x));
            return x;
        }
        #region Admin Methods 

        public void DisplayAll(string Type) // retive(select) data from Data Base // Done
        {
            if (Type == "Member")
            {

                var members = context.Members.ToList();

                if (members.Count == 0)
                {
                    Console.WriteLine("No Members Found.");
                }
                else
                {
                    foreach (var member in members)
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine($"ID: {member.Id}");
                        Console.WriteLine($"Name: {member.Name}");
                        Console.WriteLine($"Email: {member.Email}");
                        Console.WriteLine($"Phone: {member.PhoneNumber}");
                        Console.WriteLine($"Address: {member.Address}");
                        Console.WriteLine($"Membership Date: {member.MembershipDate}");
                        Console.WriteLine($"Status: {member.Status}");
                    }
                }


            }
            else if (Type == "Book")
            {

                var books = context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Category)
                    .ToList();

                if (books.Count == 0)
                {
                    Console.WriteLine("No Books Found.");
                }
                else
                {
                    foreach (var book in books)
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine($"ID: {book.Id}");
                        Console.WriteLine($"Title: {book.Title}");
                        Console.WriteLine($"Price: {book.Price}");
                        Console.WriteLine($"Publication Year: {book.PublicationYear}");
                        Console.WriteLine($"Available Copies: {book.AvailableCopies}");
                        Console.WriteLine($"Total Copies: {book.TotalCopies}");
                        Console.WriteLine($"Author: {book.Author.FirstName} {book.Author.LastName}");
                        Console.WriteLine($"Category: {book.Category.Title}");
                    }
                }

            }
            else if (Type == "Category")
            {

                var categories = context.Categories.ToList();

                if (categories.Count == 0)
                {
                    Console.WriteLine("No Categories Found.");
                }
                else
                {
                    foreach (var category in categories)
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine($"ID: {category.Id}");
                        Console.WriteLine($"Title: {category.Title}");
                        Console.WriteLine($"Description: {category.Description}");
                    }
                }

            }
            else if (Type == "Author")
            {

                var authors = context.Authors.ToList();

                if (authors.Count == 0)
                {
                    Console.WriteLine("No Authors Found.");
                }
                else
                {
                    foreach (var author in authors)
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine($"ID: {author.Id}");
                        Console.WriteLine($"Name: {author.FirstName} {author.LastName}");
                        Console.WriteLine($"Date Of Birth: {author.DateOfBirth}");
                    }
                }

            }
            else
            {
                Console.WriteLine("\nInvalid Type\n");
            }
        }

        public void DisplayAvailableBooks()
        {
            var query = context.Books.Where(b => b.AvailableCopies > 0);

            if (query.Count() == 0)
            {
                Console.WriteLine("\n There isn't Available Books to Borrow");
                return;
            }

            var books = query.Select(b => new
            {
                b.Id,
                b.Title,
                b.Price,
                b.AvailableCopies,
                authorName = b.Author.FirstName + " " + b.Author.LastName,
                categoryTitle = b.Category.Title

            });
            foreach (var book in books)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"Book ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.authorName}");
                Console.WriteLine($"Category: {book.categoryTitle}");
                Console.WriteLine($"Price: {book.Price}");
                Console.WriteLine($"Available Copies: {book.AvailableCopies}");
            }


        }
        public void DisplayMemberData(int id)// Done
        {

            var member = context.Members.FirstOrDefault(m => m.Id == id);

            if (member == null)
            {
                Console.WriteLine("Member Not Found.");
            }
            else
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"ID: {member.Id}");
                Console.WriteLine($"Name: {member.Name}");
                Console.WriteLine($"Email: {member.Email}");
                Console.WriteLine($"Phone: {member.PhoneNumber}");
                Console.WriteLine($"Address: {member.Address}");
                Console.WriteLine($"Membership Date: {member.MembershipDate}");
                Console.WriteLine($"Status: {member.Status}");
            }

        }
        public void AddNew(string Type)// Done
        {
            bool added = false;
            if (Type == "Member")
            {
                string name;
                do
                {
                    Console.Write("Enter Member Name: ");
                    name = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(name) || name.Length > 50)
                    {
                        Console.WriteLine("Name is required and must not exceed 50 characters.");
                    }

                } while (string.IsNullOrWhiteSpace(name) || name.Length > 50);

                string email;

                do
                {
                    Console.Write("Enter Member Email: ");
                    email = Console.ReadLine() ?? "";

                    if (!new EmailAddressAttribute().IsValid(email) || email.Length > 100)
                    {
                        Console.WriteLine("Invalid Email. Please enter a valid email.");
                    }

                } while (!new EmailAddressAttribute().IsValid(email) || email.Length > 100);

                string phone;

                do
                {
                    Console.Write("Enter Member Phone Number: ");
                    phone = Console.ReadLine() ?? "";

                    if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^01[0125][0-9]{8}$"))
                    {
                        Console.WriteLine("Invalid Phone Number. Example: 01012345678");
                    }

                } while (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^01[0125][0-9]{8}$"));

                string address;

                do
                {
                    Console.Write("Enter Member Address: ");
                    address = Console.ReadLine() ?? "";

                    if (address.Length > 100)
                    {
                        Console.WriteLine("Address must not exceed 100 characters.");
                    }

                } while (address.Length > 100);

                var member = new Member
                {
                    Name = name,
                    Email = email,
                    PhoneNumber = phone,
                    Address = address
                };

                context.Members.Add(member);
                context.SaveChanges();

                added = true;
            }
            else if (Type == "Book")
            {

                string title;

                do
                {
                    Console.Write("Enter Book Title: ");
                    title = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(title) || title.Length > 50)
                        Console.WriteLine("Title is required and must not exceed 50 characters.");

                } while (string.IsNullOrWhiteSpace(title) || title.Length > 50);


                decimal price;

                do
                {
                    Console.Write("Enter Book Price: ");

                    if (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
                    {
                        Console.WriteLine("Price must be a valid positive number.");
                        price = 0;
                    }

                } while (price <= 0);


                int publicationYear;

                do
                {
                    Console.Write("Enter Publication Year: ");
                    publicationYear = TakeInput(x => x > 0);

                    if (publicationYear > DateTime.Now.Year || publicationYear < 1950)
                        Console.WriteLine("Publication Year cannot be in the future or Before 1950.");

                } while (publicationYear > DateTime.Now.Year || publicationYear < 1950);



                Console.Write("Enter Total Copies: ");
                int totalCopies = TakeInput(x => x > 0);



                int availableCopies;

                do
                {
                    Console.Write("Enter Available Copies: ");
                    availableCopies = TakeInput(x => x >= 0);

                    if (availableCopies > totalCopies)
                        Console.WriteLine("Available Copies cannot exceed Total Copies.");

                } while (availableCopies > totalCopies);



                Console.WriteLine("\nAvailable Authors:");
                DisplayAll("Author");

                int authorId;

                do
                {
                    Console.Write("\nEnter Author ID: ");
                    authorId = TakeInput(x => x > 0);

                    if (!context.Authors.Any(a => a.Id == authorId))
                        Console.WriteLine("Author not found. Please enter an existing Author ID.");

                } while (!context.Authors.Any(a => a.Id == authorId));



                Console.WriteLine("\nAvailable Categories:");
                DisplayAll("Category");

                int categoryId;

                do
                {
                    Console.Write("Enter Category ID: ");
                    categoryId = TakeInput(x => x > 0);

                    if (!context.Categories.Any(c => c.Id == categoryId))
                        Console.WriteLine("Category not found. Please enter an existing Category ID.");

                } while (!context.Categories.Any(c => c.Id == categoryId));



                var book = new Book
                {
                    Title = title,
                    Price = price,
                    PublicationYear = publicationYear,
                    TotalCopies = totalCopies,
                    AvailableCopies = availableCopies,
                    AuthorId = authorId,
                    CategoryId = categoryId
                };

                context.Books.Add(book);
                context.SaveChanges();



                added = true;
            }
            else if (Type == "Category")
            {

                string title;

                do
                {
                    Console.Write("Enter Category Title: ");
                    title = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(title) || title.Length > 50)
                    {
                        Console.WriteLine("Title is required and must not exceed 50 characters.");
                    }

                } while (string.IsNullOrWhiteSpace(title) || title.Length > 50);



                string description;

                do
                {
                    Console.Write("Enter Category Description: ");
                    description = Console.ReadLine() ?? "";

                    if (description.Length > 100)
                    {
                        Console.WriteLine("Description must not exceed 100 characters.");
                    }

                } while (description.Length > 100);



                var category = new Category
                {
                    Title = title,
                    Description = description
                };

                context.Categories.Add(category);
                context.SaveChanges();

                added = true;
            }

            else if (Type == "Author")
            {
                string firstName;
                do
                {
                    Console.Write("Enter Author First Name: ");
                    firstName = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 20)
                        Console.WriteLine("First Name is required and must not exceed 20 characters.");

                } while (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 20);


                string lastName;
                do
                {
                    Console.Write("Enter Author Last Name: ");
                    lastName = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 20)
                        Console.WriteLine("Last Name is required and must not exceed 20 characters.");

                } while (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 20);


                DateOnly dateOfBirth;

                do
                {
                    Console.Write("Enter Date Of Birth (yyyy-MM-dd): ");
                    string date = Console.ReadLine() ?? "";

                    if (!DateOnly.TryParseExact(
                        date,
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out dateOfBirth) || dateOfBirth > DateOnly.FromDateTime(DateTime.Today))
                    {
                        Console.WriteLine("Invalid Date Of Birth.");
                        dateOfBirth = DateOnly.MaxValue;
                    }

                } while (dateOfBirth == DateOnly.MaxValue);


                var author = new Author
                {
                    FirstName = firstName,
                    LastName = lastName,
                    DateOfBirth = dateOfBirth
                };

                context.Authors.Add(author);
                context.SaveChanges();

                added = true;
            }


            else
            {
                Console.WriteLine("\nInvalid Type\n");
            }
            Console.ForegroundColor = added ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(added ? "\nAdding Succeeded" : "\nAdding failed");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void Remove(string Type) //Done
        {
            bool removed = false;
            Console.Write($"Enter The {Type} ID:");
            int id = TakeInput(x => x > 0);

            if (Type == "Member")//Done
            {
                var member = context.Members
                    .FirstOrDefault(m => m.Id == id);

                if (member == null)
                {
                    Console.WriteLine("Member Not Found.");
                }
                else
                {
                    bool hasLoans = context.MemberLoans
                        .Any(ml => ml.MemberId == id);

                    if (hasLoans)
                    {
                        var LoansCount = context.MemberLoans.Count(x => x.MemberId == member.Id);
                        Console.WriteLine($"This member has {LoansCount} loans, Removing this member will remove its loans,Are you Sure?");
                        Console.WriteLine("1. Yes / 2.No");
                        int choice = TakeInput(x => x >= 1 && x <= 2);
                        if (choice == 1)
                        {
                            var thisMemberLoans = context.Loans.Where(x => x.MemberLoan.MemberId == member.Id);

                            foreach (var loan in thisMemberLoans)
                            {
                                context.Remove(loan);
                            }
                            context.Members.Remove(member);
                            context.SaveChanges();
                            removed = true;
                        }

                    }
                    else
                    {
                        context.Members.Remove(member);
                        context.SaveChanges();

                        removed = true;
                    }
                }
            }

            else if (Type == "Book")//Done
            {
                var book = context.Books
                    .FirstOrDefault(b => b.Id == id);

                if (book == null)
                {
                    Console.WriteLine("Book Not Found.");
                }
                else
                {
                    bool hasLoans = context.MemberLoans
                        .Any(ml => ml.BookId == id);

                    if (hasLoans)
                    {
                        Console.WriteLine("Cannot remove this Book because it has Loan records.");
                    }
                    else
                    {
                        context.Books.Remove(book);
                        context.SaveChanges();

                        removed = true;
                    }
                }
            }

            else if (Type == "Category")//Done
            {
                var category = context.Categories
                    .FirstOrDefault(c => c.Id == id);

                if (category == null)
                {
                    Console.WriteLine("Category Not Found.");
                }
                else
                {
                    bool hasBooks = context.Books
                        .Any(b => b.CategoryId == id);

                    if (hasBooks)
                    {
                        Console.WriteLine("Cannot remove this Category because it has Books.");
                    }
                    else
                    {
                        context.Categories.Remove(category);
                        context.SaveChanges();

                        removed = true;
                    }
                }
            }

            else if (Type == "Author")
            {
                var author = context.Authors
                    .FirstOrDefault(a => a.Id == id);

                if (author == null)
                {
                    Console.WriteLine("Author Not Found.");
                }
                else
                {
                    bool hasBooks = context.Books
                        .Any(b => b.AuthorId == id);

                    if (hasBooks)
                    {
                        Console.WriteLine("Cannot remove this Author because they have Books.");
                    }
                    else
                    {
                        context.Authors.Remove(author);
                        context.SaveChanges();

                        removed = true;
                    }
                }
            }

            else
            {
                Console.WriteLine("\nInvalid Type\n");
            }
            Console.ForegroundColor = removed ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(removed ? "\nRemoving Succeeded" : "\nRemoving failed");
            Console.ForegroundColor = ConsoleColor.White;
        }
        #endregion

        #region Member Methods
        public void SearchBookBy(string Type)// Done
        {

            //IQueryable<Book> query = context.Books
            //    .AsNoTracking()
            //    .Include(b => b.Author)
            //    .Include(b => b.Category);

            var query = context.Books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Price,
                b.AvailableCopies,
                authorName = b.Author.FirstName + " " + b.Author.LastName,
                categoryTitle = b.Category.Title
            });


            if (Type == "Title")
            {
                Console.Write("Enter Book Title: ");
                string title = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine("Search value cannot be empty.");
                    return;
                }

                query = query.Where(b => b.Title.Contains(title));
            }
            else if (Type == "Category")
            {
                Console.Write("Enter Category Title: ");
                string category = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(category))
                {
                    Console.WriteLine("Search value cannot be empty.");
                    return;
                }

                query = query.Where(b => b.categoryTitle.Contains(category));
            }
            else if (Type == "Author")
            {
                Console.Write("Enter Author Name: ");
                string author = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(author))
                {
                    Console.WriteLine("Search value cannot be empty.");
                    return;
                }

                query = query.Where(b => b.authorName.Contains(author));
            }
            else
            {
                Console.WriteLine("Invalid Search Type.");
                return;
            }

            var books = query.ToList();

            if (books.Count == 0)
            {
                Console.WriteLine("No Books Found.");
                return;
            }

            foreach (var book in books)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"Book ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.authorName}");
                Console.WriteLine($"Category: {book.categoryTitle}");
                Console.WriteLine($"Price: {book.Price}");
                Console.WriteLine($"Available Copies: {book.AvailableCopies}");
            }

        }

        public void Borrow(int ID) // Done
        {

            var member = context.Members
                .FirstOrDefault(m => m.Id == ID);

            if (member == null)
            {
                Console.WriteLine("Member Not Found.");
                return;
            }

            if (member.Status != MemberStatus.Active)
            {
                Console.WriteLine("Your Membership is not Active.");
                return;
            }

            Console.Write("Enter Book ID: ");
            int bookId = TakeInput(x => x > 0);

            var book = context.Books
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null)
            {
                Console.WriteLine("Book Not Found.");
                return;
            }

            if (book.AvailableCopies <= 0)
            {
                Console.WriteLine("No Available Copies.");
                return;
            }
            bool isBorrowed = context.MemberLoans.Any(ml => ml.BookId == bookId && ml.MemberId == ID && ml.ReturnDate == null);

            if (isBorrowed)
            {
                Console.WriteLine("You have borrowed this Book and haven't returned it yet");
                return;
            }

            var Loan = new Loan
            {
                LoanDate = DateTime.Now,
                Status = LoanStatus.Borrowed
            };
            context.Loans.Add(Loan);
            context.SaveChanges();



            var memberLoan = new MemberLoan
            {
                MemberId = ID,
                BookId = bookId,
                DueDate = DateTime.Now.AddDays(14),
                LoanId = Loan.Id
            };
            context.MemberLoans.Add(memberLoan);

            book.AvailableCopies--;
            context.SaveChanges();



            Console.WriteLine("Book Borrowed Successfully!");
            Console.WriteLine($"Due Date: {memberLoan.DueDate:d}");
        }

        public void ReturnBook(int id) // Done
        {


            var member = context.Members
                .FirstOrDefault(m => m.Id == id);

            if (member == null)
            {
                Console.WriteLine("Member Not Found.");
                return;
            }

            Console.Write("Enter Book ID: ");
            int bookId = TakeInput(x => x > 0);

            var book = context.Books
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null)
            {
                Console.WriteLine("Book Not Found.");
                return;
            }

            var memberloan = context.MemberLoans.FirstOrDefault(ml => ml.MemberId == id && ml.BookId == bookId);


            if (memberloan == null)
            {
                Console.WriteLine("You don't have an active loan for this book.");
                return;
            }

            memberloan.ReturnDate = DateTime.Now;

            Loan? loan = context.Loans.FirstOrDefault(l => l.Id == memberloan.LoanId);

            loan.Status = LoanStatus.Returned;

            book.AvailableCopies++;

            if (memberloan.ReturnDate.Value.Date > memberloan.DueDate.Date)
            {
                int lateDays = (memberloan.ReturnDate.Value.Date - memberloan.DueDate.Date).Days;

                decimal fineAmount = lateDays * 0.1m * book.Price;

                Fine fine = new Fine
                {
                    Amount = fineAmount,
                    LoanId = loan.Id,
                    Status = FineStatus.Pending
                };

                context.Fines.Add(fine);

                Console.WriteLine($"You returned the book {lateDays} day(s) late.");
                Console.WriteLine($"Your fine is: {fineAmount} EGP");
                Console.WriteLine("Note: if the fine still unpaid for 30 days, membership will be susbended");
            }

            context.SaveChanges();

            Console.WriteLine("Book Returned Successfully!");
        }


        public void PayFine(int id) //Done
        {
            
            List<Fine> fines = context.Fines
                .Where(f => f.Loan.MemberLoan.MemberId == id && f.Status == FineStatus.Pending)
                .Include(f => f.Loan)
                .ThenInclude(l => l.MemberLoan)
                .ThenInclude(ml => ml.Book)
                .ToList();
               

            if (fines.Count == 0)
            {
                Console.WriteLine("You don't have any pending fines.");
                return;
            }


            Console.WriteLine("Your Pending Fines:");

            for (int i = 0; i < fines.Count; i++)
            {
                Console.WriteLine(
                    $"Fine ID: {fines[i].Id} | Book: {fines[i].Loan.MemberLoan.Book.Title} | Amount: {fines[i].Amount} EGP");
            }

            Console.Write("Enter Fine ID to pay: ");
            int fineId = TakeInput(x => x > 0);

            var selectedFine = fines.FirstOrDefault(f => f.Id == fineId);

            if (selectedFine == null)
            {
                Console.WriteLine("Invalid Fine ID.");
                return;
            }

            selectedFine.Status = FineStatus.Paid;
            selectedFine.PaidDate = DateTime.Now;

            context.SaveChanges();

            Console.WriteLine("Fine Paid Successfully!");
            bool stillHaveFines = context.Fines.Any(f => f.Loan.MemberLoan.MemberId == id && f.Status == FineStatus.Pending);
            if (!stillHaveFines && context.Members.First(m => m.Id == id).Status == MemberStatus.Suspended)
            {
                Console.WriteLine("\nAll Fines are paid!\nYour MemberShip is now Active.");
                context.Members.First(m => m.Id == id).Status = MemberStatus.Active;
                context.SaveChanges();
            }
        }
        #endregion
    }
}
