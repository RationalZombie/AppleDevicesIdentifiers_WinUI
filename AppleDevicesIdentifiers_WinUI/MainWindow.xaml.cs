using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppleDevicesIdentifiers_WinUI
{
    public class DeviceItem
    {
        public string Name { get; set; }
        public string Identifier { get; set; }
        public DeviceItem(string name, string identifier)
        {
            Name = name;
            Identifier = identifier;
        }
    }
    public sealed partial class MainWindow : Window
    {
        private readonly Dictionary<string, List<DeviceItem>> _deviceDatabase = new Dictionary<string, List<DeviceItem>>();
        // 引入原生的 GetDpiForWindow
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd); public MainWindow()
        {
            InitializeComponent();
            // 【关键修改 1】：将应用程序内容延伸到标题栏区域
            ExtendsContentIntoTitleBar = true;
            // 【关键修改 2】：指定哪个控件充当窗口的标题栏（负责响应拖拽、双击最大化等行为）
            SetTitleBar(CustomTitleBar);

            // 【新增】在窗口绘制前直接计算缩放并调整大小，彻底告别闪烁
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            uint dpi = GetDpiForWindow(hWnd);
            double scale = dpi / 96.0;

            int scaledWidth = (int)(600 * scale);
            int scaledHeight = (int)(600 * scale);
            AppWindow.Resize(new Windows.Graphics.SizeInt32(scaledWidth, scaledHeight));

            AppWindow.Changed += AppWindow_Changed;

            InitializeDeviceDatabase();
        }

        #region 1. Data Initialization
        private void InitializeDeviceDatabase()
        {
            // iPhone List
            _deviceDatabase["iPhone"] = new List<DeviceItem>
            {
                new DeviceItem("iPhone", "iPhone1,1 (Original)"),
                new DeviceItem("iPhone 3G", "iPhone1,2 (3G)"),
                new DeviceItem("iPhone 3GS", "iPhone2,1 (3GS)"),
                new DeviceItem("iPhone 4", "iPhone3,1 (GSM), iPhone3,2 (GSM Rev A), iPhone3,3 (CDMA)"),
                new DeviceItem("iPhone 4S", "iPhone4,1 (Dual-Band)"),
                new DeviceItem("iPhone 5", "iPhone5,1 (GSM North America), iPhone5,2 (Global/CDMA)"),
                new DeviceItem("iPhone 5C", "iPhone5,3 (GSM North America), iPhone5,4 (Global/China)"),
                new DeviceItem("iPhone 5S", "iPhone6,1 (GSM North America), iPhone6,2 (Global/China)"),
                new DeviceItem("iPhone 6", "iPhone7,2"),
                new DeviceItem("iPhone 6 Plus", "iPhone7,1"),
                new DeviceItem("iPhone 6S", "iPhone8,1"),
                new DeviceItem("iPhone 6S Plus", "iPhone8,2"),
                new DeviceItem("iPhone SE", "iPhone8,4"),
                new DeviceItem("iPhone 7", "iPhone9,1 (Qualcomm/CDMA), iPhone9,3 (Intel/GSM)"),
                new DeviceItem("iPhone 7 Plus", "iPhone9,2 (Qualcomm/CDMA), iPhone9,4 (Intel/GSM)"),
                new DeviceItem("iPhone 8", "iPhone10,1 (Qualcomm/CDMA), iPhone10,4 (Intel/GSM)"),
                new DeviceItem("iPhone 8 Plus", "iPhone10,2 (Qualcomm/CDMA), iPhone10,5 (Intel/GSM)"),
                new DeviceItem("iPhone X", "iPhone10,3 (Qualcomm/CDMA), iPhone10,6 (Intel/GSM)"),
                new DeviceItem("iPhone XS", "iPhone11,2"),
                new DeviceItem("iPhone XS Max", "iPhone11,4, iPhone11,6"),
                new DeviceItem("iPhone XR", "iPhone11,8"),
                new DeviceItem("iPhone 11", "iPhone12,1"),
                new DeviceItem("iPhone 11 Pro", "iPhone12,3"),
                new DeviceItem("iPhone 11 Pro Max", "iPhone12,5"),
                new DeviceItem("iPhone SE 2", "iPhone12,8 (2nd Gen)"),
                new DeviceItem("iPhone 12 mini", "iPhone13,1"),
                new DeviceItem("iPhone 12", "iPhone13,2"),
                new DeviceItem("iPhone 12 Pro", "iPhone13,3"),
                new DeviceItem("iPhone 12 Pro Max", "iPhone13,4"),
                new DeviceItem("iPhone 13 mini", "iPhone14,4"),
                new DeviceItem("iPhone 13", "iPhone14,5"),
                new DeviceItem("iPhone 13 Pro", "iPhone14,2"),
                new DeviceItem("iPhone 13 Pro Max", "iPhone14,3"),
                new DeviceItem("iPhone SE 3", "iPhone14,6 (3rd Gen)"),
                new DeviceItem("iPhone 14", "iPhone14,7"),
                new DeviceItem("iPhone 14 Plus", "iPhone14,8"),
                new DeviceItem("iPhone 14 Pro", "iPhone15,2"),
                new DeviceItem("iPhone 14 Pro Max", "iPhone15,3"),
                new DeviceItem("iPhone 15", "iPhone15,4"),
                new DeviceItem("iPhone 15 Plus", "iPhone15,5"),
                new DeviceItem("iPhone 15 Pro", "iPhone16,1"),
                new DeviceItem("iPhone 15 Pro Max", "iPhone16,2"),
                new DeviceItem("iPhone 16", "iPhone17,3"),
                new DeviceItem("iPhone 16 Plus", "iPhone17,4"),
                new DeviceItem("iPhone 16 Pro", "iPhone17,1"),
                new DeviceItem("iPhone 16 Pro Max", "iPhone17,2"),
                new DeviceItem("iPhone 16e", "iPhone17,5"),
                new DeviceItem("iPhone 17 Pro", "iPhone18,1"),
                new DeviceItem("iPhone 17 Pro Max", "iPhone18,2"),
                new DeviceItem("iPhone 17", "iPhone18,3"),
                new DeviceItem("iPhone Air", "iPhone18,4"),
                new DeviceItem("iPhone 17e", "iPhone18,5"),
                new DeviceItem("iPhone 18 Pro", "iPhone19,2"),
                new DeviceItem("iPhone 18 Pro Max", "iPhone19,3 (US), iPhone19,7"),
                new DeviceItem("iPhone Duo", "iPhone19,4")
            };

            // iPad List
            _deviceDatabase["iPad"] = new List<DeviceItem>
            {
                new DeviceItem("iPad", "iPad1,1 (Wi-Fi/Cellular)"),
                new DeviceItem("iPad 2", "iPad2,1 (Wi-Fi), iPad2,2 (GSM), iPad2,3 (CDMA), iPad2,4 (Wi-Fi Rev A)"),
                new DeviceItem("iPad 3", "iPad3,1 (Wi-Fi), iPad3,2 (CDMA), iPad3,3 (GSM)"),
                new DeviceItem("iPad 4", "iPad3,4 (Wi-Fi), iPad3,5 (GSM), iPad3,6 (MM/CDMA)"),
                new DeviceItem("iPad 5", "iPad6,11 (Wi-Fi), iPad6,12 (Cellular)"),
                new DeviceItem("iPad 6", "iPad7,5 (Wi-Fi), iPad7,6 (Cellular)"),
                new DeviceItem("iPad 7", "iPad7,11 (Wi-Fi), iPad7,12 (Cellular)"),
                new DeviceItem("iPad 8", "iPad11,6 (Wi-Fi), iPad11,7 (Cellular)"),
                new DeviceItem("iPad 9", "iPad12,1 (Wi-Fi), iPad12,2 (Cellular)"),
                new DeviceItem("iPad 10", "iPad13,18 (Wi-Fi), iPad13,19 (Cellular)"),
                new DeviceItem("iPad (A16)", "iPad15,7 (Wi-Fi), iPad15,8 (Cellular)"),
                new DeviceItem("iPad Air", "iPad4,1 (Wi-Fi), iPad4,2 (Cellular), iPad4,3 (China)"),
                new DeviceItem("iPad Air 2", "iPad5,3 (Wi-Fi), iPad5,4 (Cellular)"),
                new DeviceItem("iPad Air 3", "iPad11,3 (Wi-Fi), iPad11,4 (Cellular)"),
                new DeviceItem("iPad Air 4", "iPad13,1 (Wi-Fi), iPad13,2 (Cellular)"),
                new DeviceItem("iPad Air 5", "iPad13,16 (Wi-Fi), iPad13,17 (Cellular)"),
                new DeviceItem("iPad Air 11-inch (M2)", "iPad14,8 (Wi-Fi), iPad14,9 (Cellular)"),
                new DeviceItem("iPad Air 11-inch (M3)", "iPad15,3 (Wi-Fi), iPad15,4 (Cellular)"),
                new DeviceItem("iPad Air 11-inch (M4)", "iPad16,8 (Wi-Fi), iPad16,9 (Cellular)"),
                new DeviceItem("iPad Air 13-inch (M2)", "iPad14,10 (Wi-Fi), iPad14,11 (Cellular)"),
                new DeviceItem("iPad Air 13-inch (M3)", "iPad15,5 (Wi-Fi), iPad15,6 (Cellular)"),
                new DeviceItem("iPad Air 13-inch (M4)", "iPad16,10 (Wi-Fi), iPad16,11 (Cellular)"),
                new DeviceItem("iPad mini", "iPad2,5 (Wi-Fi), iPad2,6 (GSM), iPad2,7 (CDMA)"),
                new DeviceItem("iPad mini 2", "iPad4,4 (Wi-Fi), iPad4,5 (Cellular), iPad4,6 (China)"),
                new DeviceItem("iPad mini 3", "iPad4,7 (Wi-Fi), iPad4,8 (Cellular), iPad4,9 (China)"),
                new DeviceItem("iPad mini 4", "iPad5,1 (Wi-Fi), iPad5,2 (Cellular)"),
                new DeviceItem("iPad mini 5", "iPad11,1 (Wi-Fi), iPad11,2 (Cellular)"),
                new DeviceItem("iPad mini 6", "iPad14,1 (Wi-Fi), iPad14,2 (Cellular)"),
                new DeviceItem("iPad mini (A17 Pro)", "iPad16,1 (Wi-Fi), iPad16,2 (Cellular)"),
                new DeviceItem("iPad mini (A20 Pro)", "iPad19,1 (Wi-Fi), iPad19,2 (Cellular)"),
                new DeviceItem("iPad Pro 9.7-inch", "iPad6,3 (Wi-Fi), iPad6,4 (Cellular)"),
                new DeviceItem("iPad Pro 10.5-inch", "iPad7,3 (Wi-Fi), iPad7,4 (Cellular)"),
                new DeviceItem("iPad Pro 11-inch", "iPad8,1 (Wi-Fi), iPad8,2 (Wi-Fi 1TB), iPad8,3 (Cellular), iPad8,4 (Cellular 1TB)"),
                new DeviceItem("iPad Pro 11-inch 2", "iPad8,9 (Wi-Fi), iPad8,10 (Cellular)"),
                new DeviceItem("iPad Pro 11-inch 3", "iPad13,4 (Wi-Fi), iPad13,5 (Wi-Fi Global), iPad13,6 (Cellular), iPad13,7 (Cellular China)"),
                new DeviceItem("iPad Pro 11-inch (M2)", "iPad14,3 (Wi-Fi), iPad14,4 (Cellular)"),
                new DeviceItem("iPad Pro 11-inch (M4)", "iPad16,3 (Wi-Fi), iPad16,4 (Cellular)"),
                new DeviceItem("iPad Pro 11-inch (M5)", "iPad17,1 (Wi-Fi), iPad17,2 (Cellular)"),
                new DeviceItem("iPad Pro 12.9-inch", "iPad6,7 (Wi-Fi), iPad6,8 (Cellular)"),
                new DeviceItem("iPad Pro 12.9-inch 2", "iPad7,1 (Wi-Fi), iPad7,2 (Cellular)"),
                new DeviceItem("iPad Pro 12.9-inch 3", "iPad8,5 (Wi-Fi), iPad8,6 (Wi-Fi 1TB), iPad8,7 (Cellular), iPad8,8 (Cellular 1TB)"),
                new DeviceItem("iPad Pro 12.9-inch 4", "iPad8,11 (Wi-Fi), iPad8,12 (Cellular)"),
                new DeviceItem("iPad Pro 12.9-inch 5", "iPad13,8 (Wi-Fi), iPad13,9 (Wi-Fi Global), iPad13,10 (Cellular), iPad13,11 (Cellular China)"),
                new DeviceItem("iPad Pro 12.9-inch (M2)", "iPad14,5 (Wi-Fi), iPad14,6 (Cellular)"),
                new DeviceItem("iPad Pro 13-inch (M4)", "iPad16,5 (Wi-Fi), iPad16,6 (Cellular)"),
                new DeviceItem("iPad Pro 13-inch (M5)", "iPad17,3 (Wi-Fi), iPad17,4 (Cellular)")
            };

            // iPod List
            _deviceDatabase["iPod"] = new List<DeviceItem>
            {
                new DeviceItem("iPod Touch", "iPod1,1"),
                new DeviceItem("iPod Touch 2", "iPod2,1"),
                new DeviceItem("iPod Touch 3", "iPod3,1"),
                new DeviceItem("iPod Touch 4", "iPod4,1"),
                new DeviceItem("iPod Touch 5", "iPod5,1"),
                new DeviceItem("iPod Touch 6", "iPod7,1"),
                new DeviceItem("iPod Touch 7", "iPod9,1")
            };

            // Apple TV List
            _deviceDatabase["Apple TV"] = new List<DeviceItem>
            {
                new DeviceItem("Apple TV 1", "AppleTV1,1 (1st Gen)"),
                new DeviceItem("Apple TV 2", "AppleTV2,1 (2nd Gen)"),
                new DeviceItem("Apple TV 3", "AppleTV3,1 (3rd Gen), AppleTV3,2 (3rd Gen Rev A)"),
                new DeviceItem("Apple TV 4", "AppleTV5,3 (HD)"),
                new DeviceItem("Apple TV 4K", "AppleTV6,2 (1st Gen)"),
                new DeviceItem("Apple TV 4K 2", "AppleTV11,1 (2nd Gen)"),
                new DeviceItem("Apple TV 4K 3", "AppleTV14,1 (3rd Gen)"),
                new DeviceItem("Apple TV 4K (4th Gen)", "AppleTV18,1")
            };

            // Apple Watch List
            _deviceDatabase["Apple Watch"] = new List<DeviceItem>
            {
                new DeviceItem("Apple Watch", "Watch1,1 (38mm), Watch1,2 (42mm)"),
                new DeviceItem("Apple Watch Series 1", "Watch2,6 (38mm), Watch2,7 (42mm)"),
                new DeviceItem("Apple Watch Series 2", "Watch2,3 (38mm), Watch2,4 (42mm)"),
                new DeviceItem("Apple Watch Series 3", "Watch3,1 (38mm Cellular), Watch3,2 (42mm Cellular), Watch3,3 (38mm GPS), Watch3,4 (42mm GPS)"),
                new DeviceItem("Apple Watch Series 4", "Watch4,1 (40mm GPS), Watch4,2 (44mm GPS), Watch4,3 (40mm Cellular), Watch4,4 (44mm Cellular)"),
                new DeviceItem("Apple Watch Series 5", "Watch5,1 (40mm GPS), Watch5,2 (44mm GPS), Watch5,3 (40mm Cellular), Watch5,4 (44mm Cellular)"),
                new DeviceItem("Apple Watch SE", "Watch5,9 (40mm GPS), Watch5,10 (44mm GPS), Watch5,11 (40mm Cellular), Watch5,12 (44mm Cellular)"),
                new DeviceItem("Apple Watch Series 6", "Watch6,1 (40mm GPS), Watch6,2 (44mm GPS), Watch6,3 (40mm Cellular), Watch6,4 (44mm Cellular)"),
                new DeviceItem("Apple Watch Series 7", "Watch6,6 (41mm GPS), Watch6,7 (45mm GPS), Watch6,8 (41mm Cellular), Watch6,9 (45mm Cellular)"),
                new DeviceItem("Apple Watch SE 2", "Watch6,10 (40mm GPS), Watch6,11 (44mm GPS), Watch6,12 (40mm Cellular), Watch6,13 (44mm Cellular)"),
                new DeviceItem("Apple Watch Series 8", "Watch6,14 (41mm GPS), Watch6,15 (45mm GPS), Watch6,16 (41mm Cellular), Watch6,17 (45mm Cellular)"),
                new DeviceItem("Apple Watch Ultra", "Watch6,18 (49mm Cellular)"),
                new DeviceItem("Apple Watch Series 9", "Watch7,1 (41mm GPS), Watch7,2 (45mm GPS), Watch7,3 (41mm Cellular), Watch7,4 (45mm Cellular)"),
                new DeviceItem("Apple Watch Ultra 2", "Watch7,5 (49mm Cellular)"),
                new DeviceItem("Apple Watch Series 10", "Watch7,8 (42mm GPS), Watch7,9 (46mm GPS), Watch7,10 (42mm Cellular), Watch7,11 (46mm Cellular)"),
                new DeviceItem("Apple Watch Ultra 3", "Watch7,12 (49mm Cellular)"),
                new DeviceItem("Apple Watch Series 11", "Watch7,17 (42mm GPS), Watch7,18 (46mm GPS), Watch7,19 (42mm Cellular), Watch7,20 (46mm Cellular)"),
                new DeviceItem("Apple Watch SE 3", "Watch7,13 (40mm GPS), Watch7,14 (44mm GPS), Watch7,15 (40mm Cellular), Watch7,16 (44mm Cellular)"),
                new DeviceItem("Apple Watch Ultra 4", "Watch8,1"),
                new DeviceItem("Apple Watch Series 12", "Watch8,2 (42mm GPS), Watch8,3 (46mm GPS), Watch8,4 (42mm Cellular), Watch8,5 (46mm Cellular)")
            };

            // HomePod List
            _deviceDatabase["HomePod"] = new List<DeviceItem>
            {
                new DeviceItem("HomePod (1st Gen)", "AudioAccessory1,1, AudioAccessory1,2"),
                new DeviceItem("HomePod mini", "AudioAccessory5,1, AudioAccessorySingle5,1"),
                new DeviceItem("HomePod (2nd Gen)", "AudioAccessory6,1"),
                new DeviceItem("HomePod mini 2", "AudioAccessory11,1")
            };

            // Apple Support model identifiers and AppleDB (MacBook Neo), December 2026.
            // Several model years share a hardware identifier.
            _deviceDatabase["Mac"] = new List<DeviceItem>
            {
                new DeviceItem("MacBook Air (15-inch, M5)", "Mac17,4"),
                new DeviceItem("MacBook Air (13-inch, M5)", "Mac17,3"),
                new DeviceItem("MacBook Air (15-inch, M4, 2025)", "Mac16,13"),
                new DeviceItem("MacBook Air (13-inch, M4, 2025)", "Mac16,12"),
                new DeviceItem("MacBook Air (15-inch, M3, 2024)", "Mac15,13"),
                new DeviceItem("MacBook Air (13-inch, M3, 2024)", "Mac15,12"),
                new DeviceItem("MacBook Air (15-inch, M2, 2023)", "Mac14,15"),
                new DeviceItem("MacBook Air (M2, 2022)", "Mac14,2"),
                new DeviceItem("MacBook Air (M1, 2020)", "MacBookAir10,1"),
                new DeviceItem("MacBook Air (Retina, 13-inch, 2020)", "MacBookAir9,1"),
                new DeviceItem("MacBook Air (Retina, 13-inch, 2019)", "MacBookAir8,2"),
                new DeviceItem("MacBook Air (Retina, 13-inch, 2018)", "MacBookAir8,1"),
                new DeviceItem("MacBook Air (13-inch, 2017)", "MacBookAir7,2"),
                new DeviceItem("MacBook Air (13-inch, Early 2015)", "MacBookAir7,2"),
                new DeviceItem("MacBook Air (11-inch, Early 2015)", "MacBookAir7,1"),
                new DeviceItem("MacBook Air (13-inch, Early 2014)", "MacBookAir6,2"),
                new DeviceItem("MacBook Air (11-inch, Early 2014)", "MacBookAir6,1"),
                new DeviceItem("MacBook Air (13-inch, Mid 2013)", "MacBookAir6,2"),
                new DeviceItem("MacBook Air (11-inch, Mid 2013)", "MacBookAir6,1"),
                new DeviceItem("MacBook Air (13-inch, Mid 2012)", "MacBookAir5,2"),
                new DeviceItem("MacBook Air (11-inch, Mid 2012)", "MacBookAir5,1"),
                new DeviceItem("MacBook Air (13-inch, Mid 2011)", "MacBookAir4,2"),
                new DeviceItem("MacBook Air (11-inch, Mid 2011)", "MacBookAir4,1"),
                new DeviceItem("MacBook Air (13-inch, Late 2010)", "MacBookAir3,2"),
                new DeviceItem("MacBook Air (11-inch, Late 2010)", "MacBookAir3,1"),
                new DeviceItem("MacBook Air (Mid 2009)", "MacBookAir2,1"),
                new DeviceItem("MacBook Neo (A18 Pro)", "Mac17,5"),
                new DeviceItem("MacBook Pro (14-inch, M6)", "Mac18,1"),
                new DeviceItem("MacBook Pro (14-inch PROLED XDR, M5 Pro or M5 Max)", "Mac17,11, Mac17,13"),
                new DeviceItem("MacBook Pro (16-inch PROLED XDR, M5 Pro or M5 Max)", "Mac17,10, Mac17,12"),
                new DeviceItem("MacBook Pro (14-inch, M5 Pro or M5 Max)", "Mac17,7, Mac17,9"),
                new DeviceItem("MacBook Pro (16-inch, M5 Pro or M5 Max)", "Mac17,6, Mac17,8"),
                new DeviceItem("MacBook Pro (14-inch, M5)", "Mac17,2"),
                new DeviceItem("MacBook Pro (14-inch, 2024, M4)", "Mac16,1"),
                new DeviceItem("MacBook Pro (14-inch, 2024, M4 Pro/Max)", "Mac16,6, Mac16,8"),
                new DeviceItem("MacBook Pro (16-inch, 2024, M4 Pro/Max)", "Mac16,7, Mac16,5"),
                new DeviceItem("MacBook Pro (14-inch, Nov 2023, M3)", "Mac15,3"),
                new DeviceItem("MacBook Pro (14-inch, Nov 2023, M3 Pro/Max)", "Mac15,6, Mac15,8, Mac15,10"),
                new DeviceItem("MacBook Pro (16-inch, Nov 2023, M3 Pro/Max)", "Mac15,7, Mac15,9, Mac15,11"),
                new DeviceItem("MacBook Pro (14-inch, 2023, M2 Pro/Max)", "Mac14,5, Mac14,9"),
                new DeviceItem("MacBook Pro (16-inch, 2023, M2 Pro/Max)", "Mac14,6, Mac14,10"),
                new DeviceItem("MacBook Pro (13-inch, M2, 2022)", "Mac14,7"),
                new DeviceItem("MacBook Pro (14-inch, 2021, M1 Pro/Max)", "MacBookPro18,3, MacBookPro18,4"),
                new DeviceItem("MacBook Pro (16-inch, 2021, M1 Pro/Max)", "MacBookPro18,1, MacBookPro18,2"),
                new DeviceItem("MacBook Pro (13-inch, M1, 2020)", "MacBookPro17,1"),
                new DeviceItem("MacBook Pro (13-inch, 2020, Two Thunderbolt 3 ports)", "MacBookPro16,3"),
                new DeviceItem("MacBook Pro (13-inch, 2020, Four Thunderbolt 3 ports)", "MacBookPro16,2"),
                new DeviceItem("MacBook Pro (16-inch, 2019)", "MacBookPro16,1, MacBookPro16,4"),
                new DeviceItem("MacBook Pro (13-inch, 2019, Two Thunderbolt 3 ports)", "MacBookPro15,4"),
                new DeviceItem("MacBook Pro (15-inch, 2019)", "MacBookPro15,1, MacBookPro15,3"),
                new DeviceItem("MacBook Pro (13-inch, 2019, Four Thunderbolt 3 ports)", "MacBookPro15,2"),
                new DeviceItem("MacBook Pro (15-inch, 2018)", "MacBookPro15,1"),
                new DeviceItem("MacBook Pro (13-inch, 2018, Four Thunderbolt 3 ports)", "MacBookPro15,2"),
                new DeviceItem("MacBook Pro (15-inch, 2017)", "MacBookPro14,3"),
                new DeviceItem("MacBook Pro (13-inch, 2017, Four Thunderbolt 3 ports)", "MacBookPro14,2"),
                new DeviceItem("MacBook Pro (13-inch, 2017, Two Thunderbolt 3 ports)", "MacBookPro14,1"),
                new DeviceItem("MacBook Pro (15-inch, 2016)", "MacBookPro13,3"),
                new DeviceItem("MacBook Pro (13-inch, 2016, Four Thunderbolt 3 ports)", "MacBookPro13,2"),
                new DeviceItem("MacBook Pro (13-inch, 2016, Two Thunderbolt 3 ports)", "MacBookPro13,1"),
                new DeviceItem("MacBook Pro (Retina, 15-inch, Mid 2015)", "MacBookPro11,4, MacBookPro11,5"),
                new DeviceItem("MacBook Pro (Retina, 13-inch, Early 2015)", "MacBookPro12,1"),
                new DeviceItem("MacBook Pro (Retina, 15-inch, Mid 2014)", "MacBookPro11,2, MacBookPro11,3"),
                new DeviceItem("MacBook Pro (Retina, 13-inch, Mid 2014)", "MacBookPro11,1"),
                new DeviceItem("MacBook Pro (Retina, 15-inch, Late 2013)", "MacBookPro11,2, MacBookPro11,3"),
                new DeviceItem("MacBook Pro (Retina, 13-inch, Late 2013)", "MacBookPro11,1"),
                new DeviceItem("MacBook Pro (Retina, 15-inch, Early 2013)", "MacBookPro10,1"),
                new DeviceItem("MacBook Pro (Retina, 13-inch, Early 2013)", "MacBookPro10,2"),
                new DeviceItem("MacBook Pro (Retina, 13-inch, Late 2012)", "MacBookPro10,2"),
                new DeviceItem("MacBook Pro (Retina, 15-inch, Mid 2012)", "MacBookPro10,1"),
                new DeviceItem("MacBook Pro (15-inch, Mid 2012)", "MacBookPro9,1"),
                new DeviceItem("MacBook Pro (13-inch, Mid 2012)", "MacBookPro9,2"),
                new DeviceItem("MacBook Pro (17-inch, Late 2011)", "MacBookPro8,3"),
                new DeviceItem("MacBook Pro (15-inch, Late 2011)", "MacBookPro8,2"),
                new DeviceItem("MacBook Pro (13-inch, Late 2011)", "MacBookPro8,1"),
                new DeviceItem("MacBook Pro (17-inch, Early 2011)", "MacBookPro8,3"),
                new DeviceItem("MacBook Pro (15-inch, Early 2011)", "MacBookPro8,2"),
                new DeviceItem("MacBook Pro (13-inch, Early 2011)", "MacBookPro8,1"),
                new DeviceItem("MacBook Pro (17-inch, Mid 2010)", "MacBookPro6,1"),
                new DeviceItem("MacBook Pro (15-inch, Mid 2010)", "MacBookPro6,2"),
                new DeviceItem("MacBook Pro (13-inch, Mid 2010)", "MacBookPro7,1"),
                new DeviceItem("MacBook Pro (17-inch, Mid 2009)", "MacBookPro5,2"),
                new DeviceItem("MacBook Pro (15-inch, Mid 2009)", "MacBookPro5,3"),
                new DeviceItem("MacBook Pro (15-inch, 2.53GHz, Mid 2009)", "MacBookPro5,3"),
                new DeviceItem("MacBook Pro (13-inch, Mid 2009)", "MacBookPro5,5"),
                new DeviceItem("MacBook Pro (17-inch, Early 2009)", "MacBookPro5,2"),
                new DeviceItem("MacBook Pro (15-inch, Late 2008)", "MacBookPro5,1"),
                new DeviceItem("MacBook Pro (17-inch, Early 2008)", "MacBookPro4,1"),
                new DeviceItem("MacBook Pro (15-inch, Early 2008)", "MacBookPro4,1"),
                new DeviceItem("MacBook (Retina, 12-inch, 2017)", "MacBook10,1"),
                new DeviceItem("MacBook (Retina, 12-inch, Early 2016)", "MacBook9,1"),
                new DeviceItem("MacBook (Retina, 12-inch, Early 2015)", "MacBook8,1"),
                new DeviceItem("MacBook (13-inch, Mid 2010)", "MacBook7,1"),
                new DeviceItem("MacBook (13-inch, Late 2009)", "MacBook6,1"),
                new DeviceItem("MacBook (13-inch, Mid 2009)", "MacBook5,2"),
                new DeviceItem("MacBook (13-inch, Early 2009)", "MacBook5,2"),
                new DeviceItem("iMac (24-inch, M6, Four ports)", "Mac18,4"),
                new DeviceItem("iMac (24-inch, M6, Two ports)", "Mac18,3"),
                new DeviceItem("iMac (24-inch, 2024, Four ports, M4)", "Mac16,3"),
                new DeviceItem("iMac (24-inch, 2024, Two ports, M4)", "Mac16,2"),
                new DeviceItem("iMac (24-inch, 2023, Four ports, M3)", "Mac15,5"),
                new DeviceItem("iMac (24-inch, 2023, Two ports, M3)", "Mac15,4"),
                new DeviceItem("iMac (24-inch, M1, 2021, Four ports)", "iMac21,1"),
                new DeviceItem("iMac (24-inch, M1, 2021, Two ports)", "iMac21,2"),
                new DeviceItem("iMac (Retina 5K, 27-inch, 2020)", "iMac20,1, iMac20,2"),
                new DeviceItem("iMac (Retina 5K, 27-inch, 2019)", "iMac19,1"),
                new DeviceItem("iMac (Retina 4K, 21.5-inch, 2019)", "iMac19,2"),
                new DeviceItem("iMac Pro (2017)", "iMacPro1,1"),
                new DeviceItem("iMac (Retina 5K, 27-inch, 2017)", "iMac18,3"),
                new DeviceItem("iMac (Retina 4K, 21.5-inch, 2017)", "iMac18,2"),
                new DeviceItem("iMac (21.5-inch, 2017)", "iMac18,1"),
                new DeviceItem("iMac (Retina 5K, 27-inch, Late 2015)", "iMac17,1"),
                new DeviceItem("iMac (Retina 4K, 21.5-inch, Late 2015)", "iMac16,2"),
                new DeviceItem("iMac (21.5-inch, Late 2015)", "iMac16,1"),
                new DeviceItem("iMac (Retina 5K, 27-inch, Mid 2015)", "iMac15,1"),
                new DeviceItem("iMac (Retina 5K, 27-inch, Late 2014)", "iMac15,1"),
                new DeviceItem("iMac (21.5-inch, Mid 2014)", "iMac14,4"),
                new DeviceItem("iMac (27-inch, Late 2013)", "iMac14,2"),
                new DeviceItem("iMac (21.5-inch, Late 2013)", "iMac14,1"),
                new DeviceItem("iMac (27-inch, Late 2012)", "iMac13,2"),
                new DeviceItem("iMac (21.5-inch, Late 2012)", "iMac13,1"),
                new DeviceItem("iMac (27-inch, Mid 2011)", "iMac12,2"),
                new DeviceItem("iMac (21.5-inch, Mid 2011)", "iMac12,1"),
                new DeviceItem("iMac (27-inch, Mid 2010)", "iMac11,3"),
                new DeviceItem("iMac (21.5-inch, Mid 2010)", "iMac11,2"),
                new DeviceItem("iMac (27-inch, Late 2009)", "iMac10,1"),
                new DeviceItem("iMac (21.5-inch, Late 2009)", "iMac10,1"),
                new DeviceItem("iMac (24-inch, Early 2009)", "iMac9,1"),
                new DeviceItem("iMac (20-inch, Early 2009)", "iMac9,1"),
                new DeviceItem("Mac mini (M6)", "Mac18,5"),
                new DeviceItem("Mac mini (M5 Pro)", "Mac17,16"),
                new DeviceItem("Mac mini (M4, 2024)", "Mac16,10"),
                new DeviceItem("Mac mini (M4 Pro, 2024)", "Mac16,11"),
                new DeviceItem("Mac mini (2023, M2)", "Mac14,3"),
                new DeviceItem("Mac mini (2023, M2 Pro)", "Mac14,12"),
                new DeviceItem("Mac mini (M1, 2020)", "Macmini9,1"),
                new DeviceItem("Mac mini (2018)", "Macmini8,1"),
                new DeviceItem("Mac mini (Late 2014)", "Macmini7,1"),
                new DeviceItem("Mac mini (Late 2012)", "Macmini6,1, Macmini6,2"),
                new DeviceItem("Mac mini (Mid 2011)", "Macmini5,1, Macmini5,2"),
                new DeviceItem("Mac mini (Mid 2010)", "Macmini4,1"),
                new DeviceItem("Mac mini (Late 2009)", "Macmini3,1"),
                new DeviceItem("Mac mini (Early 2009)", "Macmini3,1"),
                new DeviceItem("Mac Studio (M5 Max)", "Mac17,14"),
                new DeviceItem("Mac Studio (M5 Ultra)", "Mac17,15"),
                new DeviceItem("Mac Studio (2025, M4 Max)", "Mac16,9"),
                new DeviceItem("Mac Studio (2025, M3 Ultra)", "Mac15,14"),
                new DeviceItem("Mac Studio (2023, M2 Max)", "Mac14,13"),
                new DeviceItem("Mac Studio (2023, M2 Ultra)", "Mac14,14"),
                new DeviceItem("Mac Studio (2022, M1 Max)", "Mac13,1"),
                new DeviceItem("Mac Studio (2022, M1 Ultra)", "Mac13,2"),
                new DeviceItem("Mac Pro (2023, M2 Ultra)", "Mac14,8"),
                new DeviceItem("Mac Pro (Rack, 2023, M2 Ultra)", "Mac14,8"),
                new DeviceItem("Mac Pro (2019)", "MacPro7,1"),
                new DeviceItem("Mac Pro (Rack, 2019)", "MacPro7,1"),
                new DeviceItem("Mac Pro (Late 2013)", "MacPro6,1"),
                new DeviceItem("Mac Pro (Mid 2012)", "MacPro5,1"),
                new DeviceItem("Mac Pro Server (Mid 2012)", "MacPro5,1"),
                new DeviceItem("Mac Pro (Mid 2010)", "MacPro5,1"),
                new DeviceItem("Mac Pro Server (Mid 2010)", "MacPro5,1"),
                new DeviceItem("Mac Pro (Early 2009)", "MacPro4,1")
            };
        }
        #endregion

        #region 2. UI Interaction
        private void CmbType_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (CmbType.SelectedItem is ComboBoxItem selectedTypeItem)
            {
                string categoryKey =
                    selectedTypeItem.Tag?.ToString() ?? string.Empty;

                CmbModel.ItemsSource = null;
                LblIdentifier.Text = string.Empty;

                if (_deviceDatabase.TryGetValue(categoryKey, out var devices))
                {
                    CmbModel.ItemsSource = devices;
                }
            }
        }

        private void CmbModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbModel.SelectedItem is DeviceItem selectedDevice)
            {
                LblIdentifier.Text = selectedDevice.Identifier;
            }
            else
            {
                LblIdentifier.Text = string.Empty;
            }
        }
        #endregion

        #region 3.Windowing
        private void AppWindow_Changed(Microsoft.UI.Windowing.AppWindow sender, Microsoft.UI.Windowing.AppWindowChangedEventArgs args)
        {
            if (args.DidSizeChange)
            {
                UpdateTitleBarLayout();
            }
        }

        private void UpdateTitleBarLayout()
        {
            if (CustomTitleBar?.XamlRoot == null || AppWindow == null) return;

            double scale = CustomTitleBar.XamlRoot.RasterizationScale;
            double rightInsetDip = AppWindow.TitleBar.RightInset / scale;
            double leftInsetDip = AppWindow.TitleBar.LeftInset / scale;

            CustomTitleBar.Margin = new Thickness(leftInsetDip, 0, rightInsetDip, 0);
        }
        #endregion

    }
}