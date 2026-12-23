{ // Шаг 1. or: несколько значений в одном case (пятница теперь тоже выходной)
    int dayNumber = 6;
    switch (dayNumber)
    {
        case 5 or 6 or 7:
            Console.WriteLine("Выходной");
            break;
        default:
            Console.WriteLine("Будний");
            break;
    }
}

{ // Шаг 2. and: диапазоны (границы изменены по заданию)
    int score = 78;
    switch (score)
    {
        case >= 0 and < 40:
            Console.WriteLine("Неудовлетворительно");
            break;
        case >= 40 and < 60:
            Console.WriteLine("Удовлетворительно");
            break;
        case >= 60 and < 80:
            Console.WriteLine("Хорошо");
            break;
        case >= 80 and <= 100:
            Console.WriteLine("Отлично");
            break;
        default:
            Console.WriteLine("Некорректный балл");
            break;
    }
}

{ // Шаг 3. switch expression (задание: категории температуры)
    int temperature = 20;
    string result = temperature switch
    {
        < 0 => "Мороз",
        < 15 => "Прохладно",
        < 25 => "Комфортно",
        < 35 => "Жарко",
        _ => "Очень жарко"
    };
    Console.WriteLine(result);
}

{ // Шаг 4. not (задание: teacher отдельно, остальные кроме admin — ограниченный доступ)
    string role = "user";
    string roleResult = role switch
    {
        "admin" => "Полный доступ",
        "teacher" => "Доступ преподавателя",
        not "admin" => "Ограниченный доступ"
    };
    Console.WriteLine(roleResult);
}

{ // Шаг 4. when (вход только при двух условиях)
    int age = 20;
    bool hasTicket = true;
    switch (age)
    {
        case >= 18 when hasTicket:
            Console.WriteLine("Вход разрешён");
            break;
        case >= 18:
            Console.WriteLine("Нет билета");
            break;
        default:
            Console.WriteLine("Возраст не подходит");
            break;
    }
}

{ // Шаг 5. goto case (просто посмотреть, как работает)
    int level = 2;
    switch (level)
    {
        case 1:
            Console.WriteLine("Начальный уровень");
            break;
        case 2:
            Console.WriteLine("Средний уровень");
            goto case 1;
        case 3:
            Console.WriteLine("Продвинутый уровень");
            break;
    }
}

{ // Самостоятельная задача А: время года
    Console.Write("Введите номер месяца: ");
    int month = int.Parse(Console.ReadLine()!);

    string season = month switch
    {
        12 or 1 or 2 => "Зима",
        3 or 4 or 5 => "Весна",
        6 or 7 or 8 => "Лето",
        9 or 10 or 11 => "Осень",
        _ => "Неверный месяц"
    };
    Console.WriteLine(season);
}

{ // Самостоятельная задача Б: категория возраста
    Console.Write("Введите возраст: ");
    int years = int.Parse(Console.ReadLine()!);

    string category = years switch
    {
        < 0 => "Ошибка",
        < 7 => "Ребёнок",
        < 18 => "Подросток",
        < 65 => "Взрослый",
        _ => "Пенсионер"
    };
    Console.WriteLine(category);
}
{ // Индивидуальный вариант: генератор
    Console.Write("Введите свою фамилию: ");
    string surname = Console.ReadLine()!.Trim();

    if (string.IsNullOrEmpty(surname))
    {
        Console.WriteLine("Фамилия не введена. Завершение работы.");
        return;
    }

    Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

    var assigned = Enumerable.Range(1, 10)
        .OrderBy(_ => rnd.Next())
        .Take(2)
        .OrderBy(x => x)
        .ToList();

    Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
}


{ // Индивидуальный вариант №3: режим работы магазина
    Console.Write("Введите день недели: ");
    string weekDay = Console.ReadLine()!.Trim().ToLower();

    string workHours = weekDay switch
    {
        "понедельник" or "вторник" or "среда" or "четверг" or "пятница" => "9:00 - 21:00",
        "суббота" => "10:00 - 20:00",
        "воскресенье" => "10:00 - 18:00",
        _ => "День не распознан"
    };
    Console.WriteLine(workHours);
}

{ // Индивидуальный вариант №9: тариф по времени
    Console.Write("Введите час (0–23): ");
    int currentHour = int.Parse(Console.ReadLine()!);

    string tariff = currentHour switch
    {
        < 0 => "Ошибка",
        < 6 => "Ночной тариф",
        < 10 => "Утренний тариф",
        < 18 => "Дневной тариф",
        < 24 => "Вечерний тариф",
        _ => "Ошибка"
    };
    Console.WriteLine(tariff);
}
