using DocumentosFactoryMethod.Interfaces;
using DocumentosFactoryMethod.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentosFactoryMethod.Factory
{
	public class ConcreteDocumentFactory : DocumentFactory
	{
		public override IDocumento CrearDocumento(string tipo)
		{
			switch (tipo)
			{
				case "1":
					return new DocumentoPDF();
				case "2":
					return new DocumentoWord();
				case "3":
					return new DocumentoExcel();
				default:
					throw new ArgumentException("Tipo de documento no soportado");
			}
		}
	}
}
