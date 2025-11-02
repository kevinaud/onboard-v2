using System.Runtime.InteropServices;

namespace Onboard.Core.Models;

/// <summary>
/// Represents parsed command-line options.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct CommandLineOptions(bool IsWslGuestMode, bool IsDryRun, bool IsVerbose);
