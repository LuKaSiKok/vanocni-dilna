namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> gifts = ReadGifts();
        PrintGifts(gifts);
        PrintGiftCount(gifts);

        Console.ReadLine();

        static List<string> ReadGifts()
        {
            List<string> gifts = new List<string>();
            Console.WriteLine("Co nadeli Jezisek?");

            while (true)
            {
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }

                gifts.Add(input);
            }
            return gifts;
        }

        static void PrintGifts(List<string> gifts)
        {
            Console.WriteLine("\nPocet darku:");
            for (int i = 0; i < gifts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gifts[i]}");
            }
        }

        static void PrintGiftCount(List<string> gifts)
        {
            Console.WriteLine($"\n Pocet darku: {gifts.count}");
        }
    }
}