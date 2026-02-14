using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class PersEnterCommand : IRemoteCommand, IHandledCommand
{
    public int UserID;
    public string SessionID;
    public string PersonID;
    
    public AmfObject DeserializeAndRespond(AmfObject amfObject)
    {
        UserID = amfObject.Get<int>("user_id");
        SessionID = amfObject.Get<string>("sid");
        PersonID = amfObject.Get<string>("pers_id");

        var response = new DefaultResponse();
        return response.Serialize();
    }
}