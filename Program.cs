namespace _108
{
    internal class Program
    {
        //2235
        static void Main(string[] args)
        {
           string input ;
            Console.Write("輸入一個數字");

            input = Console.ReadLine();

            int r;
            r = Convert.ToInt32(input);


            string input1;
            Console.Write("再輸入一個數字");

            input1 = Console.ReadLine();

            int k;
            k = Convert.ToInt32(input1);

            float a = 0.851861861616f;
                double i = 0.0008564846186161866864186f;
            Console.Write("兩者相加得");

            Console.WriteLine(Sum(r, k));
            
        //分析函式 1.回傳值int 2.帶入參數int num1, int sum2
         int Sum(int num1, int num2)
            {
                //1.輸入
                //int sum1, int sum2

                //2.處理
                int towNum;
                towNum = num1 + num2;
                //3.輸出
                int result;
                result = towNum;

                return result;
            }
        }
    }
}
