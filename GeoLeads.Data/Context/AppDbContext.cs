using GeoLeads.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace GeoLeads.Data.Context
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}

		public DbSet<Appointment> Appointments { get; set; } = default!;
		public DbSet<AppointmentStatus> AppointmentStatuses { get; set; } = default!;
		public DbSet<HomeValue> HomeValues { get; set; } = default!;
		public DbSet<Income> Incomes { get; set; } = default!;
		public DbSet<Lead> Leads { get; set; } = default!;
		public DbSet<LeadStatus> LeadStatuses { get; set; } = default!;
		public DbSet<OwnerType> OwnerTypes { get; set; } = default!;
		public DbSet<Participant> Participants { get; set; } = default!;
		public DbSet<Territory> Territories { get; set; } = default!;
		public DbSet<User> Users { get; set; } = default!;
		public DbSet<UserType> UserTypes { get; set; } = default!;
	}
}
