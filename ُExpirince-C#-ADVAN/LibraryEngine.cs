
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _ُExpirince_C__ADVAN
{
    public class LibraryEngine
    {
        #region  User Defined Delegate
        public static void ProcessBooks(List<Book> books, GetBookDetailDelegate fPtr)
        {
            Console.WriteLine("Using User Defined Delegate:");
            foreach (Book book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }

        #endregion

        #region b. BCL Func
        public static void ProcessBooksUsingFunc(List<Book> books, Func<Book, string> fPtr)
        {
            Console.WriteLine("Using BCL Func Delegate:");
            foreach (Book book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }
        #endregion

        #region c. Anonymous Method
        public static void ProcessBooksUsingAnonymous(List<Book> books)
        {
            Console.WriteLine("Using Anonymous Method for GetISBN:");
            GetBookDetailDelegate fPtr = delegate (Book b)
            {
                return b.ISBN;
            };

            foreach (Book book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }
        #endregion

        #region d. Lambda Expression
        public static void ProcessBooksUsingLambda(List<Book> books)
        {
            Console.WriteLine("Using Lambda Expression for GetPublicationDate:");
            Func<Book, string> fPtr = b => b.publicationDate.ToShortDateString();

            foreach (Book book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }

        #endregion

        
    }
}

