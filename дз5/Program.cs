using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// ================= ЗАДАЧА 2: СТУДЕНТ =================
class Student
{
    public string Фамилия, Имя, Экзамен;
    public int ГодРождения, Баллы;

    public Student(string фамилия, string имя, int год, string экзамен, int баллы)
    {
        Фамилия = фамилия; Имя = имя; ГодРождения = год; Экзамен = экзамен; Баллы = баллы;
    }

    public override string ToString() => $"{Фамилия} {Имя} | {ГодРождения} | {Экзамен} | {Баллы}";
}

// ================= ЗАДАЧА 3: БАБУЛЯ =================
class Бабуля
{
    public string Имя;
    public int Возраст;
    public List<string> Болезни = new List<string>();
    public List<string> Лекарства = new List<string>();

    public Бабуля(string имя, int возраст) { Имя = имя; Возраст = возраст; }

    public void ДобавитьБолезнь(string болезнь, string лекарство)
    {
        Болезни.Add(болезнь); Лекарства.Add(лекарство);
    }
}

// ================= ЗАДАЧА 3: БОЛЬНИЦА =================
class Больница
{
    public string Название;
    public List<string> ЛечимыеБолезни = new List<string>();
    public int Вместимость;
    public List<Бабуля> Пациенты = new List<Бабуля>();

    public Больница(string название, int вместимость, params string[] болезни)
    {
        Название = название; Вместимость = вместимость;
        ЛечимыеБолезни.AddRange(болезни);
    }

    public bool ЕстьМесто() => Пациенты.Count < Вместимость;

    public bool Лечит(Бабуля б)
    {
        if (б.Болезни.Count == 0) return true;
        int лечимых = б.Болезни.Count(x => ЛечимыеБолезни.Contains(x));
        return лечимых > б.Болезни.Count / 2.0;
    }

    public void Принять(Бабуля б) => Пациенты.Add(б);

    public double ПроцентЗаполненности() => Вместимость == 0 ? 0 : (double)Пациенты.Count / Вместимость * 100;
}

class Program
{
    static void Main()
    {
        Задача1();
        Задача2();
        Задача3();
        Console.ReadKey();
    }

    // ================= ЗАДАЧА 1 =================
    static void Задача1()
    {
        Console.WriteLine("\n===== ЗАДАЧА 1 =====");

        List<string> pictures = new List<string>();
        for (int i = 1; i <= 32; i++)
        {
            pictures.Add($"pic{i}.jpg");
            pictures.Add($"pic{i}.jpg");
        }

        Console.WriteLine("Исходный:");
        for (int i = 0; i < pictures.Count; i++) Console.Write($"{i}:{pictures[i]} ");
        Console.WriteLine();

        Random rnd = new Random();
        for (int i = pictures.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(0, i + 1);
            string t = pictures[i]; pictures[i] = pictures[j]; pictures[j] = t;
        }

        Console.WriteLine("Перемешанный:");
        for (int i = 0; i < pictures.Count; i++) Console.Write($"{i}:{pictures[i]} ");
        Console.WriteLine();
    }

    // ================= ЗАДАЧА 2 =================
    static void Задача2()
    {
        Console.WriteLine("\n===== ЗАДАЧА 2 =====");
        string path = @"D:\Влад\Downloads\fio_mail.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не найден");
        }

        Dictionary<string, Student> students = new Dictionary<string, Student>();
        foreach (string line in File.ReadAllLines(path))
        {
            string[] p = line.Split(';');
            Student s = new Student(p[0], p[1], int.Parse(p[2]), p[3], int.Parse(p[4]));
            students[$"{s.Фамилия} {s.Имя}"] = s;
        }

        while (true)
        {
            Console.WriteLine("\nМеню: Новый студент / Удалить / Сортировать / Выход");
            Console.Write("Команда: ");
            string cmd = Console.ReadLine();
            if (cmd == "Выход") break;

            if (cmd == "Новый студент")
            {
                Console.Write("Фамилия: "); string fam = Console.ReadLine();
                Console.Write("Имя: "); string name = Console.ReadLine();
                Console.Write("Год: "); int year = int.Parse(Console.ReadLine());
                Console.Write("Экзамен: "); string exam = Console.ReadLine();
                Console.Write("Баллы: "); int score = int.Parse(Console.ReadLine());
                students[$"{fam} {name}"] = new Student(fam, name, year, exam, score);
                Console.WriteLine("Добавлен.");
            }
            else if (cmd == "Удалить")
            {
                Console.Write("Фамилия: "); string fam = Console.ReadLine();
                Console.Write("Имя: "); string name = Console.ReadLine();
                Console.WriteLine(students.Remove($"{fam} {name}") ? "Удалён." : "Не найден.");
            }
            else if (cmd == "Сортировать")
            {
                foreach (var s in students.Values.OrderBy(x => x.Баллы))
                    Console.WriteLine(s);
            }
        }
    }

    // ================= ЗАДАЧА 3 =================
    static void Задача3()
    {
        Console.WriteLine("\n===== ЗАДАЧА 3 =====");

        Stack<Больница> больницы = new Stack<Больница>();
        больницы.Push(new Больница("Городская", 2, "Простуда", "Грипп"));
        больницы.Push(new Больница("Кардиоцентр", 1, "Гипертония", "Аритмия"));
        больницы.Push(new Больница("Терапевтическая", 3, "Простуда", "Гастрит", "Грипп"));

        Queue<Бабуля> бабули = new Queue<Бабуля>();
        List<Бабуля> всеБабули = new List<Бабуля>();

        Console.WriteLine("Ввод бабуль (пустое имя — конец):");
        while (true)
        {
            Console.Write("Имя: "); string имя = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(имя)) break;
            Console.Write("Возраст: "); int возраст = int.Parse(Console.ReadLine());
            Бабуля б = new Бабуля(имя, возраст);
            Console.Write("Сколько болезней? "); int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Болезнь {i + 1}: "); string бол = Console.ReadLine();
                Console.Write($"Лекарство от {бол}: "); string лек = Console.ReadLine();
                б.ДобавитьБолезнь(бол, лек);
            }
            бабули.Enqueue(б);
            всеБабули.Add(б);
        }

        while (бабули.Count > 0)
        {
            Бабуля б = бабули.Dequeue();
            Больница найдена = null;

            foreach (Больница бл in больницы)
                if (бл.ЕстьМесто() && бл.Лечит(б)) { найдена = бл; break; }

            if (найдена == null && б.Болезни.Count == 0)
                foreach (Больница бл in больницы)
                    if (бл.ЕстьМесто()) { найдена = бл; break; }

            if (найдена != null) { найдена.Принять(б); Console.WriteLine($"{б.Имя} → {найдена.Название}"); }
            else Console.WriteLine($"{б.Имя} осталась на улице плакать :(");
        }

        Console.WriteLine("\n--- БАБУЛИ ---");
        foreach (Бабуля б in всеБабули)
            Console.WriteLine($"{б.Имя} ({б.Возраст}): {string.Join(", ", б.Болезни)}");

        Console.WriteLine("\n--- БОЛЬНИЦЫ ---");
        foreach (Больница бл in больницы)
        {
            Console.WriteLine($"\n{бл.Название} (вместимость {бл.Вместимость})");
            Console.WriteLine($"Лечит: {string.Join(", ", бл.ЛечимыеБолезни)}");
            Console.WriteLine($"Пациентов: {бл.Пациенты.Count}");
            Console.WriteLine($"Заполненность: {бл.ПроцентЗаполненности():F1}%");
            foreach (Бабуля б in бл.Пациенты)
                Console.WriteLine($"  - {б.Имя} ({б.Возраст})");
        }
    }
    
    }
}