module GodotFSharp3.Core.MyScenePrepareViaCode

open Godot
open System.Reactive.Disposables
    
type Control with
    member this.FullRect () =
        this.SetAnchorsPreset Control.LayoutPreset.FullRect
        this

    member this.Center () =
        this.SetAnchorsPreset Control.LayoutPreset.Center
        this.GrowHorizontal <- Control.GrowDirection.Both
        this.GrowVertical <- Control.GrowDirection.Both
        this

let prepare (main : Node) =
    do main.AddChild ^ FG.Node(
        Name = "Config"
        , Children'AddRange = [
            let minor = FG.Node(Name = "Minor")
            minor.SetMeta("Radius", Variant.CreateFrom 128)
            minor
        ]
    )

    do main.AddChild ^ FG.CanvasLayer(
        Name = "UI"
        , Children'AddRange = [
            FG.ColorRect(
                Name = "ClickCanvas"
                , Color = Colors.White
                , MouseFilter = Control.MouseFilterEnum.Pass
            ).FullRect()
            FG.Label(
                Text = "Кликните в произвольном месте."
                , Name = "Hint"
                , LabelSettings = FG.LabelSettings(
                    FontColor = Colors.Black
                )
            ).Center()
        ]
    )

let initWhenReady main =
    GD.whenReady main ^ fun () -> prepare main