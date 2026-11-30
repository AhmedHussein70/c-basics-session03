using System.Text;

namespace C__Assignment03_ControlFlow_Strings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01 - ToUpper() and String Immutability

            string title = "clean code";

            string upperTitle = title.ToUpper();

            Console.WriteLine(title);
            Console.WriteLine(upperTitle);

            //------------------------------------------------------------

            // Q02 - ReferenceEquals()

            string firstTitle = "Clean Code";
            string secondTitle = "Clean Code";

            Console.WriteLine(
                object.ReferenceEquals(firstTitle, secondTitle)
            );

            //------------------------------------------------------------

            // Q03 - StringBuilder and Append()

            StringBuilder sb = new StringBuilder();

            sb.Append("Book List");
            sb.Append(" - Updated");

            Console.WriteLine(sb);

            //------------------------------------------------------------

            // Q04 - StringBuilder and Replace()

            sb.Replace("Book List", "Library");

            Console.WriteLine(sb);

            //------------------------------------------------------------

            // Q05 - String Concatenation (+)

            string bookTitle = "Clean Code";
            int pages = 464;

            string sentence = "Book: " + bookTitle + ", Pages: " + pages;

            Console.WriteLine(sentence);

            //------------------------------------------------------------

            // Q06 - String Interpolation

            sentence = $"Book: {bookTitle}, Pages: {pages}";

            Console.WriteLine(sentence);

            //------------------------------------------------------------

            // Q07 - String.Format()

            sentence = string.Format(
                "Book: {0}, Pages: {1}",
                bookTitle,
                pages
            );

            Console.WriteLine(sentence);

            //------------------------------------------------------------

            // Q08 - If / Else

            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }

            //------------------------------------------------------------

            // Q09 - Logical AND (&&)

            bool isAvailable = true;

            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }

            //------------------------------------------------------------

            // Q10 - Switch Statement

            string titleSwitch = "Refactoring";

            switch (titleSwitch)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;

                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;

                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }

            //------------------------------------------------------------

            // Q11 - Ternary Operator

            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);

            //------------------------------------------------------------

            // Q12 - For Loop

            string[] books =
            {
                "Clean Code",
                "The Pragmatic Programmer",
                "Refactoring"
            };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            //------------------------------------------------------------

            // Q13 - While Loop

            int counter = 0;

            while (counter < books.Length)
            {
                Console.WriteLine(books[counter]);

                counter++;
            }

            //------------------------------------------------------------

            // Q14 - Do-While Loop

            int count = 0;

            do
            {
                Console.WriteLine("Checking book...");

                count++;

            } while (count < 3);

            //------------------------------------------------------------

            // Q15 - Foreach Loop

            foreach (string book in books)
            {
                Console.WriteLine(book);
            }

            //------------------------------------------------------------

            // Q16 - Break Statement

            foreach (string book in books)
            {
                if (book == "Refactoring")
                {
                    break;
                }

                Console.WriteLine(book);
            }

            //------------------------------------------------------------

            // Q17 - Continue Statement

            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(book);
            }

            //------------------------------------------------------------

            // Q18 - Method and Return

            PrintFirstBook(books);
        }

        //------------------------------------------------------------

        // Q18 - PrintFirstBook Method

        static void PrintFirstBook(string[] books)
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }
    }
}
