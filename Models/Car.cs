using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarLectureDemo.Models
{
    //Domain Model meaning it represents a concept within the problem domain and links to a database table.
    public class Car
    {
        //Entity Framework Core will recognize a property named "Id" or "<ClassName>Id" as the primary key
        //by convention.

        //Describe how you can code a primary key for an entity by convention and
        //describe when the value for that primary key will be automatically generated.

        //Code First Entity Framework Core will automatically generate values for primary keys

        [Required]
        public int CarId { get; set; }

        [Required]
        public string Make { get; set; }

        [Required]
        
        public string Model { get; set; }

        [Required]
        public int Year { get; set; }

        [NotMapped]
        public string Slug => $"{Year}-{Make?.ToLower()}-{Model?.ToLower()}";

        //database design, a one-to-one relationship occurs when one record in Table A is associated
        //with exactly one record in Table B, and vice versa.

        //When is a One-to-One Relationship Beneficial?
        //While you could technically put all information into one massive table, splitting it into a one-to-one relationship is beneficial for:


        //Table Bloat & Performance: If you have dozens of columns that are rarely accessed(like technical specifications or "blob" data),
        //moving them to a separate table keeps the main table "lean" and fast to query.

        //Security & Separation of Concerns: You might want to store public car info in one table
        //and sensitive/private data(like GPS tracking history or internal maintenance logs)
        //in another with restricted access.

        //Navigation Property
        [ValidateNever]
        public virtual CarDetails CarDetails { get; set; }

    }
}
