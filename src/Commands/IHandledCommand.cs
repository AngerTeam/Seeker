using Seeker.AMF;

namespace Seeker.Commands;

interface IHandledCommand : IRemoteCommand
{
    AmfObject DeserializeAndRespond(AmfObject amfObject);
}