// Task 01 - Shipment Reference Validation

using System.Text;

string? reference;

while (true)
{
    Console.Write("Shipment reference: ");
    reference = Console.ReadLine();

    reference = reference?.Trim().ToUpperInvariant();

    bool isValidReference = true;

    if (reference == null)
    {
        Console.WriteLine("Reference cannot be null.");
        return;
    }
    else if (reference.Length != 7 || !reference.StartsWith("SH-"))
    {
        isValidReference = false;
    }

    if (isValidReference)
    {
        for (int i = 3; i < reference.Length; i++)
        {
            if (!char.IsAsciiDigit(reference[i]))
            {
                isValidReference = false;
                break;
            }
        }
    }

    if (!isValidReference)
    {
        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
        continue;
    }
    else
    {
        break;
    }
}

// Task 02 - Customer Name Validation

string? customerName;

while (true)
{
    Console.Write("Customer name: ");
    customerName = Console.ReadLine();

    if (customerName == null)
    {
        Console.WriteLine("Customer name cannot be empty.");
        return;
    }

    if (string.IsNullOrWhiteSpace(customerName))
    {
        Console.WriteLine("Invalid name. Use letters and spaces only.");
        continue;
    }

    customerName = customerName.Trim();

    bool isValidName = true;
    bool isFirstChar = true;

    StringBuilder sb = new StringBuilder();

    for (int i = 0; i < customerName.Length; i++)
    {
        char c = customerName[i];

        if (!char.IsLetter(c) && c != ' ')
        {
            isValidName = false;
            break;
        }

        if (isFirstChar)
        {
            sb.Append(char.ToUpperInvariant(c));
            isFirstChar = false;
        }
        else if (char.IsLetter(c))
        {
            sb.Append(char.ToLowerInvariant(c));
        }

        if (c == ' ' && char.IsLetter(customerName[i + 1]))
        {
            isFirstChar = true;
            sb.Append(' ');
        }

    }

    if (isValidName)
    {
        customerName = sb.ToString();
        break;
    }
    else
    {
        Console.WriteLine("Invalid name. Use letters and spaces only.");
        continue;
    }
}

// Task 03 - Origin, Destination and Category

string? origin;

while (true)
{
    Console.Write("Origin: ");
    origin = Console.ReadLine();

    if (origin == null)
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        return;
    }

    origin = origin.Trim();

    bool result = origin.Equals("Cairo", StringComparison.OrdinalIgnoreCase)
               || origin.Equals("Berlin", StringComparison.OrdinalIgnoreCase)
               || origin.Equals("Dubai", StringComparison.OrdinalIgnoreCase);

    if (!result)
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        continue;
    }

    origin = char.ToUpperInvariant(origin[0]) + origin.Substring(1).ToLowerInvariant();

    break;
}

string? destination;

while (true)
{
    Console.Write("Destination: ");
    destination = Console.ReadLine();

    if (destination == null)
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        return;
    }

    destination = destination.Trim();

    bool result = destination.Equals("Cairo", StringComparison.OrdinalIgnoreCase)
               || destination.Equals("Berlin", StringComparison.OrdinalIgnoreCase)
               || destination.Equals("Dubai", StringComparison.OrdinalIgnoreCase);

    if (!result)
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        continue;
    }

    bool isSameCenter = origin.Equals(destination, StringComparison.OrdinalIgnoreCase);

    if (isSameCenter)
    {
        Console.WriteLine("Destination must be different from origin.");
        continue;
    }

    destination = char.ToUpperInvariant(destination[0]) + destination.Substring(1).ToLowerInvariant();

    break;
}

string? category;

while (true)
{
    Console.Write("Category (Express / Standard / Heavy Cargo): ");
    category = Console.ReadLine();

    if (category == null)
    {
        Console.WriteLine("Unknown category.");
        return;
    }

    category = category.Trim();

    bool result = category.Equals("Standard", StringComparison.OrdinalIgnoreCase)
               || category.Equals("Express", StringComparison.OrdinalIgnoreCase)
               || category.Equals("Heavy Cargo", StringComparison.OrdinalIgnoreCase);

    if (!result)
    {
        Console.WriteLine("Unknown category.");
        continue;
    }

    category = char.ToUpperInvariant(category[0]) + category.Substring(1).ToLowerInvariant();

    if (category.Equals("Heavy cargo", StringComparison.OrdinalIgnoreCase))
    {
        category = "Heavy Cargo";
    }

    break;
}
