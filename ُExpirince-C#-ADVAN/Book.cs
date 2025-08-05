using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _ُExpirince_C__ADVAN

{
    public delegate string GetBookDetailDelegate(Book b);
    public class Book
    {
        public string title { get; set; }
        public string ISBN { get; set; }
        public DateTime publicationDate { get; set; }
        public decimal Price { get; set; }
        public Book (string title, string ISBN, DateTime publicationDate, decimal price)
        {
            this.title = title;
            this.ISBN = ISBN;
            this.publicationDate = publicationDate;
            this.Price = price; 
        }
        public override string ToString()
        {
            return $"Title: {title}, ISBN: {ISBN}, Published: {publicationDate.ToShortDateString()}, Price: {Price:C}";
        }

    }
}
