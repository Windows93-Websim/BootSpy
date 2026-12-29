using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Text.RegularExpressions;

internal class BootSpyLauncher
{
    private static void Main(string[] args)
    {
        if (args.Length == 0 || args[0] != "--in-cmd")
        {
            string executable = Process.GetCurrentProcess().MainModule.FileName;
            ProcessStartInfo startInfo = new ProcessStartInfo(
                "cmd.exe",
                "/k \"\"" + executable + "\" --in-cmd\"");
            startInfo.UseShellExecute = true;
            Process.Start(startInfo);
            return;
        }

        Console.Title = "BootSpyWin93Ver - Safe Mode Hardware & Boot Logo Detector";
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("====================================================");
        Console.WriteLine("       BootSpyWin93Ver - Safe Mode Diagnostics      ");
        Console.WriteLine("====================================================");
        Console.ResetColor();

        string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string dataDirectory = Path.Combine(baseDirectory, "data");
        string manufacturer = "Unknown";
        string model = "Unknown";

        try
        {
            using (ManagementObjectSearcher searcher =
                new ManagementObjectSearcher("SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
            using (ManagementObjectCollection.ManagementObjectEnumerator enumerator =
                searcher.Get().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    ManagementBaseObject computer = enumerator.Current;
                    manufacturer = GetValue(computer, "Manufacturer", "Unknown");
                    model = GetValue(computer, "Model", "Unknown");
                }
            }
        }
        catch
        {
        }

        bool proton = IsProtonEnvironment(manufacturer, model);
        bool wine = !proton && IsWineEnvironment(manufacturer, model);
        if (proton)
        {
            manufacturer = "Valve";
            model = "Proton";
        }
        else if (wine)
        {
            manufacturer = "The Wine Project";
            model = "Wine";
        }

        string osDescription = Environment.OSVersion.ToString();
        try
        {
            using (ManagementObjectSearcher searcher =
                new ManagementObjectSearcher("SELECT Caption, Version FROM Win32_OperatingSystem"))
            using (ManagementObjectCollection.ManagementObjectEnumerator enumerator =
                searcher.Get().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    ManagementBaseObject operatingSystem = enumerator.Current;
                    osDescription = string.Concat(
                        GetValue(operatingSystem, "Caption", "Unknown"),
                        " (",
                        GetValue(operatingSystem, "Version", "Unknown"),
                        ")");
                }
            }
        }
        catch
        {
        }

        Console.WriteLine("[+] Manufacturer : " + manufacturer);
        Console.WriteLine("[+] Model        : " + model);
        Console.WriteLine("[+] OS Detected  : " + osDescription);
        Console.WriteLine();

        string[] checkedFiles = {
            "winload.exe", "ntoskrnl.exe", "smss.exe",
            "csrss.exe", "wininit.exe", "dwm.exe"
        };
        Console.WriteLine("[*] Safe-Mode File Check (0 EXEs executed):");
        foreach (string checkedFile in checkedFiles)
        {
            string path = Path.Combine(dataDirectory, checkedFile);
            Console.WriteLine("    -> " + checkedFile +
                (File.Exists(path) ? " [OK]" : " [MISSING]"));
        }

        string hardwareDescription = manufacturer + " " + model;
        Dictionary<string, string> brands = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "omen", "OMEN" },
            { "hp", "HP|Hewlett-Packard|Pavilion|Envy|Spectre|EliteBook|ProBook|Victus" },
            { "dell", "Dell|Alienware|XPS|Latitude|Inspiron|Precision" },
            { "lenovo", "Lenovo|ThinkPad|IdeaPad|Legion|Yoga" },
            { "asus", "ASUS|ASUSTeK|ROG|ZenBook|VivoBook|TUF" },
            { "acer", "Acer|Predator|Nitro|Aspire|Swift" },
            { "msi", "MSI|Micro-Star" },
            { "apple", "Apple|MacBook|iMac|Mac" },
            { "microsoft", "Microsoft|Surface" },
            { "samsung", "Samsung|Galaxy Book" },
            { "razer", "Razer|Blade" },
            { "gigabyte", "Gigabyte|AORUS" },
            { "toshiba", "Toshiba|Dynabook|Satellite" },
            { "sony", "Sony|VAIO" },
            { "wine", "The Wine Project|Wine Project|Wine" },
            { "proton", "Valve|Steam Deck|SteamOS|Proton" }
        };

        string matchedBrand = null;
        foreach (KeyValuePair<string, string> brand in brands)
        {
            if (Regex.IsMatch(hardwareDescription, brand.Value, RegexOptions.IgnoreCase))
            {
                matchedBrand = brand.Key;
                break;
            }
        }

        Console.WriteLine();
        if (!string.IsNullOrEmpty(osDescription) && matchedBrand != null)
        {
            string[] logoPaths = {
                Path.Combine(baseDirectory, matchedBrand + ".png"),
                Path.Combine(dataDirectory, matchedBrand + ".png"),
                Path.Combine(dataDirectory, matchedBrand + "_white.png")
            };

            string logoPath = null;
            foreach (string candidate in logoPaths)
            {
                if (File.Exists(candidate))
                {
                    logoPath = candidate;
                    break;
                }
            }

            if (logoPath != null)
            {
                string baseLogoPath = Path.Combine(baseDirectory, matchedBrand + ".png");
                if (!logoPath.Equals(baseLogoPath, StringComparison.OrdinalIgnoreCase))
                    File.Copy(logoPath, baseLogoPath, true);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[+] OS & Hardware Verified! Opening boot logo: " + baseLogoPath);
                Console.ResetColor();
                try
                {
                    ProcessStartInfo logoStartInfo = new ProcessStartInfo(baseLogoPath);
                    logoStartInfo.UseShellExecute = true;
                    Process.Start(logoStartInfo);
                }
                catch
                {
                    Console.WriteLine("[!] Logo found, but this environment could not open it.");
                }
            }
            else
            {
                Console.WriteLine("[!] Brand matched (" + matchedBrand + "), but no PNG logo was found.");
            }
        }
        else
        {
            Console.WriteLine("[!] No matching brand logo found for: " + hardwareDescription);
        }
    }

    private static string GetValue(ManagementBaseObject obj, string name, string fallback)
    {
        object value = obj[name];
        return value == null ? fallback : value.ToString().Trim();
    }

    private static bool IsWineEnvironment(string manufacturer, string model)
    {
        if (Regex.IsMatch(
            manufacturer + " " + model,
            @"The Wine Project|Wine Project|\bWine\b",
            RegexOptions.IgnoreCase))
            return true;

        string[] wineVariables = {
            "WINEPREFIX", "WINELOADER", "WINEBOOTSTRAPMODE",
            "WINEARCH", "WINEDEBUG"
        };
        foreach (string variable in wineVariables)
        {
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable)))
                return true;
        }
        return false;
    }

    private static bool IsProtonEnvironment(string manufacturer, string model)
    {
        if (Regex.IsMatch(
            manufacturer + " " + model,
            @"\bValve\b|Steam Deck|SteamOS|Proton",
            RegexOptions.IgnoreCase))
            return true;

        string[] protonVariables = {
            "STEAM_COMPAT_DATA_PATH", "STEAM_COMPAT_CLIENT_INSTALL_PATH",
            "STEAM_COMPAT_MOUNTS", "SteamGameId", "SteamAppId"
        };
        foreach (string variable in protonVariables)
        {
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable)))
                return true;
        }

        string protonDetected = Environment.GetEnvironmentVariable("PROTON");
        return !string.IsNullOrEmpty(protonDetected);
    }
}
