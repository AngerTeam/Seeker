using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Seeker.Helpers;
using Seeker.AMF;
using Seeker.Commands;

namespace Seeker.Controllers;

[ApiController]
public class APIController : Controller
{
    [HttpPost("/auth")]
    public async Task<IActionResult> Auth()
    {
        var packet = AmfHelper.ReadObject(await HttpContext.Request.ToBytes());
        Console.WriteLine(JsonSerializer.SerializeToNode(packet)?.ToJsonString());
        
        var command = CommandManager.GetFromPacket(packet);
        if (command is IHandledCommand handledCommand)
        {
            var response = handledCommand.DeserializeAndRespond(packet);
            response.EnsureStatus();
            Console.WriteLine(JsonSerializer.SerializeToNode(response)?.ToJsonString());
            return File(AmfHelper.Write(response), "application/octet-stream");
        }
        
        var error = new AmfObject();
        error.Properties["status"] = 404;
        error.Properties["error"] = $"[AUTH] No command under the ID {packet.Properties["cmd"]} was found";
        return File(AmfHelper.Write(error), "application/octet-stream");
    }
    
    [HttpPost("/game")]
    public async Task<IActionResult> Game()
    {
        var packet = AmfHelper.ReadObject(await HttpContext.Request.ToBytes());
        Console.WriteLine(JsonSerializer.SerializeToNode(packet)?.ToJsonString());
        
        var command = CommandManager.GetFromPacket(packet);
        if (command is IHandledCommand handledCommand)
        {
            var response = handledCommand.DeserializeAndRespond(packet);
            response.EnsureStatus();
            Console.WriteLine(JsonSerializer.SerializeToNode(response)?.ToJsonString());
            return File(AmfHelper.Write(response), "application/octet-stream");
        }
        
        var error = new AmfObject();
        error.Properties["status"] = 404;
        error.Properties["error"] = $"[GAME] No command under the ID {packet.Properties["cmd"]} was found";
        return File(AmfHelper.Write(error), "application/octet-stream");
    }
}
