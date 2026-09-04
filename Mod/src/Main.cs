using System.IO;
using System.Linq;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;
using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow;

namespace jlib
{
	public class JLib : MelonMod
	{
		public const string Version = "1.1.0";

		public static Page rootPage;
		public static Player_Health playerHealth;
		public static Camera playerCamera;

		public static bool isFusionInstalled;

		public override void OnInitializeMelon()
		{
			rootPage = Page.Root.CreatePage("Jorink", Color.red);

			Hooking.OnLevelLoaded += OnLevelLoaded;
		}

		public override void OnLateInitializeMelon()
		{
			isFusionInstalled = FindMelon("LabFusion", "Lakatrazz") != null;
		}

		// I get them once here and then use them across mods.
		private void OnLevelLoaded(LevelInfo levelInfo)
		{
			playerHealth = Player.RigManager.health.TryCast<Player_Health>();
			playerCamera = UnityEngine.Object.FindObjectOfType<Camera>();
		}

		public static ModPage Register(string name, Color color)
		{
			// Saves prefs to UserData/Jorink/<name>.cfg
			var folder = Path.Combine(MelonEnvironment.UserDataDirectory, "Jorink");
			Directory.CreateDirectory(folder);

			var category = MelonPreferences.CreateCategory(name);
			category.SetFilePath(Path.Combine(folder, name + ".cfg"));

			return new ModPage(rootPage.CreatePage(name, color), category);
		}
	}
}
