using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        List<int[]> lines = new List<int[]>();
        using (StreamReader reader = new StreamReader("../../../../Входные данные.txt"))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line.Split().Select(int.Parse).ToArray());
            }
        }
        List<List<int>> numsR = new List<List<int>>();
        List<int> numsInUse = new List<int>();
        foreach (int[] nums in lines)
        {
            List<int> numsFrom = new List<int>();
            if (!numsInUse.Contains(nums[0]))
            {
                numsInUse.Add(nums[0]);
                numsFrom.Add(nums[0]);
            }
            if (!numsInUse.Contains(nums[1]))
            {
                numsInUse.Add(nums[1]);
                numsFrom.Add(nums[1]);
            }
            foreach (int ji in numsFrom)
            {
                List<int> numsrr = new List<int>();
                numsrr.Add(ji);
                if (numsrr.Count > 0)
                {
                    for (int i = 0; i < lines.Count; i++)
                    {
                        if (lines[i][0] == numsrr[0]) numsrr.Add(lines[i][1]);
                        else if (lines[i][1] == numsrr[0]) numsrr.Add(lines[i][0]);
                    }
                    numsR.Add(numsrr);
                }
            }
        }
        List<int> result = new List<int>();
        int index = 0;
        while (numsR.Count > 2)
        {
            int mm = 0, min = int.MaxValue, ind = 0;
            foreach (List<int> numsL in numsR.ToArray())
            {
                int[] nums = numsL.ToArray();
                Console.WriteLine();
                for (int i = 0; i < nums.Length; i++)
                {
                    if (i == 0) Console.Write($"Из {nums[i]} в: ");
                    else Console.Write(nums[i] + " ");
                }
                if (nums.Length == 2 && nums[0] < min) { min = nums[0]; mm = nums[1]; index = ind; }
                ind++;
            }
            Console.WriteLine($"\nВыбор: из {min} в {mm}\nУдаление точки {min}\n{mm} в путь");
            numsR[numsR.FindIndex(x => x[0] == mm)].Remove(min);
            result.Add(mm);
            numsR.RemoveAt(index);
        }
        Console.WriteLine();
        foreach (int res in result) Console.Write(res + " ");
    }
}