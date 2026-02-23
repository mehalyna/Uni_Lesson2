using System;

namespace Uni_Lesson2
{
    // ============================================
    // 7. ENUM AND STRUCT EXAMPLES
    // ============================================
    
    // Enum: A value type that defines a set of named constants
    enum DayOfWeek
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }

    enum StudentGrade
    {
        A = 90,
        B = 80,
        C = 70,
        D = 60,
        F = 0
    }

    // Struct: A value type that can contain data and methods
    struct Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public double DistanceFromOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }
    }

    struct Student
    {
        public string Name;
        public int Age;
        public double GPA;

        public Student(string name, int age, double gpa)
        {
            Name = name;
            Age = age;
            GPA = gpa;
        }
    }

    // Class: A reference type for comparison with struct
    class Person
    {
        public string Name;
        public int Age;

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# FUNDAMENTALS DEMO ===\n");

            // ============================================
            // 1. COMMON TYPE SYSTEM (CTS)
            // ============================================
            Console.WriteLine("1. COMMON TYPE SYSTEM");
            Console.WriteLine("   All types in C# derive from System.Object");
            Console.WriteLine("   Types can be: Value Types or Reference Types\n");

            // ============================================
            // 2. VALUE AND REFERENCE TYPES
            // ============================================
            Console.WriteLine("2. VALUE vs REFERENCE TYPES");
            
            // Value type example (stored on stack)
            int valueA = 10;
            int valueB = valueA;  // Creates a copy
            valueB = 20;
            Console.WriteLine($"   Value Types - valueA: {valueA}, valueB: {valueB}");
            Console.WriteLine("   (Changing valueB doesn't affect valueA)\n");

            // Reference type example (stored on heap)
            Person personA = new Person("Alice", 25);
            Person personB = personA;  // Copies the reference, not the object
            personB.Name = "Bob";
            Console.WriteLine($"   Reference Types - personA: {personA.Name}, personB: {personB.Name}");
            Console.WriteLine("   (Changing personB affects personA - same object!)\n");

            // ============================================
            // 3. BUILT-IN DATA TYPES
            // ============================================
            Console.WriteLine("3. BUILT-IN DATA TYPES");
            
            // Integer types
            byte myByte = 255;                    // 8-bit: 0 to 255
            sbyte mySByte = -128;                 // 8-bit: -128 to 127
            short myShort = -32768;               // 16-bit
            ushort myUShort = 65535;              // 16-bit
            int myInt = -2147483648;              // 32-bit
            uint myUInt = 4294967295;             // 32-bit
            long myLong = -9223372036854775808;   // 64-bit
            ulong myULong = 18446744073709551615; // 64-bit

            // Floating-point types
            float myFloat = 3.14f;                // 32-bit, ~7 digits precision
            double myDouble = 3.14159265359;      // 64-bit, ~15-16 digits precision
            decimal myDecimal = 123.456789m;      // 128-bit, ~28-29 digits precision

            // Other types
            char myChar = 'A';                    // 16-bit Unicode character
            bool myBool = true;                   // true or false
            string myString = "Hello, C#!";       // Reference type

            Console.WriteLine($"   byte: {myByte}, int: {myInt}, long: {myLong}");
            Console.WriteLine($"   float: {myFloat}, double: {myDouble}, decimal: {myDecimal}");
            Console.WriteLine($"   char: {myChar}, bool: {myBool}, string: {myString}\n");

            // ============================================
            // 4. DECLARING VARIABLES
            // ============================================
            Console.WriteLine("4. DECLARING VARIABLES");
            
            // Explicit type declaration
            int explicitInt = 42;
            
            // Implicit type declaration (var keyword)
            var implicitInt = 42;        // Compiler infers int
            var implicitString = "Text"; // Compiler infers string
            
            // Constants
            const double PI = 3.14159;
            const int MAX_STUDENTS = 100;

            Console.WriteLine($"   Explicit: {explicitInt}, Implicit: {implicitInt}");
            Console.WriteLine($"   Constants: PI = {PI}, MAX_STUDENTS = {MAX_STUDENTS}\n");

            // ============================================
            // 5. OPERATORS
            // ============================================
            Console.WriteLine("5. OPERATORS");
            
            // Arithmetic operators
            int a = 10, b = 3;
            Console.WriteLine($"   Arithmetic: {a} + {b} = {a + b}");
            Console.WriteLine($"   Arithmetic: {a} - {b} = {a - b}");
            Console.WriteLine($"   Arithmetic: {a} * {b} = {a * b}");
            Console.WriteLine($"   Arithmetic: {a} / {b} = {a / b}");
            Console.WriteLine($"   Arithmetic: {a} % {b} = {a % b} (modulus/remainder)");

            // Comparison operators
            Console.WriteLine($"   Comparison: {a} > {b} = {a > b}");
            Console.WriteLine($"   Comparison: {a} == {b} = {a == b}");
            Console.WriteLine($"   Comparison: {a} != {b} = {a != b}");

            // Logical operators
            bool x = true, y = false;
            Console.WriteLine($"   Logical: {x} && {y} = {x && y} (AND)");
            Console.WriteLine($"   Logical: {x} || {y} = {x || y} (OR)");
            Console.WriteLine($"   Logical: !{x} = {!x} (NOT)");

            // Increment/Decrement
            int counter = 5;
            Console.WriteLine($"   Increment: counter++ = {counter++} (post), now {counter}");
            Console.WriteLine($"   Increment: ++counter = {++counter} (pre), now {counter}\n");

            // ============================================
            // 6. TYPE CASTING
            // ============================================
            Console.WriteLine("6. TYPE CASTING");
            
            // Implicit casting (automatic - smaller to larger type)
            int intNum = 100;
            double doubleNum = intNum;  // int to double
            Console.WriteLine($"   Implicit: int {intNum} to double {doubleNum}");

            // Explicit casting (manual - larger to smaller type)
            double originalDouble = 9.78;
            int castedInt = (int)originalDouble;  // Loses decimal part
            Console.WriteLine($"   Explicit: double {originalDouble} to int {castedInt}");

            // Using Convert class
            string numberString = "123";
            int convertedInt = Convert.ToInt32(numberString);
            Console.WriteLine($"   Convert: string \"{numberString}\" to int {convertedInt}");

            // Using Parse
            string floatString = "45.67";
            float parsedFloat = float.Parse(floatString, System.Globalization.CultureInfo.InvariantCulture);
            Console.WriteLine($"   Parse: string \"{floatString}\" to float {parsedFloat}");

            // Safe parsing with TryParse
            string invalidString = "abc";
            bool success = int.TryParse(invalidString, out int result);
            Console.WriteLine($"   TryParse: \"{invalidString}\" success={success}, result={result}\n");

            // ============================================
            // 7. ENUM AND STRUCT
            // ============================================
            Console.WriteLine("7. ENUM AND STRUCT");
            
            // Enum usage
            DayOfWeek today = DayOfWeek.Monday;
            Console.WriteLine($"   Enum: Today is {today} (value: {(int)today})");
            
            StudentGrade grade = StudentGrade.A;
            Console.WriteLine($"   Enum: Grade {grade} requires {(int)grade}+ points");

            // Struct usage
            Point p1 = new Point(3, 4);
            Console.WriteLine($"   Struct: Point({p1.X}, {p1.Y})");
            Console.WriteLine($"   Distance from origin: {p1.DistanceFromOrigin():F2}");

            Student student1 = new Student("John Doe", 20, 3.75);
            Console.WriteLine($"   Struct: {student1.Name}, Age: {student1.Age}, GPA: {student1.GPA}");

            // Value type behavior of structs
            Point p2 = p1;  // Creates a copy
            p2.X = 10;
            Console.WriteLine($"   Struct copying: p1.X = {p1.X}, p2.X = {p2.X}");
            Console.WriteLine("   (Structs are value types - changes don't affect original)\n");

            // ============================================
            // SUMMARY
            // ============================================
            Console.WriteLine("=== SUMMARY ===");
            Console.WriteLine("✓ Common Type System: All types inherit from System.Object");
            Console.WriteLine("✓ Value Types: Stack-stored, copied by value (int, struct, enum)");
            Console.WriteLine("✓ Reference Types: Heap-stored, copied by reference (class, string)");
            Console.WriteLine("✓ Built-in Types: int, double, bool, char, string, etc.");
            Console.WriteLine("✓ Variables: Explicit (int x), Implicit (var x), Constants (const)");
            Console.WriteLine("✓ Operators: Arithmetic, Comparison, Logical, Increment/Decrement");
            Console.WriteLine("✓ Type Casting: Implicit, Explicit, Convert, Parse, TryParse");
            Console.WriteLine("✓ Enum: Named constants grouped together");
            Console.WriteLine("✓ Struct: Custom value type with fields and methods");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
