using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class ServersCommand : IRemoteCommand, IHandledCommand
{
    public int UserID;
    public string SessionID;
    
    public AmfObject DeserializeAndRespond(AmfObject amfObject)
    {
        UserID = amfObject.Get<int>("user_id");
        SessionID = amfObject.Get<string>("sid");

        var response = new ServersResponse();
        return response.Serialize();
    }
}