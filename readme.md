Freezer is a 32-bit troll/joke program. It finds all current processes and freezes them through a function called [NtSuspendProcess](https://ntdoc.m417z.com/ntsuspendprocess). 

Although this is mostly harmless, it can cause potential data loss as the only way of rectification after the program has run is to hard reset the computer.

[If you want to download this program, click here](https://github.com/drhousep/freezer/releases)

# Compatibility
Compatible with Windows XP all the way to Windows 11 (likely compatible with Win9x)

[You must have NET 2.0 installed, which if you dont, the framework exes are in the NET folder.](https://github.com/drhousep/freezer/tree/main/NET)

# Removing the warning
You can remove the warning by creating a DWORD value (it MUST be a DWORD or else it will NOT work) titled "disablewarn" in HKCU\Software\Freezer\ and setting it to 1.

If you don't want to, there is a batch file that does it for you.

# UPDATE LOG
### 12/02/2026
* Added warning on execution (you can disable this though)
* Code now disposes the process variable after suspending a process.

### 11/30/2026
* Patched some things
