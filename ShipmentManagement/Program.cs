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