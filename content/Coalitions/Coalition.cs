using TC2.Base.Components;

namespace TC2.Conquest
{
	[Asset.Hjson(prefix: "coalition.", capacity_world: 8, capacity_region: 0, capacity_local: 4,
	flags_global: Asset.Flags.Auto_Entity, flags_world: Asset.Flags.Auto_Entity)]
	public interface ICoalition: IAsset2<ICoalition, ICoalition.Data>
	{
		[Flags]
		public enum Flags: uint
		{
			None = 0,

		}

		[Flags]
		public enum Tags: ulong
		{
			None = 0,

		}

		[FixedAddressValueType] public static FixedArray256<IFaction.Handle> coalition_to_faction;
		[FixedAddressValueType] public static FixedArray256<ICoalition.Handle> faction_to_coalition;

		[FixedAddressValueType] public static FixedArray256<ICompany.Handle> coalition_to_company;
		[FixedAddressValueType] public static FixedArray512<ICoalition.Handle> company_to_coalition;

		[FixedAddressValueType] public static FixedArray256<ICoalition.Handle> location_to_coalition;

		static void IAsset2<ICoalition, ICoalition.Data>.OnRefresh(ICoalition.Definition definition)
		{
			ref var data = ref definition.GetData();

			var identifier = definition.identifier;

			var h_coalition = definition.GetHandle();
			var h_faction = data.h_faction;
			var h_company = data.h_company;

			ICoalition.coalition_to_faction[(byte)h_coalition.id] = h_faction;
			ICoalition.faction_to_coalition[(byte)h_faction.id] = h_coalition;

			ICoalition.coalition_to_company[(byte)h_coalition.id] = h_company;
			ICoalition.company_to_coalition[h_company.id] = h_coalition;
		}

		public struct Data(): IName, IDescription, IIcon
		{
			[Save.Force] public required string name;
			[Save.Force] public required string name_short;
			[Save.Force] public required string name_imperial;

			[Save.NewLine]
			[Save.Force, Save.MultiLine] public string desc;
			[Save.Force, Save.MultiLine] public string goal;

			[Save.NewLine]
			[Save.MultiLine] public string lore;

			[Save.NewLine]
			[Save.Force] public required ICoalition.Flags flags;
			[Save.Force] public required ICoalition.Tags tags;
			[Save.Force] public required NPC.Connotations connotations;
			[Save.Force] public required IMap.Services services;
			[Save.Force] public required IMap.Industry industry;
			[Save.Force] public required ICompany.Authority authority;

			[Save.NewLine]
			public Ideology ideology;

			[Save.NewLine]
			[Save.Force] public required ICompany.Handle h_company;
			[Save.Force] public required IFaction.Handle h_faction;
			[Save.Force] public required ICatalogue.Handle h_catalogue;
			[Save.Force] public required ILocation.Handle h_location_headquarters;

			[Save.NewLine]
			[Save.Force] public required Color32BGRA color_a;
			[Save.Force] public required Color32BGRA color_b;
			[Save.Force] public required Color32BGRA color_gui = Color32BGRA.GUI;
			//[Save.Force] public required Color32BGRA color_gui = Color32BGRA.GUI;

			[Save.NewLine]
			[Save.Force] public required Sprite icon;

			[Save.NewLine]
			[Save.Force] public ISoundMix.Handle h_soundmix_music;
			[Save.Force] public ISoundMix.Handle h_soundmix_music_cue;

			readonly ReadOnlySpan<char> IName.GetName() => this.name;
			readonly ReadOnlySpan<char> IName.GetShortName() => this.name_short;
			readonly ReadOnlySpan<char> IDescription.GetDescription() => this.desc;
			readonly Sprite IIcon.GetIcon() => this.icon;
		}
	}

	public static partial class Coalition
	{
		[IComponent.Data(Net.SendType.Reliable, IComponent.Scope.Global)]
		public partial struct Data: IComponent
		{
			[Flags]
			public enum Flags: ushort
			{
				None = 0,
			}

			public ICoalition.Handle h_coalition;
			//public IBankAccount.Handle h_bank;
			public IBankAccount.Handle h_bank;
			public ushort unused_00;
			public Coalition.Data.Flags flags;

			//public uint unused_00;
			public uint unused_01;
			public uint unused_02;
		}

		public static ICoalition.Handle GetCoalitionHandle(this IFaction.Handle h_faction) => ICoalition.faction_to_coalition[(byte)h_faction.id];
		public static ICoalition.Handle GetCoalitionHandle(this ICompany.Handle h_company) => ICoalition.company_to_coalition[h_company.id];
		public static ICoalition.Handle GetCoalitionHandle(this ILocation.Handle h_location) => ICoalition.location_to_coalition[(byte)h_location.id];

		public static IFaction.Handle GetFactionHandle(this ICoalition.Handle h_coalition) => ICoalition.coalition_to_faction[(byte)h_coalition.id];
		public static ICompany.Handle GetCompanyHandle(this ICoalition.Handle h_coalition) => ICoalition.coalition_to_company[(byte)h_coalition.id];

		// TODO: cache this
		public static ICoalition.Handle GetCoalitionHandle(ref this Region.Data.Common region)
		{
			ref var location_data = ref region.GetLocation();
			if (location_data.IsNull()) return default;

			return location_data.h_company.GetCoalitionHandle();
		}

		// TODO: cache this
		public static ICoalition.Handle GetCoalitionHandle(ref this Region.Data region)
		{
			ref var location_data = ref region.GetLocation();
			if (location_data.IsNull()) return default;

			return location_data.h_company.GetCoalitionHandle();
		}

		//public static ICoalition.Handle GetCoalitionHandle(this ILocation.Handle h_location) => ICoalition.location_to_coalition[(byte)h_location.id];

		[ISystem.Event<ILocation.RefreshEvent>(ISystem.Mode.Single, ISystem.Scope.Global)]
		public static void OnLocationRefreshEvent(ISystem.Info.Global info, Entity ent_location, 
		[Source.Owned] ref ILocation.RefreshEvent ev,
		[Source.Owned] ref Location.Data location)
		{
			location.h_location = ev.h_asset;
			ICoalition.location_to_coalition[ev.h_asset.id] = ev.data.h_company.GetCoalitionHandle();
		}

		[ISystem.Event<ICoalition.RefreshEvent>(ISystem.Mode.Single, ISystem.Scope.Global)]
		public static void OnCoalitionRefreshEvent(ISystem.Info.Global info, ref Region.Data.Global region, Entity ent_coalition,
		[Source.Owned] ref ICoalition.RefreshEvent ev,
		[Source.Owned] ref Coalition.Data coalition,
		[Source.Owned, Optional(nullable: true)] ref Faction.Data faction,
		[Source.Owned, Optional(nullable: true)] ref Company.Data company)
		{
			//App.WriteValue((ent_coalition, coalition.h_coalition, ev.h_asset), color: App.Color.Cyan);

			coalition.h_coalition = ev.h_asset;
#if SERVER
			ref var coalition_data = ref ev.data;
			if (coalition_data.IsNotNull())
			{
				if (faction.IsNotNull())
				{
					faction.id = coalition_data.h_faction;
					faction.Sync(ent_coalition);
				}

				if (company.IsNotNull())
				{
					company.h_company = coalition_data.h_company;
					company.Sync(ent_coalition);
				}
			}
#endif
		}

		[ISystem.Update.A(ISystem.Mode.Single, ISystem.Scope.Global)]
		public static void OnUpdate(ISystem.Info.Global info, ref Region.Data.Global region, Entity ent_coalition,
		[Source.Owned] ref Coalition.Data coalition)
		{

		}

#if CLIENT
		public partial struct CoalitionGUI: IGUICommand
		{
			public Entity ent_coalition;
			public Coalition.Data coalition;

			public void Draw()
			{
				ref var coalition_data = ref this.coalition.h_coalition.GetData();
				if (coalition_data.IsNull()) return;

				var rect_canvas = GUI.GetCanvasRect();

				using (var window = GUI.Window.Standalone(identifier: "hud.coalition"u8,
				position: rect_canvas.GetPosition(pivot: new(0.50f, 1.00f), offset: new(0.00f, -(96.00f + 12.00f))),
				pivot: new(0.50f, 1.00f),
				size: new(0.00f, 0.00f),
				flags: GUI.Window.Flags.No_Appear_Focus))
				{
					if (window.show)
					{
						GUI.Title(coalition_data.GetName());
					}
				}
			}
		}

		[ISystem.LateGUI(ISystem.Mode.Single, ISystem.Scope.Global)]
		public static void OnGUI(Entity ent_coalition,
		[Source.Owned] in Coalition.Data coalition)
		{
			return;

			var gui = new Coalition.CoalitionGUI()
			{
				ent_coalition = ent_coalition,
				coalition = coalition
			};
			gui.Submit();
		}
#endif
	}
}

