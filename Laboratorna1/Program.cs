using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TransportManager
{
    // Базовый класс "Транспортное средство"
    public abstract class Vehicle
    {
        // Имя/модель транспортного средства
        public string Name { get; protected set; }

        // Тип транспортного средства 
        public virtual string TypeName => "Vehicle";

         protected Vehicle(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        // Виртуальный метод для вывода информации
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"{TypeName}: {Name}");
        }
    }

    // Электросамокат
    public class ElectricScooter : Vehicle
    {
        public ElectricScooter(string name) : base(name) { }

        public override string TypeName => "ElectricScooter";

        public override void DisplayInfo()
        {
            Console.WriteLine($"Электросамокат: {Name}");
        }
    }

    // Легковой автомобиль
    public class Car : Vehicle
    {
        public Car(string name) : base(name) { }

        public override string TypeName => "Car";

        public override void DisplayInfo()
        {
            Console.WriteLine($"Автомобиль: {Name}");
        }
    }

    // Менеджер транспортных средств — владеет коллекцией Vehicle 
    public class VehicleManager
    {
        
        private readonly List<Vehicle> vehicles = new List<Vehicle>();

        public IReadOnlyList<Vehicle> Vehicles => vehicles.AsReadOnly();

        // Добавление
        public void AddVehicle(Vehicle v)
        {
            if (v == null) throw new ArgumentNullException(nameof(v));
            vehicles.Add(v);
        }

        // Удаление по индексу 
        public bool RemoveVehicleAt(int index)
        {
            if (index < 0 || index >= vehicles.Count) return false;
            vehicles.RemoveAt(index);
            return true;
        }

        // Показать все (с номерами)
        public void DisplayAll()
        {
            if (!vehicles.Any())
            {
                Console.WriteLine("Список транспортных средств пуст.");
                return;
            }

            Console.WriteLine("\n--- Список транспортных средств ---");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                vehicles[i].DisplayInfo(); 
            }
        }

        // Поиск по подстроке в имени 
        public void FindByName(string substring)
        {
            if (string.IsNullOrWhiteSpace(substring))
            {
                Console.WriteLine("Пустой ключ поисka.");
                return;
            }

            var found = vehicles
                .Where(v => v.Name.IndexOf(substring, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (!found.Any())
            {
                Console.WriteLine("Совпадений не найдено.");
                return;
            }

            Console.WriteLine($"Найдено {found.Count} совпадение(ий):");
            foreach (var v in found) v.DisplayInfo();
        }

        // Сохранение в файл
        public void SaveToFile(string path)
        {
            var lines = vehicles.Select(v => $"{v.TypeName};{Escape(v.Name)}");
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        // Загрузка из файла 
        public void LoadFromFile(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Файл не найден", path);

            vehicles.Clear();

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(new[] { ';' }, 2);
                if (parts.Length != 2) continue;
                var type = parts[0];
                var name = Unescape(parts[1]);

                if (string.Equals(type, "Car", StringComparison.OrdinalIgnoreCase))
                    vehicles.Add(new Car(name));
                else if (string.Equals(type, "ElectricScooter", StringComparison.OrdinalIgnoreCase))
                    vehicles.Add(new ElectricScooter(name));
                else
                    
                    Console.WriteLine($"Пропущена строка: неизвестный тип '{type}'");
            }
        }

        private static string Escape(string s) => s.Replace("\n", "\\n").Replace("\r", "\\r");
        private static string Unescape(string s) => s.Replace("\\n", "\n").Replace("\\r", "\r");
    }

    class Program
    {
        // Списки моделей 
        static readonly List<string> DefaultScooters = new List<string>
        {
            "Xiaomi M365",
            "Segway Ninebot",
            "Kugoo S3",
            "Dualtron Thunder",
            "Razor E300",
            "Yamato PES 0809",
            "Inokim Light 2"
        };

        static readonly List<string> DefaultCars = new List<string>
        {
            "Tesla Model 3",
            "BMW i8",
            "Toyota Camry",
            "Audi A6",
            "Mercedes-Benz E-Class",
            "Hyundai Sonata",
            "Kia K5"
        };

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var manager = new VehicleManager();
            const string filename = "vehicles.txt";

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Меню управления транспортом ===");
                Console.WriteLine("1. Добавить электросамокат");
                Console.WriteLine("2. Добавить автомобиль");
                Console.WriteLine("3. Показать все транспортные средства");
                Console.WriteLine("4. Удалить транспорт по номеру");
                Console.WriteLine("5. Найти транспорт по названию");
                Console.WriteLine("6. Сохранить в файл");
                Console.WriteLine("7. Загрузить из файла");
                Console.WriteLine("8. Добавить демонстрационные элементы (пример)");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Ошибка ввода: введите номер пункта.");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            {
                                var name = ChooseFromList("электросамокат", DefaultScooters);
                                manager.AddVehicle(new ElectricScooter(name));
                                Console.WriteLine("Электросамокат добавлен.");
                                break;
                            }
                        case 2:
                            {
                                var name = ChooseFromList("автомобиль", DefaultCars);
                                manager.AddVehicle(new Car(name));
                                Console.WriteLine("Автомобиль добавлен.");
                                break;
                            }
                        case 3:
                            manager.DisplayAll();
                            break;
                        case 4:
                            {
                                if (!manager.Vehicles.Any())
                                {
                                    Console.WriteLine("Список пуст, удалять нечего.");
                                    break;
                                }
                                manager.DisplayAll();
                                Console.Write("Введите номер транспорта для удаления: ");
                                var idxStr = Console.ReadLine();
                                if (int.TryParse(idxStr, out int idx) && idx >= 1 && idx <= manager.Vehicles.Count)
                                {
                                    manager.RemoveVehicleAt(idx - 1);
                                    Console.WriteLine("Элемент удалён.");
                                }
                                else Console.WriteLine("Неверный номер.");
                                break;
                            }
                        case 5:
                            {
                                Console.Write("Введите часть названия для поиска: ");
                                var key = Console.ReadLine();
                                manager.FindByName(key ?? string.Empty);
                                break;
                            }
                        case 6:
                            {
                                manager.SaveToFile(filename);
                                Console.WriteLine($"Данные сохранены в '{filename}'.");
                                break;
                            }
                        case 7:
                            {
                                if (!File.Exists(filename))
                                {
                                    Console.WriteLine($"Файл '{filename}' не найден.");
                                    break;
                                }
                                manager.LoadFromFile(filename);
                                Console.WriteLine("Данные загружены из файла.");
                                break;
                            }
                        case 8:
                            {
                                // Заполнить список примерами
                                manager.AddVehicle(new ElectricScooter(DefaultScooters[0]));
                                manager.AddVehicle(new ElectricScooter(DefaultScooters[1]));
                                manager.AddVehicle(new Car(DefaultCars[0]));
                                Console.WriteLine("Демонстрационные элементы добавлены.");
                                break;
                            }
                        case 0:
                            exit = true;
                            Console.WriteLine("Выход из программы.");
                            break;
                        default:
                            Console.WriteLine("Неверный пункт меню.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        // Функция выбора из списка с опцией ввода своего названия
        static string ChooseFromList(string what, IReadOnlyList<string> options)
        {
            Console.WriteLine($"\nВыберите {what} из списка:");
            for (int i = 0; i < options.Count; i++)
                Console.WriteLine($"{i + 1}. {options[i]}");
            Console.WriteLine($"{options.Count + 1}. Ввести своё название");

            while (true)
            {
                Console.Write("Ваш выбор: ");
                var s = Console.ReadLine();
                if (!int.TryParse(s, out int choice))
                {
                    Console.WriteLine("Ошибка: введите число.");
                    continue;
                }

                if (choice >= 1 && choice <= options.Count)
                {
                    return options[choice - 1];
                }
                else if (choice == options.Count + 1)
                {
                    Console.Write("Введите название: ");
                    var name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Название не может быть пустым.");
                        continue;
                    }
                    return name.Trim();
                }
                else
                {
                    Console.WriteLine("Неверный выбор, попробуйте ещё раз.");
                }
            }
        }
    }
}
