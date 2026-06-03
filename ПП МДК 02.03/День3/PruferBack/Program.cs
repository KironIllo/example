class Program
{
    static void Main()
    {
        List<int> nums = new List<int>();
        using (StreamReader reader = new StreamReader("../../../../Входные данные.txt")) nums = (reader.ReadLine().Split().Select(int.Parse).ToList());

        List<int> numsInUse = new List<int>();
        Console.Write("Код: ");
        foreach (int num in nums) Console.Write(num + " ");
        Console.Write("\nНомера: ");
        for (int i = 0; i < nums.Count + 2; i++) { numsInUse.Add(i + 1); Console.Write(i + 1 + " "); }
        List<string> result = new List<string>();
        Console.WriteLine("\n");
        for (int j = 0; numsInUse.Count > 1;)
        {
            int min = int.MaxValue;
            foreach (int i in numsInUse)
            {
                if (!nums[..].Contains(i) && i < min) min = i;
            }
            bool ch = true;
            foreach (int i in nums)
            {
                if (i == nums[j] && ch)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(i + " ");
                    Console.ForegroundColor = ConsoleColor.White;
                    ch = false;
                }
                else Console.Write(i + " ");
            }
            Console.WriteLine();
            foreach (int i in numsInUse)
            {
                if (i == min)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(i + " ");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else Console.Write(i + " ");
            }
            Console.WriteLine();
            numsInUse.Remove(min);
            result.Add(nums[j] + " " + min);
            Console.WriteLine(@"\/\/\/\/\/\/\/\/" + "\n" + nums[j] + " " + min + "\n");
            if (nums.Count > 1) nums.RemoveAt(j);
        }
        foreach(string res  in result) Console.WriteLine(res);
    }
}