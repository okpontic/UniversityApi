using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace UniversityApi.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [JsonIgnore]
        public List<Student> Students { get; set; } = new List<Student>();
    }
}