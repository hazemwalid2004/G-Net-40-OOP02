using System;

namespace assOOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Q1_Part1
            //a) Identify at least two problems with this design from an encapsulation perspective.
            // 1- owner and balance is a public attribute 2-in the method we don't make a condition to cheak the balance this make the balance negative value and this can't be valid
            //b) Describe how you would fix this class to follow proper encapsulation principles.You do not need to write the full code.
            // make the owner and balance private 
            // make a condition if (balance > 0) {balance-=amount} to cheak the balance
            // c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
            // because this will make a invalid and make bugs
            #endregion
            #region Q2_part2
            //What is the difference between a field and a property in C#?
            // field -> can't validate it and access direct / property -> can validate it and controll acess
            //Can a property contain logic?
            //yes 
            // Give an example of a read-only property that returns a calculated value.
            /*
             * private int price 
             * private int totalpieces
             * public int total
             * {
             * get {return price * totalpieces }
             * }
             */
            #endregion
            #region Q3_part1
            //a) What is `this[int index]` called? Explain its purpose.
            // this is a indexer 
            //control data and provide array like access to object 
            //b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
            //exception error / we make a condition to ensure the length array
            //c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
            //yes / examble if we have a library we want to search a book using name or using ISBN so we need to make a teo indexer to do this 

            #endregion
            #region Q4_part1
            //a)What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?
            // mean -> the field can't access by object can acess with whole class
            //item access by object
            //b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
            //no because static belong to the class not to object so can't access instance field in it 
            #endregion
            #region Part2
            TicketSystem[] tickets=new TicketSystem[3];
            Cinema cinema=new Cinema();
            for (int i = 0; i < tickets.Length; i++)
            {
               
                Console.WriteLine($"Enter date for ticket {i+1}:");
                Console.WriteLine("Movie Name:");
                String Movie = Console.ReadLine();
                Console.WriteLine("Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX):");
                type type01 = (type)Enum.Parse(typeof(type), Console.ReadLine());
                Console.WriteLine("Seat Row (A, B, C...)");
                char seatRow = char.Parse(Console.ReadLine());
                Console.WriteLine("Seat Number:");
                int seatNumber = int.Parse(Console.ReadLine());
                Console.WriteLine("Price:");
                decimal pri = decimal.Parse(Console.ReadLine());
                tickets[i] = new TicketSystem(Movie,type01,new seatlocation(seatRow,seatNumber),pri);
                //tickets[i].movieName = Movie;
                //tickets[i].Type = type01;
                //tickets[i].Seat=new seatlocation(seatRow, seatNumber);
                //tickets[i].price = pri;
                cinema.AddTicket(tickets[i]);
            }
            Console.WriteLine("======All tickets======");
            for (int i = 0; i < tickets.Length; i++)
            {
                Console.WriteLine($"Ticket # {i+1}| {tickets[i].movieName} | {tickets[i].Type} | seat : {tickets[i].Seat.toString()} | Price:{tickets[i].price} EGP | After Tax : {tickets[i].PriceAfterTax} EGP");
            }
            Console.WriteLine("Enter movie name To search:");
            String? Movie1 = Console.ReadLine();
            if (cinema[Movie1] != null)
            {
                Console.WriteLine($"found:{cinema[Movie1].movieName} | {cinema[Movie1].Type} | seat:{cinema[Movie1].Seat.toString()} | Price:{cinema[Movie1].price}");
            }
            else
                Console.WriteLine("Not found");
            Console.WriteLine("======statistics=======");
            Console.WriteLine($"Total Tickets sold : {TicketSystem.GetTotalTicketsSold()}");
            Console.WriteLine($"Bokking Referance 1:{BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Bokking Referance 2:{BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Group Discount(5 tickets*80 EGP):{BookingHelper.CalcGroupDiscount(5,80)} EGP (10% off Applied)");
            #endregion
        }
    }
}
