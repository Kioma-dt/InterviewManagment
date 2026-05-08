namespace InterviewManagment.Models.Entities
{
    //public class SessionResultConfiguration
    //: IEntityTypeConfiguration<SessionResult>
    //{
    //    public void Configure(EntityTypeBuilder<SessionResult> builder)
    //    {
    //        var listConverter = new ValueConverter<List<string>, string>(
    //            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
    //            v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!
    //        );

    //        builder.Property<List<string>>("_softSkills")
    //            .HasColumnName("SoftSkills")
    //            .HasConversion(listConverter);

    //        builder.Property<List<string>>("_hardSkills")
    //            .HasColumnName("HardSkills")
    //            .HasConversion(listConverter);
    //    }
    //}
    public class InterviewResult
    {
        List<string> _softSkils = new();
        List<string> _hardSkils = new();

        public InterviewResult() { }

        public InterviewResult(IEnumerable<string> softSkils, IEnumerable<string> hardSkils, bool isHired)
        {
            _softSkils = softSkils.ToList();
            _hardSkils = hardSkils.ToList();
            IsHired = isHired;
        }

        public IReadOnlyCollection<string> SoftSkils { get => _softSkils.AsReadOnly(); }
        public IReadOnlyCollection<string> HardSkils { get => _hardSkils.AsReadOnly(); }
        public bool IsHired { get; private set; } = false;

        public void AddSoftSkill(string skill)
        {
            _softSkils.Add(skill);
        }

        public void AddHardSkill(string skill)
        {
            _hardSkils.Add(skill);
        }

        public void ChangeHiring(bool isHired)
        {
            IsHired = isHired;
        }
    }
}
