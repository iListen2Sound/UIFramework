using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UIFramework.InputManager;

namespace UIFramework.UiExtensions;

internal class BindingDescriptor : IBindingDescriptor
{
	public Action Delegate { get; set; } = null;
}
