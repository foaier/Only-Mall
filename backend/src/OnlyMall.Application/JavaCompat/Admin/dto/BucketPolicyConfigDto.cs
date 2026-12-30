using OnlyMall.Shared.Serialization;
using System.Text.Json.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class BucketPolicyConfigDto
{
    [JsonPropertyName("Version")] public string? Version { get; set; }
    [JsonPropertyName("Statement")] public List<Statement>? Statements { get; set; }

    [JsonConstructor]
    internal BucketPolicyConfigDto(string? Version, List<Statement>? Statements)
    {
        this.Version = Version;
        this.Statements = Statements;
    }

    private static readonly JavaData<BucketPolicyConfigDto> Data = new("BucketPolicyConfigDto",
        ("Version", x => x.getVersion()),
        ("Statement", x => x.getStatement()));

    protected virtual bool canEqual(object? other) => other is BucketPolicyConfigDto;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is BucketPolicyConfigDto other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();

    public static BucketPolicyConfigDtoBuilder builder() => new();

    public sealed class BucketPolicyConfigDtoBuilder
    {
        internal BucketPolicyConfigDtoBuilder() { }
        private string? version;
        private List<Statement>? statements;
        public BucketPolicyConfigDtoBuilder Version(string? value) { version = value; return this; }
        public BucketPolicyConfigDtoBuilder Statement(List<Statement>? value) { statements = value; return this; }
        public BucketPolicyConfigDto build() => new(version, statements);
        public string toString() => Data.Text(build(), nameof(BucketPolicyConfigDtoBuilder));
        public override string ToString() => toString();
    }

    public class Statement
    {
        [JsonPropertyName("Effect")] public string? Effect { get; set; }
        [JsonPropertyName("Principal")] public string? Principal { get; set; }
        [JsonPropertyName("Action")] public string? Action { get; set; }
        [JsonPropertyName("Resource")] public string? Resource { get; set; }

        [JsonConstructor]
        internal Statement(string? Effect, string? Principal,
            string? Action, string? Resource)
        {
            this.Effect = Effect;
            this.Principal = Principal;
            this.Action = Action;
            this.Resource = Resource;
        }

        private static readonly JavaData<Statement> Data = new("BucketPolicyConfigDto.Statement",
            ("Effect", x => x.getEffect()),
            ("Principal", x => x.getPrincipal()),
            ("Action", x => x.getAction()),
            ("Resource", x => x.getResource()));

        protected virtual bool canEqual(object? other) => other is Statement;
        public bool equals(object? o) => ReferenceEquals(this, o)
            || o is Statement other && other.canEqual(this) && Data.Same(this, other);
        public int hashCode() => Data.Hash(this);
        public string toString() => Data.Text(this);
        public override bool Equals(object? obj) => equals(obj);
        public override int GetHashCode() => hashCode();
        public override string ToString() => toString();

        public static StatementBuilder builder() => new();

        public sealed class StatementBuilder
        {
            internal StatementBuilder() { }
            private string? effect, principal, action, resource;
            public StatementBuilder Effect(string? value) { effect = value; return this; }
            public StatementBuilder Principal(string? value) { principal = value; return this; }
            public StatementBuilder Action(string? value) { action = value; return this; }
            public StatementBuilder Resource(string? value) { resource = value; return this; }
            public Statement build() => new(effect, principal, action, resource);
            public string toString() => Data.Text(build(), nameof(StatementBuilder));
            public override string ToString() => toString();
        }

        public string? getEffect() => Effect;
        public void setEffect(string? value) => Effect = value;
        public string? getPrincipal() => Principal;
        public void setPrincipal(string? value) => Principal = value;
        public string? getAction() => Action;
        public void setAction(string? value) => Action = value;
        public string? getResource() => Resource;
        public void setResource(string? value) => Resource = value;
    }

    public string? getVersion() => Version;
    public void setVersion(string? value) => Version = value;
    public List<Statement>? getStatement() => Statements;
    public void setStatement(List<Statement>? value) => Statements = value;
}
