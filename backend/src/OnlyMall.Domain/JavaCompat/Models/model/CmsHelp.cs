using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace OnlyMall.Domain.JavaCompat.Models.model;

[Serializable]
public class CmsHelp
{
    private long? id;
    private long? categoryId;
    private string? icon;
    private string? title;
    private int? showStatus;
    private DateTime? createTime;
    private int? readCount;
    private string? content;
    private const long serialVersionUID = 1L;

    [JsonPropertyName("id")] public long? Id { get => id; set => this.id = value; }
    public long? getId() => id;
    public void setId(long? id) => this.id = id;
    [JsonPropertyName("categoryId")] public long? CategoryId { get => categoryId; set => this.categoryId = value; }
    public long? getCategoryId() => categoryId;
    public void setCategoryId(long? categoryId) => this.categoryId = categoryId;
    [JsonPropertyName("icon")] public string? Icon { get => icon; set => this.icon = value; }
    public string? getIcon() => icon;
    public void setIcon(string? icon) => this.icon = icon;
    [JsonPropertyName("title")] public string? Title { get => title; set => this.title = value; }
    public string? getTitle() => title;
    public void setTitle(string? title) => this.title = title;
    [JsonPropertyName("showStatus")] public int? ShowStatus { get => showStatus; set => this.showStatus = value; }
    public int? getShowStatus() => showStatus;
    public void setShowStatus(int? showStatus) => this.showStatus = showStatus;
    [JsonPropertyName("createTime")] public DateTime? CreateTime { get => createTime; set => setCreateTime(value); }
    public DateTime? getCreateTime() => createTime;
    public void setCreateTime(DateTime? createTime) => JavaModelText.set(this, nameof(createTime), ref this.createTime, createTime);
    [JsonPropertyName("readCount")] public int? ReadCount { get => readCount; set => this.readCount = value; }
    public int? getReadCount() => readCount;
    public void setReadCount(int? readCount) => this.readCount = readCount;
    [JsonPropertyName("content")] public string? Content { get => content; set => this.content = value; }
    public string? getContent() => content;
    public void setContent(string? content) => this.content = content;

    public int hashCode() => RuntimeHelpers.GetHashCode(this);
    public override int GetHashCode() => hashCode();
    public string toString()
    {
        var sb = new StringBuilder();
        sb.Append(GetType().Name).Append(" [");
        sb.Append("Hash = ").Append(hashCode());
        sb.Append(", id=").Append(JavaModelText.valueOf(id));
        sb.Append(", categoryId=").Append(JavaModelText.valueOf(categoryId));
        sb.Append(", icon=").Append(JavaModelText.valueOf(icon));
        sb.Append(", title=").Append(JavaModelText.valueOf(title));
        sb.Append(", showStatus=").Append(JavaModelText.valueOf(showStatus));
        sb.Append(", createTime=").Append(JavaModelText.valueOf(this, nameof(createTime), createTime));
        sb.Append(", readCount=").Append(JavaModelText.valueOf(readCount));
        sb.Append(", content=").Append(JavaModelText.valueOf(content));
        sb.Append(", serialVersionUID=").Append(serialVersionUID).Append("]");
        return sb.ToString();
    }
    public override string ToString() => toString();
}
