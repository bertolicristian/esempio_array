namespace esempio_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = 6;

            int[] numeri; //dichiarazione
            numeri = new int[N]; //creazione

            int[] numeri2 = new int[N]; //dichiarazione e creazione

            //input sul vettore
            for (int i = 0; i < N; i++)
            {
                numeri[i] = Convert.ToInt32(Console.ReadLine());
            } 

            for (int i = 0;i < N; i++)
            {
                Console.Write(" [" + numeri[i] + "] ");
            }
            
            

        }
    }
}
