[<AutoOpen>]
module Signals

open Godot
open System.Reactive.Disposables

module SignalHandler =
    type Main<'node, 'message> = {
        Trigger : 'node -> 'message -> unit
        ConsumeSub : System.IDisposable -> unit
    }

    let create consumeSub trigger = {
        Trigger = trigger
        ConsumeSub = consumeSub
    }
    
type CompositeDisposable with
    member this.CreateChild () =
        let child = IDisposable.composite ()
        this.Add child
        child.Add ^ IDisposable.create ^ fun () -> ignore ^ this.Remove child
        child

    member this.HandleSignal trigger =
        SignalHandler.create this.Add trigger 

    member this.HandleSignalOneTime trigger =
        let child = this.CreateChild ()
        SignalHandler.create child.Add ^ fun a b ->
            trigger a b
            child.Dispose()

module IDisposable =
    let handleSignalOneTime trigger =
        let child = IDisposable.composite ()
        SignalHandler.create child.Add ^ fun node message ->
            trigger node message
            child.Dispose()

type Node with
    member this.Ready'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = System.Action(fun () -> value.Trigger this ())
            this.add_Ready handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_Ready handler

type CanvasItem with
    member this.Draw'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = System.Action(fun () -> value.Trigger this ())
            this.add_Draw handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_Draw handler

type Control with
    member this.GuiInput'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = Control.GuiInputEventHandler(fun ev -> value.Trigger this ev)
            this.add_GuiInput handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_GuiInput handler

    member this.ItemRectChanged'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = System.Action(fun () -> value.Trigger this ())
            this.add_ItemRectChanged handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_ItemRectChanged handler

type BaseButton with
    member this.Pressed'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = System.Action(fun () -> value.Trigger this ())
            this.add_Pressed handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_Pressed handler
    
    member this.ButtonDown'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = System.Action(fun () -> value.Trigger this ())
            this.add_ButtonDown handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_ButtonDown handler

    member this.ButtonUp'Handler
        with set (value : SignalHandler.Main<_,_>) =
            let handler = System.Action(fun () -> value.Trigger this ())
            this.add_ButtonUp handler
            value.ConsumeSub ^ IDisposable.create ^ fun () -> this.remove_ButtonUp handler

// ---

type BaseButton with
    member this.Pressed'AsEvent (disposables : CompositeDisposable) =
        let event = Event<_>()
        let handler = System.Action(fun () -> event.Trigger ())
        this.add_Pressed handler
        disposables.Add ^ IDisposable.create ^ fun () -> this.remove_Pressed handler
        event.Publish

type BaseButton with
    member this.Pressed'AsEvent consumeSub =
        let event = Event<_>()
        let handler = System.Action(fun () -> event.Trigger ())
        this.add_Pressed handler
        consumeSub ^ IDisposable.create ^ fun () -> this.remove_Pressed handler
        event.Publish

type BaseButton with
    //member this.Pressed'PushTo consumeSub event =
    //    let handler = System.Action(fun () -> (event : _ Event).Trigger ())
    //    this.add_Pressed handler
    //    consumeSub ^ IDisposable.create ^ fun () -> this.remove_Pressed handler

    member this.Pressed'PushTo consumeSub trigger =
        let handler = System.Action(fun () -> trigger ())
        this.add_Pressed handler
        consumeSub ^ IDisposable.create ^ fun () -> this.remove_Pressed handler