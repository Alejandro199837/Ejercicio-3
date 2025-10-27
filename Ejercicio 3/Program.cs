using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear libros usando las clases anidadas dentro de `Libro`
            Libro.LibroBase libro1 = new Libro.LibroBase("El Principito", "Antoine de Saint-Exupéry", 100);
            Libro.LibroDigital libroDigital1 = new Libro.LibroDigital("Cien Años de Soledad", "Gabriel García Márquez", 400, 5.2);

            // Construir resúmenes usando los getters públicos
            string resumenLibro1 =
                $"Título: {libro1.ObtenerTitulo()}\nAutor: {libro1.ObtenerAutor()}\nNúmero de páginas: {libro1.ObtenerNumeroPaginas()}";

            string resumenLibroDigital1 =
                $"Título: {libroDigital1.ObtenerTitulo()}\nAutor: {libroDigital1.ObtenerAutor()}\nNúmero de páginas: {libroDigital1.ObtenerNumeroPaginas()}\nTamaño del archivo: {libroDigital1.ObtenerTamanioArchivo()} MB";

            Console.WriteLine(resumenLibro1);
            Console.WriteLine();
            Console.WriteLine(resumenLibroDigital1);
        }
    }
}
