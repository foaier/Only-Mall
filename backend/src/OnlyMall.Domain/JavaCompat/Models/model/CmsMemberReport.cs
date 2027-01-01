using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace OnlyMall.Domain.JavaCompat.Models.model;

[Serializable]
public class CmsMemberReport
{
    private long? id;
    private int? reportType;
    private string? reportMemberName;
    private DateTime? createTime;
    private string? reportObject;
    private int? reportStatus;
    private int? handleStatus;
    private string? note;
    private const long serialVersionUID = 1L;

    [JsonPropertyName("id")] public long? Id { get => id; set => this.id = value; }
    public long? getId() => id;
    public void setId(long? id) => this.id = id;
    [JsonPropertyName("reportType")] public int? ReportType { get => reportType; set => this.reportType = value; }
    public int? getReportType() => reportType;
    public void setReportType(int? reportType) => this.reportType = reportType;
    [JsonPropertyName("reportMemberName")] public string? ReportMemberName { get => reportMemberName; set => this.reportMemberName = value; }
    public string? getReportMemberName() => reportMemberName;
    public void setReportMemberName(string? reportMemberName) => this.reportMemberName = reportMemberName;
    [JsonPropertyName("createTime")] public DateTime? CreateTime { get => createTime; set => setCreateTime(value); }
    public DateTime? getCreateTime() => createTime;
    public void setCreateTime(DateTime? createTime) => JavaModelText.set(this, nameof(createTime), ref this.createTime, createTime);
    [JsonPropertyName("reportObject")] public string? ReportObject { get => reportObject; set => this.reportObject = value; }
    public string? getReportObject() => reportObject;
    public void setReportObject(string? reportObject) => this.reportObject = reportObject;
    [JsonPropertyName("reportStatus")] public int? ReportStatus { get => reportStatus; set => this.reportStatus = value; }
    public int? getReportStatus() => reportStatus;
    public void setReportStatus(int? reportStatus) => this.reportStatus = reportStatus;
    [JsonPropertyName("handleStatus")] public int? HandleStatus { get => handleStatus; set => this.handleStatus = value; }
    public int? getHandleStatus() => handleStatus;
    public void setHandleStatus(int? handleStatus) => this.handleStatus = handleStatus;
    [JsonPropertyName("note")] public string? Note { get => note; set => this.note = value; }
    public string? getNote() => note;
    public void setNote(string? note) => this.note = note;

    public int hashCode() => RuntimeHelpers.GetHashCode(this);
    public override int GetHashCode() => hashCode();
    public string toString()
    {
        var sb = new StringBuilder();
        sb.Append(GetType().Name).Append(" [");
        sb.Append("Hash = ").Append(hashCode());
        sb.Append(", id=").Append(JavaModelText.valueOf(id));
        sb.Append(", reportType=").Append(JavaModelText.valueOf(reportType));
        sb.Append(", reportMemberName=").Append(JavaModelText.valueOf(reportMemberName));
        sb.Append(", createTime=").Append(JavaModelText.valueOf(this, nameof(createTime), createTime));
        sb.Append(", reportObject=").Append(JavaModelText.valueOf(reportObject));
        sb.Append(", reportStatus=").Append(JavaModelText.valueOf(reportStatus));
        sb.Append(", handleStatus=").Append(JavaModelText.valueOf(handleStatus));
        sb.Append(", note=").Append(JavaModelText.valueOf(note));
        sb.Append(", serialVersionUID=").Append(serialVersionUID).Append("]");
        return sb.ToString();
    }
    public override string ToString() => toString();
}
