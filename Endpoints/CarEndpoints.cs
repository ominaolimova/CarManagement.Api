

using CarManagement.Api.Data;
using CarManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagement.Api.Endpoints;

public static class CarEndpoints
{
    public static void MapCarEndpoints(this WebApplication app)
    {
        app.MapGet("/cars", async (AppDbContext db) =>
        {
            var cars = await db.Cars.ToListAsync();

            return Results.Ok(cars);
        });


        app.MapGet("/cars/{id:int}",async (int id, AppDbContext db) =>
        {
            var cars = await db.Cars.FindAsync(id);

            if(cars is null)
            {
                return Results.NotFound();
            }
                return Results.Ok(cars);
        });


        app.MapPost("/cars", async (Car car1, AppDbContext db) =>
        {
            db.Cars.Add(car1);
            await db.SaveChangesAsync();
            return Results.Created($"/cars/{car1.Id}",car1);
        });


        app.MapPut("/cars/{id:int}", async (int id, Car car2, AppDbContext db) =>
        {
            var cars = await db.Cars.FindAsync(id);

            if(car2 is null)
            {
                return Results.NotFound();
            }
             
            cars?.Brand = car2.Brand;
            cars?.Color = car2.Color;
            cars?.Model = car2.Model;
            cars?.Mileage = car2.Mileage;
            cars?.Price = car2.Price;
            cars?.Year = car2.Year;
            
            await db.SaveChangesAsync();

            return Results.Ok(car2);
        });


        app.MapDelete("/cars/{id:int}", async (int id, AppDbContext db) =>
        {
            var cars = await db.Cars.FindAsync(id);

            if(cars is null)
            {
                return Results.NotFound();
            }

            db.Cars.Remove(cars);

            await db.SaveChangesAsync();

            return Results.NoContent();
            
        });
    }
}