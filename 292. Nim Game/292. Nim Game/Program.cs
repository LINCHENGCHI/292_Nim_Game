using System;

namespace _292._Nim_Game
{
    class Program
    {
        static void Main(string[] args)
        {

        //1. 輸入
        // int n 石頭數

        //2. 處理
        //如果石頭數是4的倍數，先手必輸
        //如果石頭不是4的倍數，可以透過拿1~3顆，讓對手拿到4的倍數的石頭，因此先手必勝。
            
        int n=3;
        if (n % 4 == 0) //計算石頭數除以4的餘數
        {
            Console.WriteLine("false"); //將false(先手會輸)的結果傳回
        }

        else
        {
             Console.WriteLine("true"); //將true(先手會贏)的結果傳回
        }
            
        }
    }
}

