using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class PvpCheckResponse : IRemoteCommand, IWritableCommand
{
    public AmfObject Serialize()
    {
        var packet = new AmfObject();
        packet.Properties["pvp_info"] = new PvpInfoMessage()
        {
            InstanceID = "seeker-main",
            IslandID = 1,
            URL = "http://localhost:22222/pvp",
            TcpPort = 22224,
            MapID = 1
        }.Serialize();
        return packet;
    }
}