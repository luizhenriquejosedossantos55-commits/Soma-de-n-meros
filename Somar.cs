using System;

namespace somar.Models


{

    public class Somar
    {
        public int Numero { get; set; }

         public int Soma(int Numero)
        {
            int valor = 0;

            for(int i = 0; i <= Numero; i++)
            {
                valor += i;

                Console.WriteLine(valor);
            
            }

            return valor;

            

 
        }
    }


   

}