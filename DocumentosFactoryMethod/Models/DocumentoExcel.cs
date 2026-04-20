using DocumentosFactoryMethod.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentosFactoryMethod.Models
{
	public class DocumentoExcel : IDocumento
	{
		public void Generar() => Console.WriteLine("Generando archivo Excel con celdas y fórmulas...");
	}
}
