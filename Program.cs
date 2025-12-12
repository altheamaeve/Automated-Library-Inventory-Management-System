using ALIMS___Final_Project;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static ALIMS_Final_Project.Navigation;
using static System.Console;
using static System.Reflection.Metadata.BlobBuilder;

namespace ALIMS_Final_Project
{

    internal class Navigation
    {
        private string currentUsername = "";  
        public void Start()
        {
            Title = "ALIMS - Online Library";
            RunLogin();
        }
        public static class UserData
        {
            public static string UserFilePath = "users.txt";
            public static List<UserAccount> Users = new List<UserAccount>();

            public static string CurrentUsername { get; set; } = "";

            public static void LoadUsers()
            {
                Users.Clear();
                if (!File.Exists(UserFilePath))
                {
                    File.Create(UserFilePath).Close();
                    return;
                }

                string[] lines = File.ReadAllLines(UserFilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length >= 3)
                    {
                        Users.Add(new UserAccount
                        {
                            Username = parts[0].Trim(),
                            Password = parts[1].Trim(), 
                            UserType = parts[2].Trim()
                        });
                    }
                }
            }

            public static void SaveUsers()
            {
                List<string> lines = new List<string>();
                foreach (var user in Users)
                {
                    lines.Add($"{user.Username},{user.Password},{user.UserType}");
                }
                File.WriteAllLines(UserFilePath, lines);
            }

            public static bool ValidateUser(string username, string password)
            {
                return Users.Any(u => u.Username == username && u.Password == password);
            }

            public static string GetUserType(string username)
            {
                var user = Users.FirstOrDefault(u => u.Username == username);
                return user?.UserType ?? "";
            }
        }

        public class UserAccount
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string UserType { get; set; } 
        }
        private void RunLogin()
        {
            while (true)
            {
                string[] options = { "Sign Up", "Log In", "Exit" };
                UserOptions loginMenu = new UserOptions("Welcome to ALIMS:", options);
                int choice = loginMenu.Run();

                if (choice == 0) ShowSignUp();
                else if (choice == 1)
                {
                    if (PerformLogin()) return; 
                }
                else if (choice == 2) Exit();
            }
        }

        private void ShowSignUp()
        {
            Clear();
            UserOptions.title();
            Console.WriteLine("=== CREATE NEW ACCOUNT ===");

            Console.Write("Enter username: ");
            string username = Console.ReadLine().Trim();

            if (UserData.Users.Any(u => u.Username == username))
            {
                Console.WriteLine("Username already exists!");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter password: ");           
            string password = ReadPassword();           

            string[] types = { "Librarian", "Patron" };
            UserOptions typeMenu = new UserOptions("Select user type:", types);
            string userType = types[typeMenu.Run()];

            UserData.Users.Add(new UserAccount
            {
                Username = username,
                Password = password,
                UserType = userType
            });
            UserData.SaveUsers();

            Console.WriteLine($"Account '{username}' created as {userType}!");
            Console.Write("\nPress any key...");
            Console.ReadKey();
        }

        private static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo keyInfo;

            do
            {
                keyInfo = Console.ReadKey(true);
                                
                if (keyInfo.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b"); 
                }
                
                else if (keyInfo.Key != ConsoleKey.Enter)
                {
                    password += keyInfo.KeyChar;
                    Console.Write("*"); 
                }
            } while (keyInfo.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }

        private bool PerformLogin()
        {
            Clear();
            UserOptions.title();
            Console.WriteLine("=== LOG IN ===");

            Console.Write("Enter username: ");
            string username = Console.ReadLine().Trim();

            Console.Write("Enter password: ");
            string password = ReadPassword();

            if (UserData.ValidateUser(username, password))
            {
                UserData.CurrentUsername = username;
                string userType = UserData.GetUserType(username);
                Console.WriteLine($"Welcome, {username}! ({userType})");

                if (userType == "Librarian")
                {
                    LibrarianStart();
                    return true;
                }
                else if (userType == "Patron")
                {
                    PatronStart();
                    return true;
                }
            }
            else
            {
                Console.WriteLine("Invalid username or password!");
            }

            Console.Write("\nPress any key...");
            Console.ReadKey();
            return false;
        }



        private void LibrarianStart()
        {
            Librarian librarian = new Librarian();  

            while (true)  
            {
                string[] options = { "Search Book", "Display Books", "View Book Details", "All Borrowed Books", "Add Book", "Remove Book", "Edit Book", "Exit" };
                UserOptions menu = new UserOptions($"===LIBRARIAN MENU===\nWelcome, {UserData.CurrentUsername}!\n ", options);
                int choice = menu.Run();


                if (choice == 0) librarian.SearchBooks();
                else if (choice == 1) librarian.DisplayBooks();
                else if (choice == 2) librarian.BookDetails();
                else if (choice == 3) librarian.AllBorrowedBooks();
                else if (choice == 4) librarian.AddBook();
                else if (choice == 5) librarian.RemoveBook();
                else if (choice == 6) librarian.EditBook();
                else if (choice == 7)
                {
                    Console.WriteLine("Switch user type? (y/n): ");
                    string answer = Console.ReadLine().Trim().ToLower();
                    if (answer == "y")
                    {
                        RunLogin();
                    }
                    else
                    {
                        Exit();
                    }
                }
            }
        }

        private void PatronStart()
        {
            Patron patron = new Patron();  

            while (true)  
            {
                string[] options = { "Search Book", "Display Books", "View Book Details", "Borrow Book", "My Borrowed Books", "Return Book", "Exit" };
                UserOptions menu = new UserOptions($"===PATRON MENU===\nWelcome, {UserData.CurrentUsername}!\n", options);
                int choice = menu.Run();

                if (choice == 0) patron.SearchBooks();
                else if (choice == 1) patron.DisplayBooks();
                else if (choice == 2) patron.BookDetails();
                else if (choice == 3) patron.BorrowBook();
                else if (choice == 4) patron.MyBorrowedBooks(); 
                else if (choice == 5) patron.ReturnBook();
                else if (choice == 6)
                {
                    Console.WriteLine("Switch user type? (y/n): ");
                    string answer = Console.ReadLine().Trim().ToLower();
                    if (answer == "y")
                    {
                        RunLogin();
                    }
                    else
                    {
                        Exit();
                    }
                }
            }
        }


        private void Exit()
        {
            Console.WriteLine("Exiting the program. Goodbye!");
            Environment.Exit(0);
        }
    }

    


    public static class LibraryData
    {
        public static string FilePath = "books.txt";
        public static List<Book> Books = new List<Book>();

        public static void LoadBooks()
        {
            Books.Clear(); 

            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
                return;
            }

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {                
                string[] parts = line.Split(',');
                if (parts.Length >= 7)
                {
                    bool isAvailable = bool.TryParse(parts[3].Trim(), out bool avail) ? avail : true;

                    DateTime? borrowedDate = DateTime.TryParse(parts[4].Trim(), out DateTime bd)
                                                ? bd : null;

                    DateTime? dueDate = DateTime.TryParse(parts[5].Trim(), out DateTime dd)
                                                ? dd : null;

                    string borrower = parts[6].Trim();

                    Books.Add(new Book
                    {
                        Title = parts[0].Trim(),
                        Author = parts[1].Trim(),
                        Genre = parts[2].Trim(),
                        IsAvailable = isAvailable,
                        BorrowedDate = borrowedDate,
                        DueDate = dueDate,
                        BorrowerUsername = borrower
                    });
                }



            }
        }
        public static void SaveAllBooks()
        {
            List<string> lines = new List<string>();
            foreach (var b in Books)
            {
                lines.Add($"{b.Title},{b.Author},{b.Genre},{b.IsAvailable}," +
                          $"{b.BorrowedDate?.ToString("O") ?? ""}," +
                          $"{b.DueDate?.ToString("O") ?? ""}," +
                          $"{b.BorrowerUsername}");
            }
            File.WriteAllLines(FilePath, lines);
        }

    }


    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime? BorrowedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string BorrowerUsername { get; set; } = "";

        public override string ToString()
        {
            return $"{Title} by {Author} - {Genre} - Available: {(IsAvailable ? "Yes" : "No")}";
        }
    }


    public interface IUser
    {
        void BookDetails();
        void DisplayBooks();
        void SearchBooks();

    }

    public interface IBorrower
    {
        void BorrowBook();
        void ReturnBook();
        void MyBorrowedBooks();
    }

    public interface ILibrarian
    {
        void AddBook();
        void RemoveBook();
        void EditBook();
        void AllBorrowedBooks();
    }



    public class CommonUserActions : IUser
    {

        public void DisplayBooks()
        {
            Clear();
            UserOptions.title();
            if (LibraryData.Books.Count == 0)
            {
                Console.WriteLine("No books available.");
                return;
            }

            var groupedBooks = LibraryData.Books.GroupBy(b => b.Genre.Trim(), StringComparer.OrdinalIgnoreCase);

            Console.WriteLine("\n=== BOOKS ===");

            foreach (var group in groupedBooks)
            {
                Console.WriteLine($"\n{group.Key.ToUpper()}");

                int count = 1;
                foreach (var book in group)
                {
                    Console.WriteLine($"   {count}. {book.Title} by {book.Author}");
                    count++;
                }
            }
        }
        public void BookDetails()
        {
            while (true)
            {
                Clear();
                UserOptions.title();

                var grouped = LibraryData.Books
                    .OrderBy(b => b.Title)
                    .GroupBy(b => b.Title[0].ToString().ToUpper());

                Console.WriteLine("\n=== SELECT A BOOK BY TITLE ===");

                foreach (var group in grouped)
                {
                    Console.WriteLine($"\n{group.Key}");

                    foreach (var book in group)
                    {
                        Console.WriteLine($"  • {book.Title}");
                    }
                }

                Console.Write("\nEnter the exact book title: ");
                string titleInput = Console.ReadLine().Trim().ToLower();

                var selected = LibraryData.Books
                    .FirstOrDefault(b => b.Title.ToLower() == titleInput);

                if (selected == null)
                {
                    Console.WriteLine("\nBook not found. Make sure you typed the title correctly.");
                    Console.ReadKey();

                    return;
                }

                Clear();
                UserOptions.title();
                Console.WriteLine("\n=== BOOK DETAILS ===");
                Console.WriteLine($"Title:       {selected.Title}");
                Console.WriteLine($"Author:      {selected.Author}");
                Console.WriteLine($"Genre:       {selected.Genre}");
                Console.WriteLine($"Available:   {(selected.IsAvailable ? "Yes" : "No")}");

                Console.WriteLine("\nView another book? (y/n): ");
                string again = Console.ReadLine().Trim().ToLower();
                if (again != "y") break;

            }
            

        }

        

        public void SearchBooks()
        { 
            string SearchAgain = "y";

            while (SearchAgain == "y")
            {
                Clear();
                UserOptions.title();
                Console.Write("Enter search keyword (title, author, genre, or topic): ");
                string keyword = Console.ReadLine().Trim().ToLower();

                var searchResults = LibraryData.Books
                    .Where(book => book.Title.ToLower().Contains(keyword)
                                || book.Author.ToLower().Contains(keyword)
                                || book.Genre.ToLower().Contains(keyword))
                    .ToList();

                if (searchResults.Count == 0)
                {
                    Console.WriteLine("No books found matching your search.");
                }
                else
                {
                    Console.WriteLine("\nSearch Results:");
                    for (int i = 0; i < searchResults.Count; i++)
                    {
                        var b = searchResults[i];
                        Console.WriteLine($"{i + 1}. {b.Title} by {b.Author} - Genre: {b.Genre} - Available: {(b.IsAvailable ? "Yes" : "No")}");
                    }
                }

                Console.Write("\nDo you want to search again? (y/n): ");
                SearchAgain = Console.ReadLine().Trim().ToLower();
            }
        }
        public void BorrowedBooks()
        {
            var borrowedBooks = LibraryData.Books.Where(b => !b.IsAvailable).ToList();

            if (borrowedBooks.Count == 0)
            {
                Console.WriteLine("You have no borrowed books.");
                Console.Write("\nPress any key to return to menu.");
                Console.ReadKey();
                return;
            }

            Clear();
            UserOptions.title();
            Console.WriteLine("Your Borrowed Books:");

            foreach (var book in borrowedBooks)
            {
                string overdueLabel = "";
                if (book.DueDate.HasValue && DateTime.Now > book.DueDate.Value)
                {
                    overdueLabel = " - Overdue";
                }

                Console.WriteLine($"\n{book.Title}{overdueLabel}");
                Console.WriteLine($"  Borrowed On: {book.BorrowedDate?.ToString("d") ?? "Unknown"}");
                Console.WriteLine($"  Due On: {book.DueDate?.ToString("d")}");
            }
            Console.Write("\nPress any key to return to menu.");
            Console.ReadKey();
        }
    }

    public class Patron : IUser, IBorrower
    {
        public void DisplayBooks()
        {            
            var patron = new CommonUserActions();
            patron.DisplayBooks();
            Console.Write("\nPress any key to return to menu");
            Console.ReadKey();
        }

        public void BookDetails()
        {
            var patron = new CommonUserActions();
            patron.BookDetails();
        }

        public void SearchBooks()
        {
            var patron = new CommonUserActions();
            patron.SearchBooks();
        }

        public void BorrowBook()
        {
            Clear();

            var sorted = LibraryData.Books.OrderBy(b => b.Title).ToList();

            var patronBorrowedBooks = LibraryData.Books
                .Where(b => !b.IsAvailable && b.BorrowerUsername == UserData.CurrentUsername)
                .ToList();

            if (patronBorrowedBooks.Count >= 2)
            {
                UserOptions.title();
                Console.WriteLine($"You have reached the maximum borrowing limit of 2 books.");
                Console.WriteLine($"Your borrowed books: {patronBorrowedBooks.Count}/2");
                Console.Write("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            var availableBooks = LibraryData.Books
                .Where(b => b.IsAvailable)
                .OrderBy(b => b.Title)
                .ToList();

            if (availableBooks.Count == 0)
            {
                Console.WriteLine("No books available to borrow.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            var grouped = availableBooks
                .GroupBy(b => b.Title[0].ToString().ToUpper());

            UserOptions.title();
            Console.WriteLine("=== Available Books ===");

            foreach (var group in grouped)
            {
                Console.WriteLine($"\n{group.Key}");

                foreach (var book in group)
                {
                    Console.WriteLine($"  • {book.Title}");
                }
            }

            Console.Write("\nEnter the exact book title to borrow: ");
            string titleInput = Console.ReadLine().Trim().ToLower();

            Book selectedBook = availableBooks
                .FirstOrDefault(b => b.Title.ToLower() == titleInput);

            if (selectedBook == null)
            {
                Console.WriteLine("\nBook not found or unavailable. Check the title and try again.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            selectedBook.IsAvailable = false;
            selectedBook.BorrowedDate = DateTime.Now;
            selectedBook.DueDate = DateTime.Now.AddDays(7);
            selectedBook.BorrowerUsername = UserData.CurrentUsername;  

            LibraryData.SaveAllBooks();

            Clear();
            UserOptions.title();
            Console.WriteLine($"'{selectedBook.Title}' borrowed successfully!");
            Console.WriteLine($"Due date: {selectedBook.DueDate.Value.ToShortDateString()}");
            Console.WriteLine($"Your books: {patronBorrowedBooks.Count + 1}/2");

            Console.Write("\nPress any key...");
            Console.ReadKey();
        }




        public void MyBorrowedBooks()
        {
            Clear();
            UserOptions.title();
            Console.WriteLine($"All Borrowed Books Overview (viewer:  {UserData.CurrentUsername}):");

            var patronBooks = LibraryData.Books
                .Where(b => !b.IsAvailable && b.BorrowerUsername == UserData.CurrentUsername)
                .ToList();

            if (patronBooks.Count == 0)
            {
                Console.WriteLine("No borrowed books.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            foreach (var book in patronBooks)
            {
                string overdueLabel = "";
                if (book.DueDate.HasValue && DateTime.Now > book.DueDate.Value)
                {
                    overdueLabel = "OVERDUE";
                }

                Console.WriteLine($"\n{book.Title}");
                Console.WriteLine($"    Borrowed: {book.BorrowedDate?.ToString("d")}");
                Console.WriteLine($"    Due: {book.DueDate?.ToString("d")}{overdueLabel}");
            }

            Console.Write("\nPress any key...");
            Console.ReadKey();
        }



        public void ReturnBook()
        {
            Clear();

            var patronBooks = LibraryData.Books
                .Where(b => !b.IsAvailable && b.BorrowerUsername == UserData.CurrentUsername)
                .ToList();

            if (patronBooks.Count == 0)
            {
                Console.WriteLine("No borrowed books to return.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            string[] bookTitles = patronBooks.Select(b => b.Title).ToArray();
            UserOptions bookMenu = new UserOptions("Select book to return:", bookTitles);
            int selectedIndex = bookMenu.Run();

            Book selectedBook = patronBooks[selectedIndex];
            selectedBook.IsAvailable = true;
            selectedBook.BorrowerUsername = "";  

            LibraryData.SaveAllBooks();

            Clear();
            UserOptions.title();
            Console.WriteLine($"'{selectedBook.Title}' returned successfully!");
            Console.Write("\nPress any key...");
            Console.ReadKey();
        }



    }


    class Librarian : IUser, ILibrarian
    {
        public void DisplayBooks()
        {
            var librarian = new CommonUserActions();
            librarian.DisplayBooks();
            Console.Write("\nPress any key to return to menu");
            Console.ReadKey();
        }

        public void BookDetails()
        {
            while (true)
            {   Clear();
                UserOptions.title();

                var grouped = LibraryData.Books
                    .OrderBy(b => b.Title)
                    .GroupBy(b => b.Title[0].ToString().ToUpper());

                Console.WriteLine("\n=== SELECT A BOOK BY TITLE ===");

                foreach (var group in grouped)
                {
                    Console.WriteLine($"\n{group.Key}");
                    

                    foreach (var book in group)
                    {
                        Console.WriteLine($"  • {book.Title}");
                    }
                }

                Console.Write("\nEnter the exact book title: ");
                string titleInput = Console.ReadLine().Trim().ToLower();

                var selected = LibraryData.Books
                    .FirstOrDefault(b => b.Title.ToLower() == titleInput);

                if (selected == null)
                {
                    Console.WriteLine("\nBook not found. Make sure you typed the title correctly.");
                    Console.ReadKey();

                    return;
                }

                Clear();
                UserOptions.title();
                Console.WriteLine("\n=== BOOK DETAILS ===");
                Console.WriteLine($"Title:       {selected.Title}");
                Console.WriteLine($"Author:      {selected.Author}");
                Console.WriteLine($"Genre:       {selected.Genre}");
                Console.WriteLine($"Available:   {(selected.IsAvailable ? "Yes" : "No")}");

                if (!selected.IsAvailable)
                {
                    Console.WriteLine($"Borrowed By: {selected.BorrowerUsername}");
                    Console.WriteLine($"Borrowed On: {selected.BorrowedDate}");
                    Console.WriteLine($"Due Date:    {selected.DueDate}");
                }
                Console.WriteLine("\nView another book? (y/n): ");
                string again = Console.ReadLine().Trim().ToLower();
                if (again != "y") break;
            }

                
        }



        public void SearchBooks()
        {
            var patron = new CommonUserActions();
            patron.SearchBooks();
        }

        public void AllBorrowedBooks()
        {
            Clear();
            Console.WriteLine($"All Borrowed Books Overview (viewer: {UserData.CurrentUsername})\n");

            var allBorrowedBooks = LibraryData.Books
                .Where(b => !b.IsAvailable)
                .OrderBy(b => b.DueDate)
                .ToList();

            if (allBorrowedBooks.Count == 0)
            {
                Console.WriteLine("No borrowed books in the library.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Total Borrowed: {allBorrowedBooks.Count}\n");

            foreach (var book in allBorrowedBooks)
            {
                string overdueLabel = "";
                if (book.DueDate.HasValue && DateTime.Now > book.DueDate.Value)
                {
                    overdueLabel = "OVERDUE";
                }

                Console.WriteLine($"    {book.Title}");
                Console.WriteLine($"Borrower: {book.BorrowerUsername}");
                Console.WriteLine($"Borrowed: {book.BorrowedDate?.ToString("d")}");
                Console.WriteLine($"Due: {book.DueDate?.ToString("d")}{overdueLabel}");
                Console.WriteLine();
            }

            Console.Write("\nPress any key to return...");
            Console.ReadKey();
        }
        public void AddBook()
        {
            Clear();
            UserOptions.title();
            Console.Write("Enter book title: ");
            string title = Console.ReadLine();
            Console.Write("Enter book author: ");
            string author = Console.ReadLine();
            Console.Write("Enter book genre: ");
            string genre = Console.ReadLine();

            LibraryData.Books.Add(new Book
            {
                Title = title,
                Author = author,
                Genre = genre,
                IsAvailable = true
            });

            LibraryData.SaveAllBooks();
            Console.WriteLine("Book added successfully!");
            Console.Write("\nPress any key to return to menu");
            Console.ReadKey();
        }

        public void RemoveBook()
        {
            Clear();
            UserOptions.title();

            if (LibraryData.Books.Count == 0)
            {
                Console.WriteLine("There are no books in the library to remove.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            var sortedBooks = LibraryData.Books
                .OrderBy(b => b.Title)
                .ToList();

            var grouped = sortedBooks
                .GroupBy(b => b.Title[0].ToString().ToUpper());

            Console.WriteLine("=== REMOVE A BOOK ===");

            foreach (var group in grouped)
            {
                Console.WriteLine($"\n{group.Key}");

                foreach (var book in group)
                {
                    Console.WriteLine($"  • {book.Title}");
                }
            }

            Console.Write("\nEnter the exact book title to remove: ");
            string titleInput = Console.ReadLine().Trim().ToLower();

            var selectedBook = LibraryData.Books
                .FirstOrDefault(b => b.Title.ToLower() == titleInput);

            if (selectedBook == null)
            {
                Console.WriteLine("\nBook not found. Check the title and try again.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            Console.Write($"\nAre you sure you want to remove \"{selectedBook.Title}\"? (y/n): ");
            string confirm = Console.ReadLine().Trim().ToLower();

            if (confirm != "y")
            {
                Console.WriteLine("\nBook removal cancelled.");
                Console.Write("\nPress any key...");
                Console.ReadKey();
                return;
            }

            LibraryData.Books.Remove(selectedBook);

            LibraryData.SaveAllBooks();

            Console.WriteLine($"\n\"{selectedBook.Title}\" has been removed from the library.");
            Console.Write("\nPress any key...");
            Console.ReadKey();
        }



        public void EditBook()
        {
            Clear();
            UserOptions.title();

            if (LibraryData.Books.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.Write("\nPress any key to return to menu");
                Console.ReadKey();
                return;
            }

            var sortedBooks = LibraryData.Books
                .OrderBy(b => b.Title)
                .ToList();

            var grouped = sortedBooks
                .GroupBy(b => b.Title[0].ToString().ToUpper());

            Console.WriteLine("=== SELECT A BOOK TO EDIT ===");

            foreach (var group in grouped)
            {
                Console.WriteLine($"\n{group.Key}");

                foreach (var book in group)
                {
                    Console.WriteLine($"  • {book.Title}");
                }
            }

            Console.Write("\nEnter the exact title of the book to edit: ");
            string titleInput = Console.ReadLine().Trim().ToLower();

            Book selectedBook = LibraryData.Books
                .FirstOrDefault(b => b.Title.ToLower() == titleInput);

            if (selectedBook == null)
            {
                Console.WriteLine("\nBook not found. Please check the title.");
                Console.Write("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            Clear();
            UserOptions.title();
            Console.WriteLine("=== BOOK DETAILS ===");
            Console.WriteLine($"Title:  {selectedBook.Title}");
            Console.WriteLine($"Author: {selectedBook.Author}");
            Console.WriteLine($"Genre:  {selectedBook.Genre}");
            Console.WriteLine($"Status: {(selectedBook.IsAvailable ? "Available" : $"Borrowed by {selectedBook.BorrowerUsername}")}");

            Console.WriteLine("\nActions:");
            Console.WriteLine("1. Edit Title");
            Console.WriteLine("2. Edit Author");
            Console.WriteLine("3. Edit Genre");
            Console.WriteLine("4. Edit Availability");

            Console.Write("\nChoose Action: ");
            if (!int.TryParse(Console.ReadLine(), out int action) || action < 1 || action > 4)
            {
                Console.WriteLine("Invalid action.");
                Console.Write("\nPress any key to return to menu");
                Console.ReadKey();
                return;
            }

            switch (action)
            {
                case 1:
                    Console.Write("\nEnter new title: ");
                    selectedBook.Title = Console.ReadLine().Trim();
                    break;

                case 2:
                    Console.Write("\nEnter new author: ");
                    selectedBook.Author = Console.ReadLine().Trim();
                    break;

                case 3:
                    Console.Write("\nEnter new genre: ");
                    selectedBook.Genre = Console.ReadLine().Trim();
                    break;

                case 4:
                    if (selectedBook.IsAvailable)
                    {
                        Console.WriteLine("\nBook is currently available. Marking it as borrowed.");
                        selectedBook.IsAvailable = false;
                        selectedBook.BorrowedDate = DateTime.Now;
                        selectedBook.DueDate = DateTime.Now.AddDays(7);

                        Console.Write("\nEnter borrower username: ");
                        selectedBook.BorrowerUsername = Console.ReadLine().Trim();
                    }
                    else
                    {
                        Console.WriteLine("\nBook is currently borrowed. Marking it as available.");
                        selectedBook.IsAvailable = true;
                        selectedBook.BorrowerUsername = null;
                        selectedBook.BorrowedDate = null;
                        selectedBook.DueDate = null;
                    }
                    break;
            }

            LibraryData.SaveAllBooks();

            Console.WriteLine("\nBook updated successfully!");
            Console.Write("\nPress any key to return to menu");
            Console.ReadKey();
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {    
            LibraryData.LoadBooks();
            UserData.LoadUsers();

            Navigation navigation = new Navigation();
            
            navigation.Start();

        }
    }
}