using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class AuthorsServices
    {

        public void AddAuthor(string name, string email, string country, List<Book> books)
        {
            using (DBContext context = new DBContext())
            {
                var author = new Author
                {
                    Name = name,
                    Email = email,
                    Country = country,

                    BookList = books

                };

                context.Authors.Add(author);
                context.SaveChanges();
                Console.WriteLine("Add Successfully");
            }

        }

        public void GetAuthors()
        {
            using (DBContext context = new DBContext())
            {
                var authors = context.Authors.Include(a => a.BookList).ToList();
                foreach (var x in authors)
                {
                    Console.WriteLine($"{x.AuthorId}....{x.Name}...{x.Email}....{x.Country}");
                    foreach (var y in x.BookList)
                    {
                        Console.WriteLine($"{y.BookId}....{y.Title}...{y.Price}....{y.PublicationYear}");
                    }

                }

            }
        }



        public void  RemoveAuthor(int id)
        {
            using (DBContext context = new DBContext())
            {
                var author = context.Authors.Find(id);

                context.Authors.Remove(author);
                context.SaveChanges();
                Console.WriteLine("remove Successfully");
            }

        }

        
        public void UpdateAuthor(int id, string? name, string? email, string? country)
        {
            using (DBContext context = new DBContext())
            {
                var author = context.Authors.Find(id);

                if (author == null)
                {
                    Console.WriteLine("Author not found!");
                    return;
                }

                // Update only the fields the user entered
                if (!string.IsNullOrWhiteSpace(name))
                    author.Name = name;

                if (!string.IsNullOrWhiteSpace(email))
                    author.Email = email;

                if (!string.IsNullOrWhiteSpace(country))
                    author.Country = country;

                context.SaveChanges();
                Console.WriteLine("Updated Successfully");
            }
        }

    }
}
