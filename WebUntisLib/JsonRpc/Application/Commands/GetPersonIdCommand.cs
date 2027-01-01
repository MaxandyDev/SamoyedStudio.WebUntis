using Newtonsoft.Json;
using WebUntis.JsonRpc.Domain.Enums;

namespace WebUntis.JsonRpc.Application.Commands
{
    internal sealed class GetPersonIdCommand
    {
        [JsonProperty("type")]
        public int Type { get; }

        [JsonProperty("sn")]
        public string Surname { get; }

        [JsonProperty("fn")]
        public string ForeName { get; }

        [JsonProperty("dob")]
        public int DateOfBirth { get; }

        public GetPersonIdCommand(EPersonType type, string surname, string foreName, int dateOfBirth = 0)
        {
            Type = (int)type;
            Surname = surname;
            ForeName = foreName;
            DateOfBirth = dateOfBirth;
        }
    }
}
