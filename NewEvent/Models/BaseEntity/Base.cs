namespace NewEvent.Models { 

	public class Base
	{
		public int Id { get; set; }	
		public bool IsDeleted { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.Now;
	}
}
