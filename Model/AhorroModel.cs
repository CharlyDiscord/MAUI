using System;
using System.Collections.Generic;
using System.Text;

namespace Ahorro.Model
{
	public class AhorroModel
	{
		public double CalcularAhorro(double metaA, double ahorroAct, double nuevaAportacion)
		{
			return (ahorroAct + nuevaAportacion);
		}

		public double Porcentaje(double aho, double met)
		{
			return (aho / met) * 100;
		}
	}
}
