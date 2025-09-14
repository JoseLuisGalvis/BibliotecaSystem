// See https://aka.ms/new-console-template for more information
using BibliotecaSystem.Models;
using System;

namespace BibliotecaSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // ENTRADA: Crear el objeto biblioteca (inicialización del sistema)
            Biblioteca biblioteca = new Biblioteca();
            Console.WriteLine();
            Console.WriteLine("\n=============================");
            Console.WriteLine("=== SISTEMA DE BIBLIOTECA ===");
            Console.WriteLine("=============================\n");

            // PROCESO: Agregar libros a la biblioteca
            Console.WriteLine();
            Console.WriteLine("\n=============================");
            Console.WriteLine("--- Agregando libros ---");
            Console.WriteLine($"Agregar 'Cien años de soledad': {biblioteca.agregarLibro("Cien años de soledad", "Gabriel García Márquez", "Sudamericana")}");
            Console.WriteLine($"Agregar '1984': {biblioteca.agregarLibro("1984", "George Orwell", "Debolsillo")}");
            Console.WriteLine($"Agregar 'El Principito': {biblioteca.agregarLibro("El Principito", "Antoine de Saint-Exupéry", "Salamandra")}");
            Console.WriteLine($"Agregar 'Rayuela': {biblioteca.agregarLibro("Rayuela", "Julio Cortázar", "Alfaguara")}");
            Console.WriteLine($"Agregar 'Ficciones': {biblioteca.agregarLibro("Ficciones", "Jorge Luis Borges", "Emece")}");
            Console.WriteLine($"Agregar duplicado '1984': {biblioteca.agregarLibro("1984", "George Orwell", "Debolsillo")}");

            // PROCESO: Registrar usuarios del sistema (lectores)
            Console.WriteLine();
            Console.WriteLine("\n=============================");
            Console.WriteLine("\n--- Registrando lectores ---");
            Console.WriteLine($"Alta lector Juan Pérez: {biblioteca.altaLector("Juan Pérez", "12345678")}");
            Console.WriteLine($"Alta lector María García: {biblioteca.altaLector("María García", "87654321")}");
            Console.WriteLine($"Alta lector duplicado Juan Pérez: {biblioteca.altaLector("Juan Pérez", "12345678")}");

            // PROCESO: Realizar operaciones de préstamo
            Console.WriteLine();
            Console.WriteLine("\n=============================");
            Console.WriteLine("\n--- Realizando préstamos ---");
            Console.WriteLine($"Prestar '1984' a Juan: {biblioteca.prestarLibro("1984", "12345678")}");
            Console.WriteLine($"Prestar 'El Principito' a Juan: {biblioteca.prestarLibro("El Principito", "12345678")}");
            Console.WriteLine($"Prestar 'Rayuela' a Juan: {biblioteca.prestarLibro("Rayuela", "12345678")}");
            Console.WriteLine($"Prestar 'Ficciones' a Juan (TOPE): {biblioteca.prestarLibro("Ficciones", "12345678")}");

            Console.WriteLine($"\nPrestar 'Cien años de soledad' a María: {biblioteca.prestarLibro("Cien años de soledad", "87654321")}");

            // Pruebas de error
            Console.WriteLine($"\nPrestar libro inexistente: {biblioteca.prestarLibro("Don Quijote", "12345678")}");
            Console.WriteLine($"Prestar a lector inexistente: {biblioteca.prestarLibro("1984", "99999999")}");

            // SALIDA: Mostrar resultados y estado actual
            Console.WriteLine();
            Console.WriteLine("\n=============================");
            Console.WriteLine("\n--- Estado actual de la biblioteca ---");
            Console.WriteLine("\nLibros disponibles en biblioteca:");
            biblioteca.listarLibros(); // ← SALIDA DE DATOS

            Console.WriteLine("\nLectores registrados:");
            biblioteca.listarLectores();

            // Prueba de eliminación
            Console.WriteLine();
            Console.WriteLine("\n=============================");
            Console.WriteLine("\n--- Prueba de eliminación ---");
            Console.WriteLine($"Eliminar 'Rayuela': {biblioteca.eliminarLibro("Rayuela")}");
            Console.WriteLine($"Eliminar libro inexistente: {biblioteca.eliminarLibro("Don Quijote")}");

            Console.WriteLine("\nLibros disponibles después de eliminar:");
            biblioteca.listarLibros();

            Console.WriteLine("\n=============================");
            Console.WriteLine("=== PRUEBAS COMPLETADAS ===");
            Console.WriteLine("=============================");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
