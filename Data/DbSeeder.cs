using KolokwiumApi.Entities;

namespace KolokwiumApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!db.Subjects.Any())
        {
            var math = new Subject("Matematyka");
            var programming = new Subject("Programowanie");

            var teacher1 = new Teacher("Anna", "Kowalska");
            var teacher2 = new Teacher("Piotr", "Nowak");

            var classroom1 = new Classroom("A101", 30);
            var classroom2 = new Classroom("B204", 24);

            var group1 = new SchoolGroup("1TI");
            var group2 = new SchoolGroup("2INF");

            db.Subjects.AddRange(math, programming);
            db.Teachers.AddRange(teacher1, teacher2);
            db.Classrooms.AddRange(classroom1, classroom2);
            db.SchoolGroups.AddRange(group1, group2);

            db.Lessons.Add(new Lesson(programming, teacher2, classroom1, group1));
        }

        if (!db.Clients.Any())
        {
            var client = new Client("Maria", "Lis", "maria.lis@example.com", "+48111222333");

            var wedding = new Wedding(
                "Wesele Maria i Adam",
                new DateTime(2026, 6, 20),
                85000m,
                "Przyjecie weselne z pelna obsluga sali, cateringu i dekoracji.",
                client);

            var mainHall = new Hall("Sala Krysztalowa", "Warszawa, ul. Kwiatowa 10", 180, 15000m, wedding);
            var gardenHall = new Hall("Sala Ogrodowa", "Warszawa, ul. Kwiatowa 12", 80, 6000m, wedding);

            var guest1 = new Guest("Karolina", "Mazur", true, "Wegetarianskie", mainHall);
            var guest2 = new Guest("Michal", "Pawlak", true, "Standardowe", mainHall);
            var guest3 = new Guest("Ewa", "Zielinska", false, "Bez glutenu", gardenHall);

            var catering = new WeddingService("Catering", 22000m, "Smaczny Stol", "Obsluga gastronomiczna calego wydarzenia.", wedding);
            var decoration = new WeddingService("Dekoracje", 7000m, "Kwiatowe Studio", "Dekoracja sali i stolow weselnych.", wedding);

            var product1 = new Product("Obiad weselny", 120m, 180, "szt.", catering);
            var product2 = new Product("Deser", 35m, 180, "szt.", catering);
            var product3 = new Product("Kompozycja kwiatowa", 250m, 20, "szt.", decoration);

            db.Clients.Add(client);
            db.Weddings.Add(wedding);
            db.Halls.AddRange(mainHall, gardenHall);
            db.Guests.AddRange(guest1, guest2, guest3);
            db.WeddingServices.AddRange(catering, decoration);
            db.Products.AddRange(product1, product2, product3);
        }

        await db.SaveChangesAsync();
    }
}
