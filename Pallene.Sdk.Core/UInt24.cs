using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace Pallene.Sdk.Core
{
    [StructLayout(LayoutKind.Sequential)]
    public struct UInt24
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        private byte[] bytes = new byte[3];

        public UInt24(): this(0) { }

        public UInt24(uint input) { 
            byte[] converted = new byte[4];
            BinaryPrimitives.WriteUInt32LittleEndian(bytes, input);
            bytes = converted.Skip(1).ToArray();
        }

        public UInt24(int input) { bytes = BitConverter.GetBytes(input).Skip(1).ToArray(); }

        public static implicit operator byte[](UInt24 input) => input.bytes;

        public static explicit operator UInt24(uint input) => new UInt24(input);

        public static explicit operator UInt24(int input) => new UInt24(input);

        public static explicit operator uint(UInt24 input) {
            byte[] padded = new byte[4];
            input.bytes.CopyTo(padded, 1);
            return BinaryPrimitives.ReadUInt32LittleEndian(padded);
        }

        public static explicit operator int(UInt24 input)
        {
            byte[] padded = new byte[4];
            input.bytes.CopyTo(padded, 1);
            return BitConverter.ToInt32(padded);
        }
    }

}
