.PHONY: build

build:
	mcs -langversion:latest -target:exe \
		-r:/usr/lib/mono/4.5/System.dll \
		-r:/usr/lib/mono/4.5/System.Core.dll \
		-r:/usr/lib/mono/4.5/System.Management.dll \
		-out:BootSpyWin93Ver.exe \
		src/BootSpyWin93Ver.cs
