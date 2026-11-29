
using System;


Console.WriteLine("==================================");
Console.WriteLine("     TeleBirr Top-Up Calculator");
Console.WriteLine("==================================");

string[] customerNames = new string[5];
string[] networks = new string[5];

decimal[] amounts = new decimal[5];
decimal[] bonuses = new decimal[5];
decimal[] extraBonuses = new decimal[5];
decimal[] totals = new decimal[5];

decimal grandTotal = 0;

// Capture five top-ups
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"\nCustomer {i + 1}");

    Console.Write("Customer name: ");
    customerNames[i] = Console.ReadLine() ?? "";

    Console.Write("Network (Ethio Telecom / Safaricom): ");
    networks[i] = Console.ReadLine() ?? "";

    // Validate network
    while (networks[i] != "Ethio Telecom" &&
           networks[i] != "Safaricom")
    {
        Console.Write("Invalid network. Enter again: ");
        networks[i] = Console.ReadLine() ?? "";
    }

    // Validate amount
    decimal amount;

    while (true)
    {
        Console.Write("Top-up amount (ETB): ");

        string input = Console.ReadLine() ?? "";

        if (decimal.TryParse(
            input,
            out amount)
            && amount > 0
            && amount <= 5000)
        {
            break;
        }

        Console.WriteLine(
            "Invalid amount! Enter between 0 and 5000 ETB."
        );
    }

    amounts[i] = amount;
}

// Calculate bonuses
for (int i = 0; i < 5; i++)
{
    decimal bonusRate = networks[i] switch
    {
        "Ethio Telecom" => 0.05m,
        "Safaricom" => 0.03m,
        _ => 0m
    };

    bonuses[i] = amounts[i] * bonusRate;

    extraBonuses[i] = amounts[i] >= 1000 ? 2m : 0m;

    totals[i] = amounts[i] + bonuses[i] + extraBonuses[i];

    grandTotal += totals[i];
}

// Print receipt
Console.WriteLine("\n================ TOP-UP RECEIPT ================");

Console.WriteLine(
    $"{"Customer",-15} {"Network",-18} {"Amount",10} {"Bonus",10} {"Extra",8} {"Total",10}"
);

Console.WriteLine(new string('-', 75));

for (int i = 0; i < 5; i++)
{
    Console.WriteLine(
        $"{customerNames[i],-15} " +
        $"{networks[i],-18} " +
        $"{amounts[i],10:N2} " +
        $"{bonuses[i],10:N2} " +
        $"{extraBonuses[i],8:N2} " +
        $"{totals[i],10:N2}"
    );
}

Console.WriteLine(new string('-', 75));

Console.WriteLine($"{"GRAND TOTAL",-63} {grandTotal,10:N2} ETB");

Console.WriteLine("================================================");

