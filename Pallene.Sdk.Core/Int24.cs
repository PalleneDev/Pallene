using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace Pallene.Sdk.Core
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Int24
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        private byte[] bytes = new byte[3];

        public Int24(): this(0) { }

        public Int24(int input) {
            byte[] converted = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(converted, input);
            bytes = converted.Skip(1).ToArray();
            bytes[0] = (byte)(
                (input > 0).ToByte() << 7 +
                (bytes[0] & 0b01111111)
                );
        }

        public static implicit operator byte[](Int24 input) => input.bytes;

        public static explicit operator Int24(int input) => new Int24(input);

        public static explicit operator int(Int24 input)
        {
            byte[] padded = [0, ..input.bytes];
            byte sign = (byte)(padded[1] & 0b1000_000);
            padded[1] &= 0b0111_1111;
            padded[0] = sign;
            return BinaryPrimitives.ReadInt32LittleEndian(padded);
        }
    }

}
