using System.Collections.Generic;
using System.IO;
using System.Text.Json.Nodes;

namespace Seeker.AMF;

public static class AmfHelper
{
    private static AmfRegistry registery = new AmfRegistry();

    public static byte[] Write(AmfObject amfObject)
    {
        return AmfWriter.Write(registery, amfObject);
    }

    public static AmfArray ReadArray(Stream stream)
    {
        object obj = AmfReader.Read(registery, stream);
        return CheckForAmfArray(obj);
    }

    public static AmfArray ReadArray(byte[] data)
    {
        object obj = AmfReader.Read(registery, data);
        return CheckForAmfArray(obj);
    }

    public static AmfObject ReadObject(Stream stream)
    {
        object obj = AmfReader.Read(registery, stream);
        return CheckForAmfObject(obj);
    }

    public static AmfObject ReadObject(byte[] data)
    {
        object obj = AmfReader.Read(registery, data);
        return CheckForAmfObject(obj);
    }

    public static AmfArray CheckForAmfArray(object obj)
    {
        if (obj != null)
        {
            AmfArray amfArray = obj as AmfArray;
            if (amfArray != null)
            {
                return amfArray;
            }
            Console.WriteLine("Wrong format!");
        }
        return null;
    }

    public static bool TryCastToArray(object source, out AmfArray amfObj)
    {
        amfObj = source as AmfArray;
        return amfObj != null;
    }

    public static bool TryCastToObject(object source, out AmfObject amfObj)
    {
        amfObj = source as AmfObject;
        return amfObj != null;
    }

    public static AmfObject CheckForAmfObject(object obj)
    {
        if (obj != null)
        {
            AmfObject amfObject = obj as AmfObject;
            if (amfObject != null)
            {
                return amfObject;
            }
            Console.WriteLine("Wrong format!");
        }
        return null;
    }

    public static bool TryGet<T>(AmfObject amf, string key, out T value)
    {
        if (amf == null)
        {
            Console.WriteLine("AMF is null!");
        }
        if (amf.Properties.ContainsKey(key))
        {
            try
            {
                value = (T)amf.Properties[key];
                return true;
            }
            catch
            {
            }
        }
        value = default(T);
        return false;
    }
}
