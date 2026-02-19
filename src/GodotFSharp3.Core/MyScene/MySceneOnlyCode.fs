module GodotFSharp3.Core.MySceneOnlyCode

open Godot
open System.Reactive.Disposables

type Minor (disposables : CompositeDisposable) as this =
    inherit Node2D()

    let color = Color.FromHsv(GD.Randf(), 0.9f, 0.95f)

    do  
        base.Name <- $"Minor #%s{color.ToHtml false}"
        disposables.Add ^ IDisposable.create this.QueueFree

    let mutable health = 1f

    do this.AddChild ^ GD.Implements._process ^ fun _ delta ->
        health <- health - float32 delta * 0.3f
        if health <= 0f then
            GD.print $"{string this.Name} -> Free"
            disposables.Dispose()
        else
            this.QueueRedraw()

    do this.Draw'Handler <- disposables.HandleSignal ^ fun _ () ->
        this.DrawCircle(Vector2.Zero, this.Radius * health, color)

    member val Radius = 32f with get, set
    
let (|LeftMouseClick|_|) (ev : InputEvent) =
    match ev with
    | :? InputEventMouseButton as ev ->
        if ev.Pressed && ev.ButtonIndex = MouseButton.Left 
        then Some ev.Position
        else None
    | _ ->
        None

type Control with
    member this.FullRect () =
        this.SetAnchorsPreset Control.LayoutPreset.FullRect
        this

    member this.Center () =
        this.SetAnchorsPreset Control.LayoutPreset.Center
        this.GrowHorizontal <- Control.GrowDirection.Both
        this.GrowVertical <- Control.GrowDirection.Both
        this

type Ready (main : Node) =
    inherit Node()

    let radius = 64f

    let disposables = IDisposable.composite()

    let canvas = FG.ColorRect(
        Name = "ClickCanvas"
        , Color = Colors.White
        , MouseFilter = Control.MouseFilterEnum.Pass
    )

    do main.AddChild ^ FG.CanvasLayer(
        Name = "UI"
        , Children'AddRange = [
            canvas.FullRect()
            FG.Label(
                Text = "Кликните в произвольном месте."
                , Name = "Hint"
                , LabelSettings = FG.LabelSettings(
                    FontColor = Colors.Black
                )
            ).Center()
        ]
    )

    //do canvas.GuiInput'Handler <- disposables.HandleSignal ^ fun _ ev ->
    do canvas.AddChild ^ GD.Implements._unhandledInput ^ fun _ ev ->
        match ev with
        | LeftMouseClick position ->
            canvas.AddChild ^ new Minor(
                disposables.CreateChild()
                , Position = position
                , Radius = radius
            )
            canvas.GetViewport().SetInputAsHandled()
        | _ ->
            ()

    do main.AddChild ^ GD.Implements._notification ^ fun _ code ->
        match int64 code with
        | Node.NotificationPredelete -> disposables.Dispose()
        | _ -> ()

let initWhenReady main =
    GD.whenReady main ^ fun () ->
        new Ready(main, Name = "Ready")
        |> main.AddChild