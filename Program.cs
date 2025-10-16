using System;
using System.Diagnostics;

namespace assignment_11
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1.Create a struct called Book
            //This struct should represent a simple book with:
            //o Title(string)
            //o Author(string)
            //o Price(double)
            //Tasks:
            //o Ask the user to enter details for 3 books(title, author, price).
            //o Store them in an array or List of Book.


            //List<Book> books = new List<Book>(3);
            //Console.WriteLine("Enter details for 3 book.");

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Book {i + 1}:");
            //    Console.Write("Title: ");
            //    string title = Console.ReadLine();
            //    Console.Write("Author: ");
            //    string author = Console.ReadLine();
            //    Console.Write("Price: ");
            //    double price= Convert.ToDouble(Console.ReadLine());

            //    Book book = new Book(title, author, price);
            //    books.Add(book);
            //}


            // o Display all book titles and the average price of the books.

            //double averagePrice = 0;
            //foreach (var item in books)
            //{
            //    Console.WriteLine($"Book Title:{item.title}");
            //    averagePrice += item.price;
            //}
            //Console.WriteLine($"Average Price of the books: {averagePrice / books.Count}");



//4.Main Program Requirements
//o Create an array or List of 3 members with different membership types.


            //List<Member> members = new List<Member>
            //{
            //    new Member(1, "glal", MemberShipType.Regular, new DateTime(2022, 1, 15)),
            //    new Member(2, "goda", MemberShipType.Premium, new DateTime(2021, 6, 10)),
            //    new Member(3, "ali", MemberShipType.VIP, new DateTime(2020, 3, 5))
            //};

//o Display all members.

            //members.ForEach(member => Console.WriteLine(member.ToString()));

//o Display only the names of members who have VIP membership.

            //Console.Write("VIP Members:");
            //foreach (var member in members)
            //{
            //    if (member.memberShip == MemberShipType.VIP)
            //    {
            //        Console.WriteLine(member.name);
            //    }
            //}


        }
    }
}
