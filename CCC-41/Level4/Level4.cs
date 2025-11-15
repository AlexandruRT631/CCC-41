using System.Reflection;

namespace CCC_41
{
    internal class Level4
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
                            string[] line = sr.ReadLine()!.Split(' ');
                            string[] space = line[0].Split(',');
                            int.TryParse(space[0], out var spaceX);
                            int.TryParse(space[1], out var spaceY);
                            int.TryParse(line[1], out var time);

                            sw.WriteLine("0 " + Level3.GetToSpace(spaceX, time) + "0");
                            sw.WriteLine("0 " + Level3.GetToSpace(spaceY, time) + "0" + "\n");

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
