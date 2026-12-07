






// // 1)
// Console.WriteLine("Salom");
// string text = Console.ReadLine()!;

// string lowerText = text.ToLower();

// Console.WriteLine($"{text} {text}");
// 2)
// Console.Write("");
// string firstName = Console.ReadLine()!;

// Console.Write("");
// string lastName = Console.ReadLine()!;

// Console.WriteLine($"Донишҷӯ /: {firstName} {lastName}");

// 3)
// Console.Write("Введите название любимой игры или фильма: ");
// string title = Console.ReadLine()!;

// Console.Write("Введите жанр: ");
// string genre = Console.ReadLine()!;

// Console.WriteLine($"Советую сыграть в {title} – это отличная игра в жанре {genre}!");

// 4)
// Console.Write("Введите имя: ");
// string name = Console.ReadLine()!;

// Console.WriteLine("*********");
// Console.WriteLine($"*  {name}  *");
// Console.WriteLine("*********");


// 5

// Console.Write("Введите целое число: ");
// int number = int.Parse(Console.ReadLine()!);

// int prev = number - 1;
// int next = number + 1;

// Console.WriteLine($"Предыдущее: {prev}, Следующее: {next}");

// 6)

// Console.Write("Введите год рождения: ");
// int birthYear = int.Parse(Console.ReadLine()!);

// int age = 2026 - birthYear;

// Console.WriteLine($"В 2026 году вам исполнится {age} лет.");

// 7)
// Console.Write("Сколько всего кусков пиццы: ");
// double slices = double.Parse(Console.ReadLine()!);

// Console.Write("Сколько человек за столом: ");
// int people = int.Parse(Console.ReadLine()!);

// int perPerson = (int)(slices / people);

// Console.WriteLine($"Каждому достанется по {perPerson} куска.");

// 8)

// Console.Write("Введите количество часов: ");
// int hours = int.Parse(Console.ReadLine()!);

// int minutes = hours * 60;
// int seconds = hours * 3600;

// Console.WriteLine($"В {hours} часах: {minutes} минут или {seconds} секунд.");

// 9)
// Console.Write("Введите цену одного товара: ");
// double price = double.Parse(Console.ReadLine()!);

// Console.Write("Введите количество штук: ");
// int quantity = int.Parse(Console.ReadLine()!);

// double total = price * quantity;

// Console.WriteLine($"Итого к оплате: {total}");

// 10)
Console.Write("Введите число a: ");
int a = int.Parse(Console.ReadLine()!);

Console.Write("Введите число b: ");
int b = int.Parse(Console.ReadLine()!);

int temp = a;
a = b;
b = temp;

Console.WriteLine($"Теперь a = {a}, а b = {b}");

