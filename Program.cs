namespace Sorkizart_Szoveg_ZSL26;

class Program
{
    static void Main(string[] args)
    { 
        string[] BemenetEgy = Console.ReadLine().Split(' ');

        int n = int.Parse(BemenetEgy[0]);
        int l = int.Parse(BemenetEgy[1]);
        
        int[] BemenetKetto = new int[n];

        ReadOnlySpan<char> span = Console.ReadLine().AsSpan().Trim();

        for (int i = 0; i < n; i++)
        {
            int whitespace = span.IndexOf(' ');
            if (whitespace == -1)
            {
                BemenetKetto[i] = int.Parse(span);
            }
            else
            {
                BemenetKetto[i] = int.Parse(span.Slice(0, whitespace));
                span = span.Slice(whitespace + 1).TrimStart();
            }
        }

        long[] dp = new long[n+1];
        int[] sorok = new int[n+1];

        for (int i = 1; i <=n; i++)
        {
            dp[i] = long.MaxValue;
            sorok[i] = int.MaxValue;
            
            int sorHossz = 0;
            
            for (int j = i; j >=1; j--)
            {
                sorHossz += BemenetKetto[j-1];

                int maradek = l - sorHossz;
                int csunyasag = maradek * maradek;

                long ujCsunyasag = dp[j - 1] + csunyasag;
                int ujSorok = sorok[j - 1] + 1;

                if (ujCsunyasag < dp[i] || (ujCsunyasag == dp[i] && ujSorok < sorok[i]))
                {
                    dp[i] = ujCsunyasag;
                    sorok[i] = ujSorok;
                    
                }

                if (sorHossz >= l)
                {
                    break;
                }
                
            }
        }
        
        Console.WriteLine($"{dp[n]} {sorok[n]}");
    }
}