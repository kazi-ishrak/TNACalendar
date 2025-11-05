using System.ComponentModel.DataAnnotations;

namespace Test_Calendar.DTOs
{
    public class CalendarCreateDto
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsPublic { get; set; } = false;
    }
}