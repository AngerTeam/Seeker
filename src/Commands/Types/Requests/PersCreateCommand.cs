using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class PersCreateCommand : IRemoteCommand, IHandledCommand
{
    public int UserID;
    public string SessionID;
    public string Name;
    
    public AmfObject DeserializeAndRespond(AmfObject amfObject)
    {
        UserID = amfObject.Get<int>("user_id");
        SessionID = amfObject.Get<string>("sid");
        Name = amfObject.Get<string>("name");

        var response = new PersCreateResponse()
        {
            PersonID = UserID.ToString(),
            Name = Name ?? "Player"
        };
        return response.Serialize();
    }
}