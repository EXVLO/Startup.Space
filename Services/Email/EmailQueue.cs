using System.Threading.Channels;
using StartupLab.Services.Email.Interfaces;

namespace StartupLab.Services.Email;

/// <summary>
/// In-memory implementation of <see cref="IEmailQueue"/>. Emails still in the queue are lost when the site stops.
/// </summary>
public class EmailQueue : IEmailQueue
{
    private readonly Channel<EmailMessage> channel = Channel.CreateBounded<EmailMessage>(
        new BoundedChannelOptions(1000) { FullMode = BoundedChannelFullMode.DropWrite, SingleReader = true });

    public bool Enqueue(EmailMessage message) => channel.Writer.TryWrite(message);

    public ValueTask<EmailMessage> DequeueAsync(CancellationToken cancellationToken) => channel.Reader.ReadAsync(cancellationToken);
}
