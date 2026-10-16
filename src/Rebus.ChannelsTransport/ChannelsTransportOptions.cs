namespace Rebus.Channels;

/// <summary>
/// Options for <see cref="ChannelsTransport"/>. Switchable per bus without touching handler code.
/// </summary>
public sealed class ChannelsTransportOptions
{
    /// <summary>
    /// Gets or sets how the transport waits for the next message. Defaults to
    /// <see cref="ChannelsReceiveMode.Blocking"/>.
    /// </summary>
    public ChannelsReceiveMode ReceiveMode { get; set; } = ChannelsReceiveMode.Blocking;

    /// <summary>
    /// Gets or sets how long a receive waits before reporting no message when
    /// <see cref="ReceiveMode"/> is <see cref="ChannelsReceiveMode.Polling"/>. Defaults to 100 ms.
    /// Ignored in <see cref="ChannelsReceiveMode.Blocking"/> mode.
    /// </summary>
    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromMilliseconds(100);
}
