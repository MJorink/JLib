using System.Linq;
using MelonLoader;
using UnityEngine;
using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow;

namespace jlib
{
	public class JLib : MelonMod
	{
		public const string Version = "1.0.0";

		public static Page rootPage;
		public static Player_Health playerHealth;

		public override void OnInitializeMelon()
		{
			rootPage = Page.Root.CreatePage("Jorink", Color.red);

			Hooking.OnLevelLoaded += OnLevelLoaded;
		}

		// I TryCast it once here and then use this across mods.
		private static void OnLevelLoaded(LevelInfo levelInfo)
		{
			playerHealth = Player.RigManager.health.TryCast<Player_Health>();
		}

		public static ModPage Register(string name, Color color)
		{
			var category = MelonPreferences.CreateCategory(name);
			category.SetFilePath(name);

			return new ModPage(rootPage.CreatePage(name, color), category);
		}
	}
}
