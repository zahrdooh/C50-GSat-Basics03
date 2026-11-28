namespace C50_GSat_Basics03
{
    using System.Text;
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            PrintFirstBook(books);

            #region question1

            //string title = "clean code";

            //string upperTitle = title.ToUpper();

            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle);

            #endregion

            #region question2
            //string str1 = "Clean Code";
            //string str2 = "Clean Code";

            //Console.WriteLine(ReferenceEquals(str1, str2));
            #endregion

            #region question3

            //StringBuilder sb = new StringBuilder();

            //sb.Append("Book List");
            //sb.Append(" - Updated");

            //Console.WriteLine(sb.ToString());
            #endregion

            #region question4

            //StringBuilder sb1 = new StringBuilder();
            //sb1.Append("Book List");
            //sb1.Append(" - Updated");
            //sb1.Replace("Book List", "Library");
            //Console.WriteLine(sb1.ToString());
            #endregion

            #region question5
            //string title = "Clean Code";
            //int pages = 464;

            //string result = "Book: " + title + ", Pages: " + pages;

            //Console.WriteLine(result);

            #endregion

            #region question6
            //string title1 = "Clean Code";
            //int pages1 = 464;

            //string result1 = $"Book: {title1}, Pages: {pages1}";

            //Console.WriteLine(result1);
            #endregion

            #region question7
            //string title = "Clean Code";
            //int pages = 464;

            //string result = string.Format("Book: {0}, Pages: {1}", title, pages);

            //Console.WriteLine(result);
            #endregion

            #region question8
            //int pages = 464;

            //if (pages > 300)
            //{
            //    Console.WriteLine("Long Book");
            //}
            //else
            //{
            //    Console.WriteLine("Short Book");
            //}
            #endregion

            #region question 9
            //int pages = 464;
            //bool isAvailable = true;

            //if (pages > 300 && isAvailable == true)
            //{
            //    Console.WriteLine("You can borrow this book");
            //}
            #endregion

            #region question10
            //string title = "Refactoring";

            //switch (title)
            //{
            //    case "Clean Code":
            //        Console.WriteLine("Great choice!");
            //        break;

            //    case "Refactoring":
            //        Console.WriteLine("Nice pick!");
            //        break;

            //    default:
            //        Console.WriteLine("Never heard of it");
            //        break;
            #endregion

            #region question11
            //int p = 464;
            //string sizeLabel = (p > 300) ? "Long Book" : "Short Book";

            //Console.WriteLine(sizeLabel);

            #endregion

            #region question12
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            // for (int i = 0; i<books.Length; i++)
            //    {
            //     Console.WriteLine((i + 1) + ". " + books[i]);

            //    }
            #endregion

            #region question13
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //int i = 0;

            //while (i < books.Length)
            //{
            //    Console.WriteLine((i + 1) + ". " + books[i]);
            //    i++;
            //}

            #endregion

            #region question14
            //int i = 0;

            //do
            //{
            //    Console.WriteLine("Checking book...");
            //    i++;
            //}
            //while (i < 3);
            #endregion

            #region question15
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //foreach (string book in books)
            //{
            //    Console.WriteLine(book);
            //}
            #endregion

            #region question16
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //foreach (string book in books)
            //{
            //    if (book == "Refactoring")
            //    {
            //        break;
            //    }

            //    Console.WriteLine(book);
            //}
            #endregion

            #region question17
            //string[] Book = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //foreach (string book in Book)
            //{
            //    if (book == "The Pragmatic Programmer")
            //    {
            //        continue;
            //    }

            //    Console.WriteLine(book);
            //}
            #endregion

            #region question18
            static void PrintFirstBook(string[] books)
            {
                if (books.Length == 0)
                {
                    return;
                }

                Console.WriteLine(books[0]);
            }
            #endregion







        }


    }
}
