using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace UniversityApi.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }

        [JsonIgnore]
        public List<Student> Students { get; set; } = new List<Student>();
    }
}