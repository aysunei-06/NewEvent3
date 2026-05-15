using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RequiredAttribute = Microsoft.Build.Framework.RequiredAttribute;

namespace NewEvent.Models
{
	public class Speakers:Base
	{
		[Required]
		[MaxLength(20, ErrorMessage = "Name cannot exceed 20 characters.")]
		[MinLength(2, ErrorMessage = "Name must be at least 2 characters long.")]
		public string FullName { get; set; }
		[Required]
		public string ImageUrl { get; set; }
		[Required]
		[MaxLength(20, ErrorMessage = "Designation cannot exceed 20 characters.")]
		[MinLength(2, ErrorMessage = "Designation  must be at least 2 characters long.")]
		public string Designation { get; set; }

		[NotMapped]

		public IFormFile Image { get; set; }
    }
}
