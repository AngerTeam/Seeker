using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class PvpInfoMessage : IRemoteCommand, IWritableCommand
{
    public string InstanceID;
    public int IslandID;
    public string URL;
    public string IP;
    public int TcpPort;
    public int MapID;
    
    public AmfObject Serialize()
    {
        var packet = new AmfObject();
        packet.Properties["instance_id"] = InstanceID;
        packet.Properties["island_id"] = IslandID;
        packet.Properties["url"] = URL;
        packet.Properties["ip"] = IP;
        packet.Properties["tcp_port"] = TcpPort;
        packet.Properties["map_id"] = MapID;
        return packet;
    }
}