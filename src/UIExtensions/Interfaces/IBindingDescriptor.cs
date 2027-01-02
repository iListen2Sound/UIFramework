using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UIFramework.InputManager;

namespace UIFramework.UiExtensions;

public interface IBindingDescriptor : IUiExtension
{
	Action Delegate { get; set; }
}