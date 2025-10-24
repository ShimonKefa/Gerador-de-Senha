using System;
using System.Text;
using System.Security.Cryptography;

namespace GeradorSenha
{
    
class Program
    {
        private const string CHAR_POOL = "ABCDEFGHIJKLMNOPQRSTUVWXYZÇabcdefghijklmnopqrstuvwxyzç0123456789!@#$%^&*()-_=+[]{};:'\",./?`~";
        private const int DEFAULT_LENGHT = 8;

        static void Main(string[] args)
        {
            Console.WriteLine("Gerdaor de senha \n");
            Console.WriteLine($" 8-> {Create_Senha(8)}\n");
            Console.WriteLine($"10-> {Create_Senha(10)}\n");
            Console.WriteLine($"12-> {Create_Senha(12)}\n");
            Console.WriteLine($"14-> {Create_Senha(14)}\n");
            Console.ReadLine();
    

    }
    public static string Create_Senha(int lenght)
        {
            if (lenght < 2)
            {
                lenght = DEFAULT_LENGHT;
            }
        //rgn é "melhor" para gerar o randômico 
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder Senha = new StringBuilder();

            for (int i = 0; i < lenght; i++)
            {
                //cria um array de 1 caractere aleatório e percorre a lenght aleatorizando cada letra
                byte[] randomNumber = new byte[1];
                rng.GetBytes(randomNumber);

                int index = randomNumber[0] % CHAR_POOL.Length;
                Senha.Append(CHAR_POOL[index]);
            }
            return Senha.ToString();
        }
    }

}