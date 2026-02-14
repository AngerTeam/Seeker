using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class ServerMessage : IRemoteCommand, IWritableCommand
{
    public string ID;
    public string Name;
    public string Location;
    
    public AmfObject Serialize()
    {
        var packet = new AmfObject();
        packet.Properties["id"] = ID;
        packet.Properties["name"] = Name;
        packet.Properties["location"] = Location;
        return packet;
    }
}