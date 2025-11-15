using System.Reflection;

namespace CCC_41
{
    internal class Level5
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
                            string[] line2 = sr.ReadLine()!.Split(',');
                            int.TryParse(line2[0], out var asteroidX);
                            int.TryParse(line2[1], out var asteroidY);
                            string[] space = line[0].Split(',');
                            int.TryParse(space[0], out var spaceX);
                            int.TryParse(space[1], out var spaceY);
                            int.TryParse(line[1], out var time);

                            if (Math.Abs(spaceX) < 5 || Math.Abs(spaceY) < 5)
                            {
                                string xReposition = "";
                                string yReposition = "";
                                string xMinusReposition = "";
                                string yMinusReposition = "";
                                bool repositionOnX = Math.Abs(spaceX) < 5;
                                if (!repositionOnX)
                                {
                                    xReposition = GetToSpaceGreedy(0, 21, true);
                                    yReposition = GetToSpaceGreedy(5, 5, true);
                                    xMinusReposition = GetToSpaceGreedy(0, 21, true);
                                    yMinusReposition = GetToSpaceGreedy(-5, 5, true);
                                }
                                else
                                {
                                    xReposition = GetToSpaceGreedy(5, 5, true);
                                    yReposition = GetToSpaceGreedy(0, 21, true);
                                    xMinusReposition = GetToSpaceGreedy(-5, 5, true);
                                    yMinusReposition = GetToSpaceGreedy(0, 21, true);
                                }
                                sw.WriteLine("0 " + xReposition + GetToSpaceGreedy(spaceX, time - 42 - (!repositionOnX ? 21 : 1), true) + (repositionOnX ? "0 " : "") + xMinusReposition + "0");
                                sw.WriteLine("0 " + yReposition + GetToSpaceGreedy(spaceY, time - 42 - (repositionOnX ? 21 : 1), false) + (!repositionOnX ? "0 " : "") + yMinusReposition + "0" + "\n");
                            }
                            else
                            {
                                bool start = (IsOverDiagonal(asteroidX, Math.Abs(asteroidY), spaceX, Math.Abs(spaceY), asteroidY < 0 ) && asteroidX > 0) ||
                                    (!IsOverDiagonal(Math.Abs(asteroidX), Math.Abs(asteroidY), Math.Abs(spaceX), Math.Abs(spaceY), asteroidY > 0) && asteroidX < 0);
                                sw.WriteLine("0 " + GetToSpaceGreedy(spaceX, time, start) + "0");
                                sw.WriteLine("0 " + GetToSpaceGreedy(spaceY, time, !start) + "0" + "\n");
                            }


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

        public static string GetToSpaceGreedy(int space, int time, bool start)
        {
            string pace = "";
            string minTravel = Level3.GetToSpace(space, time);
            int deadTime = 0;
            foreach (string travel in minTravel.Split(" "))
            {
                int.TryParse((travel), out var currentTime);
                deadTime += Math.Abs(currentTime);
            }
            deadTime = time - deadTime - 2;

            if (start)
            {
                for (int i = 0; i < deadTime; i++)
                {
                    pace += "0 ";
                }
            }
            pace += minTravel;
            if (!start)
            {
                for (int i = 0; i < deadTime; i++)
                {
                    pace += "0 ";
                }
            }
            return pace;
        }
        
        private static bool IsOverDiagonal(double x, double y, double a, double b, bool withEqual)
        {
            double cross = x * b - y * a;

            if (Math.Abs(cross) == 0)
                return withEqual;

            return cross > 0;
        }
    }
}
