using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeksegOOP
{
	internal class Croissant : Peksutemeny
	{
		private string toltelek;

		public Croissant(string nev, int ar, double mennyiseg, string toltelek) : base(nev, ar, mennyiseg)
		{
			this.Toltelek = toltelek;
		}

		public string Toltelek { get => toltelek; set => toltelek = value; }

		public override void Megkostol()
		{
			this.mennyiseg -= 0.5;
			Console.WriteLine($"A {this.toltelek} teasütemény nagyon finom!");
		}

		public override string ToString()
		{
			return base.ToString() + $" {this.toltelek}";
		}
	}
}
