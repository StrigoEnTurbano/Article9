module GodotFSharp3.Core.EntryPoint

open Godot

let summonFSharp node =
    match string (node : Node).Name with
    | "EntryPoint" ->
        do ()
    | "MyScene" ->
        MyScene.initWhenReady ^ node.GetParent()
    | "MyScenePrepare" ->
        MyScenePrepareViaCode.initWhenReady ^ node.GetParent()
    | "MySceneMix" ->
        let main = FG.Node2D(Parent = node)
        MyScenePrepareViaCode.initWhenReady main
        MyScene.initWhenReady main
    | "MySceneOnlyCode" ->
        MySceneOnlyCode.initWhenReady node
    | "CmdlineUserArgs" ->
        OS.GetCmdlineUserArgs()
        |> List.ofSeq
        |> function
            | "MySceneMix" :: [] ->
                MyScenePrepareViaCode.initWhenReady node
                MyScene.initWhenReady node
            | "MySceneOnlyCode" :: [] ->
                MySceneOnlyCode.initWhenReady node
            | other ->
                GD.whenReady node ^ fun () ->
                    node.AddChild ^ FG.Label(
                        Text = sprintf "Unexpected cmdline user args: %A" other
                    )
    | unexpected ->
        GD.print $"unexpected node.Name: %A{unexpected}"