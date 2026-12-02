//Task1

// try
// {
//     System.Console.Write("Enter First number: ");
//     int a = Convert.ToInt32(Console.ReadLine());
//     System.Console.Write("Enter Second number: ");
//     int b = Convert.ToInt32(Console.ReadLine());


//     System.Console.WriteLine($"Резултать: {a/b}");
// }
// catch (DivideByZeroException ex)
// {
//     System.Console.WriteLine($"Делить на нол нельзя - {ex.Message}");
// }
// catch(FormatException ex)
// {
//     System.Console.WriteLine($"введите число {ex.Message}");
// }
// finally
// {
//     System.Console.WriteLine("Финиш!");
// }

//Task2

// DateTime dateTime = DateTime.Now;
// dateTime.ToString("yyyy-MM-dd HH:mm:ss");
// System.Console.WriteLine(dateTime.ToString(("yyyy-MM-dd HH:mm:ss")));

//Task3


// System.Console.WriteLine("Enter a date (YYYY-MM-DD):");
// string a = Console.ReadLine();
// DateTime dateTime = DateTime.Parse(a);
// TimeSpan b = DateTime.Today - dateTime;
// System.Console.WriteLine(b.Days);


//Task4

// System.Console.Write("Enter number of month between 1 and 12: ");

// int n = int.Parse(Console.ReadLine());

// System.Console.WriteLine($"{n}.{(Months)n}.");

// public enum Months
// {
//     January = 1,
//     Feburary,
//     March,
//     Aprel,
//     May,
//     June,
//     July,
//     August,
//     September,
//     October,
//     November,
//     December
// }

//Task5


// System.Console.Write("Enter color Red, Blue or Green: ");
// string a = Console.ReadLine();


// Color selectedColor = (Color)Enum.Parse(typeof(Color), a, true);
// switch (selectedColor)
// {
//     case Color.Red:
//     {
//         Console.WriteLine("RGB: 255, 0, 0");
//     }
//         break;
//         case Color.Green:
//         {
//                     Console.WriteLine("RGB: 0, 255, 0");
//         }
//         break;
//             case Color.Blue:
//         {
//                     Console.WriteLine("RGB: 0, 0, 255");
//         }
//         break;

// }


// public enum Color
// {
//     Red,
//     Green,
//     Blue
// }

//Task6

// System.Console.Write("Enter your order number (0-4)");
// int a = Convert.ToInt32(Console.ReadLine());

//  System.Console.WriteLine($"{(Order)a}.");

// public enum Order
// {
//     New,
//     Processing,
//     Shipped,
//     Delivered,
//     Cancelled
// }

//Task7

// System.Console.WriteLine();



// public enum UserType
// {
//     Guest,
//     Member,
//     VIP
// }

