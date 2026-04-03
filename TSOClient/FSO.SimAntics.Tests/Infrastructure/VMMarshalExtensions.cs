using System.IO;
using FSO.SimAntics.Marshals;

namespace FSO.SimAntics.Tests.Infrastructure
{
    public static class VMMarshalExtensions
    {
        /// <summary>
        /// Serializes a VMMarshal to a byte array for snapshot comparison.
        /// </summary>
        public static byte[] ToBytes(this VMMarshal marshal)
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                marshal.SerializeInto(writer);
                writer.Flush();
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Deserializes a VMMarshal from a byte array.
        /// </summary>
        public static VMMarshal FromBytes(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            using (var reader = new BinaryReader(ms))
            {
                var marshal = new VMMarshal();
                marshal.Deserialize(reader);
                return marshal;
            }
        }
    }
}
