namespace App1
{
    class Program
    {
        static int HexToDecimal(string hex)
        {
           string hexChars = "0123456789ABCDEF";
            var dec = 0;
            foreach (char c in hex)
            {
                dec=dec*16+hexChars.IndexOf(c);
            }


            return dec;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(HexToDecimal("100"));
            Console.WriteLine(HexToDecimal("3D"));
            Console.WriteLine(HexToDecimal("D00"));
            Console.WriteLine(HexToDecimal("10"));
        }
    }
} 