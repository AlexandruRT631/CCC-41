using System.Reflection;

namespace CCC_41
{
    internal class Level2
    {
        public static void Solve()
        {
            string basePath = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
            string className = MethodBase.GetCurrentMethod()!.DeclaringType!.Name;
            string fullPath = Path.Combine(basePath, className);

            try
            {
                foreach (var inPath in Directory.GetFiles(fullPath))
                {
                    if (Path.GetExtension(inPath).Equals(".in", StringComparison.OrdinalIgnoreCase))
                    {
                        string outPath = inPath.Replace(".in", ".out");
                        File.Create(outPath).Close();
                        StreamReader sr = new StreamReader(inPath);
                        StreamWriter sw = new StreamWriter(outPath);

                        int.TryParse(sr.ReadLine(), out int lines);
                        while (lines != 0)
                        {
                            int sum = 0;
                            int pos = 0;
                            string[] line = sr.ReadLine().Split(' ');
                            foreach (var stringNumber in line)
                            {
                                int.TryParse(stringNumber, out var number);
                                sum += Math.Abs(number) + (number == 0 ? 1 : 0);
                                if (number != 0)
                                {
                                    pos += number / Math.Abs(number);
                                }
                            }

                            sw.WriteLine(pos + " " + sum);
                            lines--;
                        }

                        sr.Close();
                        sw.Close();
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

    }
}
