using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportChallenges.Models;

namespace SportChallenges.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var db = new AppDbContext();

            db.Database.EnsureCreated();

            if (!db.Categories.Any())
            {
                db.Categories.AddRange(
                    new Category { Name = "Бег", Description = "Беговые испытания" },
                    new Category { Name = "Ходьба", Description = "Испытания по ходьбе" },
                    new Category { Name = "Силовые тренировки", Description = "Силовые упражнения" },
                    new Category { Name = "Общие упражнения", Description = "Другие упражнения" }
                );

                db.SaveChanges();
            }

            if (!db.Challenges.Any())
            {
                var running = db.Categories.First(c => c.Name == "Бег");
                var walking = db.Categories.First(c => c.Name == "Ходьба");
                var strength = db.Categories.First(c => c.Name == "Силовые тренировки");

                db.Challenges.AddRange(
                    new Challenge
                    {
                        Title = "Первые 10 километров",
                        Description = "Постепенно преодолей дистанцию в 10 километров.",
                        GoalValue = 10,
                        Unit = "км",
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(30),
                        CategoryId = running.Id
                    },
                    new Challenge
                    {
                        Title = "Активный месяц",
                        Description = "Пройди 100 километров за месяц.",
                        GoalValue = 100,
                        Unit = "км",
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(30),
                        CategoryId = walking.Id
                    },
                    new Challenge
                    {
                        Title = "1000 приседаний",
                        Description = "Выполни 1000 приседаний за 30 дней.",
                        GoalValue = 1000,
                        Unit = "повторений",
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(30),
                        CategoryId = strength.Id
                    }
                );

                db.SaveChanges();
            }
        }
    }
}
