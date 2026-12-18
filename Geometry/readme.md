# Geometry – Plot Points / Plot Lines (Visual Studio extension)

Copy coordinate triples `(x, y, z)` from the debugger or a watch window, then plot them in 2D (z is ignored) from the **Tools** menu.

- **Tools → Plot Points**: plots every `(x, y, z)` found in the clipboard as a dot.
- **Tools → Plot Lines**: each clipboard line is read as pairs of points (p0→p1, p2→p3, ...), and each pair is drawn as a segment.

## Requirements

- Visual Studio 2019/2022 with the **Visual Studio extension development** workload
- .NET Framework 4.7.2

No other dependencies or setup needed.

## Install

**From a release:** download the `.vsix` from [Releases](../../releases) and double-click it.

**From source:**

1. Clone the repo and open `Geometry.sln` in Visual Studio.
2. Build in `Release`.
3. Double-click the generated `.vsix` in `bin\Release` to install.

To debug, press F5 to launch the experimental instance.

## Usage

Point input (one point per line):

```
(540.155305465, 284.837027892, 0.000000000)
(579.590992754, 303.537833047, 0.000000000)
```

Line input (each line holds start/end pairs):

```
(307.08, 281.34, 0.0),(307.08, 245.90, 0.0),(326.77, 281.34, 0.0),(326.77, 245.90, 0.0)
```

1. Copy the text.
2. Tools → **Plot Points** or **Plot Lines**.
3. A plot window opens.

## Troubleshooting

- **Menu items missing:** run `devenv.exe /rootsuffix Exp /updateconfiguration`, or reset the experimental instance.
- **Nothing happens:** check that the clipboard contains `(x, y, z)` triples.
