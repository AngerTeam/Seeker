using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class ServersResponse : IRemoteCommand, IWritableCommand
{
    public AmfObject Serialize()
    {
        var servers = new AmfArray();
        servers.DenseElements.Add(new ServerMessage()
        {
            ID = "seeker-central",
            Name = "Central",
            Location = "Unspecified"
        }.Serialize());
        
        var people = new AmfArray();
        
        var packet = new AmfObject();
        packet.Properties["server_list"] = servers;
        packet.Properties["pers_list"] = people;
        return packet;
    }
}