using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class ServerEnterCommand : IRemoteCommand, IHandledCommand
{
    public int UserID;
    public string SessionID;
    public string ServerID;
    
    public AmfObject DeserializeAndRespond(AmfObject amfObject)
    {
        UserID = amfObject.Get<int>("user_id");
        SessionID = amfObject.Get<string>("sid");
        ServerID = amfObject.Get<string>("server_id");

        var response = new ServerEnterResponse()
        {
            URL = "http://localhost:22222/game",
            ChatURL = "http://localhost:22222/chat",
            ChatTCPPort = 22223,
        };
        return response.Serialize();
    }
}