//ASSIGNMENT 1

System.Console.Write("whats the item price?");
string itemprice = Console.ReadLine() ?? "";

System.Console.Write("whats the quantity?");
string itemquantity = Console.ReadLine() ?? "";
//validate if both inputs are valid
if (decimal.TryParse(itemprice, out decimal price) && 
int.TryParse(itemquantity, out int quantity) &&
price >=0 && quantity >= 0)
{
    decimal subtotal = (price * quantity);
//apply 5%discount only if subtotal >=5000 otherwise 0
    decimal discount = (subtotal >= 5000m) ? subtotal * 0.05m : 0m;
    decimal discountedsubtotal = subtotal - discount;
    //calculate 15% tax
    decimal tax = discountedsubtotal * 0.15m;
    decimal finaltotal = discountedsubtotal + tax;
    System.Console.WriteLine($"subtotal: {subtotal}");
    System.Console.WriteLine($"discount: {discount}");
    System.Console.WriteLine($"tax: {tax:N2}");
    System.Console.WriteLine($"finaltotal: {finaltotal:N2}");
}
else
{
    System.Console.WriteLine("please enter a non negative number");
}

System.Console.WriteLine();
System.Console.WriteLine();




//ASSIGNMENT 2

Console.Write("How many sales figures? ");
if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
{
    Console.WriteLine("Please enter a positive number.");
    return;
}

decimal[] sales = new decimal[count];
for (int i = 0; i < count; i++)
{
    Console.Write($"Enter sale n.o{i + 1}: ");
    if (!decimal.TryParse(Console.ReadLine(), out sales[i]) || sales[i] < 0)
    {
        Console.WriteLine("Please enter a non-negative number.");
        i--; // Go back one step so the user can re-enter this sale
    }
}

decimal total = 0;
decimal highest = sales[0];
decimal lowest = sales[0];
int overTenThousand = 0;

for (int i = 0; i < count; i++)
{
    total = total + sales[i];

    if (sales[i] > highest)
    {
        highest = sales[i];
    }
    if (sales[i] < lowest)
    {
        lowest = sales[i];
    }
    if (sales[i] >= 10000)
    {
        overTenThousand++;
    }
}
decimal average = total / count;

Console.WriteLine($"\nTotal: {total}");
Console.WriteLine($"Average: {average}");
Console.WriteLine($"Highest: {highest}");
Console.WriteLine($"Lowest: {lowest}");
Console.WriteLine($"At least 10,000: {overTenThousand}");


System.Console.WriteLine();
System.Console.WriteLine();


//ASSIGNMENT 3

Dictionary<string, string> staffDirectory = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
staffDirectory.Add("EMP01", "kylie jen");
staffDirectory.Add("EMP02", "nara pat");
staffDirectory.Add("EMP03", "alya sew");
staffDirectory.Add("EMP04", "ken jen");
staffDirectory.Add("EMP05", "brad pitt");

Console.Write("Enter a Staff ID: ");
string searchId = Console.ReadLine() ?? "";

if (staffDirectory.TryGetValue(searchId, out string? staffName))
{
    Console.WriteLine($"Staff Found: {staffName}");
}
else
{
    Console.WriteLine("Staff not found");
}


System.Console.WriteLine();
System.Console.WriteLine();


//ASSIGNMENT 4

Console.Write("Enter employee name: ");
string employeeName = Console.ReadLine() ?? "";

Console.Write("Enter basic salary: ");
if (!decimal.TryParse(Console.ReadLine(), out decimal basicSalary) || basicSalary < 0)
{
    Console.WriteLine("Please enter a non-negative number.");
    return;
}

Console.Write("Enter years of service: ");
if (!int.TryParse(Console.ReadLine(), out int yearsOfService) || yearsOfService < 0)
{
    Console.WriteLine("Please enter a non-negative whole number.");
    return;
}

decimal allowance = CalculateAllowance(basicSalary, yearsOfService);
decimal grossEstimate = basicSalary + allowance;

Console.WriteLine($"Employee Name:    {employeeName}");
Console.WriteLine($"Basic Salary:     {basicSalary:N2}");
Console.WriteLine($"Years of Service: {yearsOfService}");
Console.WriteLine($"Allowance:        {allowance:N2}");
Console.WriteLine($"Gross Estimate:   {grossEstimate:N2}");
Console.WriteLine("\nNote: This calculation is based on a classroom rule its not an official payroll policy.");

decimal CalculateAllowance(decimal salary, int years)
{
    decimal rate = (years >= 5) ? 0.10m : 0.05m;
    return salary * rate;
}

System.Console.WriteLine();
System.Console.WriteLine();




//ASSIGNMENT 5
// Main loop to keep displaying the menu until the user selects Exit (4)
bool running = true;

while (running)
{
    Console.WriteLine("1. Budget Estimate");
    Console.WriteLine("2. Discount Calculator");
    Console.WriteLine("3. Sales Summary");
    Console.WriteLine("4. Exit");
    Console.Write("Select from 1-4): ");

    string choice = Console.ReadLine() ?? "";

    // Route the user's menu choice using a switch statement
    switch (choice)
    {
        case "1":
            RunBudgetEstimate();
            break;
        case "2":
            RunDiscountCalculator();
            break;
        case "3":
            RunSalesSummary();
            break;
        case "4":
            Console.WriteLine("Exiting Business Information Desk. Goodbye!");
            running = false;
            break;
        default:
            Console.WriteLine("Please enter a number between 1 and 4.");
            break;
    }
}

// Method 1: Budget Estimate
static void RunBudgetEstimate()
{
    Console.Write("Enter expected monthly revenue: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal revenue) || revenue < 0)
    {
        Console.WriteLine("Please enter a valid non-negative number for revenue.");
        return;
    }

    Console.Write("Enter expected monthly expenses: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal expenses) || expenses < 0)
    {
        Console.WriteLine("Please enter a valid non-negative number for expenses.");
        return;
    }

    decimal netBalance = revenue - expenses;
    string status = (netBalance >= 0) ? "Surplus (Within Budget)" : "Deficit (Over Budget)";

    Console.WriteLine($"Total Revenue:  {revenue:N2}");
    Console.WriteLine($"Total Expenses: {expenses:N2}");
    Console.WriteLine($"Net Balance:    {netBalance:N2} ({status})");
}

// Method 2: Discount & Tax Calculator 
static void RunDiscountCalculator()
{
    Console.Write("Enter item price: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
    {
        Console.WriteLine("Please enter a valid non-negative item price.");
        return;
    }

    Console.Write("Enter quantity: ");
    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
    {
        Console.WriteLine("Please enter a valid non-negative whole number for quantity.");
        return;
    }

    decimal subtotal = price * quantity;
    decimal discount = (subtotal >= 5000m) ? subtotal * 0.05m : 0m;
    decimal tax = (subtotal - discount) * 0.15m;
    decimal finalTotal = subtotal - discount + tax;

    Console.WriteLine($"Subtotal:    {subtotal:N2}");
    Console.WriteLine($"Discount:    {discount:N2}");
    Console.WriteLine($"Tax (15%):   {tax:N2}");
    Console.WriteLine($"Final Total: {finalTotal:N2}");
}

// --- Method 3: Sales Summary using List<decimal> ---
static void RunSalesSummary()
{
    Console.Write("How many sales entries would you like to record? ");
    if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
    {
        Console.WriteLine("Please enter a whole number greater than 0.");
        return;
    }

    // Store validated sales entries in a List<decimal>
    List<decimal> salesList = new List<decimal>();

    for (int i = 0; i < count; i++)
    {
        Console.Write($"Enter sale #{i + 1}: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal sale) || sale < 0)
        {
            Console.WriteLine("Please enter a non-negative number.");
            i--; // Repeat this entry
        }
        else
        {
            salesList.Add(sale);
        }
    }

    // Calculate summary metrics using a basic loop
    decimal total = 0m;
    decimal highest = salesList[0];
    decimal lowest = salesList[0];

    for (int i = 0; i < salesList.Count; i++)
    {
        total += salesList[i];
        if (salesList[i] > highest) highest = salesList[i];
        if (salesList[i] < lowest) lowest = salesList[i];
    }

    decimal average = total / salesList.Count;

    Console.WriteLine($"Total Sales:   {total:N2}");
    Console.WriteLine($"Average Sales: {average:N2}");
    Console.WriteLine($"Highest Sale:  {highest:N2}");
    Console.WriteLine($"Lowest Sale:   {lowest:N2}");
}
