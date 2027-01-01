namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Type of exam, needed to query exams.</summary>
    public sealed class ExamType
    {
        /// <summary>Id for <see cref="WebUntis.JsonRpc.IJsonRpcClient.GetExamsAsync"/>.</summary>
        public int Id { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>Long name.</summary>
        public string LongName { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public ExamType(int id, string name, string longName)
        {
            Id = id;
            Name = name;
            LongName = longName;
        }
    }
}
