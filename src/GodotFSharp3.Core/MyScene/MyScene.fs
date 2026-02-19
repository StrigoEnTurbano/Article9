module GodotFSharp3.Core.MyScene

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

type Ready (main : Node) =
    inherit Node()

    let radius =
        main.getNode("Config/Minor")
            .GetMeta("Radius", Variant.CreateFrom 64)
            .AsInt32()
        |> float32

    let disposables = IDisposable.composite()

    let canvas : Control = main.getNode "UI/ClickCanvas"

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