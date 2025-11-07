using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using biblioteca46;

namespace semana121
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ordenamiento OD= new Ordenamiento();
            OD.mostrar();
            Console.WriteLine("elementos ordenados");
            OD.ordenarBurbuja();
            OD.mostrar();

        }
    }
}
