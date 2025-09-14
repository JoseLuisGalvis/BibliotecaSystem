using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaSystem.Models
{
    /// <summary>
    /// Representa a un lector/usuario del sistema de biblioteca
    /// Encapsula toda la información y comportamiento relacionado con los lectores
    /// </summary>
    public class Lector
    {
        // ================== ATRIBUTOS/ESTADO ==================
        private string nombre;           // ← Nombre completo del lector
        private string dni;              // ← Documento único de identificación
        private List<Libro> librosPrestados; // ← Lista de libros actualmente prestados

        // ================== CONSTRUCTOR ==================
        /// <summary>
        /// Crea una nueva instancia de Lector con los datos básicos
        /// Inicializa la lista de libros prestados como vacía
        /// </summary>
        public Lector(string nombre, string dni)
        {
            this.nombre = nombre;   // ← Asigna el nombre proporcionado
            this.dni = dni;         // ← Asigna el DNI proporcionado
            this.librosPrestados = new List<Libro>(); // ← Inicializa lista vacía
        }

        // ================== MÉTODOS DE ACCESO (Getters) ==================
        public string getDni() { return dni; }         // ← Retorna el DNI del lector
        public string getNombre() { return nombre; }   // ← Retorna el nombre del lector

        // ================== MÉTODOS DE NEGOCIO ==================

        /// <summary>
        /// Verifica si el lector puede tomar otro libro en préstamo
        /// según la regla de negocio: máximo 3 libros por lector
        /// </summary>
        public bool PuedeTomarPrestado()
        {
            // REGLA DE NEGOCIO: Máximo 3 libros prestados simultáneamente
            return librosPrestados.Count < 3; // ← True si tiene menos de 3 libros
        }

        /// <summary>
        /// Agrega un libro a la lista de libros prestados del lector
        /// No realiza validaciones (asume que ya se validó PuedeTomarPrestado())
        /// </summary>
        public void AgregarLibro(Libro libro)
        {
            // OPERACIÓN: Añade el libro a la lista de prestados
            librosPrestados.Add(libro); // ← El libro ahora está prestado a este lector
        }

        /// <summary>
        /// Remueve un libro de la lista de libros prestados
        /// Busca por título y lo elimina si lo encuentra
        /// </summary>
        public bool QuitarLibro(string titulo)
        {
            // BÚSQUEDA: Encuentra el libro por título usando LINQ
            Libro libro = librosPrestados.Find(l => l.getTitulo().Equals(titulo));

            // VALIDACIÓN Y ELIMINACIÓN: Si encontró el libro, lo remueve
            if (libro != null)
            {
                librosPrestados.Remove(libro); // ← Remueve el libro de la lista
                return true; // ← Indica éxito en la operación
            }

            return false; // ← Indica que no se encontró el libro
        }

        // ================== REPRESENTACIÓN TEXTO ==================
        /// <summary>
        /// Retorna una representación en texto del lector y sus libros prestados
        /// Usado para mostrar información en consola
        /// </summary>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder(); // ← Constructor eficiente de strings

            // INFORMACIÓN BÁSICA: Nombre y DNI
            sb.AppendLine($"Lector: {nombre} (DNI: {dni})");

            // ESTADO DE PRÉSTAMOS: Cantidad actual vs máximo permitido
            sb.AppendLine($"Libros prestados: {librosPrestados.Count}/3");

            // LISTA DETALLADA: Títulos de todos los libros prestados
            foreach (var libro in librosPrestados)
            {
                sb.AppendLine($"  - {libro.getTitulo()}"); // ← Cada libro en nueva línea
            }

            return sb.ToString(); // ← Convierte el StringBuilder a string
        }
    }
}
