using System.Text;

namespace PrototypeHomework
{
    public static class Program
    {
        static void Main(string[] args)
        {
            // 1. Создание объектов
            var cabinet = new Cabinet
            {
                Id = 1, Name = "Офисный шкаф",
                Manufacturer = "Шатура",
                Length = 800, Width = 400, Height = 1800
            };

            var wardrobe = new Wardrobe
            {
                Id = 2, Name = "Платяной шкаф",
                Manufacturer = "ИКЕА",
                Length = 1200, Width = 600, Height = 2200,
                NumberOfDoors = 3, HasMirror = true
            };

            var ledWardrobe = new LedWardrobe
            {
                Id = 3, Name = "Шкаф с подсветкой",
                Manufacturer = "DIY",
                Length = 1500, Width = 650, Height = 2400,
                NumberOfDoors = 4, HasMirror = false,
                HasLedLighting = true, SmartLed = "Yandex Smart Home"
            };

            // 2. Клонирование через IMyCloneable<T>
            Cabinet    cabinetClone    = cabinet.Clone();
            Wardrobe   wardrobeClone   = wardrobe.Clone();
            LedWardrobe ledClone       = ledWardrobe.Clone();

            cabinetClone.Id = 101; cabinetClone.Name = "Офисный шкаф (клон)";   cabinetClone.Length = 900;
            wardrobeClone.Id = 102; wardrobeClone.Name = "Платяной шкаф (клон)"; wardrobeClone.NumberOfDoors = 2;
            ledClone.Id = 103;      ledClone.Name = "Шкаф с подсветкой (клон)"; ledClone.SmartLed = "Marusia Home";

            //3. Клонирование через ICloneable 
            Cabinet     cabinetIcl = (Cabinet)    ((ICloneable)cabinet).Clone();
            LedWardrobe ledIcl     = (LedWardrobe)((ICloneable)ledWardrobe).Clone();
            cabinetIcl.Name = "Офисный шкаф (ICloneable)";
            ledIcl.SmartLed = "Sber Home";

            // 4. Ковариантность 
            IMyCloneable<Furniture> baseRef = ledWardrobe;
            Furniture covClone = baseRef.Clone();

            Console.OutputEncoding = Encoding.UTF8;

            PrintTitle("1. ИСХОДНЫЕ ОБЪЕКТЫ");
            PrintRow("Класс",       "ID", "Название",          "Производитель", "Размеры (Д×Ш×В)",      "Доп. свойства");
            PrintSep();
            PrintRow("Cabinet",     "1",  "Офисный шкаф",      "Шатура",        "800×400×1800",          "—");
            PrintRow("Wardrobe",    "2",  "Платяной шкаф",     "ИКЕА",          "1200×600×2200",         "Дверей: 3, Зеркало: Да");
            PrintRow("LedWardrobe", "3",  "Шкаф с подсветкой", "DIY",           "1500×650×2400",         "LED: Да | Yandex Smart Home");
            PrintBottom();

            PrintTitle("2. IMyCloneable<T> — строгая типизация, без приведения типов");
            PrintRow("Класс",       "Поле",         "Оригинал",             "Клон",                    "Независимы?");
            PrintSep();
            PrintRow("Cabinet",     "Name",         "Офисный шкаф",         "Офисный шкаф (клон)",     "✓ Да");
            PrintRow("",            "Length (мм)",  "800",                  "900",                     "");
            PrintSep();
            PrintRow("Wardrobe",    "Name",         "Платяной шкаф",        "Платяной шкаф (клон)",    "✓ Да");
            PrintRow("",            "NumberOfDoors","3",                    "2",                       "");
            PrintSep();
            PrintRow("LedWardrobe", "Name",         "Шкаф с подсветкой",   "Шкаф с подсветкой (клон)","✓ Да");
            PrintRow("",            "SmartLed",     "Yandex Smart Home",    "Marusia Home",            "");
            PrintBottom();

            PrintTitle("3. ICloneable — стандартный интерфейс, возвращает object");
            PrintRow("Класс",       "Поле",     "Оригинал",             "Клон (после приведения)",      "Независимы?");
            PrintSep();
            PrintRow("Cabinet",     "Name",     "Офисный шкаф",         "Офисный шкаф (ICloneable)",    "✓ Да");
            PrintSep();
            PrintRow("LedWardrobe", "SmartLed", "Yandex Smart Home",    "Sber Home",                    "✓ Да");
            PrintBottom();

            PrintTitle("4. Ковариантность IMyCloneable<out T>");
            PrintRow("Параметр",                       "Значение");
            PrintSep();
            PrintRow("Интерфейс переменной",           "IMyCloneable<Furniture>");
            PrintRow("Реальный тип источника",         ledWardrobe.GetType().Name);
            PrintRow("Реальный тип клона",             covClone.GetType().Name);
            PrintRow("Name клона",                     covClone.Name);
            PrintRow("Ковариантность сработала",       covClone.GetType() == ledWardrobe.GetType() ? "✓ Да" : "✗ Нет");
            PrintBottom();

            PrintTitle("5. СРАВНЕНИЕ ИНТЕРФЕЙСОВ");
            PrintRow("Критерий",                  "IMyCloneable<out T>",          "ICloneable (.NET BCL)");
            PrintSep();
            PrintRow("Тип возврата",              "T (конкретный тип)",            "object");
            PrintRow("Приведение типов",          "Не нужно",                      "Обязательное явное");
            PrintRow("Ковариантность",            "Да (out T)",                    "Нет");
            PrintRow("Ошибки типов",              "Компиляция",                    "Рантайм (InvalidCastException)");
            PrintRow("Boxing для struct",         "Отсутствует",                   "Присутствует");
            PrintRow("Стандартность",             "Пользовательский",              "Часть BCL, общеизвестен");
            PrintRow("Совместимость",             "Только свой код",               "Сторонние библиотеки");
            PrintRow("Контракт клонирования",     "Можно зафиксировать (Deep)",    "Не определён (Shallow/Deep)");
            PrintBottom();

            Console.WriteLine("\nНажмите Enter для выхода.");
            Console.ReadLine();
        }

        private static readonly int[] ColW = [14, 30, 30, 30, 16];

        private static void PrintTitle(string title)
        {
            Console.WriteLine();
            string line = new('═', ColW[0] + ColW[1] + ColW[2] + ColW[3] + ColW[4] + (ColW.Length * 3) - 1);
            Console.WriteLine($"╔{line}╗");
            string inner = $" {title} ".PadRight(line.Length);
            Console.WriteLine($"║{inner}║");
            Console.WriteLine($"╚{line}╝");
        }

        private static void PrintRow(params string[] cells)
        {
            var sb = new StringBuilder("│");
            for (int i = 0; i < ColW.Length; i++)
            {
                string val = i < cells.Length ? cells[i] : "";
                val = val.Length > ColW[i] ? $"{val.AsSpan(0, ColW[i] - 1)}…" : val;
                sb.Append(' ').Append(val.PadRight(ColW[i])).Append(" │");
            }
            Console.WriteLine(sb.ToString());
        }

        private static void PrintSep()
        {
            var sb = new StringBuilder("├");
            for (int i = 0; i < ColW.Length; i++)
            {
                sb.Append(new string('─', ColW[i] + 2));
                sb.Append(i < ColW.Length - 1 ? '┼' : '┤');
            }
            Console.WriteLine(sb.ToString());
        }

        private static void PrintBottom()
        {
            var sb = new StringBuilder("└");
            for (int i = 0; i < ColW.Length; i++)
            {
                sb.Append(new string('─', ColW[i] + 2));
                sb.Append(i < ColW.Length - 1 ? '┴' : '┘');
            }
            Console.WriteLine(sb.ToString());
        }
    }
}
