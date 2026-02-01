namespace Celeste.Mod.BingoUI {
	public static class UnCollect {
		public static void Load() {
			On.Celeste.SaveData.RegisterHeartGem += UnGetHeart;
			On.Celeste.SaveData.RegisterCassette += UnGetCassette;
			On.Celeste.SaveData.AddStrawberry_AreaKey_EntityID_bool += UnGetStrawberry;
		}

		public static void Unload() {
			On.Celeste.SaveData.RegisterHeartGem -= UnGetHeart;
			On.Celeste.SaveData.RegisterCassette -= UnGetCassette;
			On.Celeste.SaveData.AddStrawberry_AreaKey_EntityID_bool -= UnGetStrawberry;
		}

	        private static void UnGetCassette(On.Celeste.SaveData.orig_RegisterCassette orig, SaveData self, AreaKey area) {
		        var areaModeStats = self.Areas[area.ID];
			var unget = BingoModule.Settings.UnCollect && areaModeStats.Cassette;
			orig(self, area);
			if (unget) {
				areaModeStats.Cassette = false;
			}
	        }

	        private static void UnGetHeart(On.Celeste.SaveData.orig_RegisterHeartGem orig, SaveData self, AreaKey area) {
		        var areaModeStats = self.Areas[area.ID].Modes[(int)area.Mode];
			var unget = BingoModule.Settings.UnCollect && areaModeStats.HeartGem;
			orig(self, area);
			if (unget) {
				areaModeStats.HeartGem = false;
			}
	        }

	        private static void UnGetStrawberry(On.Celeste.SaveData.orig_AddStrawberry_AreaKey_EntityID_bool orig, SaveData self, AreaKey area, EntityID strawberry, bool golden) {
		        var areaModeStats = self.Areas[area.ID].Modes[(int)area.Mode];
			var unget = BingoModule.Settings.UnCollect && areaModeStats.Strawberries.Contains(strawberry);
			orig(self, area, strawberry, golden);
			if (unget) {
				areaModeStats.Strawberries.Remove(strawberry);
				areaModeStats.TotalStrawberries--;
				self.TotalStrawberries--;
				if (golden) {
					self.TotalGoldenStrawberries--;
				}
			}
		}
	}
}
