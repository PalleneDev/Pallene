using System.Buffers.Binary;

namespace Pallene.Sdk.Core
{
    public static class CdbGenerator
    {

        public static CommandDescriptorBlock Blank(bool immed, byte blankingType, int startAddress)
        {
            CommandDescriptorBlock CDB = new(12, 0xA1);
            byte[] sAddressBuf = new byte[sizeof(int)];
            BinaryPrimitives.WriteInt32LittleEndian(sAddressBuf, startAddress);
            sAddressBuf.CopyTo(CDB, 2);
            CDB[1, 4] = immed;
            CDB[1].SetBits(3, (byte)blankingType, 0);
            return CDB;
        }

        public static CommandDescriptorBlock CloseTrackSession(bool immed, byte closeFunction, ushort logicalTrackNo)
        {
            CommandDescriptorBlock CDB = new(10, 0x5B);
            CDB[1,0] = immed;
            CDB[2].SetBits(0, closeFunction, 3);
            byte[] trackNoBuf = new byte[sizeof(ushort)];
            BinaryPrimitives.WriteUInt16LittleEndian(trackNoBuf, logicalTrackNo);
            trackNoBuf.CopyTo(CDB, 4);
            return CDB;
        }
        
        public static CommandDescriptorBlock StartStopUnit(bool immed, byte formatLayerNumber, byte powerConditions, bool formatLayer, bool loEj, bool start)
        {
            CommandDescriptorBlock CDB = new(6, 0x1B);
            CDB[1, 0] = immed;
            CDB[3].SetBits(0, formatLayerNumber, 2);
            CDB[4, 0] = start;
            CDB[4, 1] = loEj;
            CDB[4, 2] = formatLayer;
            CDB[4].SetBits(4, powerConditions, 4);
            return CDB;
        }

        public static CommandDescriptorBlock TestUnitReady() => new CommandDescriptorBlock(6, 0x00);

        public static CommandDescriptorBlock GetConfiguration(byte rt, ushort startingFeatureNumber, ushort allocationLength)
        {
            CommandDescriptorBlock CDB = new(10, 0x46);
            CDB[1].SetBits(0, rt, 2);
            byte[] sfnBuf = new byte[sizeof(ushort)];
            BinaryPrimitives.WriteUInt16LittleEndian(sfnBuf, startingFeatureNumber);
            sfnBuf.CopyTo(CDB, 2);
            byte[] allocLenBuf = new byte[sizeof(ushort)];
            BinaryPrimitives.WriteUInt16LittleEndian(allocLenBuf, allocationLength);
            allocLenBuf.CopyTo(CDB, 7);
            return CDB;
        }

        public static CommandDescriptorBlock PreventAllowMediumRemoval(bool persistent, bool prevent)
        {
            CommandDescriptorBlock CDB = new(6, 0x1E);
            CDB[4, 0] = prevent;
            CDB[4, 1] = persistent;
            return CDB;
        }


        [Flags]
        public enum NotificationClassRequest: byte
        {
            OperationalChange = 0b0000_0010,
            PowerManagement = 0b0000_0100,
            ExternalRequest = 0b0000_1000,
            Media = 0b0001_0000,
            MultiHost = 0b0010_0000,
            DeviceBusy = 0b0100_0000
        }

        public static CommandDescriptorBlock GetEventStatusNotification(bool polled, NotificationClassRequest notificationClassRequest, ushort allocationLength)
        {
            CommandDescriptorBlock CDB = new(10, 0x4A);
            CDB[1, 0] = polled;
            CDB[4] = (byte)notificationClassRequest;
            byte[] allocLenBuf = new byte[sizeof(ushort)];
            BinaryPrimitives.WriteUInt16LittleEndian(allocLenBuf, allocationLength);
            allocLenBuf.CopyTo(CDB, 7);
            return CDB;
        }


        public static CommandDescriptorBlock SendCueSheet(UInt24 cueSheetSize)
        {
            CommandDescriptorBlock cdb = new(10, 0x5D);
            ((byte[])cueSheetSize).CopyTo(cdb, 6);
            return cdb;
        }
    }
}
