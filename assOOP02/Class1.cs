using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assOOP02
{
    internal class TicketSystem
    {
        private string MovieName;
        private decimal Price;
        private static int ticketCounter=0;
        
        public TicketSystem(string _MovieName, type _Type, seatlocation _seat, decimal _Price)
        {
            MovieName = _MovieName;
            Type = _Type;
            Seat = _seat;
            Price = _Price;
            ticketCounter++ ;
            TicketId = ticketCounter ;
        }
        public TicketSystem(string _MovieName) : this(_MovieName, type.Standard, new seatlocation('A', 1), 50)
        {
        }
        public string movieName
        {
            get { return MovieName; }
            set
            {
                if (MovieName != null || MovieName != "")
                {
                    MovieName = value;
                }
            }
        }
        public type Type { get; set; }
        public seatlocation Seat { get; set; }

        public decimal price
        {
            get { return Price; }
            set
            {
                if (Price>0)
                {
                    Price = value;
                }
            }
        }
        public decimal PriceAfterTax => Price + (Price * 14 / 100);
        public int TicketId { get; private set; }
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        //public double CalcTotal(double taxPercent)
        //{
        //    return Price + (Price * taxPercent / 100.0);
        //}
        //public void ApplyDiscount(ref double discountAmount)
        //{
        //    if (discountAmount > 0 && discountAmount <= Price)
        //    {
        //        Price -= discountAmount;
        //        discountAmount = 0.00;
        //    }
        //}
        //public void PrintTicket()
        //{
        //    Console.WriteLine($"movie   : {MovieName}");
        //    Console.WriteLine($"Type    : {Type}");
        //    Console.WriteLine($"seat    : {Seat.toString()}");
        //    Console.WriteLine($"Price   : {Price}");
        //    Console.WriteLine($"Total (14% tax):{CalcTotal(14)}");
        //}
    }
}
