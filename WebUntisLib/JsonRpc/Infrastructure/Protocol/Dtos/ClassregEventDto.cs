using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class ClassregEventDto
    {
        [JsonProperty("studentid")]
        public string StudentId { get; set; }

        [JsonProperty("surname")]
        public string Surname { get; set; }

        [JsonProperty("forname")]
        public string ForeName { get; set; }

        [JsonProperty("date")]
        public int Date { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("categoryId")]
        public int? CategoryId { get; set; }

        [JsonProperty("eventId")]
        public int EventId { get; set; }

        [JsonProperty("lessonId")]
        public int LessonId { get; set; }

        [JsonProperty("time")]
        public int Time { get; set; }

        [JsonProperty("teachers")]
        public ClassregEventTeachersDto Teachers { get; set; }
    }

    internal sealed class ClassregEventTeachersDto
    {
        [JsonProperty("createUser")]
        public ClassregEventTeacherRefDto CreateUser { get; set; }

        [JsonProperty("updateUser")]
        public ClassregEventTeacherRefDto UpdateUser { get; set; }
    }

    internal sealed class ClassregEventTeacherRefDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("externalKey")]
        public string ExternalKey { get; set; }
    }
}
