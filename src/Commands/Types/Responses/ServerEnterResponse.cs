using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class ServerEnterResponse : IRemoteCommand, IWritableCommand
{
    public string URL;
    public string ChatURL;
    public string ChatIP;
    public int ChatTCPPort;
    
    public AmfObject Serialize()
    {
        var packet = new AmfObject();
        packet.Properties["url"] = URL;
        packet.Properties["charUrl"] = ChatURL;
        packet.Properties["chatIp"] = ChatIP;
        packet.Properties["chatTcpPort"] = ChatTCPPort;
        return packet;
    }
}