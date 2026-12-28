// Task 01 - Shipment Reference Validation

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