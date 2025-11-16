using System;

namespace Chaykalak_10.C_
{
    internal class Progr
    {
        delegate int MathOperation(int a, int b);
        static void Main(string[] args)
        {
            //var mother = new
            //{
            //    Name = "Дракон",
            //    level = 50,
            //    ISboss = true
            //}

            //var products = new[]
            //{
            //    new { Name = "Молоко", Price = 59.99, Category = "Продукты" },
            //    new { Name = "Ноутбук", Price = 49990.00, Category = "Электроника" },
            //    new { Name = "Щётка для зубов", Price = 120.50, Category = "Гигиена" }
            //};

            //Console.WriteLine("Список товаров:");
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.Name} ({product.Category}) - {product.Price} P");
            //}

            //Student student = new Student();
            //student.Name = "Данара";
            //student.University = "ВФ ВолГУ";
            //student.SayHello();
            //Console.WriteLine($"Учится в: {student.University}");


            Dog dog = new Dog { Name = "Бобик" };
            Cat cat = new Cat { Name = "Мурка" };
            dog.Info();
            dog.MakeSound();
            cat.Info();
            cat.MakeSound();


            //Лямбда
            Button button = new Button();
            button.OnClick += () => Console.WriteLine("Кнопка нажата!");
            button.Click();


            //Интерфейсы
            List<ISound> sounds = new List<ISound>
            {
            new Bird(),
            new Phone(),
            };
            foreach (var sound in sounds)
            {
                sound.MakeSound();
            }
            Book book = new Book { Name = "Война и мир" };
            Console.WriteLine(book.Name);
            Duck duck = new Duck();
            ((IFlier)duck).Fly();
            ((ISwimmer)duck).Swim();


            //Полиморфизм
            Animal[] animals = {
            new Dog { Name = "Бобик" },
            new Cat { Name = "Мурка" }
            };
            foreach (var animal in animals)
            {
                animal.Info();
                animal.MakeSound();
            }


            //LINQ
            List<int> numbers = new List<int> { 3, 2, 10, 6, 8, 3, 9, 21, 42, 32, 14, 13, 78, 66, 46, 99 };

            List<int> evenNumbers = new List<int>();
            foreach (var num in numbers)
            {
                if (num % 2 == 0)
                    evenNumbers.Add(num);
            }
            List<int> multiplied = new List<int>();
            foreach (var num in evenNumbers)
            {
                multiplied.Add(num * 10);
            }

            multiplied.Sort((a, b) => b.CompareTo(a));

            Console.WriteLine("Результат (без LINQ):");
            foreach (var num in multiplied)
            {
                Console.WriteLine(num);
            }
            var result = numbers
            .Where(n => n % 2 == 0)
            .Select(n => n * 10)
            .OrderByDescending(n => n);

            Console.WriteLine("Результат (с LINQ):");
            foreach (var num in result)
            {
                Console.WriteLine(num);
            }
            List<string> names = new List<string> { "Анна", "Иван", "Мария", "Пётр" };

            // Без LINQ
            List<string> longNames = new List<string>();
            foreach (var name in names)
            {
                if (name.Length > 4)
                    longNames.Add(name);
            }
            foreach (var name in longNames)
            {
                Console.WriteLine(name);
            }
            // C LINQ
            var linqlongNames = names.Where(name => name.Length > 4);

            foreach (var name in linqlongNames)
            {
                Console.WriteLine(name);
            }
            List<int> nums = new List<int> { 10, 5, 20, 3 };

            // Без LINQ
            int min = nums[0];
            foreach (var num in nums)
            {
                if (num < min)
                    min = num;
            }
            Console.WriteLine($"Минимальное число (без LINQ): {min}");
            List<int> nums2 = new List<int> { 10, 5, 20, 3 };

            //C LINQ
            int linqMin = nums2.Min();
            Console.WriteLine($"Минимальное число (с LINQ): {linqMin}");

            List<int> numbers2 = new List<int> { 1, 2, 3, 4 };

            //Без LINQ
            List<int> squares = new List<int>();
            foreach (var num in numbers2)
            {
                squares.Add(num * num);
            }

            Console.WriteLine("\nКвадраты чисел (без LINQ):");
            Console.WriteLine(string.Join(", ", squares));
            // С LINQ
            var LingSquares = numbers2.Select(n => n * n);
            Console.WriteLine("Квадраты чисел (c LINQ):");
            Console.WriteLine(string.Join(", ", LingSquares));

            List<Student> students = new()
            {
            new Student { Name = "Андрей", Score = 90 },
            new Student { Name = "Вика", Score = 78 },
            new Student { Name = "Денис", Score = 84 },
            new Student { Name = "Лена", Score = 95 },
            new Student { Name = "Олег", Score = 65 }
            };

            List<Student> goodStudents = new List<Student>();
            int total = 0;

            foreach (var s in students)
            {
                total += s.Score;
                if (s.Score > 80)
                    goodStudents.Add(s);
            }

            goodStudents.Sort((a, b) => a.Name.CompareTo(b.Name));

            Console.WriteLine("Студенты с баллом выше 80:");
            foreach (var s in goodStudents)
            {
                Console.WriteLine($"{s.Name} - {s.Score}");
            }

            Console.WriteLine($"Средний балл: {(double)total / students.Count:F1}");

            var goodStudents2 = students
                .Where(s => s.Score > 80)
                .OrderBy(s => s.Name);

            var averageScore = students.Average(s => s.Score);

            Console.WriteLine("Студенты с баллом > 80:");
            foreach (var s in goodStudents2)
            Console.WriteLine($"{s.Name} - {s.Score}");

            Console.WriteLine($"Средний балл: {averageScore:F1}");

            //Ужин
            public static async Task<string> MakeSoupAsync()
            {
                Console.WriteLine("Начали варить суп...");
                await Task.Delay(3000);
                return "Суп";
            }
            public static async Task<string> MakeSaladAsync()
            {
                Console.WriteLine("Начали резать салат...");
                await Task.Delay(1000);
                return "Салат";
            }

            public static async Task CookDinnerAsync()
            {
                Task<string> soupTask = MakeSoupAsync();
                Task<string> saladTask = MakeSaladAsync();
                string soup = await soupTask;
                string salad = await saladTask;

                Console.WriteLine($"Готово: {soup} и {salad}");
            }

            static async Task Main()
            {
                Console.WriteLine("Начинаем готовить ужин...");
                await CookDinnerAsync();
                Console.WriteLine("Ужин готов!");
            }
        
    }
    class Student
    {
        public string Name;
        public int Score;
    }
}

