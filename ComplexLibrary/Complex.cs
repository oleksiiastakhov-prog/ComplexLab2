using System;

namespace ComplexLibrary
{
    /// <summary>
    /// Клас для роботи з комплексними числами
    /// </summary>
    public class Complex
    {
        // Властивості класу
        /// <summary>
        /// Дійсна частина комплексного числа
        /// </summary>
        public double Real { get; set; }

        /// <summary>
        /// Уявна частина комплексного числа
        /// </summary>
        public double Imaginary { get; set; }

        // Конструктори
        /// <summary>
        /// Конструктор за замовчуванням (створює число 0 + 0i)
        /// </summary>
        public Complex()
        {
            Real = 0;
            Imaginary = 0;
        }

        /// <summary>
        /// Конструктор з параметрами
        /// </summary>
        /// <param name="real">Дійсна частина</param>
        /// <param name="imaginary">Уявна частина</param>
        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        /// <summary>
        /// Конструктор копіювання
        /// </summary>
        /// <param name="other">Комплексне число для копіювання</param>
        public Complex(Complex other)
        {
            Real = other.Real;
            Imaginary = other.Imaginary;
        }

        // Функція введення
        /// <summary>
        /// Введення комплексного числа з консолі
        /// </summary>
        public void Input()
        {
            Console.Write("Введіть дійсну частину: ");
            Real = double.Parse(Console.ReadLine());
            Console.Write("Введіть уявну частину: ");
            Imaginary = double.Parse(Console.ReadLine());
        }

        // Перевизначення ToString
        /// <summary>
        /// Повертає рядкове представлення комплексного числа
        /// </summary>
        public override string ToString()
        {
            if (Imaginary >= 0)
                return $"{Real} + {Imaginary}i";
            else
                return $"{Real} - {Math.Abs(Imaginary)}i";
        }

        // ==================== АРИФМЕТИЧНІ ОПЕРАЦІЇ ====================

        /// <summary>
        /// Додавання двох комплексних чисел
        /// </summary>
        public static Complex operator +(Complex c1, Complex c2)
        {
            return new Complex(c1.Real + c2.Real, c1.Imaginary + c2.Imaginary);
        }

        /// <summary>
        /// Віднімання двох комплексних чисел
        /// </summary>
        public static Complex operator -(Complex c1, Complex c2)
        {
            return new Complex(c1.Real - c2.Real, c1.Imaginary - c2.Imaginary);
        }

        /// <summary>
        /// Множення двох комплексних чисел
        /// (a + bi) * (c + di) = (ac - bd) + (ad + bc)i
        /// </summary>
        public static Complex operator *(Complex c1, Complex c2)
        {
            double real = c1.Real * c2.Real - c1.Imaginary * c2.Imaginary;
            double imaginary = c1.Real * c2.Imaginary + c1.Imaginary * c2.Real;
            return new Complex(real, imaginary);
        }

        // ==================== ОПЕРАЦІЇ З ДІЙСНИМИ ЧИСЛАМИ ====================

        /// <summary>
        /// Додавання дійсного числа до комплексного
        /// </summary>
        public static Complex operator +(Complex c, double d)
        {
            return new Complex(c.Real + d, c.Imaginary);
        }

        /// <summary>
        /// Додавання комплексного числа до дійсного
        /// </summary>
        public static Complex operator +(double d, Complex c)
        {
            return new Complex(c.Real + d, c.Imaginary);
        }

        /// <summary>
        /// Віднімання дійсного числа з комплексного
        /// </summary>
        public static Complex operator -(Complex c, double d)
        {
            return new Complex(c.Real - d, c.Imaginary);
        }

        /// <summary>
        /// Віднімання комплексного числа з дійсного
        /// </summary>
        public static Complex operator -(double d, Complex c)
        {
            return new Complex(d - c.Real, -c.Imaginary);
        }

        /// <summary>
        /// Множення комплексного числа на дійсне
        /// </summary>
        public static Complex operator *(Complex c, double d)
        {
            return new Complex(c.Real * d, c.Imaginary * d);
        }

        /// <summary>
        /// Множення дійсного числа на комплексне
        /// </summary>
        public static Complex operator *(double d, Complex c)
        {
            return new Complex(c.Real * d, c.Imaginary * d);
        }

        // ==================== ОПЕРАЦІЇ ПОРІВНЯННЯ ====================

        /// <summary>
        /// Порівняння двох комплексних чисел на рівність
        /// </summary>
        public static bool operator ==(Complex c1, Complex c2)
        {
            if (ReferenceEquals(c1, null) && ReferenceEquals(c2, null))
                return true;
            if (ReferenceEquals(c1, null) || ReferenceEquals(c2, null))
                return false;
            return Math.Abs(c1.Real - c2.Real) < 1e-10 && Math.Abs(c1.Imaginary - c2.Imaginary) < 1e-10;
        }

        /// <summary>
        /// Порівняння двох комплексних чисел на нерівність
        /// </summary>
        public static bool operator !=(Complex c1, Complex c2)
        {
            return !(c1 == c2);
        }

        /// <summary>
        /// Перевизначення Equals
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Complex))
                return false;
            Complex c = (Complex)obj;
            return this == c;
        }

        /// <summary>
        /// Перевизначення GetHashCode
        /// </summary>
        public override int GetHashCode()
        {
            return Real.GetHashCode() ^ Imaginary.GetHashCode();
        }

        // ==================== ОПЕРАЦІЇ TRUE / FALSE ====================

        /// <summary>
        /// Перевантаження true: комплексне число вважається істинним, 
        /// якщо хоча б одна з його частин не дорівнює нулю
        /// </summary>
        public static bool operator true(Complex c)
        {
            return c.Real != 0 || c.Imaginary != 0;
        }

        /// <summary>
        /// Перевантаження false: комплексне число вважається хибним, 
        /// якщо обидві частини дорівнюють нулю
        /// </summary>
        public static bool operator false(Complex c)
        {
            return c.Real == 0 && c.Imaginary == 0;
        }

        // ==================== ПРИВЕДЕННЯ ТИПІВ ====================

        /// <summary>
        /// Неявне приведення дійсного числа до комплексного
        /// (double автоматично перетворюється на Complex)
        /// </summary>
        public static implicit operator Complex(double d)
        {
            return new Complex(d, 0);
        }

        /// <summary>
        /// Явне приведення комплексного числа до дійсного
        /// (повертає дійсну частину)
        /// </summary>
        public static explicit operator double(Complex c)
        {
            return c.Real;
        }

        // ==================== ДОПОМІЖНІ МЕТОДИ ====================

        /// <summary>
        /// Обчислення модуля комплексного числа
        /// |a + bi| = sqrt(a² + b²)
        /// </summary>
        public double Modulus()
        {
            return Math.Sqrt(Real * Real + Imaginary * Imaginary);
        }

        /// <summary>
        /// Обчислення аргументу комплексного числа (в радіанах)
        /// </summary>
        public double Argument()
        {
            return Math.Atan2(Imaginary, Real);
        }

        /// <summary>
        /// Спряжене комплексне число
        /// Якщо z = a + bi, то z* = a - bi
        /// </summary>
        public Complex Conjugate()
        {
            return new Complex(Real, -Imaginary);
        }
    }
}