using Seeker.AMF;
using Seeker.Helpers;

namespace Seeker.Commands.Types;

public class DefaultResponse : IRemoteCommand, IWritableCommand
{   
    public AmfObject Serialize()
    {
        return new AmfObject();
    }
}