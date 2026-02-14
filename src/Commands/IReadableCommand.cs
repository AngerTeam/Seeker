using Seeker.AMF;

namespace Seeker.Commands;

interface IReadableCommand : IRemoteCommand
{
    void Deserialize(AmfObject amfObject);
}