using DocumentosFactoryMethod.Factory;
using DocumentosFactoryMethod.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentosFactoryMethod
{
	internal class Program
	{
		static void Main(string[] args)
		{
			DocumentFactory factory = new ConcreteDocumentFactory();

			Console.WriteLine("--- SISTEMA DE GESTIÓN DE DOCUMENTOS ---");
			Console.WriteLine("Ingrese el tipo de documento a crear: ");
			Console.WriteLine("1. PDF");
			Console.WriteLine("2. Word");
			Console.WriteLine("3. Excel");
			string seleccion = Console.ReadLine();

			try
			{
				IDocumento miDoc = factory.CrearDocumento(seleccion);
				miDoc.Generar();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error: {ex.Message}");
			}

			Console.WriteLine("\nPresione cualquier tecla para salir...");
			Console.ReadKey();
		}
	}
}
