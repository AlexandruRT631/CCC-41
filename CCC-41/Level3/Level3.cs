using System.Reflection;

namespace CCC_41
{
    internal class Level3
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
                            string[] line = sr.ReadLine().Split(' ');
                            int.TryParse(line[0], out var space);
                            int.TryParse(line[1], out var time);
                            
                            sw.WriteLine("0 " + GetToSpace(space, time) + "0");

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

        public static string GetToSpace(int space, int time)
        {
            string pace = "";
            int travel = space > 0 ? 5 : -5;
            int edgeSpacing = Math.Min(Math.Abs(space) / 2, 4);
            int middleSpacing = Math.Max(Math.Abs(space) - edgeSpacing * 2, 0);
            for (int i = 0; i < edgeSpacing; i++)
            {
                pace += (travel + " ");
                travel += ((-1) * travel) / Math.Abs(travel);
            }
            for (int i = 0; i < middleSpacing; i++)
            {
                pace += (travel + " ");
            }
            for (int i = 0; i < edgeSpacing; i++)
            {
                travel += travel / Math.Abs(travel);
                pace += (travel + " ");
            }
            return pace;
        }
    }
}
