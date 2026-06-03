class Program
{
    static void Main()
    {
        int n = 0;
        List<string> times = new List<string>();
        using (StreamReader reader = new StreamReader("../../../../Входные данные.txt"))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                times.Add(line);
                n++;
            }
        }
        int[][] detailTime = new int[n][];
        int[][] optDetailtime = new int[n][];
        List<int> allTime = new List<int>();
        for (int i = 0; i < n; i++)
        {
            detailTime[i] = new int[2];
            int[] timeForDetail = times[i].Split().Select(int.Parse).ToArray();
            Console.WriteLine(times[i]);
            detailTime[i][0] = timeForDetail[0];
            detailTime[i][1] = timeForDetail[1];
        }
        Console.WriteLine("Начальное: " + findMax(detailTime, n) + "\n");
        int middle = n / 2;
        bool min = true;
        for (int i = 0, j = 1; optDetailtime[middle] is null;)
        {
            int timeLine = 0;
            if (min)
            {
                for (int c = 0; c < n; c++)
                {
                    if (detailTime[timeLine][0] == -1 || detailTime[c][0] != -1 && detailTime[c][1] != -1 && detailTime[c][0] < detailTime[timeLine][0]) timeLine = c;
                }
                optDetailtime[i] = detailTime[timeLine].ToArray();
                i++;
            }
            else
            {
                for (int c = 0; c < n; c++)
                {
                    if (detailTime[timeLine][1] == -1 || detailTime[c][0] != -1 && detailTime[c][1] != -1 && detailTime[c][1] < detailTime[timeLine][1]) timeLine = c;
                }
                optDetailtime[n - j] = detailTime[timeLine].ToArray();
                j++;
            }
            for (int k = 0; k < n; k++)
            {
                if (optDetailtime[k] is not null)
                {
                    if (min && k == i - 1) Console.ForegroundColor = ConsoleColor.Green;
                    else Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(optDetailtime[k][0] + " ");
                    if (!min && k == n - j + 1) Console.ForegroundColor = ConsoleColor.Green;
                    else Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine(optDetailtime[k][1]);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else Console.WriteLine("* *");
            }
            Console.WriteLine();
            min = !min;
            detailTime[timeLine][0] = -1;
            detailTime[timeLine][1] = -1;

        }
        foreach (int[] time in optDetailtime) Console.WriteLine(time[0] + " " + time[1]);
        Console.WriteLine("Оптимальное: " + findMax(optDetailtime, n));
    }
    static int findMax(int[][] optDetailtime, int n)
    {
        int max = 0;
        Console.WriteLine();
        for (int i = 0; i < n; i++)
        {
            int time = 0;
            for (int j = 0; j < i + 1; j++)
            {
                if (time != 0) Console.Write(" + ");
                time += optDetailtime[j][0];
                Console.Write(optDetailtime[j][0]);
                if (j > 0) { time -= optDetailtime[j - 1][1]; Console.Write(" - " + optDetailtime[j - 1][1]); }
            }
            Console.WriteLine(" = " + time);
            if (time > max) max = time;
        }
        return max;
    }
}