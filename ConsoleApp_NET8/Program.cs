using ConsoleApp_NET8;
using Microsoft.Management.Infrastructure;
using Microsoft.Win32.SafeHandles;
using QSoft.DevCon;
using QSoft.DevCon.EMI;
using System.Runtime.InteropServices;
using System.Text;

var disk = File.OpenHandle(@"\\.\C:", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
//var read = disk.QUERY_USN_JOURNAL();
//disk.READ_USN_JOURNAL(read);
disk.ENUM_USN_DATA();

try
{
    for(int i=0; i<10; i++)
    {
        foreach (var oo in DevCon_EMI.Guid_EMI.DevicesFromInterface())
        {
            using var iemhandle = oo.DevicePath().OpenHandle();
            iemhandle.EMIVersion();
            var meta = iemhandle.EMIMetadata_v2();
            var measure = iemhandle.EMI_Get_Measurement(meta.Channels.Length);
            foreach (var zz in meta.Channels.Zip(measure))
            {
                System.Diagnostics.Trace.WriteLine($"{zz.First}: {zz.Second.Time} {zz.Second.Energy}");
            }
        }
        await Task.Delay(1000);
    }
    
    var ggu = Guid.Parse("{6bdd1fc6-810f-11d0-bec7-08002be2092f}");
    var ddd = ggu.ClassDesc();

    //DevCon_SMBIOS.RSMB();
    var guid = "Volume".GetClassGuids().FirstOrDefault();
    var disks = QSoft.DevCon.DevConExtension.GUID_DEVINTERFACE_DISK.DevicesFromInterface();
    foreach (var oo in disks)
    {
        System.Diagnostics.Trace.WriteLine(oo.As().GetFriendName());
        using var handle = oo.DevicePath().OpenHandle();
        handle.DESCRIPTOR();
        handle.DeviceTemperature();
        handle.AdapterTemperature();
        var healthinfo = handle.Nvme_HealthInfoLog();
        handle.Nvme_ErrorInfoLog();
        var firmareslotinfo =  handle.Nvme_FirmwareSlotInfo();
    }


    var batterys = "Battery".GetClassGuids().FirstOrDefault()
        .DevicesFromInterface().Select(x=>x.DevicePath());
    foreach(var oo in batterys)
    {
        using var handle = oo.OpenHandle();
        var battery = handle.BatteryTag();
        var manufacture_name = battery.BatteryManufactureName();
        var info = battery.BatteryInfo();
        battery.BatteryGranularityInformation();
    }

    //var batterys1 = QSoft.DevCon.Battery.BatteryReport.GetAll();

    //while(true)
    //{
    //    await Task.Delay(1000);
    //    foreach (var oo in batterys1)
    //    {
    //        oo.Update();
    //        System.Diagnostics.Trace.WriteLine(oo);
    //    }
    //}




    //foreach (var oo in batterys)
    //{
    //    using var ff = oo.devpath.OpenHandle();
    //    ff.GetBatteryInfo();
    //}
}
catch(Exception ee)
{
    System.Diagnostics.Trace.WriteLine(ee.Message);
}

////USB xHCI 相容的主機控制器
////USB 根集線器 (USB 3.0)

////transform date is default value to null
//var alldevices = Guid.Empty.Devices()
//    .Select(x => new
//    {
//        description = x.DeviceDesc(),
//        driverdate = x.DriverDate().OrNull()?.ToString("yyyy/MM/dd") ?? "",
//    });


//try
//{
//    var aaaaa = "Camera".Devices().Select(x => new
//    {
//        fn = x.GetFriendName(),
//        date = x.DriverDate().OrNull()?.ToString("yyyy/MM/dd")??"",
//        version = x.DriverVersion(),
//        desc = x.DeviceDesc(),
//        pandel = x.Panel(),
//    });
//    foreach(var oo in Guid.Empty.Devices())
//    {
//        var classguid = oo.ClassGuid();
//        var classdesc = classguid.ClassDesc();
//        if(classdesc == "")
//        {

//        }
//        var fn = oo.GetFriendName();
//        if(fn == null)
//        {
//            var desc = oo.DeviceDesc();
//        }
//    }
//}
//catch(Exception ee)
//{

//}

//var subs = "Usb".Devices().Select(x => new
//{
//    childs = x.Childrens(),
//    enumerator = x.EnumeratorName(),
//    desc = x.DeviceDesc(),
//    pps = x.AllPropertys(),
//    classdesc = x.ClassGuid().ClassDesc(),
//    //x.DeviceDesc,
//    instanceid = x.DeviceInstanceId(),
//});
//var allChildIds = subs.SelectMany(device => device.childs, (x, y) => new {parent = x, child = y });
//foreach(var oo in allChildIds)
//{
//    System.Diagnostics.Trace.WriteLine($"parent: {oo.parent}, child: {oo.child}");
//}
//var jj = subs.Join(allChildIds, x => x.instanceid.ToUpperInvariant(), y => y.child.ToUpperInvariant(), (x,y)=>new { c = x, p = y.parent});
//var ccc = jj.Where(x => x.p.enumerator == "PCI");
//var usb32 = ccc.Where(x => x.c.enumerator != "USB4");
//foreach(var oo in usb32)
//{

//}

//var usbcontroller = DevConExtension.GUID_DEVINTERFACE_USB_HOST_CONTROLLER.DevicesFromInterface()
//    .Select(x => new
//    {
//        devicepath = x.DevicePath(),
//        friendname = x.As().GetFriendName(),
//        instanceid = x.As().DeviceInstanceId(),
//        childs = x.As().Childrens(),
//    });

//var usbhub = DevConExtension.GUID_DEVINTERFACE_USB_HUB.DevicesFromInterface()
//    .Select(x => new
//    {
//        devicepath = x.DevicePath(),
//        friendname = x.As().GetFriendName(),
//        desc = x.As().DeviceDesc(),
//        instanceid = x.As().DeviceInstanceId(),
//        childs = x.As().Childrens(),
//    });
//var controlers = usbcontroller.SelectMany(x=>x.childs, (parent, child) => new { parent = parent, child = child });
//var pc = controlers.Join(usbhub, x => x.child.ToUpperInvariant(), y => y.instanceid.ToUpperInvariant(), (x, y) => new { controller = x.parent, hub = y });
//foreach(var oo in pc)
//{
//    using var ff = File.OpenHandle(oo.controller.devicepath, FileMode.Open);
//    using var ff1 = File.OpenHandle(oo.hub.devicepath, FileMode.Open);
//    ff1.GET_NODE_INFORMATION();
//    var nodeinfo = ff1.NodeInfo();
//    for(uint i= 1; i < nodeinfo.HubInformation.HubDescriptor.bNumberOfPorts; i++)
//    {
//        var pcps = ff1.GetPortConntorProperties(i);
//        var nodeEX = ff1.GetNodeConnectionInformationEX(i);
//        if (nodeEX.ConnectionStatus == USB_CONNECTION_STATUS.DeviceConnected)
//        {
//            var desc = ff1.GetConfigDescriptor(i);
//        }
//        else
//        {
//            var desc = ff1.GetConfigDescriptor(i);
//        }
            
//    }
//    var nodes = ff1.NodeInfo(nodeex => nodeex.ConnectionStatus == USB_CONNECTION_STATUS.DeviceConnected,
//        (nodeex, desc) => new { nodeex, desc });
//    var aa3 = nodes.Select(x => new {x.nodeex, usb = x.desc.ParseConfig1((usb, mem) => new { usb, mem }) });
//    var aa4 = aa3.SelectMany(x => x.usb, (x, y) => new { x.nodeex.ConnectionIndex, y });
//    //var aa1 = nodes.Select(x=>x.desc).ParseConfig1((usb, mem) => new { usb, mem });
//    //var aa2 = aa1.SelectMany(x => x.values, (x,y)=>new { x,y});
//    //foreach(var oo2 in aa2)
//    //{

//    //}


//    System.Diagnostics.Trace.WriteLine($"controller: {oo.controller.friendname}, hub: {oo.hub.desc}");
//}



//var usbs = DevConExtension.GUID_DEVINTERFACE_USB_DEVICE.DevicesFromInterface();
//foreach(var usb in usbs)
//{
//    var desc = usb.As().DeviceDesc();
//    var firendname = usb.As().GetFriendName();
//    System.Diagnostics.Trace.WriteLine($"desc: {desc}, friendname: {firendname}");
//    var devicepath = usb.DevicePath();

//    //using var ff = File.OpenHandle(devicepath, FileMode.Open);
//    //var roothubname = ff.GetRootHubName();
//    //devicepath = $"\\\\.\\{roothubname}";
//    //using var ff1 = File.OpenHandle(devicepath, FileMode.Open);
//    //ff1.GET_NODE_INFORMATION();
//}

//var cameras = DevConExtension.KSCATEGORY_AUDIO.DevicesFromInterface()
//                .Select(x => new
//                {
                    
//                    devicepath = x.DevicePath(),
//                    friendname = x.As().GetFriendName(),
//                    classname = x.As().GetClass(),
//                    panel = x.As().Panel(),
//                }).ToList();


//var aaa = "Camera".Devices().Select(x => new
//{
//    vp = x.VidPid(),
//    name = x.GetFriendName(),
//    isconnect = x.IsConnected(),
//    preset = x.IsPresent(),
//    id = x.DeviceInstanceId(),
//    problemcode = x.ProblemCode(),
//    powerdata = x.PowerData(),
//    ids = x.HardwareIDs(),
//    panel = x.Panel(),
//    //x.DeviceDesc,
//    aa = x.CompatibleIDs()
//});
//foreach(var oo in aaa)
//{
//    System.Diagnostics.Trace.WriteLine($"panel: {oo.panel}");
//    System.Diagnostics.Trace.WriteLine($"{oo.name}");
//    System.Diagnostics.Trace.WriteLine($"{oo.vp.vid} {oo.vp.pid}");
//    System.Diagnostics.Trace.WriteLine(oo.powerdata?.ToString());
//}

//Console.ReadLine();

