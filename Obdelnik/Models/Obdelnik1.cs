namespace Obdelnik.Models
{
	public class Obdelnik1
	{
		private int stranaA;
		private int stranaB;

		private int NormalizujStranu(int val) => Math.Max(0, val);
		public int StranaA { get => stranaA; set => stranaA = NormalizujStranu(value); }
		public int StranaB { get => stranaB; set => stranaB = NormalizujStranu(value); }
		public int Obvod { get; private set; }
		public int Obsah { get; private set; }
		public double Uhlopricka { get; private set; }

		private void SpocitejObvod()
		{
			Obvod = 2 * (StranaA + StranaB);
		}

		private void SpocitejObsah()
		{
			Obsah = StranaA * StranaB;
		}

		private void SpocitejUhlopricku()
		{
			Uhlopricka = Math.Sqrt(StranaA * StranaA + Math.Pow(StranaB, 2));
		}

		public void SpocitejVse()
		{
			SpocitejObvod();
			SpocitejObsah();
			SpocitejUhlopricku();
		}
	}
}
