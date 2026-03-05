using System.Net.Sockets;

namespace Assignment
{

    #region practical

    //public class Ticket
    //{
    //    private static int counter = 0;
    //    public int TicketId { get; }
    //    public string MovieName { get; set; }
    //    private decimal price;
    //    public decimal Price
    //    {
    //        get { return price; }
    //        set
    //        {
    //            if (value > 0)
    //                price = value;
    //        }
    //    }
    //    public decimal PriceAfterTax
    //    {
    //        get { return Price * 1.14m; }
    //    }
    //    public Ticket(string movieName, decimal price)
    //    {
    //        MovieName = movieName;
    //        Price = price;

    //        counter++;
    //        TicketId = counter;
    //    }
    //    public static int GetTotalTickets()
    //    {
    //        return counter;
    //    }
    //    public override string ToString()
    //    {
    //        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    //    }
    //}


    //public class StandardTicket : Ticket
    //{
    //    public string SeatNumber { get; set; }
    //    public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
    //    {
    //        SeatNumber = seatNumber;
    //    }
    //    public override string ToString()
    //    {
    //        return base.ToString() + $" | Seat: {SeatNumber}";
    //    }
    //}

    //public class VIPTicket : Ticket
    //{
    //    public bool LoungeAccess { get; set; }
    //    public decimal ServiceFee { get; } = 50;
    //    public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
    //    {
    //        LoungeAccess = loungeAccess;
    //    }
    //    public override string ToString()
    //    {
    //        string lounge = LoungeAccess ? "Yes" : "No";
    //        return base.ToString() + $" | Lounge: {lounge} | Service Fee: {ServiceFee} EGP";
    //    }
    //}

    //public class IMAXTicket : Ticket
    //{
    //    public bool Is3D { get; set; }
    //    public IMAXTicket(string movieName, decimal price, bool is3D)  : base(movieName, price)
    //    {
    //        Is3D = is3D;
    //        if (Is3D)
    //            Price += 30;
    //    }
    //    public override string ToString()
    //    {
    //        string value = Is3D ? "Yes" : "No";
    //        return base.ToString() + $" | IMAX 3D: {value}";
    //    }
    //}

    //public sealed class Projector
    //{
    //    public void Start()
    //    {
    //        Console.WriteLine("Projector started.");
    //    }
    //    public void Stop()
    //    {
    //        Console.WriteLine("Projector stopped.");
    //    }
    //}

    //public class Cinema
    //{
    //    public string CinemaName { get; set; }
    //    private Projector projector = new Projector();
    //    private Ticket[] tickets = new Ticket[20];
    //    public Cinema(string name)
    //    {
    //        CinemaName = name;
    //    }
    //    public void AddTicket(Ticket t)
    //    {
    //        for (int i = 0; i < tickets.Length; i++)
    //        {
    //            if (tickets[i] == null)
    //            {
    //                tickets[i] = t;
    //                return;
    //            }
    //        }
    //    }
    //    public void PrintAllTickets()
    //    {
    //        Console.WriteLine("\n========== All Tickets ==========");
    //        foreach (var t in tickets)
    //        {
    //            if (t != null)
    //                Console.WriteLine(t);
    //        }
    //    }
    //    public void OpenCinema()
    //    {
    //        Console.WriteLine("========== Cinema Opened ==========");
    //        projector.Start();
    //    }
    //    public void CloseCinema()
    //    {
    //        Console.WriteLine("\n========== Cinema Closed ==========");
    //        projector.Stop();
    //    }
    //}

    #endregion


    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            #region  Part 01 : Theoretical Questions

            #region Q1 
            //a) A University has Departments. If the university is closed, the departments no longer exist
            //  Composition

            //b) A Driver uses a Car. The driver does not own the car.
            //  Association

            //c) A Dog is an Animal.
            //  Inheritance

            //d) A Team has Players. If the team is deleted, the players still exist.
            //  Aggregation

            //e) A method receives a Logger as a parameter and calls it inside the method only.
            //  Dependency
            #endregion


            #region Q2
            // a) protected field :
            // accessible in child class even if it is in another assembly
            // not accessible from outside using an object instance


            // b) protected internal : accessible from same assembly and from derived classes in other assemblies
            // private protected : accessible from same assembly and from derived classes in same assembly

            // c) sealed class : prevents inheritance
            // sealed method ": prevents overriding in child classes


            // d) yes , you can create objects from sealed classes because sealed only prevents inheritance not object creation
            #endregion


            #endregion


            #region Part 02 : Practical 
            //Cinema cinema = new Cinema("City Center");
            //cinema.OpenCinema();
            //Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            //Ticket t2 = new VIPTicket("Avengers", 200, true);
            //Ticket t3 = new IMAXTicket("Dune", 180, false);
            //cinema.AddTicket(t1);
            //cinema.AddTicket(t2);
            //cinema.AddTicket(t3);
            //cinema.PrintAllTickets();
            //Console.WriteLine("\n========== Statistics ==========");
            //Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());
            //Console.WriteLine("\nBooking Ref 1: BK-1");
            //Console.WriteLine("Booking Ref 2: BK-2");
            //cinema.CloseCinema();

            #endregion
        }
    }
}
