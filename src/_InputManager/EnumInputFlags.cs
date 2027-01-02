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
/// ShortName = [Binding Name], Description = [Binding], Prompt = [define press point if analog]
/// </summary>
[Flags]
internal enum InputFlags : ulong
{
	None			= 0,
	[Display(ShortName = "LSystem",Description = Broker.LCONTROL+ "{SystemButton}", GroupName ="None")]
	LSystem			= 1 << 0, // 1			000000000000000000000000
	[Display(ShortName = "RSystem", Description = Broker.RCONTROL + "{SystemButton}", GroupName = "None")]
	RSystem			= 1 << 1, // 2			0000000000000000000000010

	[Display(ShortName = "LMenu", Description = Broker.LCONTROL + "{MenuButton}", GroupName = "None")]
	LMenu			= 1 << 2, // 4			0000000000000000000000100
	[Display(ShortName = "RMenu", Description = Broker.RCONTROL + "{MenuButton}", GroupName = "None")]
	RMenu			= 1 << 3, // 8			0000000000000000000001000

	[Display(ShortName = "LPrimary", Description = Broker.LCONTROL + "{PrimaryButton}", GroupName = "None")]
	LPrimary		= 1 << 4, // 16			0000000000000000000010000
	[Display(ShortName = "RPrimary", Description = Broker.RCONTROL + "{PrimaryButton}", GroupName = "None")]
	RPrimary		= 1 << 5, // 32			0000000000000000000100000

	[Display(ShortName = "LSecondary", Description = Broker.LCONTROL + "{SecondaryButton}", GroupName = "None")]
	LSecondary		= 1 << 6, // 64			0000000000000000001000000
	[Display(ShortName = "RSecondary", Description = Broker.RCONTROL + "{SecondaryButton}", GroupName = "None")]
	RSecondary		= 1 << 7, // 128		0000000000000000010000000

	[Display(ShortName = "LOutside", Description = Broker.LCONTROL + "{FaceButtonOutside}", GroupName = "None")]
	LOutside		= 1 << 8, // 256		0000000000000000100000000
	[Display(ShortName = "ROutside", Description = Broker.RCONTROL + "{FaceButtonOutside}", GroupName = "None")]
	ROutside		= 1 << 9, // 512		0000000000000001000000000

	[Display(ShortName = "LTop", Description = Broker.LCONTROL + "{FaceButtonTop}", GroupName = "None")]
	LTop			= 1 << 10, // 1024		0000000000000010000000000
	[Display(ShortName = "RTop", Description = Broker.RCONTROL + "{FaceButtonTop}", GroupName = "None")]
	RTop			= 1 << 11, // 2048		0000000000000100000000000

	[Display(ShortName = "LGrip", Description = Broker.LCONTROL + "{Grip}", GroupName = "Exclude:Index", Prompt = "analog")]
	LGrip			= 1 << 12, // 4096		0000000000001000000000000
	[Display(ShortName = "RGrip", Description = Broker.RCONTROL + "{Grip}", GroupName = "Exclude:Index", Prompt = "analog")]
	RGrip			= 1 << 13, // 8192		0000000000010000000000000

	[Display(ShortName = "LGripClick", Description = Broker.LCONTROL + "{GripButton}", GroupName = "None")]
	LGripClick		= 1 << 14, // 16384		0000000000100000000000000
	[Display(ShortName = "RGripClick", Description = Broker.RCONTROL + "{GripButton}", GroupName = "None")]
	RGripClick		= 1 << 15, // 32768		0000000001000000000000000

	[Display(ShortName = "LTrigger", Description = Broker.LCONTROL + "{Trigger}", GroupName = "None", Prompt = "analog")]
	LTrigger		= 1 << 16, // 65536		0000000010000000000000000
	[Display(ShortName = "RTrigger", Description = Broker.RCONTROL + "{Trigger}", GroupName = "None", Prompt = "analog")]
	RTrigger		= 1 << 17, // 131072	0000000100000000000000000

	[Display(ShortName = "LTriggerClick", Description = Broker.LCONTROL + "{TriggerButton}", GroupName = "None")]
	LTriggerClick	= 1 << 18, // 262144	0000001000000000000000000
	[Display(ShortName = "RTriggerClick", Description = Broker.RCONTROL + "{TriggerButton}", GroupName = "None")]
	RTriggerClick	= 1 << 19, // 524288	0000010000000000000000000

	[Display(ShortName = "LBumper", Description = Broker.LCONTROL + "{ShoulderButton}", GroupName = "None")]
	LBumper			= 1 << 20, // 1048576	0000100000000000000000000
	[Display(ShortName = "RBumper", Description = Broker.RCONTROL + "{ShoulderButton}", GroupName = "None")]
	RBumper			= 1 << 21, // 2097152	0001000000000000000000000

	[Display(ShortName = "LStick", Description = Broker.LCONTROL + "{Primary2DAxisClick}", GroupName = "None")]
	LStick			= 1 << 22, // 4194304	0010000000000000000000000
	[Display(ShortName = "RStick", Description = Broker.RCONTROL + "{Primary2DAxisClick}", GroupName = "None")]
	RStick			= 1 << 23, // 8388608	0100000000000000000000000

	[Display(ShortName = "LTrackpad", Description = Broker.LCONTROL + "{Secondary2DAxisForce}", GroupName = "None", Prompt = "analog")]
	LTrackpad		= 1 << 24,
	[Display(ShortName = "RTrackpad", Description = Broker.RCONTROL + "{Secondary2DAxisForce}", GroupName = "None", Prompt = "analog")]
	RTrackpad		= 1 << 25,

	[Display(ShortName = "LGripForce", Description = Broker.LCONTROL + "{GripForce}", GroupName = "None", Prompt = "analog")]
	LGripForce		= 1 << 26,
	[Display(ShortName = "RGripForce", Description = Broker.RCONTROL + "{GripForce}", GroupName = "None", Prompt = "analog")]
	RGripForce = 1 << 27,

}				
				
				
				