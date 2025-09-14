using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaSystem.Models
{
    /// <summary>
    /// Representa un libro en el sistema de biblioteca
    /// Encapsula los datos básicos de identificación de un libro
    /// </summary>
    public class Libro
    {
        // ================== ATRIBUTOS/ESTADO ==================
        private string titulo;     // ← Título principal del libro
        private string autor;      // ← Autor o autores del libro  
        private string editorial;  // ← Casa editorial que publicó el libro

        // ================== CONSTRUCTOR ==================
        /// <summary>
        /// Crea una nueva instancia de Libro con los datos básicos
        /// </summary>
        public Libro(string titulo, string autor, string editorial)
        {
            this.titulo = titulo;     // ← Asigna el título proporcionado
            this.autor = autor;       // ← Asigna el autor proporcionado
            this.editorial = editorial; // ← Asigna la editorial proporcionada
        }

        // ================== MÉTODOS DE ACCESO (Getters) ==================
        public string getTitulo() { return titulo; }       // ← Retorna el título
        public string getAutor() { return autor; }         // ← Retorna el autor
        public string getEditorial() { return editorial; } // ← Retorna la editorial

        // ================== REPRESENTACIÓN TEXTO ==================
        /// <summary>
        /// Retorna una representación en texto legible del libro
        /// Usado para mostrar información en consola y listados
        /// </summary>
        public override string ToString()
        {
            // FORMATO: "Libro: [Título] - Autor: [Autor] - Editorial: [Editorial]"
            return $"Libro: {titulo} - Autor: {autor} - Editorial: {editorial}";
        }
    }
}
