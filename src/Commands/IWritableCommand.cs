using Seeker.AMF;

namespace Seeker.Commands;

interface IWritableCommand : IRemoteCommand
{
    AmfObject Serialize();
}