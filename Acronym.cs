using System;

namespace Acronym {
    class AcronymClass {
        public static void Main(string[] args) {
            Console.Write("Write Phrase : ");
            string input = Console.ReadLine();

            string acro = Char.ToUpper(input[0]).ToString();

            for (int i = 1; i < input.Length; i++) {
                if (input[i] == ' ' && i + 1 < input.Length) {
                    acro += Char.ToUpper(input[i + 1]);
                }
            }

            Console.WriteLine("\nYour Acronym is " + acro);
        }
    }
}
