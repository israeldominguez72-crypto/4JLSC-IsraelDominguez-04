using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_IsraelDominguez_04
{
    abstract class FiguraGeometrica
    {
        public abstract string Descripcion();
        public abstract double Area();

    }
    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;
        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }
        public override string Descripcion()
        {
            //If condicional de comparacion de altura con base para determinar si es cuadrado o rectangulo
            return "Figura geometrica Cuadrilatero";
            // throw new NotImplementedException();
        }
        public override double Area()
        {
            return baseCuadrilatero * altura;
            //throw new NotImplementedException();
        }

        class Triangulo : FiguraGeometrica
        {
            private double baseTriangulo;
            private double altura;

            public Triangulo(double baseTriangulo, double altura)
            {
                this.baseTriangulo = baseTriangulo;
                this.altura = altura;
            }

            public override string Descripcion()
            {
                return "Figura geometrica Triangulo";
                //throw new NotImplementedException();
            }
            public override double Area()
            {
                return ((baseTriangulo * altura) / 2);
                //throw me NotImplementedException();
            }
        }
        class Circulo : FiguraGeometrica
        {
            private double radio;
            public Circulo(double radio)
            {
                this.radio = radio;
            }
            //Override es la palabra clave para la relacion con la clase abstracta (Principal)
            public override string Descripcion()
            {
                return "Figura geometrica circulo";
            }
            public override double Area()
            {
                return (radio * radio) * Math.PI;
            }
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Seleccione una figura geometrica");
                Console.WriteLine("1. Cuadrilatero");
                Console.WriteLine("2. Triangulo");
                Console.WriteLine("3. Circulo");
                string input = Console.ReadLine();
                int opcion;
                if (!int.TryParse(input, out opcion))
                {
                    Console.WriteLine("Error: Debes ingresar un numero entero.");
                    return;
                }
                else
                {
                    FiguraGeometrica figura = null;
                    switch (opcion)
                    {
                        case 1:
                            {
                                Console.WriteLine("Ingrese la base del cuadrado: ");
                                if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
                                {
                                    Console.WriteLine("Error: Debes ingresar un numero para la base del cuadrilatero.");
                                    return;
                                }
                                Console.WriteLine("Ingrese la altura del cuadrilatero: ");
                                if (!double.TryParse(Console.ReadLine(), out double altura))
                                {
                                    Console.WriteLine("Error: Debes ingresar un numero para la altura del cuadrilatero.");
                                    return;
                                }
                                figura = new Cuadrilatero(baseCuadrilatero, altura);
                                break;
                            }
                        case 2:
                            {
                                Console.WriteLine("Ingresa la base del triangulo: ");
                                if (!double.TryParse(Console.ReadLine(), out double baseTriangulo))
                                {
                                    Console.WriteLine("Error: Debes ingresar un numero para la base del triangulo");
                                    return;
                                }
                                Console.WriteLine("Ingresa la altura del triangulo: ");
                                if (!double.TryParse(Console.ReadLine(), out double altura))
                                {
                                    Console.WriteLine("Error: Debes ingresar un numero para la altura del triangulo");
                                    return;
                                }
                                figura = new Triangulo(baseTriangulo, altura);
                                break;
                            }
                        case 3:
                            {
                                Console.WriteLine("Ingresa el radio del circulo: ");
                                if (!double.TryParse(Console.ReadLine(), out double radio))
                                {
                                    Console.WriteLine("Error: Debes ingresar un numero para el radio del circulo");
                                    return;
                                }
                                figura = new Circulo(radio);
                                break;
                            }
                        default:
                            Console.WriteLine("Opcion no valida");
                            return;
                    }
                    Console.WriteLine(figura.Descripcion());
                    Console.WriteLine($"El area es: {figura.Area():F2}");
                    Console.ReadKey();
                }
            }
        }
    }
}
