using Microsoft.AspNetCore.Mvc;
using Seeker.AMF;

namespace Seeker.Helpers;

internal static class Extensions
{
    public static async Task<byte[]> ToBytes(this HttpRequest Request)
    {
        using var memoryStream = new MemoryStream();
        await Request.Body.CopyToAsync(memoryStream);
        memoryStream.Position = 0;
        return memoryStream.ToArray();
    }
    
    public static void EnsureStatus(this AmfObject packet)
    {
        if (!packet.Properties.ContainsKey("status"))
        {
            packet.Properties["status"] = 0;
        }
    }
    
    public static T Get<T>(this AmfObject packet, string key)
    {
        if (packet.Properties.TryGetValue(key, out var obj))
        {
            return (T)obj;
        }
        
        return default!;
    }
}