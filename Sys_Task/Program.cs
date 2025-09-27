using Microsoft.Data.SqlClient;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Sys_Task.Models;
using System;
using System.Data.Common;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

class Program
{
    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }


////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


    static bool IsPalindrome(int number)
    {
        int original = number;
        int reversed = 0;

        while (number > 0)
        {
            int digit = number % 10;
            reversed = reversed * 10 + digit;
            number /= 10;
        }

        return original == reversed;
    }

///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


    static void Main(string[] args) {



        #region  Task 1

        //1. int qebul eden funskiya yazin, Cutolub olmadigini geriye qaytarsin

        //int n = int.Parse(Console.ReadLine());

        //if (IsEven(n))
        //{
        //     Console.WriteLine("Number is even");
        //}

        //else
        //{
        //    Console.WriteLine("Number is not even");
        //}


        #endregion


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        #region  Task 2

        // 2. Ededin polindrom olmasini yoxlayan funksiya


        //Console.Write("Enter number: ");
        //int n = int.Parse(Console.ReadLine());

        //if (IsPalindrome(n))
        //    Console.WriteLine($"Number is palindrome");
        //else
        //    Console.WriteLine($"Number is not palindrome");


        #endregion


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        #region  Task 3

        // 3. Library DB-den Authorlari geri qaytaran Funksiya yazin Task ile


        //        using (var context = new LibraryContext())
        //        {
        //            foreach (var author in context.Authors)
        //            {
        //                Console.WriteLine(@$"
        //Author's Name: {author.FirstName}        
        //Author's LastName: {author.LastName}");
        //            }
        //        }


        #endregion


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        #region  Task 4

        //4. Library DB-de Authorlari Firstname-i deyisdirmek ucun Funksiya yazin  


        //using var context = new LibraryContext();

        //Console.Write("Enter author ID: ");
        //int id = int.Parse(Console.ReadLine());

        //Console.Write("Enter new FirstName: ");
        //string newName = Console.ReadLine();

        //var author = context.Authors.FirstOrDefault(a => a.Id == id);

        //if (author != null)
        //{
        //    author.FirstName = newName;
        //    context.SaveChanges();

        //    Console.WriteLine($"New Name: {author.FirstName} {author.LastName}");
        //}
        //else
        //{
        //    Console.WriteLine("This id not found,try again");
        //}

        //Console.ReadKey();


        #endregion


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        #region  Task 5

        // 6. Library DB-den Books ve Categoriyalari geri qaytaran funskiya yazin


//        using var context = new LibraryContext();

//        var booksWithCategories = context.Books
//            .Include(b => b.IdCategoryNavigation)  
//            .ToList();

//        foreach (var book in booksWithCategories)
//        {
//            Console.WriteLine(@$"
//Book: {book.Name}  
//Category: {book.IdCategoryNavigation.Name}");
//        }

//        Console.ReadKey();


        #endregion




    }
}


