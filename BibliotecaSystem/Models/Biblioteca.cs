using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaSystem.Models
{
    public class Biblioteca
    {
        // ALMACENAMIENTO: Listas para guardar los datos (ENTRADA)
        private List<Libro> libros;     // ← Base de datos de libros
        private List<Lector> lectores;  // ← Base de datos de lectores

        // CONSTRUCTOR: Inicializa las listas vacías
        public Biblioteca()
        {
            this.libros = new List<Libro>();
            this.lectores = new List<Lector>();
        }

        // MÉTODO BUSCAR: Procesa búsqueda en la lista
        private Libro buscarLibro(string titulo)
        {
            Libro libroBuscado = null;
            int i = 0;
            // PROCESO: Recorrer lista hasta encontrar el libro
            while (i < libros.Count && !libros[i].getTitulo().Equals(titulo))
                i++;
            // SALIDA: Retornar libro encontrado o null
            if (i != libros.Count)
                libroBuscado = libros[i];
            return libroBuscado;
        }

        // Busca un lector por DNI en la lista de lectores registrados
        // Retorna el lector si lo encuentra, NULL si no existe
        private Lector buscarLector(string dni)
        {
            Lector lectorBuscado = null;  // ← Inicializamos como null
            int i = 0;  // ← Índice para recorrer la lista

            // RECORRIDO: Buscamos por DNI (documento único)
            while (i < lectores.Count && !lectores[i].getDni().Equals(dni))
                i++;  // ← Pasamos al siguiente lector

            // VERIFICACIÓN: Si encontramos al lector
            if (i != lectores.Count)
                lectorBuscado = lectores[i];  // ← Guardamos el lector encontrado

            return lectorBuscado;  // ← Retornamos el lector (o null)
        }

        // ================== MÉTODOS PÚBLICOS (API del Sistema) ==================

        // Agrega un nuevo libro al sistema si no existe previamente
        // Retorna TRUE si se agregó exitosamente, FALSE si ya existía
        public bool agregarLibro(string titulo, string autor, string editorial)
        {
            bool resultado = false;  // ← Asumimos que fallará
            Libro libro = buscarLibro(titulo);  // ← Verificamos si ya existe

            // VALIDACIÓN: Solo agregamos si el libro NO existe
            if (libro == null)
            {
                // CREACIÓN: Instanciamos el nuevo libro
                libro = new Libro(titulo, autor, editorial);
                // ALMACENAMIENTO: Lo agregamos a la lista
                libros.Add(libro);
                resultado = true;  // ← Marcamos como exitoso
            }
            return resultado;  // ← Retornamos el resultado
        }

        // Elimina un libro del sistema si existe y está disponible
        // Retorna TRUE si se eliminó, FALSE si no existía o estaba prestado
        public bool eliminarLibro(string titulo)
        {
            bool resultado = false;  // ← Asumimos que fallará
            Libro libro = buscarLibro(titulo);  // ← Buscamos el libro

            // VALIDACIÓN: Solo eliminamos si el libro EXISTE
            if (libro != null)
            {
                // ELIMINACIÓN: Removemos de la lista
                libros.Remove(libro);
                resultado = true;  // ← Marcamos como exitoso
            }
            return resultado;  // ← Retornamos el resultado
        }

        // Muestra por consola TODOS los libros disponibles en el sistema
        public void listarLibros()
        {
            // ITERACIÓN: Recorremos cada libro en la lista
            foreach (var libro in libros)
                Console.WriteLine(libro);  // ← Usa el método ToString() del libro
        }

        // Registra un nuevo lector en el sistema si no existe previamente
        // Retorna TRUE si se registró, FALSE si ya existía
        public bool altaLector(string nombre, string dni)
        {
            bool resultado = false;  // ← Asumimos que fallará
            Lector lector = buscarLector(dni);  // ← Verificamos si ya existe

            // VALIDACIÓN: Solo registramos si el lector NO existe
            if (lector == null)
            {
                // CREACIÓN: Instanciamos el nuevo lector
                lector = new Lector(nombre, dni);
                // ALMACENAMIENTO: Lo agregamos a la lista
                lectores.Add(lector);
                resultado = true;  // ← Marcamos como exitoso
            }
            return resultado;  // ← Retornamos el resultado
        }

        // MÉTODO PRESTAR: Lógica completa de préstamo
        public string prestarLibro(string titulo, string dni)
        {
            // ENTRADA: Buscar libro y lector
            Libro libro = buscarLibro(titulo);
            Lector lector = buscarLector(dni);

            // PROCESO: Validaciones y reglas de negocio
            if (libro == null) return "LIBRO INEXISTENTE";           // ← Validación 1
            if (lector == null) return "LECTOR INEXISTENTE";         // ← Validación 2
            if (!lector.PuedeTomarPrestado()) return "TOPE DE PRESTAMO ALCANZADO"; // ← Validación 3

            // PROCESO: Realizar el préstamo (transferir libro)
            libros.Remove(libro);            // ← Quitar de biblioteca
            lector.AgregarLibro(libro);      // ← Dar al lector

            // SALIDA: Mensaje de éxito
            return "PRESTAMO EXITOSO";
        }

        public void listarLectores()
        {
            foreach (var lector in lectores)
                Console.WriteLine(lector);
        }
    }
}
