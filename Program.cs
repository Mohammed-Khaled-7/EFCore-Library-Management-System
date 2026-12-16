using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using LMS.Models;

namespace LMS
{
    public class Program
    {

        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            context.Database.Migrate();

            Methods methods = new Methods(context);

            int user;

            Console.WriteLine("Note: Check SQL Server connection string before start.");
            do
            {
                Console.WriteLine("\n<============== Library Management System ==============>\n");

                Console.WriteLine("Who Are you?\n[1] Admin \t\t [2] Member \t\t [3] Exit");
                user = Methods.TakeInput(x => x >= 1 && x <= 3);
                #region Admin
                if (user == 1)
                {
                    int choice;
                    do
                    {
                        Console.WriteLine("\nWelcome Admin!\nWhat do you want to do today?\n");
                        Console.WriteLine("[1] Register a new Member");
                        Console.WriteLine("[2] Track Member activity"); // Display one member info 
                        Console.WriteLine("[3] Add a new Book");
                        Console.WriteLine("[4] Add a new Category");
                        Console.WriteLine("[5] Add a new Author");
                        Console.WriteLine("[6] Display all Members");
                        Console.WriteLine("[7] Display all Books");
                        Console.WriteLine("[8] Display all Categories");
                        Console.WriteLine("[9] Display all Authors");
                        Console.WriteLine("[10] Remove a Member");
                        Console.WriteLine("[11] Remove a Book");
                        Console.WriteLine("[12] Remove a Category"); //We also have to remove all books in this Category
                        Console.WriteLine("[13] Remove an Author"); // We also have to remove all books for this Author
                        Console.WriteLine("[14] Logout");
                        choice = Methods.TakeInput(x => x >= 1 && x <= 14);
                        Console.Clear();
                        switch (choice)
                        {
                            case 1:
                                {
                                    methods.AddNew("Member");
                                    break;
                                }
                            case 2:
                                {
                                    Console.Write("Enter Member ID: ");
                                    int id = Methods.TakeInput(x => x > 0);
                                    methods.DisplayMemberData(id);
                                    break;
                                }
                            case 3:
                                {
                                    methods.AddNew("Book");
                                    break;
                                }
                            case 4:
                                {
                                    methods.AddNew("Category");
                                    break;
                                }
                            case 5:
                                {
                                    methods.AddNew("Author");
                                    break;
                                }
                            case 6:
                                {
                                    methods.DisplayAll("Member");
                                    break;
                                }
                            case 7:
                                {
                                    methods.DisplayAll("Book");
                                    break;
                                }
                            case 8:
                                {
                                    methods.DisplayAll("Category");
                                    break;
                                }
                            case 9:
                                {
                                    methods.DisplayAll("Author");
                                    break;
                                }
                            case 10:
                                {
                                    methods.Remove("Member");
                                    break;
                                }
                            case 11:
                                {
                                    methods.Remove("Book");
                                    break;
                                }
                            case 12:
                                {
                                    methods.Remove("Category");
                                    break;
                                }
                            case 13:
                                {
                                    methods.Remove("Author");
                                    break;
                                }

                            case 14:
                                {
                                    Console.Clear();
                                    Console.WriteLine("Logining Out......");
                                    break;
                                }

                        }

                    } while (choice != 14);

                }
                #endregion

                #region Member
                else if (user == 2)
                {
                    var member = new Member();

                    Console.Write("Enter Your ID:");
                    int ID = Methods.TakeInput(x => x > 0);


                    if (context.Members.Any(m => m.Id == ID))
                    {
                        member = context.Members.First(m => m.Id == ID);

                        var diffDate = DateTime.Now.AddDays(-30);

                        bool hasUnPaidFines = context.Fines
                        .Any(f => f.Loan.MemberLoan.MemberId == ID
                        && f.Status == FineStatus.Pending
                        && f.IssuedDate <= diffDate
                        );
                        if (hasUnPaidFines)
                        {

                            member.Status = MemberStatus.Suspended;
                            context.SaveChanges();

                            Console.WriteLine("Note: Your MemberShip became Suspended due to unpaid Fine\n");
                        }
                        
                        int choice;
                        do
                        {
                            Console.WriteLine($"\n\nWelcome {member.Name}! What do you want to do today?\n");
                            Console.WriteLine("[1] Display My Info");
                            Console.WriteLine("[2] Display All Available Books");
                            Console.WriteLine("[3] Serach Book");
                            Console.WriteLine("[4] Borrow a Book");
                            Console.WriteLine("[5] Return a Book");
                            Console.WriteLine("[6] Pay a Fine");
                            Console.WriteLine("[7] Logout");

                            choice = Methods.TakeInput(x => x >= 1 && x <= 7);
                            Console.Clear();
                            switch (choice)
                            {
                                case 1:
                                    {
                                        Console.Write($"ID: {member.Id}\tName: {member.Name}\tEmail:{member.Email}\tStatus: ");
                                        Console.ForegroundColor = member.Status == MemberStatus.Active ? ConsoleColor.Green : ConsoleColor.Red;
                                        Console.Write(member.Status);
                                        Console.ForegroundColor = ConsoleColor.White;
                                        break;
                                    }
                                case 2:
                                    {
                                        methods.DisplayAvailableBooks();
                                        break;
                                    }
                                case 3:
                                    {
                                        Console.WriteLine("Search by?");
                                        Console.WriteLine("[1] Title\t\t[2] Category\t\t [3] Author");
                                        int Type = Methods.TakeInput(x => x >= 1 && x <= 3);
                                        methods.SearchBookBy(Type == 1 ? "Title" : Type == 2 ? "Category" : "Author");
                                        break;
                                    }
                                case 4:
                                    {
                                        methods.Borrow(ID);
                                        break;
                                    }
                                case 5:
                                    {

                                        methods.ReturnBook(ID);
                                        break;
                                    }
                                case 6:
                                    {

                                        methods.PayFine(ID);
                                        break;
                                    }
                                case 7:
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Logining Out........");
                                        break;
                                    }
                            }
                        } while (choice != 7);
                    }
                    else
                        Console.WriteLine("\nNot Found!");
                }

                #endregion

                else
                {
                    Console.WriteLine("\nExiting.....");
                }


            } while (user != 3);

        }


    }
}