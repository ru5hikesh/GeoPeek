# Graph Report - Geometry  (2026-12-14)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 41 nodes · 48 edges · 5 communities (2 shown, 3 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 1 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- GeometryPackage.InitializeAsync
- PlotPointsCommand
- GeometryPackage.cs
- Geometry

## God Nodes (most connected - your core abstractions)
1. `PlotPointsCommand` - 9 edges
2. `Geometry` - 5 edges
3. `GeometryPackage` - 3 edges
4. `Geometry` - 2 edges
5. `Instance` - 1 edges
6. `ServiceProvider` - 1 edges
7. `Microsoft.VisualStudio.SDK (18.11.1036)` - 1 edges
8. `Microsoft.VSSDK.BuildTools (18.11.1034)` - 1 edges
9. `net472` - 1 edges
10. `Microsoft.NET.Sdk` - 1 edges

## Surprising Connections (you probably didn't know these)
- `PlotPointsCommand` --references--> `AsyncPackage`  [EXTRACTED]
  Geometry/PlotPointsCommand.cs →   _Bridges community 2 → community 1_

## Import Cycles
- None detected.

## Communities (5 total, 3 thin omitted)

### Community 2 - "PlotPointsCommand"
Cohesion: 0.25
Nodes (3): PlotPointsCommand, Instance, ServiceProvider

### Community 4 - "Geometry"
Cohesion: 0.33
Nodes (5): net472, Geometry, Microsoft.VisualStudio.SDK (18.11.1036), Microsoft.VSSDK.BuildTools (18.11.1034), Microsoft.NET.Sdk

## Knowledge Gaps
- **6 isolated node(s):** `Instance`, `ServiceProvider`, `Microsoft.VisualStudio.SDK (18.11.1036)`, `Microsoft.VSSDK.BuildTools (18.11.1034)`, `net472` (+1 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 25 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **3 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PlotPointsCommand` connect `PlotPointsCommand` to `PlotPointsCommand.cs`, `GeometryPackage.InitializeAsync`?**
  _High betweenness centrality (0.403) - this node is a cross-community bridge._
- **What connects `Instance`, `ServiceProvider`, `Microsoft.VisualStudio.SDK (18.11.1036)` to the rest of the system?**
  _6 weakly-connected nodes found - possible missing edges._
- **Why does `GeometryPackage` connect `GeometryPackage.InitializeAsync` to `GeometryPackage.cs`?**
  _High betweenness centrality (0.057) - this node is a cross-community bridge._