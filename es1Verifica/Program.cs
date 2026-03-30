namespace es1Verifica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] M = { { 1, 1, 1, 0 }, { 1, 1, 0, 1 }, { 1, 0, 1, 1 }, { 1, 1, 1, 0 } };

            bool c = true;
            int k = 0;

            for(int e=0; e<M.GetLength(0)-1 ; e++)
            {
                for(int i = e + 1; i <= M.GetLength(1) - 1; i++)
                {
                    k = 0;

                    while (c && k < M.GetLength(1))
                    {
                        if (M[e, k] != M[i, k])
                        {
                            c = false;
                        }

                        k = k + 1;
                    }
                }
            }

            Console.WriteLine(c);
        }
    }
}
