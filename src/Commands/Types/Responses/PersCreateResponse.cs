using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class PersCreateResponse : IRemoteCommand, IWritableCommand
{
    public string PersonID;
    public string Name;
    
    public AmfObject Serialize()
    {
        var packet = new AmfObject();
        packet.Properties["pers_id"] = PersonID;
        packet.Properties["name"] = Name;
        return packet;
    }
}