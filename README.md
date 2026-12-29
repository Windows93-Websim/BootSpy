# BootSpyWin93Ver

a lightweight windows hardware and boot logo detector with retro vibes

## what it does

- checks ur pc manufacturer model and windows version using wmi
- matches ur brand (hp omen dell alienware lenovo thinkpad asus rog acer predator msi surface samsung razer gigabyte toshiba sony wine proton) and opens ur transparent boot logo png
- verifies the system files inside data/ in safe mode without opening any real exes
- all popups inside data/ are dark mode so ur eyes dont burn

## code

built in c# and powershell using wmi (`Win32_ComputerSystem` and `Win32_OperatingSystem`) plus `dwmapi.dll` for dark mode popups

## how to use

1. put everything in C:\BootSpyWin93Ver
2. run BootSpyWin93Ver.exe
3. cmd will pop up show ur specs check data/ and open ur boot logo automatically

## building

Run `make build` on a Mono-equipped system. The executable is .NET/Mono compatible,
including Wine environments.
