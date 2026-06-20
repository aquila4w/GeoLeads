using GeoLeads.Data.Model;

namespace GeoLeads.Data.Context;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (db.LeadStatuses.Any())
        {
            return;
        }

        db.LeadStatuses.AddRange(
            new LeadStatus { Status = "New" },
            new LeadStatus { Status = "Contacted" },
            new LeadStatus { Status = "Qualified" },
            new LeadStatus { Status = "Closed" });

        db.OwnerTypes.AddRange(
            new OwnerType { Type = "Owner" },
            new OwnerType { Type = "Renter" });

        db.Incomes.AddRange(
            new Income { IncomeRange = "< $50k" },
            new Income { IncomeRange = "$50k - $100k" },
            new Income { IncomeRange = "$100k - $150k" },
            new Income { IncomeRange = "> $150k" });

        db.HomeValues.AddRange(
            new HomeValue { HomeValueRange = "< $250k" },
            new HomeValue { HomeValueRange = "$250k - $500k" },
            new HomeValue { HomeValueRange = "$500k - $750k" },
            new HomeValue { HomeValueRange = "> $750k" });

        db.Territories.AddRange(
            new Territory { Name = "North" },
            new Territory { Name = "South" },
            new Territory { Name = "Central" });

        db.UserTypes.Add(new UserType { Type = "Agent" });

        db.AppointmentStatuses.AddRange(
            new AppointmentStatus { Status = "Scheduled" },
            new AppointmentStatus { Status = "Completed" },
            new AppointmentStatus { Status = "Cancelled" });

        db.Users.Add(new User
        {
            Email = "agent@demo.com",
            Password = "password",
            FirstName = "Demo",
            LastName = "Agent",
            UserTypeId = 1
        });

        db.Participants.AddRange(
            new Participant { FirstName = "Alice", LastName = "Anderson", Email = "alice@example.com", PhoneNumber = "555-0101" },
            new Participant { FirstName = "Bob", LastName = "Brown", Email = "bob@example.com", PhoneNumber = "555-0102" },
            new Participant { FirstName = "Carol", LastName = "Clark", Email = "carol@example.com", PhoneNumber = "555-0103" });

        await db.SaveChangesAsync(cancellationToken);

        // Clustered around the map's default center (Cheney, WA) so the markers are
        // visible at the Leads view's high default zoom.
        db.Leads.AddRange(
            new Lead { Name = "5th Street Property", Address = "425 5th St, Cheney, WA 99004", HomeSize = 1800, ResidentSince = 2015, BedroomCount = 3, OwnerTypeId = 1, IncomeId = 2, HomeValueId = 2, TerritoryId = 1, LeadStatusId = 1, Latitude = 47.58036m, Longitude = -117.55478m, PhoneNumber = "509-555-0101" },
            new Lead { Name = "5th Street Bungalow", Address = "500 5th St, Cheney, WA 99004", HomeSize = 2400, ResidentSince = 2010, BedroomCount = 4, OwnerTypeId = 1, IncomeId = 3, HomeValueId = 3, TerritoryId = 2, LeadStatusId = 2, Latitude = 47.58048m, Longitude = -117.55466m, PhoneNumber = "509-555-0102" },
            new Lead { Name = "5th Street Cottage", Address = "340 5th St, Cheney, WA 99004", HomeSize = 1200, ResidentSince = 2020, BedroomCount = 2, OwnerTypeId = 2, IncomeId = 1, HomeValueId = 1, TerritoryId = 3, LeadStatusId = 3, Latitude = 47.58024m, Longitude = -117.55489m, PhoneNumber = "509-555-0103" },
            new Lead { Name = "College Avenue Home", Address = "451 College Ave, Cheney, WA 99004", HomeSize = 1600, ResidentSince = 2018, BedroomCount = 3, OwnerTypeId = 1, IncomeId = 4, HomeValueId = 4, TerritoryId = 1, LeadStatusId = 4, Latitude = 47.58042m, Longitude = -117.55495m, PhoneNumber = "509-555-0104" },
            new Lead { Name = "College Avenue Cottage", Address = "301 College Ave, Cheney, WA 99004", HomeSize = 1450, ResidentSince = 2017, BedroomCount = 3, OwnerTypeId = 2, IncomeId = 2, HomeValueId = 2, TerritoryId = 2, LeadStatusId = 1, Latitude = 47.58030m, Longitude = -117.55470m, PhoneNumber = "509-555-0105" });

        await db.SaveChangesAsync(cancellationToken);
    }
}
