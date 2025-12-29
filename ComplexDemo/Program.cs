using System;
using ComplexLibrary;

namespace ComplexDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  ДЕМОНСТРАЦІЯ РОБОТИ КЛАСУ COMPLEX (КОМПЛЕКСНІ ЧИСЛА)      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Створення комплексних чисел
            Console.WriteLine("═══ 1. Створення комплексних чисел ═══");
            Complex c1 = new Complex(3, 4);
            Complex c2 = new Complex(1, -2);
            Complex c3 = new Complex();

            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"c3 = {c3}");
            Console.WriteLine();

            // Арифметичні операції між комплексними числами
            Console.WriteLine("═══ 2. Арифметичні операції між комплексними числами ═══");
            Complex sum = c1 + c2;
            Complex diff = c1 - c2;
            Complex mult = c1 * c2;

            Console.WriteLine($"{c1} + {c2} = {sum}");
            Console.WriteLine($"{c1} - {c2} = {diff}");
            Console.WriteLine($"{c1} * {c2} = {mult}");
            Console.WriteLine();

            // Операції з дійсними числами
            Console.WriteLine("═══ 3. Операції з дійсними числами ═══");
            double d = 5.0;
            Complex c4 = c1 + d;
            Complex c5 = c1 - d;
            Complex c6 = c1 * d;

            Console.WriteLine($"{c1} + {d} = {c4}");
            Console.WriteLine($"{c1} - {d} = {c5}");
            Console.WriteLine($"{c1} * {d} = {c6}");
            Console.WriteLine();

            Console.WriteLine($"{d} + {c1} = {d + c1}");
            Console.WriteLine($"{d} - {c1} = {d - c1}");
            Console.WriteLine($"{d} * {c1} = {d * c1}");
            Console.WriteLine();

            // Порівняння
            Console.WriteLine("═══ 4. Порівняння комплексних чисел ═══");
            Complex c7 = new Complex(3, 4);
            Complex c8 = new Complex(3, 4);
            Complex c9 = new Complex(1, 1);

            Console.WriteLine($"{c7} == {c8} : {c7 == c8}");
            Console.WriteLine($"{c7} != {c8} : {c7 != c8}");
            Console.WriteLine($"{c7} == {c9} : {c7 == c9}");
            Console.WriteLine($"{c7} != {c9} : {c7 != c9}");
            Console.WriteLine();

            // Операції true/false
            Console.WriteLine("═══ 5. Перевірка на істинність (true/false) ═══");
            Complex cZero = new Complex(0, 0);
            Complex cNonZero = new Complex(1, 0);

            Console.WriteLine($"Число {cZero}:");
            if (cZero)
                Console.WriteLine("  - вважається ІСТИННИМ (не нульове)");
            else
                Console.WriteLine("  - вважається ХИБНИМ (нульове)");

            Console.WriteLine($"Число {cNonZero}:");
            if (cNonZero)
                Console.WriteLine("  - вважається ІСТИННИМ (не нульове)");
            else
                Console.WriteLine("  - вважається ХИБНИМ (нульове)");
            Console.WriteLine();

            // Приведення типів
            Console.WriteLine("═══ 6. Приведення типів ═══");

            // Неявне приведення double -> Complex
            Console.WriteLine("Неявне приведення (double -> Complex):");
            Complex c10 = 7.5;  // неявне приведення
            Console.WriteLine($"  double 7.5 -> Complex: {c10}");
            Console.WriteLine();

            // Явне приведення Complex -> double
            Console.WriteLine("Явне приведення (Complex -> double):");
            Complex c11 = new Complex(3.14, 2.71);
            double realPart = (double)c11;  // явне приведення
            Console.WriteLine($"  {c11} -> double: {realPart} (дійсна частина)");
            Console.WriteLine();

            // Допоміжні методи
            Console.WriteLine("═══ 7. Додаткові операції ═══");
            Complex c12 = new Complex(3, 4);

            Console.WriteLine($"Число: {c12}");
            Console.WriteLine($"  Модуль: {c12.Modulus():F4}");
            Console.WriteLine($"  Аргумент (радіани): {c12.Argument():F4}");
            Console.WriteLine($"  Аргумент (градуси): {c12.Argument() * 180 / Math.PI:F2}°");
            Console.WriteLine($"  Спряжене число: {c12.Conjugate()}");
            Console.WriteLine();

            // Демонстрація методу Equals
            Console.WriteLine("═══ 8. Метод Equals ═══");
            Complex c13 = new Complex(2, 3);
            Complex c14 = new Complex(2, 3);
            Complex c15 = new Complex(1, 1);

            Console.WriteLine($"{c13}.Equals({c14}): {c13.Equals(c14)}");
            Console.WriteLine($"{c13}.Equals({c15}): {c13.Equals(c15)}");
            Console.WriteLine();

            // Приклад складної операції
            Console.WriteLine("═══ 9. Складна операція ═══");
            Complex z1 = new Complex(1, 2);
            Complex z2 = new Complex(3, -1);
            Complex result = (z1 + z2) * 2 - new Complex(1, 1);

            Console.WriteLine($"({z1} + {z2}) * 2 - (1 + 1i) = {result}");
            Console.WriteLine();

            // Введення з клавіатури (опціонально)
            Console.WriteLine("═══ 10. Введення комплексного числа ═══");
            Console.Write("Бажаєте ввести своє комплексне число? (y/n): ");
            string answer = Console.ReadLine();

            if (answer?.ToLower() == "y")
            {
                Complex userComplex = new Complex();
                userComplex.Input();
                Console.WriteLine($"Ви ввели: {userComplex}");
                Console.WriteLine($"Його модуль: {userComplex.Modulus():F4}");
            }

            Console.WriteLine();
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}