using LuxuryCarRental.Models;

namespace LuxuryCarRental.Data
{
    // Seeds the database with the same sample data used in the original React project (data.ts)
    // plus the sample UserAccount records and promo codes required by the assignment spec.
    public static class DbSeeder
    {
        public static void Seed(LuxuryCarDbContext context)
        {
            context.Database.EnsureCreated();

            SeedVehicles(context);
            SeedBlogPosts(context);
            SeedTestimonials(context);
            SeedUserAccounts(context);
            SeedPromoCodes(context);

            context.SaveChanges();
        }

        private static void SeedVehicles(LuxuryCarDbContext context)
        {
            if (context.Vehicles.Any()) return;

            var vehicles = new List<Vehicle>
            {
                new Vehicle
                {
                    Brand = "Mercedes-Benz", Model = "S-Class S500", Category = VehicleCategory.LuxurySedan,
                    PricePerDay = 450, Transmission = "Automatic", FuelType = "Gasoline", Seats = 5,
                    Image = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&q=80&w=600",
                    Available = true, Status = VehicleStatus.Available,
                    Engine = "3.0L Inline-6 Turbo", Acceleration = "4.9s (0-100 km/h)", TopSpeed = "250 km/h", Horsepower = "429 hp",
                    Features = "Active Ambient Lighting|Burmester 3D Sound|Rear Seat Entertainment|Panoramic Sunroof|Air Body Control Suspension"
                },
                new Vehicle
                {
                    Brand = "Chevrolet", Model = "Corvette Stingray C8", Category = VehicleCategory.SportsCar,
                    PricePerDay = 550, Transmission = "Automatic", FuelType = "Gasoline", Seats = 2,
                    Image = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?auto=format&fit=crop&q=80&w=600",
                    Available = true, Status = VehicleStatus.Available,
                    Engine = "6.2L V8 DI LT2", Acceleration = "2.9s (0-100 km/h)", TopSpeed = "312 km/h", Horsepower = "495 hp",
                    Features = "Mid-engine V8 layout|Performance Exhaust|Brembo brakes|Launch Control|Bose Premium Sound System"
                },
                new Vehicle
                {
                    Brand = "Porsche", Model = "Cayenne Coupe GTS", Category = VehicleCategory.PremiumSUV,
                    PricePerDay = 500, Transmission = "Automatic", FuelType = "Gasoline", Seats = 5,
                    Image = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&q=80&w=600",
                    Available = true, Status = VehicleStatus.Available,
                    Engine = "4.0L Twin-Turbo V8", Acceleration = "4.5s (0-100 km/h)", TopSpeed = "270 km/h", Horsepower = "453 hp",
                    Features = "Sport Design Package|Adaptive Air Suspension|Porsche Active Suspension Management|Sports Exhaust|HD Matrix Headlights"
                },
                new Vehicle
                {
                    Brand = "Tesla", Model = "Model S Plaid", Category = VehicleCategory.ElectricHybrid,
                    PricePerDay = 480, Transmission = "Automatic", FuelType = "Electric", Seats = 5,
                    Image = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&q=80&w=600",
                    Available = true, Status = VehicleStatus.Available,
                    Engine = "Tri-Motor AWD Electric", Acceleration = "2.1s (0-100 km/h)", TopSpeed = "322 km/h", Horsepower = "1,020 hp",
                    Features = "Yoke Steering wheel|Autopilot capability|17\" Cinematic touch display|Studio Sound System|Sub-zero Weather Package"
                },
                new Vehicle
                {
                    Brand = "Cadillac", Model = "Escalade Platinum", Category = VehicleCategory.PremiumSUV,
                    PricePerDay = 600, Transmission = "Automatic", FuelType = "Gasoline", Seats = 7,
                    Image = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&q=80&w=600",
                    Available = true, Status = VehicleStatus.Available,
                    Engine = "6.2L V8 engine", Acceleration = "5.9s (0-100 km/h)", TopSpeed = "210 km/h", Horsepower = "420 hp",
                    Features = "38\" Curved OLED Display|Super Cruise hands-free driving|AKG Studio 36-speaker system|Mulan Leather seats|Fridge/Freezer Console"
                },
                new Vehicle
                {
                    Brand = "Audi", Model = "R8 V10 Performance", Category = VehicleCategory.SportsCar,
                    PricePerDay = 700, Transmission = "Automatic", FuelType = "Gasoline", Seats = 2,
                    Image = "https://images.unsplash.com/photo-1605559424843-9e4c228bf1c2?auto=format&fit=crop&q=80&w=600",
                    Available = true, Status = VehicleStatus.Available,
                    Engine = "5.2L Naturally Aspirated V10", Acceleration = "3.1s (0-100 km/h)", TopSpeed = "331 km/h", Horsepower = "602 hp",
                    Features = "Quattro permanent AWD|Audi Virtual Cockpit|Carbon fiber exterior pack|Laser Headlights|Dynamic Steering"
                }
            };

            context.Vehicles.AddRange(vehicles);
        }

        private static void SeedBlogPosts(LuxuryCarDbContext context)
        {
            if (context.BlogPosts.Any()) return;

            context.BlogPosts.AddRange(
                new BlogPost
                {
                    Title = "Top 5 Luxury Scenic Routes in Vietnam for a Perfect Road Trip",
                    Category = "Travel Guides",
                    Summary = "From the dramatic ocean cliffs of Hai Van Pass to the golden terrace hills of Sapa, experience Vietnam in absolute comfort.",
                    Content = "Vietnam is home to some of the world's most awe-inspiring scenic roads. Driving a luxury sports car or a premium SUV turns these standard routes into lifetime memories.\n\nFirst on the list is the legendary Hai Van Pass near Da Nang, featuring tight hairpins and dramatic drops into the East Sea. A Porsche Cayenne GTS is perfect here, combining raw power with stable active roll stabilization.\n\nSecond is the Nha Trang to Cam Ranh coastal highway, where you can glide beside sapphire waters in a Mercedes-Benz S500, with the premium massage seats keeping you in pure bliss.\n\nThird is the Ma Pi Leng Pass in Ha Giang. For this demanding terrain, our professional chauffeur services with 4x4 Luxury SUVs are highly recommended to ensure maximum safety while you absorb the colossal karst canyons.",
                    Image = "https://images.unsplash.com/photo-1528127269322-539801943592?auto=format&fit=crop&q=80&w=600",
                    Date = new DateTime(2026, 7, 5),
                    Author = "Alex Nguyen"
                },
                new BlogPost
                {
                    Title = "Why Selecting a Professional Chauffeur is Key to Your Wedding Day Success",
                    Category = "Wedding Ideas",
                    Summary = "Discover how seamless logistical coordination, pristine wedding fleet styling, and bespoke guest transport enhance your celebration.",
                    Content = "Your wedding day is a cascade of precious moments, and nothing says elegance like arriving in a flawless Mercedes-Benz S-Class led by a professionally certified, immaculately dressed chauffeur.\n\nOur specialized wedding ceremony packages are designed to take all transportation stress away:\n- Punctuality Guaranteed: GPS-optimized routes and backup protocols ensure drivers arrive 15 minutes before the scheduled time.\n- Bespoke Vehicle Decor: Exquisite floral arrangements, custom ribbons, and color-coordinated schemes tailored to your wedding theme.\n- VIP Hospitality: Chauffeurs are trained in elite hospitality, offering refreshments, holding umbrellas, and assisting with bridal gowns.",
                    Image = "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&q=80&w=600",
                    Date = new DateTime(2026, 6, 28),
                    Author = "Elena Le"
                },
                new BlogPost
                {
                    Title = "The Future of Rental Fleets: The Electric Luxury Revolution",
                    Category = "Industry Trends",
                    Summary = "Exploring how high-performance electric vehicles like Tesla and Porsche Taycan are transforming the elite car rental ecosystem.",
                    Content = "The luxury car segment is evolving faster than ever, and electric vehicles are leading the charge. Our addition of the Tesla Model S Plaid has shown that customers no longer look for loud engines to feel power.\n\nElectric luxury offers several unmatched advantages:\n- Instant Torque: Experience unmatched acceleration in absolute silence.\n- Sustainability: Zero-emission travel that aligns with modern environmental goals without sacrificing style.\n- Cutting-edge Tech: Over-the-air updates, state-of-the-art autopilots, and gorgeous glass dashboards that redefine the driving cockpit.\n\nWe plan to expand our hybrid and electric fleet by 40% by the end of 2027.",
                    Image = "https://images.unsplash.com/photo-1563720223185-11003d516935?auto=format&fit=crop&q=80&w=600",
                    Date = new DateTime(2026, 6, 14),
                    Author = "David Tran"
                }
            );
        }

        private static void SeedTestimonials(LuxuryCarDbContext context)
        {
            if (context.Testimonials.Any()) return;

            context.Testimonials.AddRange(
                new Testimonial
                {
                    Name = "Phan Minh Hoang", Role = "CEO, VinaTech Group",
                    Avatar = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&q=80&w=150",
                    Rating = 5,
                    Text = "Dich vu hoan hao! Toi thue chiec Mercedes-Benz S500 cho chuyen cong tac keo dai 3 ngay tai Ha Noi. Xe sach se hoan hao, giao dung gio va phong thai tai xe vo cung chuyen nghiep.",
                    VehicleModel = "Mercedes-Benz S500"
                },
                new Testimonial
                {
                    Name = "Nguyen Thuy Duong", Role = "Fashion Designer",
                    Avatar = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?auto=format&fit=crop&q=80&w=150",
                    Rating = 5,
                    Text = "We booked the Corvette Stingray for our pre-wedding photoshoot and wedding day. The car was the absolute star of our album. Customer support was incredibly cooperative and accommodating!",
                    VehicleModel = "Chevrolet Corvette C8"
                },
                new Testimonial
                {
                    Name = "Jonathan Vance", Role = "Expat / Travel Blogger",
                    Avatar = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&q=80&w=150",
                    Rating = 5,
                    Text = "Renting the Porsche Cayenne GTS for our family road trip to Da Lat was the best decision. Exceptional power for climbing pass-roads and plenty of cargo space for all our luggage. Highly recommended!",
                    VehicleModel = "Porsche Cayenne GTS"
                }
            );
        }

        private static void SeedUserAccounts(LuxuryCarDbContext context)
        {
            if (context.UserAccounts.Any()) return;

            // Passwords are intentionally stored in plain text, per the student-project requirement.
            context.UserAccounts.AddRange(
                new UserAccount
                {
                    FullName = "System Administrator",
                    Email = "admin@luxurycar.com",
                    Password = "admin123",
                    Phone = "0900000000",
                    Role = UserRole.Admin,
                    LicenseStatusValue = LicenseStatus.None,
                    LoyaltyPoints = 0,
                    IsVip = false
                },
                new UserAccount
                {
                    FullName = "Sample Customer",
                    Email = "customer@luxurycar.com",
                    Password = "customer123",
                    Phone = "0911111111",
                    Role = UserRole.Customer,
                    LicenseStatusValue = LicenseStatus.None,
                    LoyaltyPoints = 100,
                    IsVip = false
                }
            );
        }

        private static void SeedPromoCodes(LuxuryCarDbContext context)
        {
            if (context.PromoCodes.Any()) return;

            context.PromoCodes.AddRange(
                new PromoCode
                {
                    Code = "SUMMER10", DiscountType = DiscountTypeOption.Percentage, DiscountValue = 10,
                    ExpiryDate = new DateTime(2026, 12, 31), MaxUses = 100, UsedCount = 0,
                    MinOrderAmount = 200, Description = "Summer promo - 10% off", IsFlashSale = false
                },
                new PromoCode
                {
                    Code = "WELCOME50", DiscountType = DiscountTypeOption.Fixed, DiscountValue = 50,
                    ExpiryDate = new DateTime(2026, 12, 31), MaxUses = 200, UsedCount = 0,
                    MinOrderAmount = 300, Description = "Welcome offer - $50 off", IsFlashSale = false
                },
                new PromoCode
                {
                    Code = "FLASH20", DiscountType = DiscountTypeOption.Percentage, DiscountValue = 20,
                    ExpiryDate = new DateTime(2026, 8, 31), MaxUses = 50, UsedCount = 0,
                    MinOrderAmount = 500, Description = "Flash sale - 20% off", IsFlashSale = true
                }
            );
        }
    }
}
