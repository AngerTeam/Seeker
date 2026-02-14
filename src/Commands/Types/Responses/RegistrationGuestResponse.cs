using Seeker.AMF;

namespace Seeker.Commands.Types;

public class RegistrationGuestResponse : IRemoteCommand, IWritableCommand
{
    public string SessionID;
    public int UserID;
    public string Email;
    public string Password;
    public double CreationTime;
    public bool Guest;
    
    public AmfObject Serialize()
    {
        var packet = new AmfObject();
        packet.Properties["sid"] = SessionID;
        packet.Properties["user_id"] = UserID;
        packet.Properties["email"] = Email;
        packet.Properties["passwd"] = Password;
        packet.Properties["ctime"] = CreationTime;
        packet.Properties["guest"] = Guest ? 1 : 0;
        packet.Properties["status"] = 0;
        return packet;
    }
}