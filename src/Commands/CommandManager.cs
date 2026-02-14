using Seeker.AMF;
using Seeker.Commands.Types;

namespace Seeker.Commands;

internal static class CommandManager
{
    private static readonly Dictionary<string, IRemoteCommand> Commands = new()
    {
        // Auth
        {"registration_guest", new RegistrationGuestCommand()},
        {"servers", new ServersCommand()},
        {"server_enter", new ServerEnterCommand()},
        
        // Game
        {"pers_create", new PersCreateCommand()},
        {"pers_enter", new PersEnterCommand()},
        {"pvp_check", new PvpCheckCommand()},
    };
    
    public static IRemoteCommand? GetFromPacket(AmfObject packet)
    {
        var cmd = (string)packet.Properties["cmd"];
        if (string.IsNullOrWhiteSpace(cmd)) return null;
        
        if (!Commands.TryGetValue(cmd, out var remoteCommand)) return null;
        return remoteCommand;
    }
}