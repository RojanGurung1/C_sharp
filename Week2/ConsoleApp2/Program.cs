namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // TODO 1: declare one variable per detail.
            //         Text uses string, a whole number uses int.
            //         The first one is done for you.
            string name = "Rojan Gurung";
            string address = "Miyapatan";
            string contact = "9825430193";
            string email = "rojangurunga.24@gmail.com";
            string college = "Rojan Gurung";
            string course = "BIT";
            string study = "3";


            // TODO 2: declare a variable for the address, contact number,
            //         email, college, course, and year of study.

            // TODO 3: print a heading line, then one labelled line per detail.
            //         The first two are done for you as a model.
            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Address: {address}");
            Console.WriteLine($"Contact Number: {contact}");
            Console.WriteLine($"Email : {email}");
            Console.WriteLine($"College : {college}");
            Console.WriteLine($"Course : {course}");
            Console.WriteLine($"Year of Study : {study}");

            // TODO 4: print a line for every remaining detail.
        }
    }
    
}


namespace PersonalDetails
{
    public class MotivationalQuote
    {

      private readonly string _quote;

      public MotivationalQuote(string quote)
    {
      _quote = quote;
    }


        // TODO 1: declare a field to hold the quote.
        //         The type is string, only this class should be able to use it,
        //         and it is never changed after it is set.

        // TODO 2: write a constructor. It takes one string parameter and
        //         stores that value in the field from TODO 1.
        //         The constructor's name is identical to the class name.

        public void PrintQuote()
        {

          Console.WriteLine("========= Quote of the Day =========");
          Console.WriteLine($"Quote of the day {_quote}");
            // TODO 3: print the heading exactly as
            //         "========== Quote of the Day ==========",
            //         then print the stored quote surrounded by
            //         double-quote characters.
        }
    }
}
