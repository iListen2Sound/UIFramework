using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace UIFramework.InputManager;

/// <summary>
/// Flag enum defining inputs 
/// Annotation Definition: 
/// ShortName = [Binding Name], Name = [Binding], Prompt = [define press point if analog]
/// </summary>
[Flags]
internal enum InputFlags : ulong
{
	None			= 0,
	[Display(ShortName = "LSystem",Name = Broker.LCONTROL+ "{SystemButton}", GroupName ="None", Description ="<Keyboard>/a")]
	LSystem			= 1 << 0, // 1			000000000000000000000000
	[Display(ShortName = "RSystem", Name = Broker.RCONTROL + "{SystemButton}", GroupName = "None", Description = "<Keyboard>/s")]
	RSystem			= 1 << 1, // 2			0000000000000000000000010

	[Display(ShortName = "LMenu", Name = Broker.LCONTROL + "{MenuButton}", GroupName = "None", Description = "<Keyboard>/o")]
	LMenu			= 1 << 2, // 4			0000000000000000000000100
	[Display(ShortName = "RMenu", Name = Broker.RCONTROL + "{MenuButton}", GroupName = "None", Description = "<Keyboard>/n")]
	RMenu			= 1 << 3, // 8			0000000000000000000001000

	[Display(ShortName = "LPrimary", Name = Broker.LCONTROL + "{PrimaryButton}", GroupName = "None", Description = "<Keyboard>/e")]
	LPrimary		= 1 << 4, // 16			0000000000000000000010000
	[Display(ShortName = "RPrimary", Name = Broker.RCONTROL + "{PrimaryButton}", GroupName = "None", Description = "<Keyboard>/t")]
	RPrimary		= 1 << 5, // 32			0000000000000000000100000

	[Display(ShortName = "LSecondary", Name = Broker.LCONTROL + "{SecondaryButton}", GroupName = "None", Description = "<Keyboard>/u")]
	LSecondary		= 1 << 6, // 64			0000000000000000001000000
	[Display(ShortName = "RSecondary", Name = Broker.RCONTROL + "{SecondaryButton}", GroupName = "None", Description = "<Keyboard>/h")]
	RSecondary		= 1 << 7, // 128		0000000000000000010000000

	[Display(ShortName = "LOutside", Name = Broker.LCONTROL + "{FaceButtonOutside}", GroupName = "None", Description = "<Keyboard>/i")]
	LOutside		= 1 << 8, // 256		0000000000000000100000000
	[Display(ShortName = "ROutside", Name = Broker.RCONTROL + "{FaceButtonOutside}", GroupName = "None", Description = "<Keyboard>/d")]
	ROutside		= 1 << 9, // 512		0000000000000001000000000

	[Display(ShortName = "LTop", Name = Broker.LCONTROL + "{FaceButtonTop}", GroupName = "None", Description = "<Keyboard>/quote")]
	LTop			= 1 << 10, // 1024		0000000000000010000000000
	[Display(ShortName = "RTop", Name = Broker.RCONTROL + "{FaceButtonTop}", GroupName = "None", Description = "<Keyboard>/l")]
	RTop			= 1 << 11, // 2048		0000000000000100000000000

	[Display(ShortName = "LGrip", Name = Broker.LCONTROL + "{Grip}", GroupName = "Exclude:Index", Prompt = "analog", Description = "<Keyboard>/comma")]
	LGrip			= 1 << 12, // 4096		0000000000001000000000000
	[Display(ShortName = "RGrip", Name = Broker.RCONTROL + "{Grip}", GroupName = "Exclude:Index", Prompt = "analog", Description = "<Keyboard>/r")]
	RGrip			= 1 << 13, // 8192		0000000000010000000000000

	[Display(ShortName = "LGripClick", Name = Broker.LCONTROL + "{GripButton}", GroupName = "None", Description = "<Keyboard>/period")]
	LGripClick		= 1 << 14, // 16384		0000000000100000000000000
	[Display(ShortName = "RGripClick", Name = Broker.RCONTROL + "{GripButton}", GroupName = "None", Description = "<Keyboard>/c")]
	RGripClick		= 1 << 15, // 32768		0000000001000000000000000

	[Display(ShortName = "LTrigger", Name = Broker.LCONTROL + "{Trigger}", GroupName = "None", Prompt = "analog", Description = "<Keyboard>/p")]
	LTrigger		= 1 << 16, // 65536		0000000010000000000000000
	[Display(ShortName = "RTrigger", Name = Broker.RCONTROL + "{Trigger}", GroupName = "None", Prompt = "analog", Description = "<Keyboard>/g")]
	RTrigger		= 1 << 17, // 131072	0000000100000000000000000

	[Display(ShortName = "LTriggerClick", Name = Broker.LCONTROL + "{TriggerButton}", GroupName = "None", Description = "<Keyboard>/y")]
	LTriggerClick	= 1 << 18, // 262144	0000001000000000000000000
	[Display(ShortName = "RTriggerClick", Name = Broker.RCONTROL + "{TriggerButton}", GroupName = "None", Description = "<Keyboard>/f")]
	RTriggerClick	= 1 << 19, // 524288	0000010000000000000000000

	[Display(ShortName = "LBumper", Name = Broker.LCONTROL + "{ShoulderButton}", GroupName = "None", Description = "<Keyboard>/semicolon")]
	LBumper			= 1 << 20, // 1048576	0000100000000000000000000
	[Display(ShortName = "RBumper", Name = Broker.RCONTROL + "{ShoulderButton}", GroupName = "None", Description = "<Keyboard>/z")]
	RBumper			= 1 << 21, // 2097152	0001000000000000000000000

	[Display(ShortName = "LStick", Name = Broker.LCONTROL + "{Primary2DAxisClick}", GroupName = "None", Description = "<Keyboard>/q")]
	LStick			= 1 << 22, // 4194304	0010000000000000000000000
	[Display(ShortName = "RStick", Name = Broker.RCONTROL + "{Primary2DAxisClick}", GroupName = "None", Description = "<Keyboard>/v")]
	RStick			= 1 << 23, // 8388608	0100000000000000000000000

	[Display(ShortName = "LTrackpad", Name = Broker.LCONTROL + "{Secondary2DAxisForce}", GroupName = "None", Prompt = "analog", Description = "<Keyboard>/j")]
	LTrackpad		= 1 << 24,
	[Display(ShortName = "RTrackpad", Name = Broker.RCONTROL + "{Secondary2DAxisForce}", GroupName = "None", Prompt = "analog", Description = "<Keyboard>/w")]
	RTrackpad		= 1 << 25,

	[Display(ShortName = "LGripForce", Name = Broker.LCONTROL + "{GripForce}", GroupName = "None", Prompt = "analog", Description = "<Keyboard>/k")]
	LGripForce		= 1 << 26,
	[Display(ShortName = "RGripForce", Name = Broker.RCONTROL + "{GripForce}", GroupName = "None", Prompt = "analog", Description = "<Keyboard>/m")]
	RGripForce = 1 << 27,

}				
				
				
				