using System.Diagnostics.Metrics;
using BLL.Services;
using DAL.Entities;

namespace LibraryManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("Select Option to Proceed");
                Console.WriteLine(@"
1. To Add Author
2. To Get Author
3. To Delete Author
4. update Author
5. Exit
");
                string userChoice = Console.ReadLine();
                if (userChoice == "1")
                {
                    AddAuthor();
                }
                else if (userChoice == "2")
                {
                    GetAuthors();
                }
                else if (userChoice == "3")
                {
                    RemoveAuthor();
                }
                else if (userChoice == "4")
                {
                    updateAuthor();
                }
                else if (userChoice == "5")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Invalid input");
                }



            }
        }
       //mai() end
        static  void AddAuthor()
        {
            AuthorsServices authorService = new AuthorsServices();

            Console.WriteLine("Enter Author Name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Author Email:");
            string email = Console.ReadLine();

            Console.WriteLine("Enter Author Country:");
            string country = Console.ReadLine();

           
            Console.WriteLine("How much book you want to Add");
            int count = int.Parse(Console.ReadLine());
            List<Book> books = new List<Book>();

            for (int i=1;i<=count;i++)
            {

                Console.WriteLine("Add books detail{i}");
                Console.WriteLine("Enter Book Title:");
                string title = Console.ReadLine();

                Console.WriteLine("Enter Book Price:");
                int price = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter publication date:");
                int publication = int.Parse(Console.ReadLine());

                books.Add(new Book
                {
                    Title =title,
                    Price=price,
                    PublicationYear=publication

                });

            }



            authorService.AddAuthor(name, email, country,books);

        }

        static void GetAuthors()
        {
            AuthorsServices authorsservices = new AuthorsServices();
            authorsservices.GetAuthors();
        }
         
        static void RemoveAuthor()
        {
            Console.WriteLine("enter Author Id You Want to Delete");
            int id = int.Parse(Console.ReadLine());
            AuthorsServices authorservices = new AuthorsServices();
            authorservices.RemoveAuthor(id);
        
        }

        static void updateAuthor()
        {
            AuthorsServices authorsservices = new AuthorsServices();
           

            Console.WriteLine("Please Enter ID to Update Author");
            int id = int.Parse(Console.ReadLine());

            string? name = null;
            string? email = null;
            string? country = null;
           
           

           
          
            bool updateRunning = true;
            while (updateRunning)
            {
                Console.WriteLine("choose option what you want to update");

                Console.WriteLine(@"
                                        1. Name
                                        2. Email
                                        3. Country
                                        4. exit
                                        ");
                Console.WriteLine("Enter your choice here"); 
                string userChoice = Console.ReadLine();
                if (userChoice == "1")
                {
                    Console.WriteLine("Please Enter New Name");
                    name = Console.ReadLine();
                }
                else if (userChoice == "2")
                {
                 Console.WriteLine("Please Enter New Email");
                 email = Console.ReadLine();
                         }
                else if (userChoice == "3")
                {
                    Console.WriteLine("Please Enter New Country Name");
                    country = Console.ReadLine();
                   

                }
                else if (userChoice == "4")
                {
                    updateRunning = false;

                }
                else
                {
                    Console.WriteLine("invalid input id");
                }

               
            }

            authorsservices.UpdateAuthor(id, name, email, country);
        }
        //end line
    }
}




