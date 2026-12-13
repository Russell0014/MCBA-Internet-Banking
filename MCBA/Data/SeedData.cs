using MCBA.Helpers;
using MCBA.Models;
using Newtonsoft.Json;

// Add this

namespace MCBA.Data;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        const string url = "https://gist.githubusercontent.com/Russell0014/b812bc1a8d4e4d03bc196b8236f105fd/raw/dd415fa76b8937df8a8c5736ca25594f97e75692/seeddata.json";
        var context = serviceProvider.GetRequiredService<DatabaseContext>();

        using var client = new HttpClient();
        var json = client.GetStringAsync(url).Result;

        var settings = new JsonSerializerSettings
        {
            DateFormatString = "dd/MM/yyyy hh:mm:ss tt",
            Converters = { new AccountTypeConverter() }
        };

        var customers = JsonConvert.DeserializeObject<Customer[]>(json, settings);

        if (context.Customers.Any())
            return;

        // Sets TransactionType to Deposit and calculates balances
        foreach (var customer in customers)
            foreach (var account in customer.Accounts)
            {
                decimal balance = 0;
                foreach (var transaction in account.Transactions)
                {
                    transaction.TransactionType = TransactionType.Deposit;
                    balance += transaction.Amount;
                }

                account.Balance = balance;
            }

        // Adds to db context
        foreach (var customer in customers) context.Customers.Add(customer);

        //Adds payee seed data
        context.AddRange(
            new Payee
            {
                Name = "Telstra",
                Address = "242 Exhibition Street",
                City = "Melbourne",
                State = "VIC",
                Postcode = "3000",
                Phone = "(03) 8647 4000"
            },
            new Payee
            {
                Name = "Optus",
                Address = "1 Lyonpark Road",
                City = "Sydney",
                State = "NSW",
                Postcode = "2113",
                Phone = "(02) 7233 2612"
            },
            new Payee
            {
                Name = "AGL Energy",
                Address = "699 Bourke St",
                City = "Docklands",
                State = "VIC",
                Postcode = "3008",
                Phone = "(03) 9077 5329"
            }
        );

        // Save changes to the database
        context.SaveChanges();

        Console.WriteLine($"Successfully seeded {customers.Length} customers to the database.");
    }
}