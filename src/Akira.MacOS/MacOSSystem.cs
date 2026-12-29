using System.Buffers.Binary;
using System.Collections;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Default <see cref="IMacOSSystem"/> implementation that reads the running system.</summary>
public sealed unsafe class MacOSSystem : IMacOSSystem
{
    /// <summary>Lets only one thread read the user accounts.</summary>
    private static readonly Lock UsersLock = new();

    /// <inheritdoc />
    public string? ReadText(string path) => Files.IgnoreMissing(() => File.ReadAllText(path));

    /// <inheritdoc />
    public IReadOnlyList<string>? List(string directory) => Files.List(directory);

    /// <inheritdoc />
    public string ResolvePath(string path)
    {
        const int maximumLength = 1024;
        var resolved = stackalloc byte[maximumLength];
        return realpath(path, resolved) == null ? path : Marshal.PtrToStringUTF8((nint)resolved)!;
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, object?>? ReadPropertyList(string path) =>
        Files.ReadUserFile(path) is { } content ? CoreFoundation.ParsePropertyList(content) : null;

    /// <inheritdoc />
    public byte[]? ReadKernelValue(string name) => Kernel.Read(name);

    /// <inheritdoc />
    public (uint User, uint System, uint Idle, uint Nice)? ReadProcessorTicks() => Kernel.ReadProcessorTicks();

    /// <inheritdoc />
    public IReadOnlyList<RegistryEntry> GetRegistryEntries(string className) => Registry.Find(className);

    /// <inheritdoc />
    public RegistryEntry? GetRegistryEntry(string path) => Registry.Get(path);

    /// <inheritdoc />
    public IReadOnlyDictionary<string, double>? ReadSensors(char prefix) => Sensors.Read(prefix);

    /// <inheritdoc />
    public IReadOnlyList<ProcessInfo> GetProcesses(bool includeArguments) => Processes.Read(includeArguments);

    /// <inheritdoc />
    public IReadOnlyList<MountedFileSystem> GetMounts()
    {
        // Offsets in struct statfs, from sys/mount.h.
        const int size = 2168;
        const int doNotWait = 2; // An unreachable server would block the call.
        const uint readOnly = 0x1;
        const uint local = 0x1000;
        const uint doNotBrowse = 0x100000;

        var buffer = new byte[(Call(null, 0) + 8) * size];
        int count;
        fixed (byte* pointer = buffer)
            count = Call(pointer, buffer.Length);

        var mounts = new List<MountedFileSystem>();
        for (var i = 0; i < count; i++)
        {
            var entry = buffer.AsSpan(i * size, size);
            var flags = BinaryPrimitives.ReadUInt32LittleEndian(entry[64..]);
            var blockSize = BinaryPrimitives.ReadUInt32LittleEndian(entry);
            var isLocal = (flags & local) != 0;
            var path = Terminated(entry.Slice(88, 1024));
            mounts.Add(new MountedFileSystem(
                Encoding.UTF8.GetString(Terminated(entry.Slice(1112, 1024))),
                Encoding.UTF8.GetString(path),
                Encoding.UTF8.GetString(Terminated(entry.Slice(72, 16))))
            {
                ReadOnly = (flags & readOnly) != 0,
                Local = isLocal,
                Hidden = (flags & doNotBrowse) != 0,
                BlockSize = blockSize,
                Total = BinaryPrimitives.ReadUInt64LittleEndian(entry[8..]) * blockSize,
                Free = BinaryPrimitives.ReadUInt64LittleEndian(entry[24..]) * blockSize,
                VolumeName = isLocal ? CoreFoundation.VolumeProperty(path, "kCFURLVolumeNameKey") : null,
                VolumeId = isLocal ? CoreFoundation.VolumeProperty(path, "kCFURLVolumeUUIDStringKey") : null,
            });
        }

        return mounts;

        static int Call(byte* pointer, int length) => RuntimeInformation.ProcessArchitecture == Architecture.X64
            ? getfsstat_x64(pointer, length, doNotWait)
            : getfsstat(pointer, length, doNotWait);
    }

    /// <inheritdoc />
    public IReadOnlyList<NetworkInterfaceInfo> GetNetworkInterfaces()
    {
        var settings = NetworkSettings();
        return [.. NetworkInterface.GetAllNetworkInterfaces().Select(item =>
        {
            var address = item.GetPhysicalAddress().GetAddressBytes();
            var properties = item.GetIPProperties();
            settings.TryGetValue(item.Name, out var names);
            return new NetworkInterfaceInfo(item.Name)
            {
                DisplayName = names.DisplayName,
                Type = names.Type,
                Index = if_nametoindex(item.Name) is not 0 and var index ? index : null,
                MacAddress = address.Any(b => b != 0) ? string.Join(':', address.Select(b => b.ToString("X2", CultureInfo.InvariantCulture))) : null,
                Mtu = properties.GetIPv4Properties()?.Mtu is > 0 and var mtu ? (uint)mtu : null,
                Speed = item.Speed > 0 ? (ulong)item.Speed : null,
                Up = item.OperationalStatus == OperationalStatus.Up,
                Loopback = item.NetworkInterfaceType == NetworkInterfaceType.Loopback,
                Addresses = [.. properties.UnicastAddresses.Select(a => (a.Address, a.PrefixLength))],
                Gateways = [.. properties.GatewayAddresses.Select(g => g.Address)],
            };
        })];
    }

    /// <inheritdoc />
    public IReadOnlyList<UserInfo> GetUsers()
    {
        // The functions share one position in the list.
        lock (UsersLock)
        {
            var users = new List<UserInfo>();
            setpwent();
            for (var user = getpwent(); user != null; user = getpwent())
            {
                users.Add(new UserInfo(
                    Marshal.PtrToStringUTF8((nint)user->Name) ?? "",
                    user->UserId,
                    Marshal.PtrToStringUTF8((nint)user->FullName) ?? "",
                    Marshal.PtrToStringUTF8((nint)user->Home) ?? ""));
            }

            endpwent();
            return users;
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<DisplayInfo> GetDisplays()
    {
        uint[] ids = [];
        uint count = 0;
        for (var attempt = 0; attempt < 4; attempt++)
        {
            var status = CGGetOnlineDisplayList(0, null, out var capacity);
            if (status != 0)
                throw new IOException($"CoreGraphics display count failed ({status}).");
            if (capacity == 0)
                return [];

            // Leave room for a display connected between the two calls. A full buffer
            // may indicate truncation, so repeat rather than report an incomplete inventory.
            ids = new uint[checked(capacity + 1)];
            fixed (uint* pointer = ids)
                status = CGGetOnlineDisplayList((uint)ids.Length, pointer, out count);
            if (status != 0)
                throw new IOException($"CoreGraphics display enumeration failed ({status}).");
            if (count < ids.Length)
                break;
            if (attempt == 3)
                throw new IOException("Display topology changed during enumeration.");
        }

        var displays = new List<DisplayInfo>();
        for (var i = 0; i < count; i++)
        {
            var id = ids[i];
            var mode = CGDisplayCopyDisplayMode(id);
            try
            {
                var bounds = CGDisplayBounds(id);
                var mirror = CGDisplayMirrorsDisplay(id);
                var rotation = CGDisplayRotation(id);
                displays.Add(new DisplayInfo(
                    id, CGDisplayVendorNumber(id), CGDisplayModelNumber(id),
                    mode == 0 ? 0 : (uint)CGDisplayModeGetPixelWidth(mode),
                    mode == 0 ? 0 : (uint)CGDisplayModeGetPixelHeight(mode),
                    mode == 0 ? 0 : CGDisplayModeGetRefreshRate(mode),
                    CGDisplayIsBuiltin(id) != 0, id == CGMainDisplayID())
                {
                    Active = CGDisplayIsActive(id) != 0,
                    Mirrored = CGDisplayIsInMirrorSet(id) != 0,
                    MirrorSource = mirror == 0 ? null : mirror,
                    X = Coordinate(bounds.X),
                    Y = Coordinate(bounds.Y),
                    LogicalWidth = Dimension(bounds.Width),
                    LogicalHeight = Dimension(bounds.Height),
                    Rotation = Coordinate(rotation),
                });
            }
            finally
            {
                if (mode != 0)
                    CGDisplayModeRelease(mode);
            }
        }

        static int? Coordinate(double value) =>
            double.IsFinite(value) && value >= int.MinValue && value <= int.MaxValue ? (int)Math.Round(value) : null;

        static uint? Dimension(double value) =>
            double.IsFinite(value) && value > 0 && value <= uint.MaxValue ? (uint)Math.Round(value) : null;

        return displays;
    }

    /// <inheritdoc />
    public IReadOnlyList<AudioDeviceInfo> GetAudioDevices()
    {
        const uint systemObject = 1;
        var list = Property("dev#");
        if (AudioObjectGetPropertyDataSize(systemObject, list, 0, null, out var size) != 0)
            return [];

        var devices = new uint[size / sizeof(uint)];
        fixed (uint* buffer = devices)
        {
            if (AudioObjectGetPropertyData(systemObject, list, 0, null, ref size, buffer) != 0)
                return [];
        }

        return [.. from device in devices.Take((int)size / sizeof(uint))
                   let id = Text(device, "uid ")
                   where id is not null
                   select new AudioDeviceInfo(id, Text(device, "lnam"), Text(device, "lmak"))];

        // Names of properties are four letters in one number, here for all channels ("glob").
        static AudioProperty Property(string selector) =>
            new(BinaryPrimitives.ReadUInt32BigEndian(Encoding.ASCII.GetBytes(selector)), 0x676C6F62, 0);

        static string? Text(uint device, string selector)
        {
            nint value = 0;
            var size = (uint)sizeof(nint);
            return AudioObjectGetPropertyData(device, Property(selector), 0, null, ref size, &value) == 0
                ? CoreFoundation.Take(value) as string
                : null;
        }
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> GetEnvironment() =>
        Environment.GetEnvironmentVariables().Cast<DictionaryEntry>()
            .ToDictionary(v => (string)v.Key, v => (string?)v.Value ?? "", StringComparer.Ordinal);

    /// <summary>Reads the names that the network settings show.</summary>
    /// <returns>The names and types, by the name of the interface.</returns>
    private static Dictionary<string, (string? DisplayName, string? Type)> NetworkSettings()
    {
        var settings = new Dictionary<string, (string?, string?)>(StringComparer.Ordinal);
        var interfaces = SCNetworkInterfaceCopyAll();
        if (interfaces == 0)
            return settings;

        for (var i = 0; i < CFArrayGetCount(interfaces); i++)
        {
            var item = CFArrayGetValueAtIndex(interfaces, i);
            if (CoreFoundation.Convert(SCNetworkInterfaceGetBSDName(item)) is string name)
            {
                settings[name] = (
                    CoreFoundation.Convert(SCNetworkInterfaceGetLocalizedDisplayName(item)) as string,
                    CoreFoundation.Convert(SCNetworkInterfaceGetInterfaceType(item)) as string);
            }
        }

        CFRelease(interfaces);
        return settings;
    }

    /// <summary>Returns a text up to the zero that ends it.</summary>
    /// <param name="text">The buffer with the text.</param>
    /// <returns>The text.</returns>
    private static Span<byte> Terminated(Span<byte> text) => text.IndexOf((byte)0) is >= 0 and var end ? text[..end] : text;
}
