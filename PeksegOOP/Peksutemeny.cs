using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeksegOOP
{
	internal abstract class Peksutemeny : IArlap
	{
		protected string nev;
		protected int ar;
		protected double mennyiseg;

		
		public Peksutemeny(string nev, int ar, double mennyiseg)
		{
			this.Nev = nev;
			this.Ar = ar;
			this.Mennyiseg = mennyiseg;
		}

		public string Nev { get => nev; set => nev = value; }
		public int Ar { get => ar; set => ar = value; }
		public double Mennyiseg { get => mennyiseg; set => mennyiseg = value; }


		public abstract void Megkostol();

		public int MennyibeKerul()
		{
			return (int)this.mennyiseg * this.ar;
		}

		public override string ToString()
		{
			return $"{this.nev} {this.mennyiseg} db/dkg {this.ar}";
		}
	}
}
