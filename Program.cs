Console.WriteLine("Привет! Я искусственный интеллект, созданный помочь тебе в разных делах.");
Console.WriteLine("Как тебя зовут?");
string name = Console.ReadLine();
Console.WriteLine($"Приятно познакомиться, {name}!");
Console.WriteLine("Сколько тебе лет?");
string age = Console.ReadLine();
int number = int.Parse(age);

if (number < 18)
{
    Console.WriteLine("Юн");
}

if (number < 60 && number > 18)
{
    Console.WriteLine("В рассвете сил");
}

if (number > 60)
{
    Console.WriteLine("Стар");
}

Console.WriteLine("Чем вам помочь? Выберите один из вариантов:");
Console.WriteLine("1 - Узнать погоду");
Console.WriteLine("2 - Рассказать анекдот");
Console.WriteLine("3 - Дать совет");
Console.WriteLine("4 - Попрощаться");
Console.WriteLine("Введите номер варианта(1-4): ");
string input_choose = Console.ReadLine();
int input = int.Parse(input_choose);

switch (input)
{
    case 1:
            Console.WriteLine("Сегодня солнечно. Одевайтесь на легке");
            break;
    case 2:
            Console.WriteLine("Какие различия у ламината и паркета - половые.");
            break;
    case 3:
            Console.WriteLine("Ни о чём не беспокоиться");
            break;
    case 4:
            Console.WriteLine("Пока!");
            break;
    default:
            Console.WriteLine("Неправильно введённое число");
            break;
}

Console.WriteLine("Спасибо за использование нашего сервиса!");