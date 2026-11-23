using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;


namespace SafeDrive.Infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<DrivingEvent> DrivingEvents => Set<DrivingEvent>();
        public DbSet<ScoreRule> ScoreRules => Set<ScoreRule>();
        public DbSet<CoachingSession> CoachingSessions => Set<CoachingSession>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<DriverScoreHistory> DriverScoreHistories => Set<DriverScoreHistory>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Finds every IEntityTypeConfiguration<T> in this project
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSeeding((context, _) =>
            {
            
                if (!context.Set<Role>().Any())
                {
                    var roles = new List<Role>
                    {
                        new Role { Id = 1, Name = "Admin" },
                        new Role { Id = 2, Name = "SafetyManager" },
                        new Role { Id = 3, Name = "Driver" }
                    };
                    context.Set<Role>().AddRange(roles);
                    context.SaveChanges();
                }

                if (!context.Set<ScoreRule>().Any())
                {
                    var scoreRules = new List<ScoreRule>
                    {
                        new ScoreRule { EventType = EventType.Speeding, PenaltyPoints = 7, IsActive = true },
                        new ScoreRule { EventType = EventType.HarshBraking, PenaltyPoints = 3, IsActive = true },
                        new ScoreRule { EventType = EventType.HarshAcceleration, PenaltyPoints = 3, IsActive = true },
                        new ScoreRule { EventType = EventType.SharpCornering, PenaltyPoints = 4, IsActive = true },
                        new ScoreRule { EventType = EventType.PhoneUsing, PenaltyPoints = 10, IsActive = true }
                    };
                    context.Set<ScoreRule>().AddRange(scoreRules);
                    context.SaveChanges();
                }

                
                if (!context.Set<User>().Any())
                {
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword("Password123");

                    var users = new List<User>
                    {
                        new User { FullName = "System Admin", Email = "admin@fleet.com", PasswordHash = hashedPassword, RoleId = 1, PhoneNumber = "0790000001", MustChangePassword = false },
                        new User { FullName = "Manager John", Email = "manager1@fleet.com", PasswordHash = hashedPassword, RoleId = 2, PhoneNumber = "0790000002", MustChangePassword = false },
                        new User { FullName = "Manager Sarah", Email = "manager2@fleet.com", PasswordHash = hashedPassword, RoleId = 2, PhoneNumber = "0790000003", MustChangePassword = false }
                    };

                 
                    for (int i = 1; i <= 10; i++)
                    {
                        bool isRisky = i > 7;
                        users.Add(new User
                        {
                            FullName = isRisky ? $"Risky Driver {i}" : $"Safe Driver {i}",
                            Email = $"driver{i}@fleet.com",
                            PasswordHash = hashedPassword,
                            RoleId = 3,
                            PhoneNumber = $"079000{i:D4}",
                            LicenceNumber = $"LIC-9988{i}",
                            CurrentScore = isRisky ? 55.0 : 92.0, 
                            RiskLevel = isRisky ? RiskLevel.High : RiskLevel.Low,
                            MustChangePassword = false
                        });
                    }

                    context.Set<User>().AddRange(users);
                    context.SaveChanges();
                }

                // 4. Seed Vehicles (8 Vehicles)
                if (!context.Set<Vehicle>().Any())
                {
                    var vehicles = new List<Vehicle>();
                    for (int i = 1; i <= 8; i++)
                    {
                        vehicles.Add(new Vehicle
                        {
                            PlateNumber = $"ABC-{1000 + i}",
                            Model = i % 2 == 0 ? "Toyota Corolla" : "Ford Transit",
                            Type = i % 3 == 0 ? VehicleType.Truck
                                 : i % 2 == 0 ? VehicleType.Car
                                 : VehicleType.Van,
                            Year = 2021 + (i % 4)
                        });
                    }
                    context.Set<Vehicle>().AddRange(vehicles);
                    context.SaveChanges();
                }

          
                if (!context.Set<Trip>().Any())
                {
                    var random = new Random();
                    var drivers = context.Set<User>().Where(u => u.RoleId == 3).ToList();
                    var vehicleList = context.Set<Vehicle>().ToList();

                    var startDate = DateTime.UtcNow.AddDays(-56); 
                    var endDate = DateTime.UtcNow;

                    var scoreHistories = new List<DriverScoreHistory>();
                    var trips = new List<Trip>();
                    var drivingEvents = new List<DrivingEvent>();

                    foreach (var driver in drivers)
                    {
                        bool isRiskyDriver = driver.RiskLevel == RiskLevel.High;


                        for (var date = startDate; date <= endDate; date = date.AddDays(1))
                        {
                            double dailyScore = isRiskyDriver ? random.Next(40, 59) : random.Next(80, 100);
                            scoreHistories.Add(new DriverScoreHistory
                            {
                                DriverId = driver.Id,
                                Date = DateOnly.FromDateTime(date),
                                Score = dailyScore
                            });
                        }

                        int tripsCountPerDriver = 16; 
                        for (int i = 0; i < tripsCountPerDriver; i++)
                        {
                            var vehicle = vehicleList[random.Next(vehicleList.Count)];
                            var tripStart = startDate.AddDays(random.Next(0, 56)).AddHours(random.Next(0, 23));

                         
                            double tripScore = isRiskyDriver ? random.Next(40, 65) : random.Next(82, 100);

                            var trip = new Trip
                            {
                                DriverId = driver.Id,
                                VehicleId = vehicle.Id,
                                StartedAt = DateTime.SpecifyKind(tripStart, DateTimeKind.Utc),
                                EndedAt = DateTime.SpecifyKind(tripStart.AddMinutes(random.Next(30, 120)), DateTimeKind.Utc),
                                DistanceKm = random.Next(15, 90),
                                Score = tripScore,
                                Status = TripStatus.Completed
                            };
                            trips.Add(trip);
                        }
                    }

                    context.Set<DriverScoreHistory>().AddRange(scoreHistories);
                    context.Set<Trip>().AddRange(trips);
                    context.SaveChanges(); 

             
                    var savedTrips = context.Set<Trip>().ToList();
                    foreach (var trip in savedTrips)
                    {
                        var driver = drivers.First(d => d.Id == trip.DriverId);
                        bool isRisky = driver.RiskLevel == RiskLevel.High;

        
                        int eventsCount = isRisky ? random.Next(2, 5) : (random.NextDouble() > 0.7 ? 1 : 0);

                        for (int e = 0; e < eventsCount; e++)
                        {
                            var drivingEvent = new DrivingEvent
                            {
                                TripId = trip.Id,
                                Type = (EventType)random.Next(1, 6),
                                Severity = isRisky ? (EventSeverity)random.Next(3, 5) : (EventSeverity)random.Next(1, 3), 
                                SpeedKmh = isRisky ? random.Next(110, 150) : random.Next(80, 95),
                                Latitude = 31.9539 + (random.NextDouble() - 0.5) / 10,
                                Longitude = 35.9106 + (random.NextDouble() - 0.5) / 10,
                                OccurredAt = DateTime.SpecifyKind(trip.StartedAt.AddMinutes(15), DateTimeKind.Utc),
                                ReviewStatus = ReviewStatus.New,
                                IsDisputed = false
                            };
                            context.Set<DrivingEvent>().Add(drivingEvent);
                        }
                    }
                    context.SaveChanges();
                }
            });
        }
    }
}