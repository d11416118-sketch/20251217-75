using System.Text;

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // int[][] data = new int[4][];

            /*string output = "";
            for(int i = 0,i < )

            int[] arr = { 1, 2, 3 };
            int[] b = { 10, 20, 30 };
            replace(arr);

            Console.WriteLine(arr[0]);
            Console.WriteLine(arr[1]);
            Console.WriteLine(arr[2]);*/
            int[] arr = {12,5,4,2 };
            BubbleSort(arr);
            Console.WriteLine(string.Join(",", arr));
            BubbleSort(arr);
            Console.WriteLine(string.Join(",", arr));
            BubbleSort(arr);
            Console.WriteLine(string.Join(",", arr));

            /*
            int j = 0;
            if (data[j] > data[j + 1])
            {
                int temp = data[j];
                data[j] = data[j + 1];
                data[j] = temp;
            }
            */
        }

        static void BubbleSort(int[] data) 
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }



       /*
        static void replace(int[] a) 
        {
            a[0] = 999;
            a = new int[] { 999, 888, 777 };
            int[] b = { 10, 20, 30 };
            a = b;
            a = (int[])b.Clone();
            
        }
       */

    }
}
