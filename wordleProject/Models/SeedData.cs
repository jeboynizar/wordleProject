using Microsoft.EntityFrameworkCore;
using wordleProject.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace wordleProject.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new wordleProjectContext(
                serviceProvider.GetRequiredService<DbContextOptions<wordleProjectContext>>());

            // Als er al woorden bestaan, niks doen
            if (context.Wordlemodel.Any())
            {
                return;
            }

            context.Wordlemodel.AddRange(
                new Wordlemodel { Letters = "apple", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "grape", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "chair", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "light", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "brick", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "storm", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "flame", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "candy", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "train", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow },
                new Wordlemodel { Letters = "pearl", Length = 5, TimesGuessed = 0, Created = DateTime.UtcNow }
            );

            context.SaveChanges();
        }
    }
    
}
