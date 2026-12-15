using System;
using System.Collections.Generic;
using System.IO;

namespace GraffitiCatalog
{
    class Program
    {
        private static Catalog catalog;

        static void Main(string[] args)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "pieces.txt");
            catalog = new Catalog(path);
            catalog.LoadFromFile();

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": AddPieceFlow(); break;
                    case "2": ViewAllFlow(); break;
                    case "3": SearchArtistFlow(); break;
                    case "4": SearchDateFlow(); break;
                    case "5": DeleteFlow(); break;
                    case "6": Console.WriteLine(catalog.GetStats()); break;
                    case "7": running = false; Console.WriteLine("Later."); break;
                    default: Console.WriteLine("Pick a number from 1 to 7."); break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("Grafiti Catalog");
            Console.WriteLine("1. Add a piece");
            Console.WriteLine("2. View all pieces");
            Console.WriteLine("3. Search by artist");
            Console.WriteLine("4. Search by date range");
            Console.WriteLine("5. Delete a piece");
            Console.WriteLine("6. View stats");
            Console.WriteLine("7. Exit");
            Console.Write("> ");
        }

        //Menu actions

        static void AddPieceFlow()
        {
            Console.WriteLine("Type of piece:");
            Console.WriteLine("  1. Tag");
            Console.WriteLine("  2. Throwup");
            Console.WriteLine("  3. Mural");
            Console.WriteLine("  4. Stencil");
            Console.Write("> ");
            string type = Console.ReadLine();

            if (type != "1" && type != "2" && type != "3" && type != "4")
            {
                Console.WriteLine("Not a valid type. Canceled.");
                return;
            }

            //Shared fields
            string title = ReadRequired("Title: ");
            string artist = ReadRequired("Artist: ");
            DateTime date = ReadDate("Date (yyyy-mm-dd): ");
            Console.Write("Location: ");
            string location = Console.ReadLine();
            Console.Write("Style (e.g. wildstyle, bubble, realism): ");
            string style = Console.ReadLine();

            int id = catalog.GetNextId();
            Piece piece;

            //Type specific fields
            switch (type)
            {
                case "1":
                    Console.Write("Hand style: ");
                    string handStyle = Console.ReadLine();
                    piece = new Tag(id, title, artist, date, location, style, handStyle);
                    break;
                case "2":
                    int colors = ReadInt("Number of colors: ", 1, 50);
                    piece = new Throwup(id, title, artist, date, location, style, colors);
                    break;
                case "3":
                    Console.Write("Dimensions (e.g. 12x8 ft): ");
                    string dims = Console.ReadLine();
                    bool commissioned = ReadYesNo("Commissioned? (y/n): ");
                    piece = new Mural(id, title, artist, date, location, style, dims, commissioned);
                    break;
                default:
                    int layers = ReadInt("Number of layers: ", 1, 20);
                    piece = new Stencil(id, title, artist, date, location, style, layers);
                    break;
            }

            catalog.AddPiece(piece);
            Console.WriteLine();
            Console.WriteLine("Added piece #" + id + ".");
        }

        static void ViewAllFlow()
        {
            ShowResults(catalog.GetAll(), "No pieces logged yet.");
        }

        static void SearchArtistFlow()
        {
            string name = ReadRequired("Artist name (partial is fine): ");
            ShowResults(catalog.SearchByArtist(name), "No pieces found for that artist.");
        }

        static void SearchDateFlow()
        {
            DateTime from = ReadDate("From (yyyy-mm-dd): ");
            DateTime to = ReadDate("To (yyyy-mm-dd): ");

            if (to < from)
            {
                Console.WriteLine("The end date is before the start date. Swapping them.");
                DateTime temp = from;
                from = to;
                to = temp;
            }

            ShowResults(catalog.SearchByDateRange(from, to), "No pieces in that date range.");
        }

        static void DeleteFlow()
        {
            if (catalog.Count == 0)
            {
                Console.WriteLine("Nothing to delete.");
                return;
            }

            ViewAllFlow();
            Console.WriteLine();
            int id = ReadInt("ID of the piece to delete: ", 1, int.MaxValue);

            Piece piece = catalog.FindById(id);
            if (piece == null)
            {
                Console.WriteLine("No piece with that ID.");
                return;
            }

            if (ReadYesNo("Delete \"" + piece.Title + "\"? (y/n): "))
            {
                catalog.DeletePiece(id);
                Console.WriteLine("Deleted.");
            }
            else
            {
                Console.WriteLine("Canceled.");
            }
        }

        //Output

        //Polymorphism: we only know each item is a Piece but Describe()
        //runs the version that belongs to its actual type.
        static void ShowResults(List<Piece> results, string emptyMessage)
        {
            if (results.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            foreach (Piece p in results)
            {
                Console.WriteLine(p.Describe());
                Console.WriteLine();
            }
            Console.WriteLine(results.Count + " piece(s) shown.");
        }

        //Input helpers (bad input won't crash anything)

        static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                Console.WriteLine("This can't be empty.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                DateTime result;
                if (DateTime.TryParse(Console.ReadLine(), out result))
                    return result;
                Console.WriteLine("Couldn't read that date. Try something like 2025-06-12.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                int result;
                if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max)
                    return result;
                Console.WriteLine("Enter a whole number between " + min + " and " + max + ".");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();
                if (input == "y" || input == "yes") return true;
                if (input == "n" || input == "no") return false;
                Console.WriteLine("Type y or n.");
            }
        }
    }
}