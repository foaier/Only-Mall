using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace OnlyMall.Domain.JavaCompat.Models.model;

[Serializable]
public class CmsHelpCategory
{
    private long? id;
    private string? name;
    private string? icon;
    private int? helpCount;
    private int? showStatus;
    private int? sort;
    private const long serialVersionUID = 1L;

    [JsonPropertyName("id")] public long? Id { get => id; set => this.id = value; }
    public long? getId() => id;
    public void setId(long? id) => this.id = id;
    [JsonPropertyName("name")] public string? Name { get => name; set => this.name = value; }
    public string? getName() => name;
    public void setName(string? name) => this.name = name;
    [JsonPropertyName("icon")] public string? Icon { get => icon; set => this.icon = value; }
    public string? getIcon() => icon;
    public void setIcon(string? icon) => this.icon = icon;
    [JsonPropertyName("helpCount")] public int? HelpCount { get => helpCount; set => this.helpCount = value; }
    public int? getHelpCount() => helpCount;
    public void setHelpCount(int? helpCount) => this.helpCount = helpCount;
    [JsonPropertyName("showStatus")] public int? ShowStatus { get => showStatus; set => this.showStatus = value; }
    public int? getShowStatus() => showStatus;
    public void setShowStatus(int? showStatus) => this.showStatus = showStatus;
    [JsonPropertyName("sort")] public int? Sort { get => sort; set => this.sort = value; }
    public int? getSort() => sort;
    public void setSort(int? sort) => this.sort = sort;

    public int hashCode() => RuntimeHelpers.GetHashCode(this);
    public override int GetHashCode() => hashCode();
    public string toString()
    {
        var sb = new StringBuilder();
        sb.Append(GetType().Name).Append(" [");
        sb.Append("Hash = ").Append(hashCode());
        sb.Append(", id=").Append(JavaModelText.valueOf(id));
        sb.Append(", name=").Append(JavaModelText.valueOf(name));
        sb.Append(", icon=").Append(JavaModelText.valueOf(icon));
        sb.Append(", helpCount=").Append(JavaModelText.valueOf(helpCount));
        sb.Append(", showStatus=").Append(JavaModelText.valueOf(showStatus));
        sb.Append(", sort=").Append(JavaModelText.valueOf(sort));
        sb.Append(", serialVersionUID=").Append(serialVersionUID).Append("]");
        return sb.ToString();
    }
    public override string ToString() => toString();
}
