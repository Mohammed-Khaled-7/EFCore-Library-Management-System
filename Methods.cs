using System;
using System.Collections.Generic;
using System.Text;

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

        public void DisplayAll(string Type) // retive(select) data from Data Base
        {
            if (Type == "Member")
            {
                /*
                 Method implemintation
                 */

            }
            else if (Type == "Book")
            {

            }
            else if (Type == "Category")
            {

            }
            else if (Type == "Author")
            {

            }
            else
            {
                Console.WriteLine("\nInvalid Type\n");
            }
        }
        public void DisplayMemberData(int id)
        {
            /*
            search for the member
            if found: display its data
            else cw(not found)
             */
        }
        public void AddNew(string Type) // Inserting data in data base using _context
        {
            bool added = false;
            if (Type == "Member")
            {
                /*
                 Method implemintation
                 */

                added = true;
            }
            else if (Type == "Book")
            {



                added = true;
            }
            else if (Type == "Category")
            {



                added = true;
            }
            else if (Type == "Author")
            {



                added = true;
            }
            else
            {
                Console.WriteLine("\nInvalid Type\n");
            }
            Console.ForegroundColor = added ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(added ? "Adding Succeded" : "Adding failed");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void Remove(string Type) // Don`t Forget to check before removing 
        {
            bool removed = false;
            Console.Write($"Enter The {Type} ID:");
            int id = TakeInput(x => x > 0);
            if (Type == "Member")
            {
                /*
                 Method implemintation
                 */


                removed = true;
            }
            else if (Type == "Book")
            {


                removed = true;
            }
            else if (Type == "Category")
            {


                removed = true;
            }
            else if (Type == "Author")
            {


                removed = true;
            }
            else
            {
                Console.WriteLine("\nInvalid Type\n");
            }
            Console.ForegroundColor = removed ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(removed ? "Removing Succeded" : "Removing failed");
            Console.ForegroundColor = ConsoleColor.White;
        }
        #endregion

        #region Member Methods
        public void SearchBookBy(string Type)
        {
            /*
            - A method that display Books (rows) which have the same title, category, author
            - Method must dipslay books id as user can use them in borrow or return
             */

            if (Type == "Title")
            {

            }
            else if (Type == "Category")
            {

            }
            else if (Type == "Author")
            {

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid Choice");
                Console.ForegroundColor = ConsoleColor.White;

            }
        }

        public void Borrow(int id)
        {
            // Implemintaion
        }
        public void ReturnBook(int id)
        {
            // Implemintaion
        }

        public void PayFine(int id)
        {
            /*Calculates fine and display it to the member
             if the member payed then change the status to "Paid"
             */

        }
        #endregion
    }
}
