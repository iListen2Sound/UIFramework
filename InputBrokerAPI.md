# Input Broker API

## Pre-ramble
 
We're quickly running out of inputs for individual mods to the point that new mods are running the risk of coming into conflict with existing ones. 

UIF's Input Broker will allow modders to register interactions with a default input from the consuming mod. But crucially, allows for user customization so conflicting bindings can be changed.

A new supported preference type has been added: `UIFramework.InputManager.InputFlags` together with a new UI.

<details><summary>Available Inputs</summary>

|Usage|Steam Frame| Quest | Index |
|---|---|---|---|
LPrimary        |Dpad Down| X |-|		 
RPrimary		|A|A|-|
LSecondary		|Dpad Right|Y|-|
RSecondary		|X|B|-|
LOutside		|Dpad Left|-|-|
ROutside		|B |-|-|
LTop			|Dpad Up|-|-|
RTop			|Y|-|-|
LGrip			|Left Grip|Left Grip|-|
RGrip			|Right Grip|Right Grip|-|
LGripClick		|Left Grip (Click)|-|-|
RGripClick		|Right Grip(Click)|-|-|
LTrigger		|Left Trigger|Left Trigger|-|
RTrigger		|Right Trigger|Right Trigger|-|
LTriggerClick	|Left Trigger (Click)|-|-|
RTriggerClick	|Right Trigger (Click)|-|-|
LBumper			|Left Bumper|-|-|
RBumper			|Right Bumper|-|-|
LStick			|Left Stick |Left Stick|-|
RStick			|Right Stick|Right Stick|-|
LMenu			|View|Menu|-|
RMenu			|Menu|Meta|-|
LSystem			|Steam|-|-|
RSystem			|Steam|-|-|
</details>

## Registration

```cs
UIFramework.InputManager.Register(MelonPreferences_Category category, string name, string displayName, InputFlags flags, Action inputHandler)
```

## Event layers
Combo performed -> Combo delegate -> Preference Delegate 