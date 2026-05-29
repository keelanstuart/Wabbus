// Wabbus "QGIS Location Capture" plugin, generated 5/21/2026 1:57:15 PM by keela

using System;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Automation;
using System.Threading;
using System.Threading.Tasks;
using Wabbus;

namespace Wabbus.UserPlugins
{
	public sealed class _bfcc37b_fe3d_4f72_b8ae_718f2bf25cf7 : Wabbus.IWabbusPlugin
	{

		// Data structure to de/serialize
		protected struct QGISMetadata
		{
			public QGISMetadata() { }

			public string Extents { get; set; } = "";
			public string Scale { get; set; } = "";
			public string Magnifier { get; set; } = "";
			public string Rotation { get; set; } = "";
		};

		// A stable GUID for this plugin.
		public System.Guid Guid => new("972d9999-97ca-48df-8ca2-c06fc1bc0bc0");

		// A human-friendly display name for this plugin.
		public string Name => "QGIS Location Capture";

		// Returns true if the plugin handles a given window, false if it does not.
		public bool CanHandleWindow(string windowTitle, System.IntPtr hwnd)
		{
			// Return true if this plugin should handle the target window.
			return windowTitle.Contains("QGIS", StringComparison.OrdinalIgnoreCase);
		}

		protected static AutomationElement? FindControlByType(AutomationElement root, ControlType t, int idx = 0, bool focusable = false)
		{
			AutomationElementCollection all;

			if (focusable)
			{
				var cond = new AndCondition(
					new PropertyCondition(AutomationElement.ControlTypeProperty, t),
					new PropertyCondition(AutomationElement.IsKeyboardFocusableProperty, true)
				);
				all = root.FindAll(TreeScope.Descendants, cond);
			}
			else
			{
				var cond = new PropertyCondition(AutomationElement.ControlTypeProperty, t);
				all = root.FindAll(TreeScope.Descendants, cond);
			}

			if (all.Count > idx)
			{
				return all[idx];
			}

			return null;
		}

		protected static AutomationElement? FindControlByNameAndType(AutomationElement root, string name, ControlType t, int idx = 0)
		{
			var cond = new PropertyCondition(AutomationElement.ControlTypeProperty, t);
			var all = root.FindAll(TreeScope.Descendants, cond);
			if (all.Count > idx)
			{
				int ct = 0;
				for (var i = 0; i < all.Count; i++)
				{
					if (all[i].Current.Name == name)
					{
						if (ct == idx)
							return all[i];

						ct++;
					}
				}
			}

			return null;
		}

		protected static string GetElementValue(AutomationElement element)
		{
			if (element.TryGetCurrentPattern(ValuePattern.Pattern, out object? patternObj))
			{
				var valuePattern = (ValuePattern)patternObj;
				return valuePattern.Current.Value ?? "";
			}

			return "";
		}

		protected static bool SetElementValue(AutomationElement element, string value)
		{
			if (!element.TryGetCurrentPattern(ValuePattern.Pattern, out object? patternObj))
				return false;

			var valuePattern = (ValuePattern)patternObj;

			if (valuePattern.Current.IsReadOnly)
				return false;

			element.SetFocus();
			valuePattern.SetValue(value);

			System.Windows.Forms.SendKeys.SendWait("{ENTER}");

			return true;
		}

		[DllImport("user32.dll")]
		protected static extern bool BlockInput(bool fBlockIt);

		[StructLayout(LayoutKind.Sequential)]
		public struct POINT
		{
			public int X;
			public int Y;
		}

		[DllImport("user32.dll", SetLastError = true)]
		protected static extern bool GetCursorPos(out POINT lpPoint);

		[DllImport("user32.dll", SetLastError = true)]
		protected static extern bool SetCursorPos(int cx, int cy);

		protected bool SwitchToCoordinates(AutomationElement root)
		{
			bool ret = false;

			// extents are not editable, so we have to switch back to coordinates
			var extentText = FindControlByNameAndType(root, "Extents", ControlType.Text);
			if (extentText != null)
			{
				var extentEdit = TreeWalker.ControlViewWalker.GetNextSibling(extentText);
				if (extentEdit != null)
				{
					var extentCheck = TreeWalker.ControlViewWalker.GetNextSibling(extentEdit);
					if (extentCheck.TryGetCurrentPattern(
						TogglePattern.Pattern,
						out object? patternObj))
					{
						var toggle = (TogglePattern)patternObj;
						toggle.Toggle();
						Thread.Sleep(100);
						ret = true;
					}
				}
			}
			
			return ret;
		}

		protected bool SwitchToExtents(AutomationElement root)
		{
			bool ret = false;

			// extents are not editable, so we have to switch back to coordinates
			var coordText = FindControlByNameAndType(root, "Coordinate", ControlType.Text);
			if (coordText != null)
			{
				var coordEdit = TreeWalker.ControlViewWalker.GetNextSibling(coordText);
				if (coordEdit != null)
				{
					var coordCheck = TreeWalker.ControlViewWalker.GetNextSibling(coordEdit);
					if (coordCheck.TryGetCurrentPattern(
						TogglePattern.Pattern,
						out object? patternObj))
					{
						var toggle = (TogglePattern)patternObj;
						toggle.Toggle();
						Thread.Sleep(100);
						ret = true;
					}
				}
			}

			return ret;
		}

		// Activates the plugin in capture mode; returns a string.
		public string CaptureMetadata(System.IntPtr hwnd)
		{
			string ret = "";
			QGISMetadata m = new();

			BlockInput(true);

			POINT curpos = new();
			GetCursorPos(out curpos);

			try
			{
				var window = AutomationElement.FromHandle(hwnd);
				if (window == null)
					throw new InvalidOperationException("Target window not found.");

				var aeRend = FindControlByType(window, ControlType.Group, 1, true);
				if (aeRend == null)
					throw new InvalidOperationException("Map pane not found.");

				int cx = (int)Math.Round((
					aeRend.Current.BoundingRectangle.Left +
					aeRend.Current.BoundingRectangle.Right) / 2.0);

				int cy = (int)Math.Round((
					aeRend.Current.BoundingRectangle.Top +
					aeRend.Current.BoundingRectangle.Bottom) / 2.0);

				SetCursorPos(cx, cy);

				var statusbar = FindControlByType(window, ControlType.StatusBar);
				if (statusbar == null)
					throw new InvalidOperationException("Status bar not found.");

				bool switched = SwitchToExtents(statusbar);

				var extentText = FindControlByNameAndType(statusbar, "Extents", ControlType.Text);
				if (extentText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(extentText);
					if (next != null)
						m.Extents = GetElementValue(next);
				}

				var scaleText = FindControlByNameAndType(statusbar, "Scale", ControlType.Text);
				if (scaleText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(scaleText);
					if (next != null)
					{
						var scaleEdit = FindControlByType(next, ControlType.Edit);
						if (scaleEdit != null)
							m.Scale = GetElementValue(scaleEdit);
					}
				}

				var magText = FindControlByNameAndType(statusbar, "Magnifier", ControlType.Text);
				if (magText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(magText);
					if (next != null)
						m.Magnifier = GetElementValue(next);
				}

				var rotText = FindControlByNameAndType(statusbar, "Rotation", ControlType.Text);
				if (rotText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(rotText);
					if (next != null)
						m.Rotation = GetElementValue(next);
				}

				if (switched)
					SwitchToCoordinates(statusbar);
			}
			finally
			{
				SetCursorPos(curpos.X, curpos.Y);

				BlockInput(false);
				ret = JsonSerializer.Serialize(m);

				Console.WriteLine($"QGIS CaptureMetadata: {ret}");
			}

			return ret;
		}

		public static bool TryParseExtent(
			string s,
			out int x1,
			out int y1,
			out int x2,
			out int y2)
		{
			x1 = y1 = x2 = y2 = 0;

			var parts = s.Split(
				new[] { ',', ':', ' ' },
				StringSplitOptions.RemoveEmptyEntries);

			if (parts.Length != 4)
				return false;

			return
				int.TryParse(parts[0], out x1) &&
				int.TryParse(parts[1], out y1) &&
				int.TryParse(parts[2], out x2) &&
				int.TryParse(parts[3], out y2);
		}

		// Activates the plugin in use mode; takes the string from a previous CaptureMetadata call. Called when the user double-clicks a row in the Report Browser window.
		public void UseMetadata(System.IntPtr hwnd, string metadata)
		{
			// Called when the user double-clicks a report associated with this plugin.
			// Use the metadata previously returned by CaptureMetadata().

			if (string.IsNullOrWhiteSpace(metadata))
				return;

			BlockInput(true);

			POINT curpos = new();
			GetCursorPos(out curpos);

			QGISMetadata? maybeMetadata = JsonSerializer.Deserialize<QGISMetadata>(metadata);
			if (!maybeMetadata.HasValue)
				return;

			QGISMetadata m = maybeMetadata.Value;
			string coord = "";

			if (!string.IsNullOrWhiteSpace(m.Extents))
			{
				if (TryParseExtent(m.Extents, out int x1, out int y1, out int x2, out int y2))
				{
					int xc = (x1 + x2) / 2;
					int yc = (y1 + y2) / 2;
					coord = $"{xc},{yc}";
				}
			}

			try
			{
				var window = AutomationElement.FromHandle(hwnd);
				if (window == null)
					throw new InvalidOperationException("Target window not found.");

				var statusbar = FindControlByType(window, ControlType.StatusBar);
				if (statusbar == null)
					throw new InvalidOperationException("Status bar not found.");

				// extents are not editable, so we have to switch back to coordinates
				bool switched = SwitchToCoordinates(statusbar);

				var aeRend = FindControlByType(window, ControlType.Group, 1, true);
				if (aeRend == null)
					throw new InvalidOperationException("Map pane not found.");

				int cx = (int)Math.Round((
					aeRend.Current.BoundingRectangle.Left +
					aeRend.Current.BoundingRectangle.Right) / 2.0);

				int cy = (int)Math.Round((
					aeRend.Current.BoundingRectangle.Top +
					aeRend.Current.BoundingRectangle.Bottom) / 2.0);

				SetCursorPos(cx, cy);

				Thread.Sleep(10);

				Console.Write("Wrote: ");

				var coordText = FindControlByNameAndType(statusbar, "Coordinate", ControlType.Text);
				if (coordText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(coordText);
					if (next != null)
					{
						SetElementValue(next, coord);
						Console.Write("coords");
					}
				}

				var scaleText = FindControlByNameAndType(statusbar, "Scale", ControlType.Text);
				if (scaleText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(scaleText);
					if (next != null)
					{
						var scaleEdit = FindControlByType(next, ControlType.Edit);
						if (scaleEdit != null)
						{
							SetElementValue(scaleEdit, m.Scale);
							Console.Write(", scale");
						}
					}
				}

				var magText = FindControlByNameAndType(statusbar, "Magnifier", ControlType.Text);
				if (magText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(magText);
					if (next != null)
					{
						SetElementValue(next, m.Magnifier);
						Console.Write(", magnifier");
					}
				}

				var rotText = FindControlByNameAndType(statusbar, "Rotation", ControlType.Text);
				if (rotText != null)
				{
					var next = TreeWalker.ControlViewWalker.GetNextSibling(rotText);
					if (next != null)
					{
						SetElementValue(next, m.Rotation);
						Console.Write(", rotation");
					}
				}
				
				Thread.Sleep(100);

				if (switched)
					SwitchToExtents(statusbar);
			}
			finally
			{
				SetCursorPos(curpos.X, curpos.Y);

				BlockInput(false);

				Console.WriteLine("");
				Console.WriteLine($"QGIS UseMetadata: {metadata}");
			}
		}

	}
}
