using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace UIFramework.InputManager;

[Flags]
internal enum InputFlags : ulong
{
	None			= 0,
	LSystem			= 1 << 0, // 1			0000000000000000000000001
	RSystem			= 1 << 1, // 2			0000000000000000000000010
	LMenu			= 1 << 2, // 4			0000000000000000000000100
	RMenu			= 1 << 3, // 8			0000000000000000000001000
	LPrimary		= 1 << 4, // 16			0000000000000000000010000
	RPrimary		= 1 << 5, // 32			0000000000000000000100000
	LSecondary		= 1 << 6, // 64			0000000000000000001000000
	RSecondary		= 1 << 7, // 128		0000000000000000010000000
	LOutside		= 1 << 8, // 256		0000000000000000100000000
	ROutside		= 1 << 9, // 512		0000000000000001000000000
	LTop			= 1 << 10, // 1024		0000000000000010000000000
	RTop			= 1 << 11, // 2048		0000000000000100000000000
	LGrip			= 1 << 12, // 4096		0000000000001000000000000
	RGrip			= 1 << 13, // 8192		0000000000010000000000000
	LGripClick		= 1 << 14, // 16384		0000000000100000000000000
	RGripClick		= 1 << 15, // 32768		0000000001000000000000000
	LTrigger		= 1 << 16, // 65536		0000000010000000000000000
	RTrigger		= 1 << 17, // 131072	0000000100000000000000000
	LTriggerClick	= 1 << 18, // 262144	0000001000000000000000000
	RTriggerClick	= 1 << 19, // 524288	0000010000000000000000000
	LBumper			= 1 << 20, // 1048576	0000100000000000000000000
	RBumper			= 1 << 21, // 2097152	0001000000000000000000000
	LStick			= 1 << 22, // 4194304	0010000000000000000000000
	RStick			= 1 << 23, // 8388608	0100000000000000000000000
	LTrackpad		= 1 << 24,
	RTrackpad		= 1 << 25,
	LGripForce		= 1 << 26,
	RGripForce		= 1 << 27,

}				
				
				
				