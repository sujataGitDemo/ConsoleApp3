using System;
using System.Collections.Generic;

class Program
{
    static Accounting accounting = new Accounting();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
           Console.WriteLine("1. New Sale");
            Console.WriteLine("2. View Accounting");
            Console.WriteLine("3. Exit");

            string choice = Console.ReadLine();

            if (choice == "1")
                NewSale();
            else if (choice == "2")
                ShowAccounting();
            else if (choice == "3")
                break;
        }
    }

    static void NewSale()
    {
        Console.Clear();

        var sessions = GetSessions();

        Console.WriteLine("--- SELECT SESSION ---");
        for (int i = 0; i < sessions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {sessions[i].Day} {sessions[i].Hour}:00 - {sessions[i].MovieTitle}");
        }

        int index = int.Parse(Console.ReadLine()) - 1;
        var selected = sessions[index];

        Console.WriteLine("\n--- TICKETS ---");

        int adults = ReadInt("Adults: ");
        int childFree = ReadInt("Children (0-5): ");
        int child = ReadInt("Children (6-11): ");
        int seniors = ReadInt("Seniors (67+): ");

        int payingTickets = adults + child + seniors;

        if (childFree > payingTickets)
        {
            Console.WriteLine("Error: Free children must have paying adult.");
            Console.ReadLine();
            return;
        }

        Console.Write("Campaign code (Enter to skip): ");
        string code = Console.ReadLine();

        decimal ticketTotal = 0;

        ticketTotal += CalculateTicket(adults, selected.Hour, code);
        ticketTotal += CalculateTicket(child, selected.Hour, code, 65);
        ticketTotal += CalculateTicket(seniors, selected.Hour, code, 90);

        Console.WriteLine("\n--- SNACKS ---");
        Console.WriteLine("1. Ahlgrens bilar (22)");
        Console.WriteLine("2. Popcorn + Coca-Cola (43)");
        Console.WriteLine("0. Done");

        decimal snackTotal = 0;

        while (true)
        {
            string input = Console.ReadLine();
            if (input == "0") break;

            if (input == "1")
                snackTotal += 22;
            else if (input == "2")
                snackTotal += 43;
        }

        accounting.AddTicketSale(ticketTotal);
        accounting.AddSnackSale(snackTotal);

        decimal vat25 = CalculateVAT(ticketTotal, 0.25m);
        decimal vat12 = CalculateVAT(snackTotal, 0.12m);

        Console.WriteLine("\n--- RECEIPT ---");
        Console.WriteLine($"Session: {selected.Day} {selected.Hour}:00 - {selected.MovieTitle}");
        Console.WriteLine($"Tickets: {ticketTotal} SEK");
        Console.WriteLine($"Snacks: {snackTotal} SEK");
        Console.WriteLine($"TOTAL: {ticketTotal + snackTotal} SEK");
        Console.WriteLine($"VAT 25%: {Math.Round(vat25, 2)} SEK");
        Console.WriteLine($"VAT 12%: {Math.Round(vat12, 2)} SEK");

        Console.ReadLine();
    }

    static decimal CalculateTicket(int count, int hour, string code, decimal basePrice = -1)
    {
        if (count == 0) return 0;

        decimal price = basePrice;

        if (price == -1)
        {
            if (hour == 13)
                price = 105;
            else
                price = 130;
        }

        price = ApplyCampaign(price, hour, code);

        return price * count;
    }

    static decimal ApplyCampaign(decimal price, int hour, string code)
    {
        if (DateTime.Now.Month == 5 && hour == 18 && code == "MAY26")
            return price * 0.5m;

        return price;
    }

    static decimal CalculateVAT(decimal total, decimal rate)
    {
        return total * (rate / (1 + rate));
    }

    static int ReadInt(string text)
    {
        Console.Write(text);
        return int.Parse(Console.ReadLine());
    }

    static void ShowAccounting()
    {
        Console.Clear();

        Console.WriteLine("--- ACCOUNTING ---");
        Console.WriteLine($"Ticket Sales: {accounting.TotalTicketSales} SEK");
        Console.WriteLine($"Snack Sales: {accounting.TotalSnackSales} SEK");
        Console.WriteLine($"VAT 25%: {Math.Round(accounting.TotalVAT25, 2)} SEK");
        Console.WriteLine($"VAT 12%: {Math.Round(accounting.TotalVAT12, 2)} SEK");

        Console.ReadLine();
    }

    static List<Session> GetSessions()
    {
        return new List<Session>
        {
            new Session("Tue",18,"Furiosa"),
            new Session("Sat",21,"Furiosa"),
            new Session("Thu",21,"Dog Day Afternoon"),
            new Session("Tue",21,"The Fall Guy"),
            new Session("Fri",21,"The Fall Guy"),
            new Session("Wed",18,"Iron Man 3"),
            new Session("Sat",13,"Iron Man 3"),
            new Session("Fri",18,"Civil War"),
            new Session("Sat",18,"Civil War"),
            new Session("Wed",21,"The Room Next Door"),
            new Session("Thu",18,"The Room Next Door")
        };
    }
}

class Session
{
    public string Day;
    public int Hour;
    public string MovieTitle;

    public Session(string day, int hour, string title)
    {
        Day = day;
        Hour = hour;
        MovieTitle = title;
    }
}

class Accounting
{
    public decimal TotalTicketSales = 0;
    public decimal TotalSnackSales = 0;
    public decimal TotalVAT25 = 0;
    public decimal TotalVAT12 = 0;

    public void AddTicketSale(decimal amount)
    {
        TotalTicketSales += amount;
        TotalVAT25 += amount * (0.25m / 1.25m);
    }

    public void AddSnackSale(decimal amount)
    {
        TotalSnackSales += amount;
        TotalVAT12 += amount * (0.12m / 1.12m);
    }
}