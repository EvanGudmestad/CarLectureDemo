using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CarLectureDemo.Models
{
    public class CarDetails
    {
        // This acts as both the Primary Key and the Foreign Key
        [Key, ForeignKey("Car")]
        public int CarId { get; set; }
        public string EngineType { get; set; }
        public int Horsepower { get; set; }
        public string Color { get; set; }

        // Navigation Property: Link back to the Car
        [JsonIgnore]
        public virtual Car Car { get; set; }

    }
}
