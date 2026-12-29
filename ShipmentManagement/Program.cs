// Task 01 - Shipment Reference Validation

using System.Globalization;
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

// Task 04 - time Validation

TimeZoneInfo berlinTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
TimeZoneInfo cairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");
TimeZoneInfo dubaiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dubai");

TimeZoneInfo originTimeZone = origin switch
{
    "Berlin" => berlinTimeZone,
    "Cairo" => cairoTimeZone,
    "Dubai" => dubaiTimeZone,
    _ => throw new InvalidOperationException("Unknown origin center.")
};

DateTime registrationDateTime;

while (true)
{
    Console.Write("Registration date (yyyy-MM-dd): ");
    string? dateInput = Console.ReadLine();

    Console.Write("Registration time (HH:mm): ");
    string? timeInput = Console.ReadLine();

    if (dateInput == null || timeInput == null)
    {
        Console.WriteLine("Invalid date or time.");
        return;
    }

    dateInput = dateInput.Trim();
    timeInput = timeInput.Trim();

    bool isValidDateTime = DateTime.TryParseExact(
    dateInput + " " + timeInput,
    "yyyy-MM-dd HH:mm",
    CultureInfo.InvariantCulture,
    DateTimeStyles.None,
    out registrationDateTime
    );

    if (!isValidDateTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }
    else if (originTimeZone.IsInvalidTime(registrationDateTime))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }
    else if (originTimeZone.IsAmbiguousTime(registrationDateTime))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }
    else
    {
        break;
    }
}

// Task 05 - Dispatch Time Calculation

TimeSpan openingTime;
TimeSpan cutoffTime;

switch (origin)
{
    case "Berlin":
        openingTime = new TimeSpan(8, 0, 0);
        cutoffTime = new TimeSpan(15, 0, 0);
        break;

    case "Cairo":
        openingTime = new TimeSpan(9, 0, 0);
        cutoffTime = new TimeSpan(14, 0, 0);
        break;

    case "Dubai":
        openingTime = new TimeSpan(8, 0, 0);
        cutoffTime = new TimeSpan(16, 0, 0);
        break;

    default:
        throw new InvalidOperationException("Unknown origin.");
}

DayOfWeek registrationDay = registrationDateTime.DayOfWeek;

TimeSpan registrationTime = registrationDateTime.TimeOfDay;

bool IsWorkingDay(string center, DayOfWeek day)
{
    return center switch
    {
        "Berlin" => day != DayOfWeek.Saturday
                 && day != DayOfWeek.Sunday,

        "Cairo" => day != DayOfWeek.Friday
                && day != DayOfWeek.Saturday,

        "Dubai" => day != DayOfWeek.Sunday,

        _ => false
    };
}

bool isWorkingDay = IsWorkingDay(origin, registrationDay);

DateTime dispatchDateTime;

if (isWorkingDay && registrationTime < openingTime)
{
    dispatchDateTime = registrationDateTime.Date.Add(openingTime);
}
else if (isWorkingDay &&
         registrationTime >= openingTime &&
         registrationTime <= cutoffTime)
{
    dispatchDateTime = registrationDateTime;
}
else
{
    DateTime nextWorkingDate = registrationDateTime.Date.AddDays(1);

    while (!IsWorkingDay(origin, nextWorkingDate.DayOfWeek))
    {
        nextWorkingDate = nextWorkingDate.AddDays(1);
    }

    dispatchDateTime = nextWorkingDate.Add(openingTime);
}

DateTime dispatchUtc =
    TimeZoneInfo.ConvertTimeToUtc(
        dispatchDateTime,
        originTimeZone
    );

TimeZoneInfo destinationTimeZone = destination switch
{
    "Berlin" => berlinTimeZone,
    "Cairo" => cairoTimeZone,
    "Dubai" => dubaiTimeZone,
    _ => throw new InvalidOperationException("Unknown destination.")
};

DateTime destinationLocalTime =
    TimeZoneInfo.ConvertTimeFromUtc(
        dispatchUtc,
        destinationTimeZone
    );


// Task 06 - Delivery Deadline Calculation

int requiredWorkingDays = category switch
{
    "Express" => 1,
    "Standard" => 3,
    "Heavy Cargo" => 5,
    _ => throw new InvalidOperationException("Unknown category.")
};

TimeSpan closingTime = destination switch
{
    "Berlin" => new TimeSpan(17, 0, 0),
    "Cairo" => new TimeSpan(16, 0, 0),
    "Dubai" => new TimeSpan(18, 0, 0),
    _ => throw new InvalidOperationException("Unknown destination.")
};

DateTime deadlineDate = destinationLocalTime.Date;

int countedWorkingDays = 0;

while (countedWorkingDays < requiredWorkingDays)
{
    deadlineDate = deadlineDate.AddDays(1);

    if (IsWorkingDay(destination, deadlineDate.DayOfWeek))
    {
        countedWorkingDays++;
    }
}

DateTime deadlineDateTime = deadlineDate.Add(closingTime);

DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(
    deadlineDateTime,
    destinationTimeZone
);


// Task 07 - Shipment Status and Trip Time

DateTime currentUtc = new DateTime(
    2026, 12, 24, 15, 0, 0,
    DateTimeKind.Utc
);

bool isDelivered;
string status;

DateTime? actualDeliveryDateTime = null;
DateTime? actualDeliveryUtc = null;
TimeSpan? tripTime = null;

while (true)
{
    Console.Write("Delivered? (Y/N): ");
    string? deliveredInput = Console.ReadLine();

    if (deliveredInput == null)
    {
        return;
    }

    deliveredInput = deliveredInput.Trim().ToUpperInvariant();

    if (deliveredInput == "Y")
    {
        isDelivered = true;
        break;
    }
    else if (deliveredInput == "N")
    {
        isDelivered = false;
        break;
    }

    Console.WriteLine("Invalid input. Enter Y or N.");
}

if (isDelivered)
{
    while (true)
    {
        Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");
        string? deliveryInput = Console.ReadLine();

        if (deliveryInput == null)
        {
            return;
        }

        deliveryInput = deliveryInput.Trim();

        bool isValidDelivery = DateTime.TryParseExact(
            deliveryInput,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime deliveryDate
        );

        if (!isValidDelivery)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (destinationTimeZone.IsInvalidTime(deliveryDate) ||
            destinationTimeZone.IsAmbiguousTime(deliveryDate))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        DateTime deliveryUtc = TimeZoneInfo.ConvertTimeToUtc(
            deliveryDate,
            destinationTimeZone
        );

        if (deliveryUtc < dispatchUtc ||
            deliveryUtc > currentUtc)
        {
            Console.WriteLine("Delivery time is not possible.");
            continue;
        }

        actualDeliveryDateTime = deliveryDate;
        actualDeliveryUtc = deliveryUtc;

        tripTime = deliveryUtc - dispatchUtc;

        if (deliveryUtc <= deadlineUtc)
        {
            status = "Delivered on Time";
        }
        else
        {
            status = "Delivered Late";
        }

        break;
    }
}
else
{
    if (currentUtc < dispatchUtc)
    {
        status = "Scheduled";
    }
    else if (currentUtc <= deadlineUtc)
    {
        status = "In Transit";
    }
    else
    {
        status = "Overdue";
    }
}

// Task 08 - Shipment Report

string FormatDuration(TimeSpan duration)
{
    string dayUnit = duration.Days == 1 ? "day" : "days";
    string hourUnit = duration.Hours == 1 ? "hour" : "hours";
    string minuteUnit = duration.Minutes == 1 ? "minute" : "minutes";

    return $"{duration.Days} {dayUnit}, " +
           $"{duration.Hours} {hourUnit}, " +
           $"{duration.Minutes} {minuteUnit}";
}

StringBuilder report = new StringBuilder();

void AppendReportLine(string label, string value)
{
    report.AppendLine($"{label.PadRight(17)}: {value}");
}

report.AppendLine(new string('=', 40));
report.AppendLine("SHIPMENT REPORT");
report.AppendLine(new string('=', 40));

AppendReportLine("Reference", reference);
AppendReportLine("Customer", customerName);
AppendReportLine("Route", $"{origin} to {destination}");
AppendReportLine("Category", category);

AppendReportLine(
    "Registered",
    $"{registrationDateTime:yyyy-MM-dd HH:mm} ({origin})"
);

AppendReportLine(
    "Dispatch",
    $"{dispatchDateTime:yyyy-MM-dd HH:mm} ({origin})"
);

AppendReportLine(
    "Dispatch UTC",
    $"{dispatchUtc:yyyy-MM-dd HH:mm} UTC"
);

AppendReportLine(
    "Destination Time",
    $"{destinationLocalTime:yyyy-MM-dd HH:mm} ({destination})"
);

AppendReportLine(
    "Deadline",
    $"{deadlineDateTime:yyyy-MM-dd HH:mm} ({destination})"
);

if (isDelivered &&
    actualDeliveryDateTime.HasValue &&
    tripTime.HasValue)
{
    AppendReportLine(
        "Delivered",
        $"{actualDeliveryDateTime.Value:yyyy-MM-dd HH:mm} ({destination})"
    );

    AppendReportLine(
        "Trip Time",
        FormatDuration(tripTime.Value)
    );
}
else
{
    AppendReportLine("Delivered", "not delivered yet");
}

AppendReportLine("Status", status);

report.AppendLine(new string('=', 40));

Console.Write(report.ToString());
