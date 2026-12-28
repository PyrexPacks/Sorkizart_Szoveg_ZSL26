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


        int legszebb = int.MaxValue;
        int sorokszama = new int();
        for (int i = 0; i < n; i++)
        {
            int sum = new int();

            if (legszebb >= (l - BemenetKetto.Sum()) * (l - BemenetKetto.Sum())) ;
        }
        
    }
}