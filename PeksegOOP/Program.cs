namespace PeksegOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pogacsa p1 = new Pogacsa("Sajtos pogi", 120, 5);
			Console.WriteLine(p1);
            p1.Megkostol();
			Console.WriteLine(p1);

            Teasutemeny t1 = new Teasutemeny("Teasüti", 100, 15, "csokis");
			Teasutemeny t2 = new Teasutemeny("Linzer", 100, 15, "baracklekváros");
			Pogacsa p2 = new Pogacsa("Tepertős pogi", 120, 5);

			t1.Megkostol();
			Console.WriteLine(t1);
			t2.Megkostol();
			Console.WriteLine(t2);
            p2.Megkostol();
            Console.WriteLine(p2);

            Croissant c1 = new Croissant("Natúr", 300, 2, "nincs");
			Croissant c2 = new Croissant("7Days", 300, 2, "csokis");

			c1.Megkostol();
			Console.WriteLine(c1);
			c2.Megkostol();
			Console.WriteLine(c2);

			List<IArlap> termekek = new List<IArlap>() { p1, p2, t1, t2, c1, c2 };
			termekek.Add(new Kave(220, true));
			termekek.Add(new Kave(220, false));
			termekek.Add(new Kave(180, true));

			foreach (var item in termekek)
			{
				Console.WriteLine(item);
			}
		}
    }
}
