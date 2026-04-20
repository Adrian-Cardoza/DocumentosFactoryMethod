using DocumentosFactoryMethod.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentosFactoryMethod.Models
{
	public class DocumentoPDF : IDocumento
	{
		public void Generar() => Console.WriteLine("Generando archivo PDF con formato vectorial...");
	}
}
