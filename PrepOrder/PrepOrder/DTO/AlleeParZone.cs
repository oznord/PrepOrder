using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
	internal class AlleeParZone
	{
		public int Allee { get; }

		public AlleeParZone(int uneAllee)
		{
			Allee = uneAllee;
		}

		public override string ToString()
		{
			return "Allée " + Allee.ToString();
		}
	}
}
