---
type: "query"
date: "2026-12-14T11:53:06.311774+00:00"
question: "Use the Graphify MCP tools to analyze my Geometry solution. Identify the main classes, their dependencies, and the geometry calculation flow."
contributor: "graphify"
outcome: "useful"
source_nodes: ["GeometryPackage", "PlotPointsCommand", "GeometryPackage.InitializeAsync", "PlotPointsCommand.InitializeAsync", "PlotPointsCommand.Execute"]
---

# Q: Use the Graphify MCP tools to analyze my Geometry solution. Identify the main classes, their dependencies, and the geometry calculation flow.

## Answer

Expanded from original query via vocab: [geometry, plot, points, command, service, data, args]. The main types are GeometryPackage, an AsyncPackage registered with Visual Studio (Geometry/GeometryPackage.cs:26-29), and PlotPointsCommand (Geometry/PlotPointsCommand.cs:21). Package initialization switches to the UI thread and calls PlotPointsCommand.InitializeAsync (Geometry/GeometryPackage.cs:45-50); command initialization obtains OleMenuCommandService and registers its Execute callback (Geometry/PlotPointsCommand.cs:83-90). PlotPointsCommand depends on Visual Studio shell/menu services and AsyncPackage, plus Clipboard, Regex, invariant-culture parsing, collections/LINQ, temporary-file IO, Guid, and Process. Flow: Execute reads clipboard text; extracts each parenthesized numeric triple; keeps only the first two coordinates as x,y; groups points by input line; serializes rows and mode=lines to a temporary JSON file; then launches C:\tools\plotenv\Scripts\python.exe with C:\tools\plot.py and that JSON path (Geometry/PlotPointsCommand.cs:101-133). Thus the C# project does not show the actual geometry calculations or plotting implementation; those are delegated to that external script, which is not represented in this graph. The graph identifies the project as targeting net472 and referencing Microsoft.VisualStudio.SDK and Microsoft.VSSDK.BuildTools.

## Outcome

- Signal: useful

## Source Nodes

- GeometryPackage
- PlotPointsCommand
- GeometryPackage.InitializeAsync
- PlotPointsCommand.InitializeAsync
- PlotPointsCommand.Execute