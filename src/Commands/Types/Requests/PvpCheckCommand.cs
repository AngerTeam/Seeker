using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class PvpCheckCommand : IRemoteCommand, IHandledCommand
{
    public AmfObject DeserializeAndRespond(AmfObject amfObject)
    {
        var response = new ServersResponse();
        return response.Serialize();
    }
}