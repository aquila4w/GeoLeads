using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class Appointment
	{
		[Key]
		public int Id { get; set; }
		public int LeadId { get; set; }
		public int UserId { get; set; }
		public int AppointmentStatusId { get; set; }
		public AppointmentStatus? AppointmentStatus { get; set; }
		public DateTime StartDateTime { get; set; }

	}
}