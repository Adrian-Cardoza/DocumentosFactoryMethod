using DocumentosFactoryMethod.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentosFactoryMethod.Factory
{
	public abstract class DocumentFactory
	{
		public abstract IDocumento CrearDocumento(string tipo);
	}
}
