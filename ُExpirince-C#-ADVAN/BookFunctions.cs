using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _ُExpirince_C__ADVAN
{
    public class BookFunctions
    {
        public string Gettitle(Book book)
        {
            return book.title;
        }
        public string GetTSBN(Book book)
        {
            return book.ISBN;
        }
        public string GetPublicationDate(Book book)
        {
            return book.publicationDate.ToShortDateString();
        }
        public string Getprice(Book book)
        {
            return book.Price.ToString("C");
        }
    }
}
