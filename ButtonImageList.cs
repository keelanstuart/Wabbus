using System;
using System.Collections.Generic;
using System.Text;

namespace Wabbus
{
	public sealed class ButtonImageSet : IDisposable
	{
		public Button Button { get; }
		private readonly Image _baseImage;
		private readonly Dictionary<int, Image> _imgByPx = new(); // key = side length in pixels
		private readonly Dictionary<int, Image> _imgByPxGrey = new(); // key = side length in pixels

		public ButtonImageSet(Button button, Image baseImage)
		{
			Button = button ?? throw new ArgumentNullException(nameof(button));
			_baseImage = baseImage ?? throw new ArgumentNullException(nameof(baseImage));
		}

		public void ApplyImage(int targetIconPx, bool hover)
		{
			targetIconPx = Math.Max(1, targetIconPx);

			if (!_imgByPx.TryGetValue(targetIconPx, out var img))
			{
				img = Helper.CreateScaledBitmap(_baseImage, targetIconPx, targetIconPx, true);
				_imgByPx[targetIconPx] = img;
			}

			if (!_imgByPxGrey.TryGetValue(targetIconPx, out var greyimg))
			{
				greyimg = Helper.CreateDesaturatedBitmap(img);
				_imgByPxGrey[targetIconPx] = greyimg;
			}

			if (Button.Enabled)
			{
				Button.Image = img;
			}
			else
				Button.Image = greyimg;
		}

		public void ClearImage()
		{
			Button.Image = null;
		}

		public void Dispose()
		{
			// base image
			foreach (var img in _imgByPx.Values)
				img.Dispose();

			_imgByPx.Clear();

			// grey image
			foreach (var img in _imgByPxGrey.Values)
				img.Dispose();

			_imgByPxGrey.Clear();
		}
	}
}
