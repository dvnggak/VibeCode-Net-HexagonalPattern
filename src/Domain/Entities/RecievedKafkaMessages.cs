using System;

namespace NetCa.Domain.Entities;
#pragma warning disable
public record RecievedKafkaMessages
{
    public Guid Id { get; set; }
    public string Topic { get; set; }
    public string Message { get; set; }
    public string Error { get; set; }
    public DateTime TimeIn { get; set; }
    public long Offset { get; set; }
    public int Partition { get; set; }
    public int? Status { get; set; }
    public string InnerMessage { get; set; }
    public string StackTrace { get; set; }
    public DateTime? TimeProcess { get; set; }
    public DateTime? TimeFinish { get; set; }
}