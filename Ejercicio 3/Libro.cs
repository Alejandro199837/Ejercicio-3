using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    // Renombrar la clase interna 'Libro' para evitar conflicto con la clase envolvente 'Libro'
    internal class Libro
    {
        public Libro(string v1, string v2, int v3)
        {
        }

        internal bool GenerarResumen()
        {
            throw new NotImplementedException();
        }

        // Clase LibroBase
        public class LibroBase
        {
            private string titulo;
            private string autor;
            private int numeroPaginas;

            public LibroBase(string titulo, string autor, int numeroPaginas)
            {
                this.titulo = titulo;
                this.autor = autor;
                this.numeroPaginas = numeroPaginas;
            }

            public string ObtenerTitulo()
            {
                return this.titulo;
            }

            public string ObtenerAutor()
            {
                return this.autor;
            }

            public int ObtenerNumeroPaginas()
            {
                return this.numeroPaginas;
            }

            protected virtual string GenerarResumen()
            {
                return $"Título: {this.titulo}\nAutor: {this.autor}\nNúmero de páginas: {this.numeroPaginas}";
            }
        }

        // Clase LibroDigital (subclase de LibroBase)
        public class LibroDigital : LibroBase
        {
            private double tamanioArchivo;

            public LibroDigital(string titulo, string autor, int numeroPaginas, double tamanioArchivo) : base(titulo, autor, numeroPaginas)
            {
                this.tamanioArchivo = tamanioArchivo;
            }

            public double ObtenerTamanioArchivo()
            {
                return this.tamanioArchivo;
            }

            protected override string GenerarResumen()
            {
                return base.GenerarResumen() + $"\nTamaño del archivo: {this.tamanioArchivo} MB";
            }
        }
    }
}

