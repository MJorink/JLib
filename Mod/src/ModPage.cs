using System;
using MelonLoader;
using UnityEngine;
using BoneLib.BoneMenu;

namespace jlib
{
	// A BoneMenu page paired with a MelonPreferences category
	public class ModPage
	{
		public readonly Page page;
		public readonly MelonPreferences_Category category;

		internal ModPage(Page page, MelonPreferences_Category category)
		{
			this.page = page;
			this.category = category;
		}

		// Bool entry
		public MelonPreferences_Entry<bool> Bool(string name, bool defaultValue, Color color, Action<bool> onChange = null)
		{
			var entry = category.CreateEntry(name, defaultValue);
			page.CreateBool(name, color, entry.Value, value => Set(entry, value, onChange));
			return entry;
		}

		// Float entry
		public MelonPreferences_Entry<float> Float(string name, float defaultValue, float increment, float min, float max, Color color, Action<float> onChange = null)
		{
			var entry = category.CreateEntry(name, defaultValue);
			page.CreateFloat(name, color, entry.Value, increment, min, max, value => Set(entry, value, onChange));
			return entry;
		}

		// Int entry
		public MelonPreferences_Entry<int> Int(string name, int defaultValue, int increment, int min, int max, Color color, Action<int> onChange = null)
		{
			var entry = category.CreateEntry(name, defaultValue);
			page.CreateInt(name, color, entry.Value, increment, min, max, value => Set(entry, value, onChange));
			return entry;
		}

		// Sub-page
		public ModPage SubPage(string name, Color color) => new ModPage(page.CreatePage(name, color), category);

		// Function Entry
		public FunctionElement Function(string name, Color color, Action action) => page.CreateFunction(name, color, action);

		// Hidden preference without a menu element
		public MelonPreferences_Entry<T> Hidden<T>(string name, T defaultValue) => category.CreateEntry(name, defaultValue);

		// Write/save hidden preference
		public void Save<T>(MelonPreferences_Entry<T> entry, T value) => Set(entry, value, null);

		private void Set<T>(MelonPreferences_Entry<T> entry, T value, Action<T> onChange)
		{
			entry.Value = value;
			category.SaveToFile(false);
			onChange?.Invoke(value);
		}
	}
}
