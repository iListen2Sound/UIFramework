using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.InputManager;

internal class Subscriber
{
	internal Action Delegate { get; set; } = null;

	private InputFlags _combo = InputFlags.None;
	internal InputFlags Combo
	{
		get
		{

			return _combo;
		}

		set
		{
			//Call subscribeTo before setting the combo. This way, the method still has access to the previous combo value that it needs to be unsubscribed from.
			Broker.SubscribeTo(value, this);
			_combo = value;
		}
	}
}
