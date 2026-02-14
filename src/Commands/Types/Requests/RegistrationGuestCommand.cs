using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class RegistrationGuestCommand : IRemoteCommand, IHandledCommand
{
    public string Platform;
    public string Locale;
    public string UDID;
    public string ClientVersion;
    public string BuildID;
    public int? NotFromStore;
    public string? PushToken;
    public int? OfflineUserId;
    public int? OfflineCrystals;
    
    public AmfObject DeserializeAndRespond(AmfObject amfObject)
    {
        Platform = amfObject.Get<string>("pf");
        Locale = amfObject.Get<string>("locale");
        UDID = amfObject.Get<string>("udid");
        ClientVersion = amfObject.Get<string>("client_version");
        BuildID = amfObject.Get<string>("bid");
        NotFromStore = amfObject.Get<int>("not_from_store");
        PushToken = amfObject.Get<string>("push_token");
        OfflineUserId = amfObject.Get<int>("offline_user_id");
        OfflineCrystals = amfObject.Get<int>("offline_crystals");

        var response = new RegistrationGuestResponse
        {
            SessionID = "1",
            UserID = 1,
            Email = "",
            Password = "",
            CreationTime = 0.0,
            Guest = true
        };
        
        return response.Serialize();
    }
}