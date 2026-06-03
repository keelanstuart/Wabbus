/*
 * Wabbus Source File
 *
 * Copyright © 2026 Keelan Stuart
 *
 * This Source Code Form is subject to the terms of the
 * Mozilla Public License, v. 2.0. If a copy of the MPL
 * was not distributed with this file, You can obtain one at
 * https://mozilla.org/MPL/2.0/
 *
 * The Wabbus name, logo, artwork, and branding are
 * Copyright © 2026 Keelan Stuart. All rights reserved.
 */

using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace Wabbus
{
	public sealed class ButtonImageSet : IDisposable
	{
		public Button Button { get; }
		private readonly Image _baseImage;
		private readonly Dictionary<int, Image> _imgByPx = new(); // key = side length in pixels
		private readonly Dictionary<int, Image> _imgByPxGrey = new(); // key = side length in pixels
		private readonly Dictionary<int, Image> _imgByPxGreen = new(); // key = side length in pixels
		private readonly Dictionary<int, Image> _imgByPxRed = new(); // key = side length in pixels

		public enum ColorMode
		{
			Normal = 0,
			Green,
			Red
		}

		public ButtonImageSet(Button button, Image baseImage)
		{
			Button = button ?? throw new ArgumentNullException(nameof(button));
			_baseImage = baseImage ?? throw new ArgumentNullException(nameof(baseImage));
		}

		public void ApplyImage(int targetIconPx, ColorMode m)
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

			if (!_imgByPxGreen.TryGetValue(targetIconPx, out var greenimg))
			{
				greenimg = Helper.CreateDesaturatedBitmap(img, 0.8f, 2.0f, 0.8f);
				_imgByPxGreen[targetIconPx] = greenimg;
			}

			if (!_imgByPxRed.TryGetValue(targetIconPx, out var redimg))
			{
				redimg = Helper.CreateDesaturatedBitmap(img, 2.0f, 1.5f, 0.8f);
				_imgByPxRed[targetIconPx] = redimg;
			}

			if (Button.Enabled)
			{
				switch (m)
				{
					case ColorMode.Normal:
						Button.Image = img;
						break;

					case ColorMode.Green:
						Button.Image = greenimg;
						break;

					case ColorMode.Red:
						Button.Image = redimg;
						break;
				}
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

			// green image
			foreach (var img in _imgByPxGreen.Values)
				img.Dispose();
			_imgByPxGreen.Clear();

			// red image
			foreach (var img in _imgByPxRed.Values)
				img.Dispose();
			_imgByPxRed.Clear();
		}
	}
}
