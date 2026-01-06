using System.Net.NetworkInformation;

internal class Program
{
    static void Swap<T>(ref T a, ref T b)
    {
        T x = a;
        a = b;
        b = x;
    }
    static T phepCong<T> (T a, T b)
    {
        dynamic A = a;
        dynamic B = b;
        return A+B;
    }

    static T Reverse<T>(T a)
    {
        string sA = "";
        if (typeof(T) == typeof(System.Int32))
        {
            dynamic A = a;
            sA = A + "";
            /*dynamic A=a;
            int len = (int)Math.Log10(A);
            int n = (int)Math.Pow(10,len-1);
            int res=0;
            while (n >= 0)
            {
                res+=(A%10)*n;
                A/=10;
                n/=10;
            }
            return (dynamic)res;
            */
        }
        else//mảng hoặc string
        {
            /*dynamic A = a;
            int n = A.Length;
            for(int i = 0; i < n; i++)
            {
                int temp = A[i];
                A[i]=A[n-1-i];
                A[n-1-i]=temp;
            }
            return A;
            */
        }
        //Xử lý với string hoặc mảng a hoặc sA
        //return (dynamic)a;
        sA.ToArray();
        return null;
    }
    static void Main(string[] args)
    {
        Console.Clear();

        int a = 2026;
        Console.WriteLine(Reverse<int>(a));
        int[] b = {1, 2, 3};
        //Console.WriteLine(Reverse<int[]>(b));
        string s = "Hello";
        //Console.WriteLine(Reverse<string>(s));
    }
}