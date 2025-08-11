namespace _14888_Operator
{
    internal class Program
    {
        static Int32 n;
        static Int32[] num;
        static Int32[] op = new Int32[4];
        static Int32 maxv = Int32.MinValue;//0으로 지정했을때, 계산 결과가 음수가 나와버리면 틀리게됨
        static Int32 minv = Int32.MaxValue;
        static void Main(string[] args)
        {
            n = Int32.Parse(Console.ReadLine());
            num = new Int32[n];
            String[] input = Console.ReadLine().Split();

            for(Int32 i = 0; i < input.Length; i++)
                num[i] = Int32.Parse(input[i]);

            String[] oper = Console.ReadLine().Split();

            for(Int32 i = 0; i < oper.Length; i++)
                op[i] = Int32.Parse(oper[i]);

            Solve(1, num[0]);

            Console.WriteLine(maxv);
            Console.WriteLine(minv);
        }

        static void Solve(Int32 depth, Int32 currentValue)
        {
            if(depth == n)
            {
                maxv = Math.Max(maxv, currentValue);
                minv = Math.Min(minv, currentValue);
                return;
            }

            else
            {
                for(Int32 i = 0; i < 4; i++)
                {
                    if (op[i] > 0)
                    {
                        op[i]--;

                        switch (i)
                        {
                            case 0:
                                Solve(depth + 1, currentValue + num[depth]);
                                break;

                            case 1:
                                Solve(depth + 1, currentValue - num[depth]);
                                break;

                            case 2:
                                Solve(depth + 1, currentValue * num[depth]);
                                break;

                            case 3:
                                if(currentValue < 0)
                                {
                                    Solve(depth + 1, -(-currentValue / num[depth]));
                                    break;
                                }
                                else
                                {
                                    Solve(depth + 1, currentValue / num[depth]);
                                    break;
                                }
                        }
                        op[i]++;
                    }
                }
            }
        }
    }
}
