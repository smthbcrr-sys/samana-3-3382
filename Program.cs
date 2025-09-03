using System;

namespace _3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //pedir codigo  , nombre y edad
            //de  un alumno mostrando en pantalla
            //ademas mostrar en que año nacio


            //entra (definir variable)
            string codigo; //n00492213 a-z o numeros "#¡"#
                string nombres; //"Jammel Smith"
            int edad;            //18
            float estatura;      //1.58
            int anionacimiento;  //float 6 - 9 demacimales desde el punto 23123.123456789
                                 //float 15 - 17 decuimal desde él puntp 231321321321.123123
                                 //desimal 28 - 29 desimal desde el punto 231231231231



            //proceso(logica)
            Console.WriteLine("ingrese su codigo: ");
            codigo= Console.ReadLine();
            Console.WriteLine("ingrese su nombres: ");
           nombres = Console.ReadLine();
            Console.WriteLine("ingrese su edad: ");
            edad = int.Parse(Console.ReadLine()); //20
            Console.WriteLine("imgrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());//20

            anionacimiento = 2025 - edad;

            //salida(imprimir el reseultado)
            Console.WriteLine("bienvenido¡");
            Console.Beep(700,1500);
            Console.Beep(600, 1200);
            Console.Beep(500, 900);
            Console.Beep(400, 700);
            Console.WriteLine(nombres + ": tu edad es : " + edad);
            Console.WriteLine("tu naciste en el año:" + anionacimiento);


        }
    }
}
