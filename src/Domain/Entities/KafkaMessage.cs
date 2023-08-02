using System;

namespace NetCa.Domain.Entities;
#pragma warning disable
public record KafkaMessage
{
    public Guid Id { get; set; }
    public string Topic { get; set; }
    public string Message { get; set; }
    public DateTime? StoredDate { get; set; }
    public bool IsSend { get; set; }
    public bool Acknowledged { get; set; }
}