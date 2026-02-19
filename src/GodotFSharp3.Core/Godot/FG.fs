namespace Godot

type FG =
    static member ignore (node : #Node) = ()
    
    static member Node () =
        new Node()

    static member Node2D () =
        new Node2D()

    static member Control () =
        new Control()

    static member Camera2D () =
        new Camera2D()

    static member Label () =
        new Label()

    static member CanvasLayer () =
        new CanvasLayer()

    static member ColorRect () =
        new ColorRect()

    static member PanelContainer () =
        new PanelContainer()

    static member MarginContainer () =
        new MarginContainer()

    static member VBoxContainer () =
        new VBoxContainer()

    static member HBoxContainer () =
        new HBoxContainer()

    static member Button () =
        new Button()

    static member CheckButton () =
        new CheckButton()

    static member ProgressBar () =
        new ProgressBar()

    static member TextureRect () =
        new TextureRect()

    static member LabelSettings () =
        new LabelSettings()

    static member StyleBoxFlat () =
        new StyleBoxFlat()