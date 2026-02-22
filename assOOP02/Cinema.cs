using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace assOOP02
{
    internal class Cinema
    {
        private TicketSystem[] tickets = new TicketSystem[20];
        public TicketSystem? this[int index]
        {
            get
            {
                if (index > 0 && index < tickets.Length)
                    return tickets[index];
                return null;
            }
            set
            {
                if (index > 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }
        public TicketSystem? this[string movie]
        {
            get
            {
                foreach (var ticket in tickets)
                {
                    if (movie == ticket.movieName)
                    {
                        return ticket;
                    }
                }
                return null;
            }
        }
        public bool AddTicket(TicketSystem t)
        {
            for (int i = 0; i <tickets.Length ; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
    }
}
