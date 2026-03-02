using System.ComponentModel.DataAnnotations;

namespace Obdelnik.Models
{
	public class ObdelnikForm
	{
		[Range(0, int.MaxValue, ErrorMessage ="Strana A musí být nezáporné celé číslo")]
		public int StranaA { get; set; }
		[Range(0, int.MaxValue, ErrorMessage = "Strana B musí být nezáporné celé číslo")]
		public int StranaB { get; set; }
	}
}
