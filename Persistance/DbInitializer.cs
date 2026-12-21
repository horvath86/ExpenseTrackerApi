using Domain;

namespace Persistence
{
    public class DbInitializer
    {
        public static async Task SeedData(AppDbContext context)
        {
            if (context.Categories.Any() || context.Expenses.Any()) return;

            var food = new Category { Name = "Food" };
            var utilities = new Category { Name = "Utilities" };
            var transportation = new Category { Name = "Transportation" };
            var entertainment = new Category { Name = "Entertainment" };

            await context.Categories.AddRangeAsync(food, utilities, transportation, entertainment);

          

            var expenses = new List<Expense>
            {
                new(){ Title="Tuesdays groceries", Amount=3543.62m, CategoryId=food.Id, Notes="Hungry" },
                new(){ Title="Electricity for May", Amount=12223.66m, CategoryId=utilities.Id, Notes="Bzzzt" },
                new(){ Title="Tickets to Novi Sad", Amount=1400m, CategoryId=transportation.Id, Notes="Travel to Novi Sad" },
                new(){ Title="GTA 5", Amount=1554.25m, CategoryId=entertainment.Id, Notes="Lets play"},
            };

            await context.Expenses.AddRangeAsync(expenses);

            await context.SaveChangesAsync();


        }
            
    }
}
