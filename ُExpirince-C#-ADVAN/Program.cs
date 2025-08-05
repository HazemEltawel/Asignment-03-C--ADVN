using _ُExpirince_C__ADVAN;
class program
{
    static void Main(string[] args)
    {
        
        List<Book> books = new List<Book>
        {
            new Book("C# in Depth", "9781617294532", new DateTime(2019, 3, 23), 45.99m),
            new Book("CLR via C#", "9780735667457", new DateTime(2012, 6, 10), 39.50m),
            new Book("Pro ASP.NET Core", "9781484254394", new DateTime(2020, 1, 15), 49.00m)
        };

        BookFunctions bookFunctions = new BookFunctions();

        GetBookDetailDelegate priceDelegate = new GetBookDetailDelegate(bookFunctions.Getprice); 
        LibraryEngine.ProcessBooks(books, priceDelegate);

        Func<Book, string> priceLambda = b => b.Price.ToString("C");
        LibraryEngine.ProcessBooksUsingFunc(books, priceLambda);


        #region User Defined Delegate
        GetBookDetailDelegate titleDelegate = new GetBookDetailDelegate(bookFunctions.Gettitle);
        LibraryEngine.ProcessBooks(books, titleDelegate);
        Console.WriteLine();
        #endregion

        #region b. BCL Func
        Func<Book, string> funcDelegate = bookFunctions.Gettitle;
        LibraryEngine.ProcessBooksUsingFunc(books, funcDelegate);
        Console.WriteLine();
        #endregion

        #region c. Anonymous Method
        LibraryEngine.ProcessBooksUsingAnonymous(books);
        Console.WriteLine();
        #endregion

        #region d. Lambda Expression
        LibraryEngine.ProcessBooksUsingLambda(books);
        #endregion






        







    }
}
