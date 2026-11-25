# HA_CTK_desktop: AutoCAD-API files, rename map (2026-11-25)

Scope: the 20 `HA_CTK_desktop` files that contain `using Autodesk...`.
Reference: `HA_CTK_lisp/*.cs`, which calls the same AutoCAD APIs in readable form.

## Renamed (15): file and delegate type, same name

Each file holds one `internal delegate` with no body, so there is no logic to change.
The old names were not referenced anywhere in the repo (text search over `*.cs`, `*.xaml`,
`*.csproj`, excluding `obj/`). The renames keep the metadata tokens, so the token
resolver is unaffected. The delegate is matched to an AutoCAD call by its signature;
the exact runtime binding is not verified.

| Old file | New name | Signature | Lisp reference |
|---|---|---|---|
| AQ3WCu6mD7VnpI7OAWhE | TransactionGetObject | `DBObject (object, ObjectId, OpenMode)` | `tr.GetObject(id, OpenMode.ForRead)` (63 uses) |
| BP3IJV6mFbhNo8DDK33p | SelectionSetGetObjectIds | `ObjectId[] (object)` | `selected.Value.GetObjectIds()` (CtkCommandHandlers.cs:99) |
| c958hD6cHSt69WfXVrfA | EditorGetSelectionWithFilter | `PromptSelectionResult (object, PromptSelectionOptions, SelectionFilter)` | `document.Editor.GetSelection(options, filter)` (:97) |
| CMyiL16mCSp4JxCjFkuO | EditorGetSelectionByFilter | `PromptSelectionResult (object, SelectionFilter)` | `document.Editor.GetSelection(filter)` (:112) |
| cNsKqd6mOHqDFguQGfX7 | DatabaseGetTransactionManager | `TransactionManager (object)` | `db.TransactionManager` (CtkAdjustTest.cs:17) |
| eQ9YAN6mHbSclfBFnrFL | PromptSelectionResultGetValue | `SelectionSet (object)` | `selected.Value` (:99) |
| GhHXld651yh9XkOgoBaP | DocumentCollectionGetMdiActiveDocument | `Document (object)` | `Application.DocumentManager.MdiActiveDocument` (:46) |
| HhCMix6mlZVDxebUZRqJ | TransactionManagerStartTransaction | `Transaction (object)` | `db.TransactionManager.StartTransaction()` (:124) |
| kDRkqC6593OglGPIniLa | ApplicationGetDocumentManager | `DocumentCollection ()` | `Application.DocumentManager` (:46) |
| PlhE2b6miIYapbe0arq4 | EditorGetDouble | `PromptDoubleResult (object, PromptDoubleOptions)` | Editor prompt for a number (lisp usage to confirm before use) |
| PtFI9O65zPSusppR4kTv | EditorGetSelection | `PromptSelectionResult (object, PromptSelectionOptions)` | `Editor.GetSelection` overload |
| q1bXiD65od5Y8KrknaEV | DocumentGetDatabase | `Database (object)` | `document.Database` (:99) |
| q8SdFJ6cdJdtt3EhM4Lt | PolylineGetPoint3dAt | `Point3d (object, int)` | polyline vertex access (no lisp use found) |
| tA8Fjs65ugiQpVjjK4fn | DocumentGetEditor | `Editor (object)` | `document.Editor` (:97) |
| Ypk4Wb6cIDdpd8yuwMQ3 | PolylineGetSegmentType | `SegmentType (object, int)` | polyline segment access (no lisp use found) |

Two rows have no lisp reference (`PolylineGetPoint3dAt`, `PolylineGetSegmentType`) and
`EditorGetDouble` is only partly confirmed. Their names come from the signature alone.

## Not renamed yet (5)

- `FhvwsN6m9jRW07jb1m7Z.cs` and `FuDXFl6m6jc3YkBFU4CV.cs`: both `PromptStatus (object)`.
  Same signature, so the name cannot tell which AutoCAD getter each one wraps.
- `Iu6Fy06cDUQe93mb8nk6.cs` and `UpIgY76cNZyfE16Rrpmw.cs`: both `double (ref Vector2d)`.
  Same signature, and lisp does not use `Vector2d`.
- `uYsOKwyHXenwM5eRgQv/fYblrfy7UBSaMH4maIl.cs`: `GeneratedType_0024`, 3723 lines,
  75 obfuscated methods (rebar calculation, image, lines). Used from `ctk_common/clsFunc.cs`
  (lines 60, 68, 71). Needs a per-method review against the lisp before any rename.

## Still open

- Compile check: not run. Protocol allows a build only on the user's direct command.
- Runtime check: none. The delegates are token-bound, so a runtime test is the real proof.
- To settle the five open files, the call sites or IL binding must be read.
