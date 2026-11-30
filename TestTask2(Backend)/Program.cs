namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Code using test cases
            string[] testbinaryData = { "11001100", "0011", "101010", "111000", "1111", "0000", "", "1100a1100" };

            foreach (string binaryString in testbinaryData)
            {
                bool isGood = IsGoodBinaryString(binaryString);
                Console.WriteLine($"Binary String: '{binaryString}', IsGood: {isGood}");
            }

            // Code to check after inputing the binary string

            //Console.WriteLine("Enter a binary string:");
            //string binaryString = Console.ReadLine();

            //bool isGood = IsGoodBinaryString(binaryString);

            //if (isGood)
            //{
            //    Console.WriteLine("The binary string is GOOD.");
            //}
            //else
            //{
            //    Console.WriteLine("The binary string is NOT GOOD.");
            //}
        }

        static bool IsGoodBinaryString(string binaryString)
        {
            int count0 = 0;
            int count1 = 0;

            // Check every prefix
            foreach (char c in binaryString)
            {
                if (c == '0') count0++;
                if (c == '1') count1++;

                if (count0 > count1)
                {
                    return false;
                }
            }

            return count0 == count1;
        }

    }
}