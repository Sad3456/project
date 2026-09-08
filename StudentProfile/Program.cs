Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();

Console.Write("Введите ваш возраст: ");
int age = int.Parse(Console.ReadLine());

Console.Write("Введите ваш город: ");
string city = Console.ReadLine();

Console.Write("Введите вашу специальность: ");
string specialty = Console.ReadLine();

// Дополнительные вопросы:
Console.Write("Введите ваш курс: ");
string course = Console.ReadLine();

Console.Write("Введите любимый язык программирования: ");
string favLanguage = Console.ReadLine();

Console.WriteLine();
Console.WriteLine("================ АНКЕТА ================");
Console.WriteLine("Имя: " + name);
Console.WriteLine("Возраст: " + age);
Console.WriteLine("Город: " + city);
Console.WriteLine("Специальность: " + specialty);
Console.WriteLine("Курс: " + course);
Console.WriteLine("Любимый язык: " + favLanguage);
Console.WriteLine("========================================");