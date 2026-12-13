using TC2.Base;
using TC2.Base.Components;
using System.Numerics.Tensors;

namespace TC2.Conquest
{
	public static partial class Phone
	{
		[Flags]
		public enum Flags: uint
		{
			None = 0u,

			No_GUI = 1u << 0,
		}

		[IComponent.Data(Net.SendType.Unreliable, IComponent.Scope.Region | IComponent.Scope.Global)]
		public partial struct Data(): IComponent
		{
			public Phone.Flags flags;
			public ICoalition.Handle h_coalition;
			public ushort unused_00;

			[Save.NewLine]
			public float range_send;
			public float range_recv;

			[Save.NewLine]
			public ISoundMix.Handle h_soundmix_transfer;

			[Save.NewLine]
			public float transfer_speed;
			[Asset.Ignore] public float transfer_progress;

			[Save.NewLine]
			[Asset.Ignore] public Entity ent_home;
			[Asset.Ignore] public Entity ent_zeppelin;
			[Asset.Ignore] public Entity ent_target;
			[Asset.Ignore] public Vec2f target_pos_a;
			[Asset.Ignore] public Vec2f target_pos_b;


		}

		public struct ActionRPC: Net.IRPC<Phone.Data>
		{
			public enum Type: uint
			{
				Undefined = 0,

				Airstrike,

				Skyhook_Deploy,
				Skyhook_Retract,
				Skyhook_Grab,
				Skyhook_Drop,

				Move,

				Link
			}

			public ActionRPC.Type type;
			public Entity? ent_target;
			public Vec2f? pos_target_a;
			public Vec2f? pos_target_b;

			public float? arg_00;

#if SERVER
			public void Invoke(Net.IRPC.Context rpc, ref Phone.Data data)
			{
				ref var region_common = ref rpc.GetRegionCommon();

				var sync = false;
				//sync |= data.flags.TrySetFlagMasked(this.flags, mask: Flags.Skyhook_Deployed | Flags.Airstrike_Pending);

				switch (this.type)
				{
					case Type.Airstrike:
					{
						//sync |= data.flags.TryAddFlag(Flags.Airstrike_Pending);
						//if (data.pos_airstrike.TrySet(this.pos_target).RelayTo(ref sync))
						//{
						//	data.t_airstrike_start = region_common.GetWorldTime() + 3.00f;
						//	data.t_airstrike_end = data.t_airstrike_start + 0.50f;
						//}
					}
					break;

					case Type.Skyhook_Deploy:
					{
						//data.ent_target_cargo = default;
						//data.pos_skyhook_target = default;
						//data.flags.AddFlag(Flags.Skyhook_Deployed);
						//sync = true;
					}
					break;

					case Type.Skyhook_Retract:
					{
						//data.ent_target_cargo = default;
						//data.pos_skyhook_target = default;
						//data.flags.RemoveFlag(Flags.Skyhook_Deployed);
						//sync = true;
					}
					break;

					case Type.Skyhook_Grab:
					{
						//sync |= data.flags.TryAddFlag(Flags.Skyhook_Toggle);
					}
					break;

					//case Type.Skyhook_Pos:
					//{
					//	data.flags.AddFlag(Flags.Skyhook_Deployed);
					//	sync |= data.pos_skyhook_target.TrySet(this.pos_target);
					//	sync = true;
					//}
					//break;

					//case Type.Move:
					//{
					//	if (data.pos_move.TrySet(this.pos_target))
					//	{
					//		data.flags.RemoveFlag(Flags.Docked | Flags.Landing);
					//		data.ent_target_dock = default;
					//		data.ent_target_cargo = default;
					//		sync = true;
					//	}
					//}
					//break;

					case Type.Link:
					{
						//if (this.ent_target.TryGetValue(out var ent_target_v))
						//{
						//	if (ent_target_v.IsSameRegion(rpc.entity) && ent_target_v.IsAlive())
						//	{
						//		ref var zeppelin = ref ent_target_v.GetComponent<Zeppelin.Data>();
						//	}
						//}
					}
					break;
				}

				if (sync)
				{
					rpc.Sync(ref data);
				}
			}
#endif
		}

		[ISystem.Update.B(ISystem.Mode.Single, ISystem.Scope.Region)]
		public static void OnUpdate(ISystem.Info info, ref Region.Data region, Entity entity,
		[Source.Owned] ref Phone.Data phone, [Source.Owned] ref Control.Data control,
		[Source.Owned] ref Transform.Data transform, [Source.Owned] ref Body.Data body,
		[Source.Owned] in Faction.Data faction)
		{

		}

#if CLIENT
		[Region.Local] public static Vector2 edit_pos_picker;
		[Region.Local] public static Entity edit_ent_picker;

		public static void DrawZeppelinActions(ref Region.Data.Common region_common, ICoalition.Handle h_coalition, Entity ent_phone, Entity ent_dock = default)
		{
			using (var group = GUI.Group.New(size: GUI.Rm))
			{
				ref var region = ref region_common.AsRegion();

				var ent_zeppelin = h_coalition.GetRegionEntity(region_common.GetID());
				var is_zeppelin_alive = ent_zeppelin.IsAlive();

				ref var zeppelin = ref Zeppelin.Data.Null;
				ref var zeppelin_transform = ref Transform.Data.Null;
				if (is_zeppelin_alive)
				{
					zeppelin = ref ent_zeppelin.GetComponent<Zeppelin.Data>();
					zeppelin_transform = ref ent_zeppelin.GetTransform();
				}

				//if (GUI.DrawButton("Summon"u8, size: new(80, 40)))
				//{
				//	var rpc = new Depot.DEV_SummonZeppelinRPC
				//	{
				//		h_coalition = h_coalition
				//	};
				//	rpc.Send(this.ent_depot);
				//}

				//GUI.SameLine();

				using (var group_top = GUI.Group.New(size: new(GUI.RmX, 32)))
				{
					group_top.DrawBackground(GUI.tex_window_sidebar);
					GUI.TitleCentered(ent_zeppelin.GetName(), size: 24, pivot: new(0.00f, 0.50f), offset: new(6, 0));
				}

				GUI.SeparatorThick();

				if (GUI.DrawButton("Dock"u8, size: new(80, 40), error: !is_zeppelin_alive || !ent_dock.IsAlive()))
				{
					var rpc = new Zeppelin.DEV_DockRPC
					{
						ent_dock = ent_dock,
						//pos_target = transform.position
					};
					rpc.Send(ent_zeppelin);
				}

				GUI.SameLine();

				if (GUI.DrawButton("Toggle Control"u8, size: new(140, 40), error: !is_zeppelin_alive))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Control,
					};
					rpc.Send(ent_zeppelin);
				}

				//GUI.NewLine();

				//if (GUI.Checkbox("Skyhook"u8, size: new(80, 40)))
				if (GUI.DrawButton("Deploy"u8, size: new(80, 40), error: !is_zeppelin_alive))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Skyhook_Deploy,
					};
					rpc.Send(ent_zeppelin);
				}

				GUI.SameLine();

				//if (GUI.Checkbox("Skyhook"u8, size: new(80, 40)))
				if (GUI.DrawButton("Retract"u8, size: new(80, 40), error: !is_zeppelin_alive))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Skyhook_Retract,
					};
					rpc.Send(ent_zeppelin);
				}

				GUI.SameLine();

				//if (GUI.Checkbox("Skyhook"u8, size: new(80, 40)))
				if (GUI.DrawButton("Grab"u8, size: new(58, 40), error: !is_zeppelin_alive))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Skyhook_Grab,
					};
					rpc.Send(ent_zeppelin);
				}

				GUI.SameLine();

				if (GUI.EntityPicker("edit.skyhook.target"u8, "Skyhook Target"u8, size: new(GUI.RmX - 40, 40),
				region_id: region_common.GetID(), entity: ref edit_ent_picker,
				layer_require: Physics.Layer.Holdable | Physics.Layer.Dynamic,
				layer_exclude: Physics.Layer.World | Physics.Layer.Static | Physics.Layer.Fire | Physics.Layer.Liquid | Physics.Layer.Water | Physics.Layer.Ignore_Hover,
				enabled: is_zeppelin_alive))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Skyhook_Target,
						ent_target = edit_ent_picker
					};
					rpc.Send(ent_zeppelin);

					edit_ent_picker = default;
				}

				GUI.SeparatorThick();

				var bb_zeppelin_move = AABB.Default;
				var bb_terrain = AABB.Default;

				if (region.IsNotNull())
				{
					bb_terrain = region.GetTerrainRect();
				}

				if (zeppelin.IsNotNull() && zeppelin_transform.IsNotNull())
				{
					var zeppelin_base_offset_y = zeppelin.offset_bay.y;

					bb_zeppelin_move = bb_terrain;
					bb_zeppelin_move.top = -16 - zeppelin_base_offset_y;
					bb_zeppelin_move.bottom = -zeppelin_base_offset_y;

					//GUI.DrawRect(region_common.WorldToCanvas(bb_zeppelin_move), color: GUI.font_color_blue_b.WithAlpha(64));
				}

				if (GUI.Picker("edit.move"u8, "Move Zeppelin"u8, size: new(48),
				ref edit_pos_picker, min: bb_zeppelin_move.a, bb_zeppelin_move.b,
				entity: ent_zeppelin, sensitivity: 1.00f, absolute: true, enabled: is_zeppelin_alive, continuous: false, color: GUI.font_color_blue_b))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Move,
						pos_target = edit_pos_picker
					};
					rpc.Send(ent_zeppelin);

					edit_pos_picker = default;
				}

				GUI.SameLine();

				var bb_skyhook = AABB.Default;
				if (zeppelin.IsNotNull() && zeppelin_transform.IsNotNull())
				{
					var wpos_crane_a = zeppelin_transform.LocalToWorld(zeppelin.offset_skyhook_crane_a);
					var wpos_crane_b = zeppelin_transform.LocalToWorld(zeppelin.offset_skyhook_crane_b);

					bb_skyhook = new AABB(wpos_crane_a.AddY(2), wpos_crane_b.AddY(80));

					if (region.IsNotNull())
					{
						region.TryGridCast(bb_skyhook.a, (bb_skyhook.b - bb_skyhook.a).GetNormalized(out var bb_diagonal_len), out var wpos_crane_b_hit, max_dist: bb_diagonal_len, allow_inside: true);
						bb_skyhook.bottom = wpos_crane_b_hit.Y;
					}

					//GUI.DrawRect(region_common.WorldToCanvas(bb_skyhook), color: GUI.font_color_yellow_b.WithAlpha(64));
				}

				if (GUI.Picker("edit.skyhook.pos"u8, "Move Skyhook"u8, size: new(48),
				ref edit_pos_picker, min: bb_skyhook.a, max: bb_skyhook.b,
				entity: ent_phone, sensitivity: 1.00f, absolute: true, enabled: is_zeppelin_alive, continuous: false, color: GUI.font_color_yellow_b))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Skyhook_Pos,
						pos_target = edit_pos_picker
					};
					rpc.Send(ent_zeppelin);

					edit_pos_picker = default;
				}

				GUI.SameLine();

				if (GUI.Picker("edit.airstrike"u8, "Air Strike"u8, size: new(48),
				ref edit_pos_picker, min: bb_terrain.a, max: bb_terrain.b,
				entity: ent_phone, sensitivity: 1.00f, absolute: true, enabled: is_zeppelin_alive, continuous: false, color: GUI.font_color_red_b))
				{
					var rpc = new Zeppelin.ActionRPC
					{
						type = Zeppelin.ActionRPC.Type.Airstrike,
						pos_target = edit_pos_picker
					};
					rpc.Send(ent_zeppelin);

					edit_pos_picker = default;
				}

				GUI.SeparatorThick();

				using (var group_info = GUI.Group.New(size: GUI.Rm, padding: new(6)))
				{
					if (zeppelin.IsNotNull())
					{
						GUI.LabelShaded("State"u8, zeppelin.flags.GetEnumName(), width: GUI.RmX);
						GUI.LabelShaded("Combat"u8, zeppelin.combat_flags.GetEnumName(), width: GUI.RmX);

						GUI.NewLine(4);
						GUI.LabelShaded("Target Distance"u8, zeppelin.dist_target, format: "0.00' m'", width: GUI.RmX);

						GUI.NewLine(4);
						GUI.LabelShaded("Target (Skyhook)"u8, zeppelin.ent_target_cargo.GetName(), width: GUI.RmX);
						GUI.LabelShaded("Position (Skyhook)"u8, zeppelin.pos_skyhook, width: GUI.RmX);
						GUI.LabelShaded("Position (Skyhook Target)"u8, zeppelin.pos_skyhook_target, width: GUI.RmX);

						if (false)
						{
							var time = App.GetCurrentTime();
							ref var random = ref region_common.GetRandom();


							var rot = (time * 3);
							var pos_noise = random.NextUnitVector2Extra(0.01f, 0.04f); // new Vec2f(Maths.Perlin(time, time * 0.50f, 4), Maths.Perlin(time * 3, time * 0.10f, 4)); // random.NextUnitVector2Extra(0.00f, 0.15f);
							var color = new Color32BGRA(0xff_f0_10_1f);
							var cpos_airstrike = region_common.WorldToCanvas(zeppelin.pos_airstrike + pos_noise);

							GUI.DrawSprite2(sprite: new Sprite("ui.hologram.atlas.00", 24, 24),
								rect: AABB.Centered(cpos_airstrike + random.NextUnitVector2Extra(0.51f, 4.04f),
								size: new Vec2f(4 * region_common.GetWorldToCanvasScale()) * random.NextVector2Range(0.99f, 1.11f)),
								layer: GUI.Layer.Background, color: color.WithAlpha(random.NextByteRange(2, 150)), rotation: rot + random.NextFloat(0.08f));

							GUI.DrawSprite2(sprite: new Sprite("ui.hologram.atlas.00", 24, 24),
								rect: AABB.Centered(cpos_airstrike + random.NextUnitVector2Extra(0.01f, 2.25f),
								size: new Vec2f(4 * region_common.GetWorldToCanvasScale()) * random.NextVector2Range(0.99f, 1.21f)),
								layer: GUI.Layer.Background, color: color.WithAlpha(random.NextByteRange(8, 75)), rotation: rot + random.NextFloat(0.08f));

							GUI.DrawSprite2(sprite: new Sprite("ui.hologram.atlas.00", 24, 24),
								rect: AABB.Centered(cpos_airstrike + random.NextUnitVector2Extra(0.01f, 1.25f),
								size: new Vec2f(4 * region_common.GetWorldToCanvasScale()) * random.NextVector2Range(0.99f, 1.21f)),
								layer: GUI.Layer.Background, color: color.WithAlpha(random.NextByteRange(24, 20)), rotation: rot + random.NextFloat(0.48f));
						}

						//GUI.Title(zeppelin.)
					}
				}
			}
		}

		public partial struct PhoneGUI: IGUICommand
		{
			public Entity ent_phone;
			public Phone.Data phone;
			public Transform.Data transform;

			public void Draw()
			{
				using (var window = GUI.Window.Interaction("Radiophone"u8, this.ent_phone))
				{
					this.StoreCurrentWindowTypeID(order: 6);
					if (window.show)
					{
						ref var region_common = ref this.ent_phone.GetRegionCommon();
						Phone.DrawZeppelinActions(region_common: ref region_common, h_coalition: this.phone.h_coalition, ent_phone: this.ent_phone);
					}
				}
			}
		}

		[ISystem.GUI(ISystem.Mode.Single, ISystem.Scope.Region)]
		public static void OnGUI([Source.Owned] in Interactable.Data interactable,
		Entity ent_phone, [Source.Owned] in Phone.Data phone, [Source.Owned] in Transform.Data transform)
		{
			if (phone.flags.HasAny(Flags.No_GUI)) return;

			if (interactable.IsActive())
			{
				var gui = new PhoneGUI()
				{
					ent_phone = ent_phone,
					phone = phone,
					transform = transform,
				};
				gui.Submit();
			}
		}
#endif
	}

	// TODO: make market stuff separate from the Depot
	public static partial class Depot
	{
		public ref struct FetchDepots
		{
			[Flags]
			public enum Flags: byte
			{
				None = 0,
			}

			public enum SearchType: byte
			{
				Nearest = 0,

				Left,
				Right
			}

			public IFaction.Handle h_faction;
			public ICoalition.Handle h_coalition;

			public required float max_distance;
			public required Vec2f world_position;
			//public required uint max_count = (uint)Constants.Characters.character_count_max;

			public required SpanList<Entity> results;

			//public IFaction.Handle h_faction;


			//public FetchNearestSpawnArgs.SearchType search_type;
			//public FetchNearestSpawnArgs.Flags flags;

			//public SpawnInfo spawn_info;

			[ISystem.Manual(ISystem.Mode.Single, ISystem.Scope.Region | ISystem.Scope.Global)]
			public static void System(ISystem.Info.Common info, [ISystem.Parameter] ref FetchDepots args,
			[Source.Owned] in Depot.Data depot, Entity ent_depot,
			[Source.Owned] in Transform.Data transform,
			[Source.Owned, Optional] in Faction.Data faction)
			{
				if (args.IsNotNull())
				{
					if (faction.id.IsAccessible(args.h_faction) && transform.position.IsInDistance(args.world_position, args.max_distance))
					{
						if (!args.results.TryAdd(ent_depot)) info.SetInterrupted(ent_depot);
					}
				}
				else
				{
					//info.SetInterrupted(entity);
				}
			}
		}

		public static float GetUnitBuyPrice(ref readonly this Depot.Data depot, in Shipment.Item item)
		{
			var unit_market_price = item.GetUnitMarketPrice();
			return unit_market_price;
		}

		public static float GetUnitSellPrice(ref readonly this Depot.Data depot, in Shipment.Item item)
		{
			var unit_market_price = item.GetUnitMarketPrice();
			var t = Maths.InvLerp01(item.max * depot.low_price_threshold, item.max, item.quantity);
			var t_pow = Maths.Pow(t, depot.low_price_falloff);

			var ret = Maths.Lerp(unit_market_price, unit_market_price * depot.low_price_multiplier, t_pow);
			return ret;
		}

		public static (long total_cost, long total_cost_max) GetTotalStockpileCost(IStockpile.Handle h_stockpile)
		{
			var total_cost = 0.00;
			var total_cost_max = 0.00;

			ref var stockpile_data = ref h_stockpile.GetData();
			if (stockpile_data.IsNotNull())
			{
				var span_items = stockpile_data.items.AsSpan();
				for (var i = 0; i < span_items.Length; i++)
				{
					ref var item = ref span_items[i];
					if (!item.header) continue;

					if (item.flags.HasAny(Shipment.Item.Flags.Trade))
					{
						var unit_price = item.GetUnitMarketPrice();
						total_cost += item.quantity * unit_price;
						total_cost_max += item.max * unit_price;
					}
				}
			}

			return ((long)total_cost, (long)total_cost_max);
		}


		[WIP]
		public struct StockAvailability
		{
			public float score;
			public float score_supply;
			public float score_demand;
			public float unused_00;

			public float score_industry;
			public float score_economy;

			[Obsolete] public float amount_base;
			[Obsolete] public float amount_max;
			public float unused_01;
			public float unused_02;
		}

		[WIP]
		public static StockAvailability CalculateStockAvailability(ref readonly this Depot.Data depot, ref IMaterial.Data material, ref ILocation.Data location)
		{
			var ret = new StockAvailability();

			if (material.IsNotNull() && location.IsNotNull())
			{
				ref var commodity = ref material.commodity.GetRefOrNull();
				if (commodity.IsNotNull())
				{
					//var score_mult = 1.00f;

					//ret.score_supply += commodity.buildings_produce.GetCount(location.buildings, location.statistics.industrialization + location.statistics.economy);
					//ret.score_demand += commodity.buildings_consume.GetCount(location.buildings, location.statistics.growth * location.statistics.economy);

					//ret.score_supply += commodity.categories.GetCount(location.goods_produced, location.statistics.industrialization);
					//ret.score_supply += commodity.categories.GetCount(location.goods_demanded, location.statistics.economy);

					//ret.score_supply += location.industry_primary.GetCount(commodity.industries_produce);
					//ret.score_supply += location.industry.GetCount(commodity.industries_produce);

					//ret.score_demand += location.goods_demanded.GetCount(commodity.categories);



					//ret.score = ret.score_supply - ret.score_demand;
				}
			}

			return ret;
		}

		[IComponent.Data(Net.SendType.Reliable, IComponent.Scope.Region | IComponent.Scope.Global)]
		public partial struct Data(): IComponent
		{
			[Flags]
			public enum Flags: ushort
			{
				None = 0,

				Use_Entrance_Stockpile = 1 << 0
			}

			public required Depot.Data.Flags flags;
			public ICoalition.Handle h_coalition;
			public IStockpile.Handle h_stockpile;

			[Save.NewLine]
			[Save.Force] public required float stock_baseline_ratio = 0.80f;
			[Save.Force] public required float stock_initial_ratio = 0.40f;
			[Save.Force] public required float stock_capacity_mult = 0.50f;

			[Save.NewLine]
			[Editor.Slider.Clamped(0.00f, 1.00f, snap: 0.001f)]
			[Save.Force] public required float low_price_threshold = 0.75f;
			[Editor.Slider.Clamped(0.00f, 10.00f, snap: 0.001f)]
			[Save.Force] public required float low_price_multiplier = 0.50f;
			[Editor.Slider.Clamped(0.00f, 10.00f, snap: 0.001f)]
			[Save.Force] public required float low_price_falloff = 0.75f;
		}

		public struct DEV_SummonZeppelinRPC: Net.IRPC<Depot.Data>
		{
			public ICoalition.Handle h_coalition;
			//public Vec2f pos_target;

#if SERVER
			public void Invoke(Net.IRPC.Context rpc, ref Depot.Data data)
			{
				App.WriteLine("summon");

				ref var coalition_data = ref this.h_coalition.GetData();
				Assert.IsNotNull(ref coalition_data);

				ref var transform = ref rpc.record.GetTransform();
				Assert.IsNotNull(ref transform);

				var region_id = rpc.GetRegionID();

				// TODO: currently assuming the coalition region entity is a actually a zeppelin
				var ent_zeppelin = this.h_coalition.GetRegionEntity(region_id);
				var ent_dock = rpc.entity;

				var pos_target = transform.position;
				var pos_spawn = pos_target.WithY(-120);

				this.h_coalition.GetOrSpawn(region_id).ContinueWith(ent_zeppelin =>
				{
					ref var zeppelin = ref ent_zeppelin.GetComponent<Zeppelin.Data>();
					if (zeppelin.IsNotNull())
					{
						ref var transform = ref ent_zeppelin.GetTransform();
						if (transform.IsNotNull())
						{
							if (transform.position.IsZero())
							{
								transform.SetPosition(pos_spawn);
								transform.Modified(ent_zeppelin, sync: true);
							}
						}

						//zeppelin.pos_move = pos_target.WithY(-zeppelin.unused_00);
						zeppelin.pos_move = pos_target.SubY(zeppelin.offset_bottom.y + 12);
						zeppelin.pos_aim = pos_target;
						zeppelin.ent_target_dock = ent_dock;

						zeppelin.Sync(ent_zeppelin);
					}
				});


			}
#endif
		}

		public struct EditRPC: Net.IRPC<Depot.Data>
		{
			public ICoalition.Handle? h_coalition;

#if SERVER
			public void Invoke(Net.IRPC.Context rpc, ref Depot.Data data)
			{
				var sync = false;

				if (this.h_coalition.HasValue && !data.h_coalition)
				{
					sync |= data.h_coalition.TrySet(this.h_coalition);
				}

				if (sync)
				{
					rpc.Sync(ref data, true);
				}
			}
#endif
		}

		[Shitcode, WIP]
		public struct DEV_SetCoalitionRPC: Net.IRPC<Depot.Data>
		{
			public IStockpile.Handle h_stockpile;
			public ICoalition.Handle h_coalition;

#if SERVER
			[Shitcode] // TODO: clean this up
			public void Invoke(Net.IRPC.Context rpc, ref Depot.Data data)
			{
				Assert.IsDevMode();
				Assert.IsAdmin(ref rpc.connection);

				var sync = false;

				ref var coalition_data = ref this.h_coalition.GetData();
				if (coalition_data.IsNotNull())
				{
					var random = XorRandom.New(true);
					//var h_stockpile = IStockpile.Handle.None;
					//var h_location = ILocation.Handle.None;

					//ref var stockpile = ref rpc.GetComponent<Stockpile.Data>();
					//if (stockpile.IsNotNull())
					//{
					//	h_stockpile = stockpile.h_stockpile;
					//	//h_locatio
					//}
					//else
					//{

					//}

					//h_location = rpc.entity.GetLocationHandle(); // TODO: hack

					data.InitMarketStockpile(ref random,
						h_stockpile: this.h_stockpile,
						h_coalition: this.h_coalition);

					//ref var stockpile_data = ref h_stockpile.GetData(out var stockpile_asset);
					//if (stockpile_data.IsNotNull())
					//{
					//	var random = XorRandom.New(true);

					//	var h_location = stockpile_data.h_location;

					//	//h_location = stockpile_

					//	ref var location_data = ref h_location.GetData();
					//	if (location_data.IsNotNull())
					//	{

					//	}

					//	var span_items_stockpile = stockpile_data.items.AsSpan();
					//	var span_items_catalogue = catalogue_data.items.AsSpan();

					//	span_items_stockpile.Clear();

					//	var count = Maths.Min(span_items_stockpile.Length, span_items_catalogue.Length);
					//	for (var i = 0; i < count; i++)
					//	{
					//		ref var item_stockpile = ref span_items_stockpile[i];
					//		ref var item_catalogue = ref span_items_catalogue[i];

					//		item_stockpile = item_catalogue;
					//		//item_stockpile.max = item_catalogue.quantity; // Maths.Max(item_catalogue.quantity, item_stockpile.material.GetQuantityFromMass(100.00f).SnapCeil(25));

					//		//item_stockpile.quantity = 0.00f;

					//		var amount_max = item_catalogue.quantity * data.stock_capacity_mult;
					//		var amount_initial = amount_max;

					//		var amount_max_mult = 1.00f;
					//		var amount_initial_mult = data.stock_initial_ratio;

					//		ref var material_data = ref item_catalogue.h_material.GetData();
					//		if (material_data.IsNotNull())
					//		{
					//			ref var commodity = ref material_data.commodity.GetRefOrNull();
					//			if (commodity.IsNotNull() && location_data.IsNotNull())
					//			{
					//				//var availability = commodity.availability;

					//				//if (commodity.flags.HasAny(IMaterial.Commodity.Flags.Subsidized))
					//				//{
					//				//	initial_ratio *= 2.50f;
					//				//}

					//				//location_data.statistics.

					//				//initial_ratio = Maths.Lerp01(initial_ratio, 1.00f, availability).Clamp01();

					//				//var availability = data.CalculateStockAvailability(ref material_data, ref location_data);

					//				amount_initial_mult = Maths.Max(amount_initial_mult, commodity.market_supply_initial_ratio);
					//				//amount_max = availability.amount_max;
					//				//initial_ratio
					//			}
					//		}

					//		//if (location_data.IsNotNull())
					//		//{
					//		//	ref var statistics = ref location_data.statistics;
					//		//	amount_max_mult *= Maths.Avg(statistics.economy, statistics.industrialization);

					//		//}

					//		amount_max *= amount_max_mult;
					//		amount_max = amount_max.SnapCeil(5);

					//		amount_max.ClampMinRef(0.00f);

					//		amount_initial *= amount_initial_mult;
					//		amount_initial *= random.NextFloatExtra(0.65f, 0.50f);
					//		amount_initial = amount_initial.Snap(1);
					//		amount_initial.ClampRef(0.00f, amount_max);

					//										 //item_stockpile.quantity = Maths.Clamp((amount_max * initial_ratio).SnapCeil(5), 0.00f, amount_max);
					//		item_stockpile.quantity = amount_initial;
					//		item_stockpile.max = amount_max; // Maths.Max(item_catalogue.quantity, item_stockpile.material.GetQuantityFromMass(100.00f).SnapCeil(25));
					//	}

					//	//stockpile_data.items

					//	stockpile_asset.Sync();
					//}

				}

				if (sync)
				{
					rpc.Sync(ref data, true);
				}
			}
#endif
		}

#if SERVER
		[ChatCommand.Region("setcoalition", "", creative: true, admin: true)]
		public static void SetCoalitionCommand(ref ChatCommand.Context context, ILocation.Handle h_location, ICoalition.Handle h_coalition)
		{
			ref var location_data = ref h_location.GetData();
			Assert.IsNotNull(ref location_data);

			ref var coalition_data = ref h_coalition.GetData();
			Assert.IsNotNull(ref coalition_data);



		}
#endif

#if SERVER
		[Shitcode, WIP]
		public static void InitMarketStockpile(ref this Depot.Data depot, ref XorRandom random, IStockpile.Handle h_stockpile, ICoalition.Handle h_coalition)
		{
			ref var stockpile_data = ref h_stockpile.GetData(out var stockpile_asset);
			if (stockpile_data.IsNull()) return;

			ref var coalition_data = ref h_coalition.GetData();
			if (coalition_data.IsNull()) return;

			var h_catalogue = coalition_data.h_catalogue;

			ref var catalogue_data = ref h_catalogue.GetData();
			if (catalogue_data.IsNull()) return;

			//if (stockpile_data.IsNotNull() && catalogue_data.IsNotNull())
			{
				var h_location = stockpile_data.h_location;

				//h_location = stockpile_

				ref var location_data = ref h_location.GetData();
				if (location_data.IsNotNull())
				{

				}

				var h_company = catalogue_data.h_company;
				ref var company_data = ref h_company.GetData();
				if (company_data.IsNotNull())
				{
					stockpile_data.h_company = h_company;
					//stockpile_data.h_faction = company_data.h_.h_company;
				}

				var span_items_stockpile = stockpile_data.items.AsSpan();
				var span_items_catalogue = catalogue_data.items.AsSpan();

				span_items_stockpile.Clear();

				var count = Maths.Min(span_items_stockpile.Length, span_items_catalogue.Length);
				for (var i = 0; i < count; i++)
				{
					ref var item_stockpile = ref span_items_stockpile[i];
					ref var item_catalogue = ref span_items_catalogue[i];

					item_stockpile = item_catalogue;
					//item_stockpile.max = item_catalogue.quantity; // Maths.Max(item_catalogue.quantity, item_stockpile.material.GetQuantityFromMass(100.00f).SnapCeil(25));

					//item_stockpile.quantity = 0.00f;

					var amount_max = item_catalogue.quantity * depot.stock_capacity_mult;
					var amount_initial = amount_max;

					var amount_max_mult = 1.00f;
					var amount_initial_mult = depot.stock_initial_ratio;

					ref var material_data = ref item_catalogue.h_material.GetData();
					if (material_data.IsNotNull())
					{
						ref var commodity = ref material_data.commodity.GetRefOrNull();
						if (commodity.IsNotNull() && location_data.IsNotNull())
						{
							//var availability = commodity.availability;

							//if (commodity.flags.HasAny(IMaterial.Commodity.Flags.Subsidized))
							//{
							//	initial_ratio *= 2.50f;
							//}

							//location_data.statistics.

							//initial_ratio = Maths.Lerp01(initial_ratio, 1.00f, availability).Clamp01();

							//var availability = data.CalculateStockAvailability(ref material_data, ref location_data);

							amount_initial_mult = Maths.Max(amount_initial_mult, commodity.market_supply_initial_ratio);
							//amount_max = availability.amount_max;
							//initial_ratio
						}
					}

					if (location_data.IsNotNull())
					{
						//amount_max_mult *= location_data.statistics.economy;
					}

					//if (location_data.IsNotNull())
					//{
					//	ref var statistics = ref location_data.statistics;
					//	amount_max_mult *= Maths.Avg(statistics.economy, statistics.industrialization);

					//}

					amount_max *= amount_max_mult;
					amount_max = amount_max.SnapCeil(5);

					amount_max.ClampMinRef(0.00f);

					amount_initial *= amount_initial_mult;
					amount_initial *= random.NextFloatExtra(0.65f, 0.50f);
					amount_initial = amount_initial.Snap(1);
					amount_initial.ClampRef(0.00f, amount_max);

					//item_stockpile.quantity = Maths.Clamp((amount_max * initial_ratio).SnapCeil(5), 0.00f, amount_max);
					item_stockpile.quantity = amount_initial;
					item_stockpile.max = amount_max; // Maths.Max(item_catalogue.quantity, item_stockpile.material.GetQuantityFromMass(100.00f).SnapCeil(25));
					item_stockpile.flags = Shipment.Item.Flags.Trade;
				}

				//span_items_stockpile.WithLength(count).Shuffle(ref random);
				//span_items_stockpile.WithLength(count).Sort();

				//stockpile_data.items

				stockpile_asset.Sync();
			}
		}

		[Shitcode, WIP]
		public static void InitMarketStockpile_B(ref XorRandom random, IStockpile.Handle h_stockpile, ICoalition.Handle h_coalition, float stock_initial_ratio, float stock_capacity_mult)
		{
			ref var stockpile_data = ref h_stockpile.GetData(out var stockpile_asset);
			if (stockpile_data.IsNull()) return;

			ref var coalition_data = ref h_coalition.GetData();
			if (coalition_data.IsNull()) return;

			var h_catalogue = coalition_data.h_catalogue;

			ref var catalogue_data = ref h_catalogue.GetData();
			if (catalogue_data.IsNull()) return;

			//if (stockpile_data.IsNotNull() && catalogue_data.IsNotNull())
			{
				var h_location = stockpile_data.h_location;
				ref var stats = ref ILocation.Statistics.Null;
				//h_location = stockpile_

				ref var location_data = ref h_location.GetData();
				if (Assert.IsNotNull(ref location_data, Assert.Level.Warn))
				{
					stats = ref location_data.statistics;
				}

				var h_company = catalogue_data.h_company;
				ref var company_data = ref h_company.GetData();
				if (company_data.IsNotNull())
				{
					stockpile_data.h_company = h_company;
					//stockpile_data.h_faction = company_data.h_.h_company;
				}


				var span_items_stockpile = stockpile_data.items.AsSpan();
				var span_items_catalogue = catalogue_data.items.AsSpan();

				span_items_stockpile.Clear();

				var count = Maths.Min(span_items_stockpile.Length, span_items_catalogue.Length);
				for (var i = 0; i < count; i++)
				{
					ref var item_stockpile = ref span_items_stockpile[i];
					ref var item_catalogue = ref span_items_catalogue[i];

					item_stockpile = item_catalogue;
					//item_stockpile.max = item_catalogue.quantity; // Maths.Max(item_catalogue.quantity, item_stockpile.material.GetQuantityFromMass(100.00f).SnapCeil(25));

					//item_stockpile.quantity = 0.00f;

					//var amount_max = item_catalogue.quantity * stock_capacity_mult;
					//var amount_initial = amount_max;

					var amount_baseline_mult = 1.00f;
					var amount_capacity_mult = 1.00f;
					var amount_initial_mult = stock_initial_ratio;

					ref var material_data = ref item_catalogue.h_material.GetData();
					if (material_data.IsNotNull())
					{
						ref var commodity = ref material_data.commodity.GetRefOrNull();
						if (commodity.IsNotNull() && location_data.IsNotNull())
						{
							//var availability = commodity.availability;

							//if (commodity.flags.HasAny(IMaterial.Commodity.Flags.Subsidized))
							//{
							//	initial_ratio *= 2.50f;
							//}

							//location_data.statistics.

							//initial_ratio = Maths.Lerp01(initial_ratio, 1.00f, availability).Clamp01();

							//var availability = data.CalculateStockAvailability(ref material_data, ref location_data);

							amount_initial_mult = Maths.Max(amount_initial_mult, commodity.market_supply_initial_ratio);
							//amount_max = availability.amount_max;
							//initial_ratio
						}
					}

					// TODO: move this outside the loop since it's constant
					if (stats.IsNotNull())
					{
						amount_capacity_mult *= Maths.Avg(stats.economy, stats.exploitability);
						amount_capacity_mult.LerpFMARef(1.00f, stats.economy * stats.industrialization * stats.colonization * stats.urbanization);
						amount_capacity_mult.LerpFMARef(1.00f, stats.wealth * stats.urbanization * stats.economy);

						amount_baseline_mult *= Maths.Avg(Maths.Max(stats.colonization, stats.industrialization), Maths.Max(Maths.Avg(stats.profitability, stats.wealth), stats.economy));
						amount_baseline_mult.LerpFMARef(1.00f, Maths.Avg(stats.industrialization, stats.urbanization) * stats.economy);

						amount_initial_mult.LerpFMARef(stats.industrialization, stats.colonization);
						amount_initial_mult.LerpFMARef(1.00f, Maths.Avg(stats.economy, stats.industrialization));

						if (stats.market_capacity_mult > 0.00f) amount_capacity_mult *= stats.market_capacity_mult;
						if (stats.market_baseline_mult > 0.00f) amount_baseline_mult *= stats.market_baseline_mult;
						if (stats.market_initial_mult > 0.00f) amount_initial_mult *= stats.market_initial_mult;

						//amount_capacity_mult *= Maths.Lerp(Maths.Max(stats.economy, stats.exploitability), stats.;
					}

					//if (location_data.IsNotNull())
					//{
					//	ref var statistics = ref location_data.statistics;
					//	amount_max_mult *= Maths.Avg(statistics.economy, statistics.industrialization);

					//}

					var amount_capacity = item_catalogue.quantity * stock_capacity_mult;
					amount_capacity *= amount_capacity_mult;
					amount_capacity = amount_capacity.SnapCeil(5);
					amount_capacity.ClampMinRef(0.00f);

					var amount_baseline = amount_capacity;
					amount_baseline *= amount_baseline_mult;
					amount_baseline = amount_baseline.SnapCeil(5);
					amount_baseline.ClampRef(0.00f, amount_capacity);

					var amount_initial = amount_baseline;
					amount_initial *= amount_initial_mult;
					amount_initial *= random.NextFloatExtra(0.65f, 0.50f);
					amount_initial = amount_initial.Snap(1);
					amount_initial.ClampRef(0.00f, amount_baseline);

					//item_stockpile.quantity = Maths.Clamp((amount_max * initial_ratio).SnapCeil(5), 0.00f, amount_max);
					item_stockpile.quantity = amount_initial;
					item_stockpile.max = amount_capacity; // Maths.Max(item_catalogue.quantity, item_stockpile.material.GetQuantityFromMass(100.00f).SnapCeil(25));
					item_stockpile.flags = Shipment.Item.Flags.Trade;
				}

				//span_items_stockpile.WithLength(count).Shuffle(ref random);
				//span_items_stockpile.WithLength(count).Sort();

				//stockpile_data.items

				stockpile_asset.Sync();
			}
		}
#endif

		public struct DEV_TradeRPC: Net.IRPC<Depot.Data>
		{
			//public Inventory.Slot inv_slot;

			public IStockpile.Handle h_stockpile;
			public int stockpile_slot_index;
			public float amount;

#if SERVER
			public void Invoke(Net.IRPC.Context rpc, ref Depot.Data data)
			{
				var amount_abs = this.amount.Abs();
				Assert.Check(amount_abs >= 1);

				var sync = false;
				var h_stockpile = this.h_stockpile; // IStockpile.Handle.None;

				//ref var stockpile = ref rpc.GetComponent<Stockpile.Data>();
				//if (stockpile.IsNotNull())
				//{
				//	h_stockpile = stockpile.h_stockpile;
				//}
				//else
				//{

				//}

				ref var stockpile_data = ref h_stockpile.GetData(out var stockpile_asset);
				if (stockpile_data.IsNotNull())
				{
					var span_items_stockpile = stockpile_data.items.AsSpan();

					ref var selected_item = ref span_items_stockpile.GetRefAtIndexOrNull(this.stockpile_slot_index);

					Assert.IsNotNull(ref selected_item);
					Assert.IsValid(ref selected_item);
					Assert.Check(selected_item.flags.HasAny(Shipment.Item.Flags.Trade));

					//var amount_abs_clamped = Maths.Min(selected_item.max);

					var unit_market_price = selected_item.GetUnitMarketPrice();
					Assert.Check(unit_market_price > 0.00f);

					var unit_market_price_sell = data.GetUnitSellPrice(in selected_item);
					var unit_market_price_buy = data.GetUnitBuyPrice(in selected_item);

					//var market_price = amount_abs * market_price_base;

					Crafting.Context.NewFromCharacter(region: ref rpc.GetRegionCommon(),
						h_character: rpc.GetSenderCharacterHandle(),
						ent_producer: rpc.entity,
						context: out var context,
						search_radius: 8.00f);

					if (this.amount.IsPositive()) // character buying from shop
					{
						var amount_abs_clamped = Maths.Min(amount_abs, Maths.Clamp(selected_item.quantity, 0, selected_item.max));

						var req = Crafting.Requirement.Money(unit_market_price_buy)
						with
						{
							snapping = 1.00f,
							amount_min = 0.00f,
							amount_max = 0.00f,
							flags = Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite
						};

						var prd = selected_item.ToProduct()
						with
						{
							amount = 1.00f,
							amount_extra = 0.00f,
							flags = Crafting.Product.Flags.Primary
						};

						Assert.Check(context.Evaluate(requirements: [req], evaluation_flags: Crafting.EvaluateFlags.Prerequisite, amount_multiplier: amount_abs_clamped));

						context.Consume(requirements: [req], amount_multiplier: amount_abs_clamped, evaluation_flags: Crafting.EvaluateFlags.Prerequisite);
						context.Produce(products: [prd], amount_multiplier: amount_abs_clamped);

						selected_item.quantity -= amount_abs_clamped;
						sync = true;
					}
					else // character selling to shop
					{
						var amount_abs_clamped = Maths.Min(amount_abs, selected_item.max - Maths.Clamp(selected_item.quantity, 0, selected_item.max));

						var req = selected_item.ToRequirement()
						with
						{
							amount = 1.00f,
							amount_min = 0.00f,
							amount_max = 0.00f,
							flags = Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite
						};

						var prd = Crafting.Product.Money(unit_market_price_sell)
						with
						{
							snapping = 1.00f,
							amount_extra = 0.00f,
							flags = Crafting.Product.Flags.Primary
						};

						//App.WriteValue((amount, amount_abs, amount_abs_clamped, unit_market_price_sell, amount_abs_clamped * unit_market_price_sell));

						Assert.Check(context.Evaluate(requirements: [req], evaluation_flags: Crafting.EvaluateFlags.Prerequisite, amount_multiplier: amount_abs_clamped));

						context.Consume(requirements: [req], amount_multiplier: amount_abs_clamped, evaluation_flags: Crafting.EvaluateFlags.Prerequisite);
						context.Produce(products: [prd], amount_multiplier: amount_abs_clamped);

						selected_item.quantity += amount_abs_clamped;
						sync = true;
					}

					if (sync)
					{
						Sound.Play(ref rpc.GetRegionCommon(), sound: Shop.snd_buy, world_position: rpc.record.GetPosition(), dist_multiplier: 0.60f, priority: 0.20f);
						stockpile_asset.Sync();
					}
				}
			}
#endif
		}


		//[ISystem.Add(ISystem.Mode.Single, ISystem.Scope.Global)]
		//[ISystem.Modified.Component<Site.Data>(ISystem.Mode.Single, ISystem.Scope.Global)]
		//[HasTag("initialized", true, Source.Modifier.Owned), HasTag("asset", true, Source.Modifier.Owned)]
		//public static void OnAdd_SetupMarket(ISystem.Info.Common info, ref Region.Data.Common region_common, ref XorRandom random, Entity ent_location,
		//[Source.Owned] ref Stockpile.Data stockpile, [Source.Owned] ref Site.Data site, [Source.Owned] ref Location.Data location,
		//[Source.Owned] in Transform.Data transform)
		//{
		//	var h_location = location.h_location;
		//	var h_stockpile = stockpile.h_stockpile;
		//	var h_company = ICompany.Handle.None;
		//	var h_faction = IFaction.Handle.None;
		//	var h_coalition = ICoalition.Handle.None;

		//	ref var location_data = ref h_location.GetData();
		//	if (location_data.IsNotNull())
		//	{
		//		h_company = location_data.h_company;
		//		h_faction = location_data.h_faction;
		//	}

		//	h_coalition = h_company.GetCoalitionHandle();

		//	App.WriteValue("Setup Market", (info.Event, info.EventID, info.EventType, ent_location, 
		//		h_location, h_stockpile, h_company, h_faction, h_coalition, site.region_id), color: App.Color.Magenta);


		//	//if (depot.flags.has)
		//	//#if SERVER
		//	//			ent_depot.TryGetInventory(Inventory.Type.Output, out var h_inventory)
		//	//#endif

		//}

		[Shitcode("Too many parameters + ugly.")]
		[ISystem.Event<ILocation.RefreshEvent>(ISystem.Mode.Single, ISystem.Scope.Global)]
		public static void OnRefreshEvent_Location_Market(ISystem.Info.Common info, ref Region.Data.Common region_common, ref XorRandom random,
		Entity ent_location, Entity ent_site,
		[Source.Owned] ref ILocation.RefreshEvent ev,
		[Source.Owned] ref Stockpile.Data stockpile, [Source.Owned] ref Site.Data site, [Source.Owned] ref Location.Data location,
		[Source.Owned] in Transform.Data transform)
		{
			//var h_location = location.h_location;
			//var h_stockpile = stockpile.h_stockpile;

			var h_location = location.h_location;
			var h_stockpile = stockpile.h_stockpile;
			var h_company = ICompany.Handle.None;
			var h_faction = IFaction.Handle.None;
			var h_coalition = ICoalition.Handle.None;

			ref var location_data = ref h_location.GetData();
			if (location_data.IsNotNull())
			{
				h_company = location_data.h_company;
				h_faction = location_data.h_faction;
			}

			h_coalition = h_company.GetCoalitionHandle();

			//App.WriteValue("OnRefreshEvent_Location_Market", (info.Event, info.EventID, info.EventType,
			//	h_location, h_stockpile, h_company, h_faction, h_coalition, 
			//	site.region_id, site.flags, site.status), 
			//	color: App.Color.Cyan);

			ref var stockpile_data = ref h_stockpile.GetData();
			if (stockpile_data.IsNotNull())
			{
#if SERVER
				if (site.flags.TrySetFlag(Site.Data.Flags.Market_Initialized))
				{
					Depot.InitMarketStockpile_B(ref random, h_stockpile: h_stockpile, h_coalition: h_coalition, stock_initial_ratio: 0.17f, stock_capacity_mult: 1.00f);
					site.Sync(ent_location);
				}
#endif
			}
		}

		[ISystem.Add(ISystem.Mode.Single, ISystem.Scope.Region | ISystem.Scope.Global), HasTag("initialized", true, Source.Modifier.Owned)]
		public static void OnAdd(ISystem.Info.Common info, ref Region.Data.Common region_common, ref XorRandom random, Entity ent_depot,
		[Source.Owned] ref Depot.Data depot,
		[Source.Owned] in Transform.Data transform)
		{
			//if (depot.flags.has)
			//#if SERVER
			//			ent_depot.TryGetInventory(Inventory.Type.Output, out var h_inventory)
			//#endif

		}

#if SERVER
		// TODO: ugly and not thread-safe
		[ISystem.Add(ISystem.Mode.Single, ISystem.Scope.Region | ISystem.Scope.Global), HasTag("initialized", true, Source.Modifier.Owned)]
		public static void OnAddStockpile(ISystem.Info.Common info, ref Region.Data.Common region_common, ref XorRandom random, Entity ent_depot,
		[Source.Owned] ref Depot.Data depot, [Source.Owned] ref Stockpile.Data stockpile,
		[Source.Owned] in Transform.Data transform)
		{
			if (!stockpile.h_stockpile && depot.flags.HasNone(Data.Flags.Use_Entrance_Stockpile))
			{
				var h_location = ent_depot.GetLocationHandle();
				if (!h_location) h_location = ent_depot.GetAssetHandle<ILocation.Handle>();

				ref var location_data = ref h_location.GetData();
				if (location_data.IsNotNull())
				{
					if (location_data.flags.HasAny(ILocation.Flags.Region))
					{
						var ent_location_g = h_location.GetGlobalEntity();
						if (ent_location_g.IsAlive())
						{
							ref var stockpile_location_g = ref ent_location_g.GetComponent<Stockpile.Data>();
							if (stockpile_location_g.IsNotNull())
							{
								if (stockpile.h_stockpile.TrySet(stockpile_location_g.h_stockpile))
								{
									depot.h_stockpile = stockpile.h_stockpile;
									stockpile.Modified(ent_depot, sync: true);
								}
							}
						}
					}
				}
			}
		}
#endif

		[ISystem.Update.B(ISystem.Mode.Single, ISystem.Scope.Region | ISystem.Scope.Global)]
		public static void OnUpdate(ISystem.Info.Common info, ref Region.Data.Common region_common, ref XorRandom random, Entity ent_depot,
		[Source.Owned] ref Depot.Data depot,
		[Source.Owned] in Transform.Data transform,
		[Source.Owned, Optional] in Faction.Data faction, [Source.Owned, Optional] in Company.Data company)
		{

			//#if SERVER
			//			ent_depot.TryGetInventory(Inventory.Type.Output, out var h_inventory)
			//#endif

		}

		// TODO: add weights span length check
		public static float WeightSum(ulong mask, ReadOnlySpan<float> w)
		{
			var sum = 0.00f;
			for (; mask != 0; mask &= mask - 1)
			{
				sum += w[Maths.TzCount(mask)];
			}
			return sum;
		}

		// https://en.wikipedia.org/wiki/Tversky_index
		public static float Tversky_Internal(ulong a, ulong b, float alpha, float beta)
		{
			var common = Maths.PopCount(a & b);
			if (common == 0) return 0.00f;

			var only_a = Maths.PopCount(a & ~b); // wanted by A, absent in B
			var only_b = Maths.PopCount(b & ~a); // present in B, irrelevant to A

			return common / (common + (alpha * only_a) + (beta * only_b));
		}

		public static float TverskyWeighted_Internal(ulong a, ulong b, float alpha, float beta, ReadOnlySpan<float> weights)
		{
			var common = WeightSum(a & b, weights);
			if (common <= 0.00f) return 0.00f;

			return common / (common + (alpha * WeightSum(a & ~b, weights)) + (beta * WeightSum(b & ~a, weights)));
		}

		public static float Tversky<T>(this T a, T b, float alpha, float beta) where T : unmanaged, Enum
		=> Tversky_Internal(a: a.GetRawValue(), b: b.GetRawValue(), alpha: alpha, beta: beta);

		public static float TverskyWeighted<T>(this T a, T b, float alpha, float beta, ReadOnlySpan<float> weights) where T : unmanaged, Enum
		=> TverskyWeighted_Internal(a: a.GetRawValue(), b: b.GetRawValue(), alpha: alpha, beta: beta, weights: weights);

		// NOTE: ILocation.Statistics is already part of ILocation.Data, but it should get lowered if this gets inlined (in case of OnUpdateEconomy system)
		// TODO: still pretty unfinished and not accurate enough
		// TODO: probably make this return a struct for future compatibility, since I'd like to have production/consumption/trading scores separate
		[Ugly, WIP]
		public static float CalculateCommodityScore(ref IMaterial.Commodity commodity, ref ILocation.Data location_data, in ILocation.Statistics stats, float availability_modifier)
		{
			var score_total = location_data.industry.GetRatio(commodity.industries_produce) * stats.industrialization;
			score_total += Tversky(commodity.buildings_produce, location_data.buildings, 0.35f, 0.25f) * Maths.Avg(stats.urbanization, stats.colonization);
			score_total -= Tversky(commodity.industries_consume, location_data.industry, 0.40f, 0.22f) * stats.industrialization;

			score_total += Tversky(commodity.buildings_sell, location_data.buildings, 0.30f, 0.22f) * stats.economy;
			//production_total *= Tversky(commodity.buildings_consume, location_data.buildings, 0.30f, 0.22f);

			score_total += Tversky(commodity.categories, IMap.Goods.Construction_Materials | IMap.Goods.Metals | IMap.Goods.Industrial | IMap.Goods.Finished_Products | IMap.Goods.Components, 0.50f, 0.22f) * stats.growth;
			if (commodity.flags.HasAny(IMaterial.Commodity.Flags.Subsidized))
			{
				score_total += (((1.00f - (stats.colonization * stats.urbanization)) - stats.corruption) * availability_modifier) / (commodity.market_price); // * (1.00f + stats.corruption));
			}

			////production_total = Tversky(commodity.buildings_consume, location_data.buildings, 0.40f, 0.22f);

			//var filled_ratio = Maths.Normalize01(item.quantity, item.max);

			//var score_total_scaled = (score_total * Maths.Max(material.quantity_max, item.max)).Snap(1);
			//var quantity_decay = 0.00f;
			//var refill_rate_mult_base = commodity.market_refill_rate_mult.ElseIfZero(0.10f);

			//if (score_total_scaled < 0.00f) // location's own production can't keep up, so it's always undersupplied and there's overall high demand
			//{
			//	quantity_decay = score_total_scaled.Abs();
			//}

			return score_total;
		}

#if SERVER
		[Shitcode, WIP, Ugly]
		[ISystem.PostUpdate.C(ISystem.Mode.Single, ISystem.Scope.Global, interval: 5.00f)]
		public static void OnUpdateEconomy(ISystem.Info.Global info, ref Region.Data.Global region_global, ref XorRandom random, Entity ent_economy,
		[Source.Owned] ref Stockpile.Data stockpile, [Source.Owned] ref Location.Data location, [Source.Global] ref World.Global world,
		[Source.Owned] ref Economy.Data economy, [Source.Owned] in Transform.Data transform,
		[Source.Owned, Optional] in Faction.Data faction, [Source.Owned, Optional] in Company.Data company)
		{
			//App.WriteValue((ent_site.GetName(), location.h_location));


			const bool use_item_resupply_chance = true;
			const bool use_resupply_progress = true;
			const float resupply_progress_mult = 0.001f;

			ref var location_data = ref location.h_location.GetData();
			if (location_data.IsNull()) return;

			if (use_resupply_progress)
			{
				// TODO: temporary, just for testing
				economy.resupply_progress += random.NextFloat01(Maths.Avg(location_data.statistics.economy, location_data.statistics.industrialization) * location_data.statistics.colonization) * info.DeltaTime * world.speed * resupply_progress_mult;
				if (economy.resupply_progress < 1.00f)
				{
					economy.Sync(ent_economy);
					return;
				}
			}

			ref var stockpile_data = ref stockpile.h_stockpile.GetData(out var d_stockpile);
			if (stockpile_data.IsNull()) return;

			var stats = location_data.statistics; // not as by-ref since it's being accessed here frequently

			economy.resupply_progress = 0.00f;
			(economy.total_market_worth, economy.total_market_worth_max) = Depot.GetTotalStockpileCost(stockpile.h_stockpile);

			var is_stockpile_dirty = false;
			//App.WriteValue(d_stockpile);

			const float update_seconds = 1.00f;
			const float refill_seconds = 2.00f;

			static float SaturateScore(float score) => score / (1.00f + score);

			//var baseline_fill = stats.market_baseline_mult > 0.00f
			//	? stats.market_baseline_mult
			//	: 0.15f;

			//baseline_fill = Maths.Clamp(baseline_fill, 0.00f, 0.90f);

			var amount_baseline_mult = 1.00f;
			//var amount_capacity_mult = 1.00f;

			//amount_capacity_mult *= Maths.Avg(stats.economy, stats.exploitability);
			//amount_capacity_mult.LerpFMARef(1.00f, stats.economy * stats.industrialization * stats.colonization * stats.urbanization);
			//amount_capacity_mult.LerpFMARef(1.00f, stats.wealth * stats.urbanization * stats.economy);

			amount_baseline_mult *= Maths.Avg(Maths.Max(stats.colonization, stats.industrialization), Maths.Max(Maths.Avg(stats.profitability, stats.wealth), stats.economy));
			amount_baseline_mult.LerpFMARef(1.00f, Maths.Avg(stats.industrialization, stats.urbanization) * stats.economy);
			if (stats.market_baseline_mult > 0.00f) amount_baseline_mult *= stats.market_baseline_mult;

			var items = stockpile_data.items.AsSpan();
			for (var i = 0; i < items.Length; i++)
			{
				ref var item = ref items[i];

				if (!item.header) continue;
				if (item.flags.HasNone(Shipment.Item.Flags.Trade)) continue;
				if (item.type != Shipment.Item.Type.Resource) continue;
				if (item.max <= 0.00f) continue;

				ref var material = ref item.h_material.GetData();
				if (material.IsNull()) continue;

				ref var commodity = ref material.commodity.GetRefOrNull();
				if (commodity.IsNull()) continue;

				var availability_modifier = Maths.Avg(commodity.availability, amount_baseline_mult);

				//if (!random.NextBool(Maths.Avg(availability_modifier, stats.economy))) continue;
				if (use_item_resupply_chance && !random.NextBool(0.10f + (stats.economy * 0.20f))) continue; // TODO: cache the added chance outside the loop

				
				/*var availability_modifier = Maths.Avg(commodity.availability, amount_baseline_mult);*/ // TensorPrimitives.Norm([commodity.availability, commodity.market_supply_min * stats.industrialization * stats.colonization, stats.economy * amount_baseline_mult]);
																									 // availability_modifier.AvgRef(commodity.categories.GetRatio(location_data.goods_trading));

				//availability_modifier = TensorPrimitives.Norm([availability_modifier, stats.economy, commodity.market_supply_initial_ratio, amount_baseline_mult]);

				// var production_raw = 1.00f; //availability_modifier;
				// // if (commodity.categories_produce.IsNotEmpty()) production_raw *= Maths.LerpFMA(0.35f, 0.90f, stats.colonization * commodity.categories_produce.GetCount(location_data.categories));
				// // if (commodity.industries_produce.IsNotEmpty()) production_raw *= Maths.LerpFMA(0.44f, 1.00f, stats.colonization * stats.industrialization * stats.economy * commodity.industries_produce.GetCount(location_data.industry));
				// // if (commodity.buildings_produce.IsNotEmpty()) production_raw *= Maths.LerpFMA(0.30f, 1.20f, stats.colonization * stats.industrialization * stats.economy * commodity.buildings_produce.GetRatio(location_data.buildings));

				// var consumption_raw = 1.00f; //stats.industrialization * stats.colonization;
				// // if (commodity.buildings_consume.IsNotEmpty()) consumption_raw *= Maths.LerpFMA(0.30f, 1.20f, stats.colonization * stats.urbanization * stats.economy * location_data.buildings.GetCount(commodity.buildings_consume));
				// // if (commodity.categories_consume.IsNotEmpty()) consumption_raw *= Maths.LerpFMA(0.35f, 0.90f, stats.colonization * commodity.categories_consume.GetCount(location_data.categories));
				// // if (commodity.industries_consume.IsNotEmpty()) consumption_raw *= Maths.LerpFMA(0.44f, 1.50f, stats.colonization * stats.industrialization * stats.economy * commodity.industries_consume.GetCount(location_data.industry));
				// // consumption_raw += commodity.categories.GetCount(IMap.Goods.Military | IMap.Goods.Munitions | IMap.Goods.Weapons, stats.military); // consumption_raw *= stats.military;

				// var supply = 0.00f;
				// supply += production_raw;
				// //supply *= Maths.SumRatio(stats.wealth, stats.exploitability);

				// var demand = 0.00f;
				// demand += consumption_raw;

				// var minimum_fill = (commodity.market_supply_min > 0.00f
				// 	? commodity.market_supply_min
				// 	: 0.10f) * amount_baseline_mult;

				// minimum_fill = Maths.Clamp(minimum_fill, 0.00f, 0.90f);

				//var target_fill = ((baseline_fill * 0.50f) + (0.70f * supply) - (0.20f * demand)) * amount_capacity_mult;
				// var target_fill = Maths.SumRatio(supply, demand); 
				var target_fill = availability_modifier; // SaturateScore(supply + (demand * stats.economy)); // Maths.SumRatio(supply, demand); 
														 // ((baseline_fill * 0.00f) + (0.00f * supply) - (1.00f * demand)); // * amount_capacity_mult;
														 //var target_fill = (Maths.Avg(baseline_fill, (0.60f * supply))) - (0.30f * demand);
														 //target_fill = Maths.Clamp(target_fill, minimum_fill, 0.90f);
														 //target_fill = Maths.Clamp(target_fill, 0.10f, 0.90f);

				//target_fill *= random.NextFloatExtra(0.90f, 0.20f);
				//target_fill = Maths.Clamp(target_fill, random.NextFloat01(0.20f), 0.20f + random.NextFloat01(0.80f));
				//target_fill = Maths.Clamp(target_fill * random.NextFloatExtra(0.95f, 0.10f), 0.01f, 0.95f);
				// target_fill = Maths.Clamp(target_fill, commodity.market_supply_min, 0.95f);


				//target_fill *= random.NextFloatExtra(0.90f, 0.20f);
				//var target_quantity = item.max * target_fill;

				//var refill_rate = commodity.market_refill_rate_mult.ElseIfZero(0.10f);

				//var response = Maths.Clamp(
				//	update_seconds * refill_rate / refill_seconds,
				//	0.00f,
				//	1.00f);

				//var score_total = location_data.industry.GetRatio(commodity.industries_produce) * stats.industrialization;
				//score_total += Tversky(commodity.buildings_produce, location_data.buildings, 0.35f, 0.25f) * Maths.Avg(stats.urbanization, stats.colonization);
				//score_total -= Tversky(commodity.industries_consume, location_data.industry, 0.40f, 0.22f) * stats.industrialization;

				//score_total += Tversky(commodity.buildings_sell, location_data.buildings, 0.30f, 0.22f) * stats.economy;
				////production_total *= Tversky(commodity.buildings_consume, location_data.buildings, 0.30f, 0.22f);

				//score_total += Tversky(commodity.categories, IMap.Goods.Construction_Materials | IMap.Goods.Metals | IMap.Goods.Industrial | IMap.Goods.Finished_Products | IMap.Goods.Components, 0.50f, 0.22f) * stats.growth;
				//if (commodity.flags.HasAny(IMaterial.Commodity.Flags.Subsidized))
				//{
				//	score_total += (((1.00f - (stats.colonization * stats.urbanization)) - stats.corruption) * availability_modifier) / (commodity.market_price); // * (1.00f + stats.corruption));
				//}

				var score_total = CalculateCommodityScore(commodity: ref commodity, location_data: ref location_data, stats: in stats, availability_modifier: availability_modifier);

				//production_total = Tversky(commodity.buildings_consume, location_data.buildings, 0.40f, 0.22f);

				var filled_ratio = Maths.Normalize01(item.quantity, item.max);

				var score_total_scaled = (score_total * Maths.Max(material.quantity_max, item.max)).Snap(1);
				var quantity_decay = 0.00f;
				var refill_rate_mult_base = commodity.market_refill_rate_mult.ElseIfZero(0.10f);

				if (score_total_scaled < 0.00f) // location's own production can't keep up, so it's always undersupplied and there's overall high demand
				{
					quantity_decay = score_total_scaled.Abs();
				}

				var target_quantity = score_total_scaled;
				var old_quantity = item.quantity;
				//var new_quantity = Maths.MoveTowards(old_quantity, target_quantity, ((random.NextFloat01(material.quantity_max * filled_ratio) * stats.economy) + quantity_decay).Snap(1));
				
				// this can actually overshoot, but let's leave it like this - it's funny
				var new_quantity = Maths.MoveTowards(old_quantity, target_quantity, (((random.NextFloat01(material.quantity_max * Maths.Avg(refill_rate_mult_base, stats.industrialization)) + quantity_decay) * stats.economy)).Snap(1)).Snap(1);

				//var old_quantity = item.quantity;
				//var delta_target = (target_quantity - old_quantity);
				//var new_quantity = old_quantity + (delta_target * random.NextFloatExtra(refill_rate, 0.50f).Clamp01());
				//var new_quantity = old_quantity + (delta_target);
				//new_quantity = Maths.Clamp(new_quantity, 0.00f, item.max); //.Snap(1);
				//new_quantity = Maths.Clamp(new_quantity, 0.00f, item.max).Snap(1);
				// new_quantity = target_quantity;
				//new_quantity = demand;
				//new_quantity = item.max * 0.75f;
				//new_quantity = target_quantity; // target_quantity; // demand; // item.max * demand;

				//new_quantity = material.quantity_max * score_total; // Tversky(commodity.buildings_produce, location_data.buildings, 0.25f, 0.25f);
				//new_quantity = score_total_scaled; // Maths.Max(material.quantity_max, item.max) * score_total; // Tversky(commodity.buildings_produce, location_data.buildings, 0.25f, 0.25f);

				//new_quantity = item.max;

				if (new_quantity != old_quantity)
				{
					item.quantity = new_quantity;
					is_stockpile_dirty = true;
				}
			}

			if (is_stockpile_dirty)
			{
				d_stockpile.Sync(register: false);
			}

			economy.Sync(ent_economy);
		}
#endif

#if CLIENT
		public struct DepotGUI: IGUICommand
		{
			public Entity ent_depot;

			public Depot.Data depot;
			public Transform.Data transform;
			//public Stockpile.Data stockpile;
			//public Entrance.Linkable.Data entrance_linkable;

			//public IFaction.Handle h_faction;
			//public ICompany.Handle h_company;

			[Region.Local] public static IRecipe.Handle h_selected_recipe_cached;
			[Region.Local] public static IEntrance.Handle h_selected_entrance_cached;
			[Region.Local] public static IStockpile.Handle h_selected_stockpile_cached;
			[Region.Local] public static Shipment.Item2.Header selected_item_header_cached;
			[Region.Local] public static int? selected_stockpile_item_slot_cached;
			[Region.Local] public static int selected_stockpile_item_amount_cached;

			[Region.Local] public static int selected_tab_index_cached = 1;
			[Region.Local] public static ICoalition.Handle h_selected_coalition_cached;
			[Region.Local] public static Vector2 edit_picker_airstrike;
			[Region.Local] public static Entity edit_ent_picker;
			[Region.Local] public static Entity ent_selected_depot_cached;

			public static bool edit_use_grid_layout = true;

			public static string edit_market_search_str = string.Empty;

			public void Draw()
			{
				using (var window = GUI.Window.Interaction(identifier: "Coalition Depot"u8, entity: this.ent_depot,
				tooltip_tab: "TODO: Desc"))
				{
					this.StoreCurrentWindowTypeID(order: -1000);
					if (window.show)
					{
						ref var region_common = ref this.ent_depot.GetRegionCommon();
						var h_character_client = Client.GetCharacterHandle();

						var h_location_depot = this.ent_depot.GetLocationHandle();

						var h_stockpile = IStockpile.Handle.None; // this.stockpile.h_stockpile;
						if (!h_stockpile) h_stockpile = h_selected_stockpile_cached;
						//if (!h_stockpile) h_stockpile = this.depot.h_stockpile;

						//if (h_selected_entrance_cached)
						//{
						//	h_stockpile = h_selected_entrance_cached.GetStockpileHandle();
						//}

						ref var stockpile_data = ref h_stockpile.GetData();

						var h_coalition = ICoalition.Handle.None; // this.depot.h_coalition;

						// temporary debug stuff
						if (!h_coalition) h_coalition = h_selected_coalition_cached;

						ref var coalition_data = ref h_coalition.GetData();

						//var h_catalogue = ICatalogue.Handle.None;
						//if (coalition_data.IsNotNull()) h_catalogue = coalition_data.h_catalogue;
						//ref var catalogue_data = ref h_catalogue.GetData();

						//var total_market_cost = 0.00;
						//var total_market_cost_max = 0.00;

						Crafting.Context.NewFromCurrentCharacter(ent_producer: this.ent_depot,
							context: out var context, search_radius: 8.00f);

						const bool show_coalitions = true;
						const bool show_markets = true;
						const bool show_warrants = false;
						const bool show_services = false;
						const bool show_production = false;

						//using (var group_left = GUI.Group.New(size: new(298 - 48, GUI.RmY), padding: new(6)))
						using (var scroll_left = GUI.Scrollbox.New(identifier: "scroll.depot.left"u8, size: new(298 - 48, GUI.RmY), padding: new(0)))
						{
							scroll_left.group_frame.DrawBackground(GUI.tex_window);

							if (show_coalitions)
							{
								using (var collapsible = GUI.Collapsible2.New("col.coalition"u8, size: new(GUI.RmX, 32), default_open: false))
								{
									GUI.TitleCentered("Coalitions"u8, size: 24, pivot: new(0.00f, 0.50f));

									if (collapsible.Inner())
									{
										using (var group_col_inner = GUI.Group.New(size: new(GUI.RmX, 0)))
										{
											var coalitions_span = ICoalition.Database.GetAssetsSpan();
											for (var i = 0; i < coalitions_span.Length; i++)
											{
												var d_coalition_tmp = coalitions_span[i];
												ref var coalition_tmp_data = ref d_coalition_tmp.GetData();
												if (coalition_tmp_data.IsNotNull())
												{
													using (var hash = GUI.ID<Depot.Data, ICoalition.Data>.Push(d_coalition_tmp.GetHandle()))
													using (var group_row = GUI.Group.New(size: new(GUI.RmX, 40), padding: new(6)))
													//using (GUI.Disabled.Push())
													using (GUI.Wrap.Push(GUI.RmX))
													{
														//group_row.DrawBackground(GUI.tex_slot_white, color: coalition_tmp_data.color_gui);
														group_row.DrawBackground(this.depot.h_coalition == d_coalition_tmp ? GUI.tex_slot_filled_white : GUI.tex_window_popup_embed, color: coalition_tmp_data.color_gui.WithColorMult(0.75f));

														GUI.TitleCentered(coalition_tmp_data.GetShortName(), font: GUI.Font.Superstar, size: 24, pivot: new(0.00f, 0.50f), offset: new(4, 0));

														var is_selected = h_selected_coalition_cached == d_coalition_tmp;
														if (GUI.Selectable3(id: hash, rect: group_row.GetOuterRect(), selected: is_selected))
														{
															h_selected_coalition_cached.Toggle(d_coalition_tmp);
														}
													}
													if (GUI.IsItemHovered())
													{
														using (var tooltip = GUI.Tooltip.New(size: new(224, 0)))
														using (GUI.Wrap.Push(GUI.RmX))
														{
															GUI.TextShaded(coalition_tmp_data.GetDescription());
														}
													}
													GUI.FocusableAsset(d_coalition_tmp);

													//GUI.DrawHoverTooltip()
												}
											}

											//if (coalition_data.IsNotNull())
											//{
											//	GUI.NewLine(4);
											//	GUI.Title(coalition_data.GetName(), size: 20);
											//	GUI.FocusableAsset(h_coalition);
											//	GUI.NewLine(4);
											//	GUI.TextShaded(coalition_data.GetDescription(), color: GUI.font_color_desc);
											//	GUI.NewLine(4);

											//	GUI.SeparatorThick();

											//	GUI.NewLine(4);

											//	GUI.Title("- TODO -"u8, size: 20);
											//}
										}
									}
								}
							}

							if (show_markets)
							{
								using (var collapsible = GUI.Collapsible2.New("col.markets"u8, size: new(GUI.RmX, 32), default_open: false))
								{
									GUI.TitleCentered("Markets"u8, size: 24, pivot: new(0.00f, 0.50f));

									if (collapsible.Inner())
									{
										using (var group_col_inner = GUI.Group.New(size: new(GUI.RmX, 0)))
										{
											var span_stockpiles = IStockpile.Database.GetAssetsSpan();
											foreach (var d_stockpile in span_stockpiles)
											{
												if (d_stockpile.data.flags.HasAny(IStockpile.Flags.Market) && d_stockpile.data.h_location)
												{
													using (var hash = GUI.ID<Depot.Data, IStockpile.Data>.Push(d_stockpile.GetHandle()))
													using (var group_row = GUI.Group.New(size: new(GUI.RmX, 40), padding: new(6)))
													//using (GUI.Disabled.Push())
													using (GUI.Wrap.Push(GUI.RmX))
													{
														//group_row.DrawBackground(GUI.tex_slot_white, color: coalition_tmp_data.color_gui);
														//group_row.DrawBackground(GUI.tex_window_popup_embed, color: GUI.col_default);

														ref var company_data = ref d_stockpile.data.h_company.GetData();
														var is_selected = h_selected_stockpile_cached == d_stockpile || h_stockpile == d_stockpile;

														group_row.DrawBackground(GUI.tex_window_popup_embed, color: company_data.IsNotNull() ? company_data.color_brand.WithColorMult(0.75f) : Color32BGRA.Neutral);

														GUI.TitleCentered(d_stockpile.GetShortName(), font: GUI.Font.Superstar, size: 24, pivot: new(0.00f, 0.50f), offset: new(4, 0));

														if (GUI.Selectable3(id: hash, rect: group_row.GetOuterRect(), selected: is_selected))
														{
															//h_selected_stockpile_cached.Toggle(d_stockpile);
															h_selected_stockpile_cached = d_stockpile;
														}
													}
													if (GUI.IsItemHovered())
													{
														//using (var tooltip = GUI.Tooltip.New(size: new(224, 0)))
														//using (GUI.Wrap.Push(GUI.RmX))
														//{
														//	//GUI.TextShaded(entrance_data.GetDescription());
														//}
													}
													//GUI.FocusableAsset(d_stockpile);
													GUI.FocusableAsset(d_stockpile.data.h_location);
												}
											}


											//var span_entrances = IEntrance.Database.GetAssetsSpan();
											//foreach (var d_entrance in span_entrances)
											//{
											//	ref var entrance_data = ref d_entrance.GetData();
											//	if (entrance_data.h_location_parent == h_location_depot)
											//	{
											//		using (var hash = GUI.ID<Depot.Data, IEntrance.Data>.Push(d_entrance.GetHandle()))
											//		using (var group_row = GUI.Group.New(size: new(GUI.RmX, 40), padding: new(6)))
											//		//using (GUI.Disabled.Push())
											//		using (GUI.Wrap.Push(GUI.RmX))
											//		{
											//			//group_row.DrawBackground(GUI.tex_slot_white, color: coalition_tmp_data.color_gui);
											//			group_row.DrawBackground(GUI.tex_window_popup_embed, color: GUI.col_default);

											//			GUI.TitleCentered(entrance_data.GetShortName(), font: GUI.Font.Superstar, size: 24, pivot: new(0.00f, 0.50f), offset: new(4, 0));

											//			var is_selected = h_selected_entrance_cached == d_entrance;
											//			if (GUI.Selectable3(id: hash, rect: group_row.GetInnerRect(), selected: is_selected))
											//			{
											//				h_selected_entrance_cached.Toggle(d_entrance);
											//			}
											//		}
											//		if (GUI.IsItemHovered())
											//		{
											//			//using (var tooltip = GUI.Tooltip.New(size: new(224, 0)))
											//			//using (GUI.Wrap.Push(GUI.RmX))
											//			//{
											//			//	//GUI.TextShaded(entrance_data.GetDescription());
											//			//}
											//		}
											//		GUI.FocusableAsset(d_entrance);
											//	}
											//}

											//foreach (ref var row in region_common.IterateQuery<Entrance.GetEntrancesQuery>())
											//{
											//	//var index = row.Index;
											//	//var count = row.Count;

											//	row.Run((ISystem.Info info, ref Region.Data region,
											//	Entity ent_entrance, Entity ent_transform,
											//	[Source.Owned] in Entrance.Data entrance,
											//	[Source.Shared] in Transform.Data transform,
											//	[Source.Shared, Optional] in Spawn.Data spawn,
											//	[Source.Shared, Optional] in Faction.Data faction) =>
											//	{
											//		var h_entrance = ent_entrance.GetAssetHandle<IEntrance.Handle>();
											//		ref var entrance_data = ref h_entrance.GetData();
											//		if (entrance_data.IsNotNull())
											//		{
											//			using (var hash = GUI.ID<Depot.Data, IEntrance.Data>.Push(h_entrance))
											//			using (var group_row = GUI.Group.New(size: new(GUI.RmX, 40), padding: new(6)))
											//			//using (GUI.Disabled.Push())
											//			using (GUI.Wrap.Push(GUI.RmX))
											//			{
											//				//group_row.DrawBackground(GUI.tex_slot_white, color: coalition_tmp_data.color_gui);
											//				group_row.DrawBackground(GUI.tex_window_popup_embed, color: GUI.col_default);

											//				GUI.TitleCentered(entrance_data.GetShortName(), font: GUI.Font.Superstar, size: 24, pivot: new(0.00f, 0.50f), offset: new(4, 0));

											//				var is_selected = h_selected_entrance_cached == h_entrance;
											//				if (GUI.Selectable3(id: hash, rect: group_row.GetInnerRect(), selected: is_selected))
											//				{
											//					h_selected_entrance_cached.Toggle(h_entrance);
											//				}
											//			}
											//			if (GUI.IsItemHovered())
											//			{
											//				using (var tooltip = GUI.Tooltip.New(size: new(224, 0)))
											//				using (GUI.Wrap.Push(GUI.RmX))
											//				{
											//					GUI.TextShaded(entrance_data.GetDescription());
											//				}
											//			}
											//			GUI.FocusableAsset(h_entrance);
											//		}
											//	});
											//}
											//GUI.Title("- TODO -"u8, size: 20);

											//region_common.AsRegion().GetEntsWithComponent()
										}
									}
								}
							}

							if (show_warrants)
							{
								using (var collapsible = GUI.Collapsible2.New("col.warrants"u8, size: new(GUI.RmX, 32), default_open: false))
								{
									GUI.TitleCentered("Warrants"u8, size: 24, pivot: new(0.00f, 0.50f));

									if (collapsible.Inner())
									{
										using (var group_col_inner = GUI.Group.New(size: new(GUI.RmX, 0)))
										{
											GUI.Title("- TODO -"u8, size: 20);
										}
									}
								}
							}

							if (show_services)
							{
								using (var collapsible = GUI.Collapsible2.New("col.services"u8, size: new(GUI.RmX, 32), default_open: false))
								{
									GUI.TitleCentered("Services"u8, size: 24, pivot: new(0.00f, 0.50f));

									if (collapsible.Inner())
									{
										using (var group_col_inner = GUI.Group.New(size: new(GUI.RmX, 0)))
										{
											GUI.Title("- TODO -"u8, size: 20);
										}
									}
								}
							}

							if (show_production)
							{
								using (var collapsible = GUI.Collapsible2.New("col.production"u8, size: new(GUI.RmX, 32), default_open: false))
								{
									GUI.TitleCentered("Production"u8, size: 24, pivot: new(0.00f, 0.50f));

									if (collapsible.Inner())
									{
										using (var group_col_inner = GUI.Group.New(size: new(GUI.RmX, 0)))
										{
											GUI.Title("- TODO -"u8, size: 20);
										}
									}
								}
							}
						}

						GUI.SameLine();

						using (var group_right = GUI.Group.New(size: GUI.Rm))
						{
							var ts = Timestamp.Now();
							var ts_elapsed = 0.00;

							var selected_tab_index = selected_tab_index_cached;
							//if (!this.depot.h_coalition || this.depot.h_coalition != h_selected_coalition_cached) selected_tab_index = 0;
							//if (!h_selected_coalition_cached) selected_tab_index = 0;

							using (var group_tabs = GUI.Group.New(size: new(GUI.RmX, 40)))
							{
								GUI.DrawTab3(text: "Overview"u8, size: new(0, GUI.RmY),
									index: 0, selected_index: ref selected_tab_index, inner: true,
									enabled: h_coalition);

								GUI.SameLine();

								GUI.DrawTab3(text: "Market"u8, size: new(0, GUI.RmY),
									index: 1, selected_index: ref selected_tab_index, inner: true,
									enabled: true); // this.depot.h_coalition && h_selected_coalition_cached == this.depot.h_coalition);

								GUI.SameLine();

								GUI.DrawTab3(text: "Zeppelin"u8, size: new(0, GUI.RmY),
									index: 2, selected_index: ref selected_tab_index, inner: true,
									enabled: this.depot.h_coalition && h_selected_coalition_cached == this.depot.h_coalition);
							}

							//if (this.depot.h_coalition && h_selected_coalition_cached == this.depot.h_coalition) selected_tab_index_cached = selected_tab_index;
							selected_tab_index_cached = selected_tab_index;

							//if (h_selected_coalition_cached != this.depot.h_coalition) selected_tab_index = 0;

							GUI.SeparatorThick();
							switch (selected_tab_index)
							{
								case 0:
								{
									if (coalition_data.IsNotNull())
									{
										using (var group_top = GUI.Group.New(size: new(GUI.RmX, 48)))
										{
											using (var group_title = GUI.Group.New(size: GUI.Rm.SubX(168), padding: new(6)))
											{
												group_title.DrawBackground(GUI.tex_window);

												GUI.TitleCentered(coalition_data.GetName(), pivot: new(0.00f, 0.50f), offset: new(8, 0), font: GUI.Font.Editia, size: 24);
												GUI.FocusableAsset(h_coalition);
											}

											GUI.SameLine();

											if (GUI.DrawButton("Join Coalition"u8, size: GUI.Rm, font_size: 20, error: this.depot.h_coalition, color: this.depot.h_coalition ? GUI.col_button : GUI.col_button_ok))
											{
												var rpc = new Depot.EditRPC
												{
													h_coalition = h_selected_coalition_cached
												};
												rpc.Send(this.ent_depot);
											}
										}

										GUI.SeparatorThick();

										using (var group_bottom = GUI.Group.New(size: GUI.Rm))
										{

										}
									}
								}
								break;

								case 1:
								{
									DrawDepotMarket(context: ref context,
										window: in window,
										ent_depot: this.ent_depot,
										depot: in this.depot,
										h_stockpile: h_stockpile);

									GUI.SeparatorThick();

									//var (total_cost, total_cost_max) = GetTotalStockpileCost(h_stockpile);

									//GUI.TextShaded($"{total_cost:N0}/{total_cost_max:N0} Đk");

									//static (double total_cost, double total_cost_max) GetTotalStockpileCost(IStockpile.Handle h_stockpile)
									//{
									//	var total_cost = 0.00;
									//	var total_cost_max = 0.00;

									//	ref var stockpile_data = ref h_stockpile.GetData();
									//	if (stockpile_data.IsNotNull())
									//	{
									//		var span_items = stockpile_data.items.AsSpan();
									//		for (var i = 0; i < span_items.Length; i++)
									//		{
									//			ref var item = ref span_items[i];
									//			if (!item.header) continue;

									//			if (item.flags.HasAny(Shipment.Item.Flags.Trade))
									//			{
									//				var unit_price = item.GetUnitMarketPrice();
									//				total_cost += item.quantity * unit_price;
									//				total_cost_max += item.max * unit_price;
									//			}
									//		}
									//	}

									//	return (total_cost, total_cost_max);
									//}

									using (var group = GUI.Group.New(size: GUI.Rm))
									{
										if (stockpile_data.IsNotNull())
										{
											if (stockpile_data.h_location)
											{
												var ent_location_g = stockpile_data.h_location.GetGlobalEntity();
												if (ent_location_g.IsAlive())
												{
													ref var economy = ref ent_location_g.GetComponent<Economy.Data>();
													if (economy.IsNotNull())
													{
														GUI.DrawHorizontalGauge(economy.resupply_progress, 1.00f, size: new(GUI.RmX * 0.50f, 24), color: GUI.font_color_yellow_b);
														if (GUI.IsItemHovered())
														{
															using (var tooltip = GUI.Tooltip.New(size: new(200, 0)))
															{
																GUI.LabelShaded("Economy Progress:"u8, economy.resupply_progress, format: "P2", font_a: GUI.Font.Superstar, size_a: 16);
															}
														}
															//GUI.TextShaded(economy.resupply_progress);
													}
												}
											}
										}

										var (total_cost, total_cost_max) = GetTotalStockpileCost(h_stockpile);

										using (var group_info = GUI.Group.New(size: GUI.Rm, padding: new(4)))
										{
											GUI.TextShaded($"{total_cost:N0}/{total_cost_max:N0} Đk");
										}

										if (false && Client.HasDebugAuthority())
										{
											ts_elapsed = ts.GetMilliseconds();

											if (h_stockpile)
											{
												if (GUI.DrawButton($"DEV: Set Coalition ({h_selected_coalition_cached})", size: new(224, GUI.RmY), color: GUI.col_button_debug))
												{
													var rpc = new Depot.DEV_SetCoalitionRPC
													{
														h_stockpile = h_stockpile,
														h_coalition = h_selected_coalition_cached
													};
													rpc.Send(this.ent_depot);
												}
												GUI.FocusableAsset(h_selected_coalition_cached);

												//GUI.TextShaded("TODO"u8);


												GUI.SameLine();
											}

											GUI.TextShaded($"{ts_elapsed:0.000} ms");
										}
									}
								}
								break;

								case 2:
								{
									if (GUI.DrawButton("Summon Zeppelin"u8, size: new(168, 40), error: !h_coalition, color: GUI.font_color_orange, font_size: 20))
									{
										var rpc = new Depot.DEV_SummonZeppelinRPC
										{
											h_coalition = h_coalition
										};
										rpc.Send(this.ent_depot);
									}

									GUI.SeparatorThick();

									using (var group_zeppelin = GUI.Group.New(size: GUI.Rm, padding: new(4)))
									{
										group_zeppelin.DrawBackground(GUI.tex_window);

										Phone.DrawZeppelinActions(region_common: ref region_common, h_coalition: h_coalition, ent_phone: this.ent_depot, ent_dock: this.ent_depot);
									}
								}
								break;
							}
							//GUI.TextShaded($"{total_inventories} inventories in {ts_elapsed:0.000} ms");
						}
					}
				}

				// TODO: move this outside DepotGUI
				static void DrawDepotMarket(ref Crafting.Context context, in GUI.Window window, Entity ent_depot, in Depot.Data depot, IStockpile.Handle h_stockpile)
				{
					const float item_cell_width = 56.00f;

					ref var stockpile_data = ref h_stockpile.GetData();
					if (stockpile_data.IsNotNull())
					{
						var h_faction = stockpile_data.h_faction;
						var h_company = stockpile_data.h_company;
						var h_location = stockpile_data.h_location;
						var h_location_player = context.region.GetLocationHandle();
						var h_coalition = h_company.GetCoalitionHandle();

						ref var company_data = ref h_company.GetData();
						ref var location_data = ref h_location.GetData();
						ref var coalition_data = ref h_coalition.GetData();

						var items_span = stockpile_data.items.AsSpan();

						var selected_amount_multiplier_abs = selected_stockpile_item_amount_cached.Abs();
						var selected_amount_multiplier_abs_clamped = selected_amount_multiplier_abs;

						var pos_worldmap_player = h_location_player.GetPosition();
						var pos_worldmap_market = h_location.GetPosition();


						//ref var 

						//new IStockpile.SlotID(0, Stockpile.SlotType.Item)

						//const bool row_layout = false; // true;
						var row_layout = !edit_use_grid_layout;

						using (var group_top = GUI.Group.New(size: GUI.Rm.SubY(48)))
						{
							using (var group_title = GUI.Group.New(size: new(GUI.RmX, 48)))
							{
								Market.MarketGUI.DrawCompanyLogo(h_company, logo_size: ICompany.LogoSize.Billboard_3x3);
								GUI.FocusableAsset(h_company);

								GUI.SameLine();

								using (var group_title_text = GUI.Group.New2(size: GUI.Rm, padding: new(10, 6, 6, 6)))
								{
									group_title_text.DrawBackground(GUI.tex_window_sidebar_b);

									GUI.TitleCentered($"{h_stockpile.GetShortName()} - {stockpile_data.h_company.GetShortName()}".ToUpperOrdinal(), pivot: new(0.00f, 0.00f), font: GUI.Font.Editia, size: 20);
									GUI.FocusableAsset(h_stockpile);

									if (location_data.IsNotNull())
									{
										GUI.TextShadedCentered(location_data.industry_primary.WithCount(4).GetEnumName(), pivot: new(0.00f, 1.00f), color: GUI.font_color_desc);
									}

									var dist_km = Vec2f.Distance(pos_worldmap_player, pos_worldmap_market) * WorldMap.km_per_unit;
									GUI.TitleCentered(dist_km, format: "0.00' km'", pivot: new(1.00f, 0.00f), size: 16);
									//GUI.TitleCentered(dist_km, format: "0.00' km'", pivot: new(1.00f, 1.00f), size: 16);
								}
							}

							GUI.SeparatorThick();

							using (var group_search = GUI.Group.New(size: new(GUI.RmX, 32)))
							{
								if (GUI.TextInput("search.market"u8, "search (Ctrl+F)"u8, text: ref edit_market_search_str, size: GUI.Rm.SubX(GUI.RmY * 1)))
								{

								}
								GUI.FocusOnCtrlF();

								GUI.SameLine();

								if (GUI.Checkbox("Toggle Grid Layout"u8, ref edit_use_grid_layout, size: new(GUI.RmY), show_text: false, show_tooltip: true))
								{

								}
							}


							GUI.SeparatorThick();

							//using (var group_items = GUI.Group.New(size: new(GUI.RmX, 0)))
							using (var group_items = GUI.Scrollbox.New("sb.depot.trade"u8, size: row_layout ? GUI.Rm : GUI.Rm.SubY(128)))
							{
								var sameline = false;

								//if (GUI.GetMouse().GetKeyDown(Mouse.Key.Forward))
								//{
								//	selected_stockpile_item_slot_cached++;
								//}
								var is_searching = edit_market_search_str.IsNotNullOrWhiteSpace();

								for (var i = 0; i < items_span.Length; i++)
								{
									ref var item = ref items_span[i];
									if (!item.IsValid()) continue;

									if (item.flags.HasNone(Shipment.Item.Flags.Trade)) continue; // TODO: make it display the item as disabled instead

									var item_name = item.GetName();
									if (is_searching)
									{
										//GUI.Text(edit_market_search_str);
										if (!item_name.Contains(edit_market_search_str, StringComparison.OrdinalIgnoreCase) && !item.GetIdentifier().Contains(edit_market_search_str, StringComparison.OrdinalIgnoreCase)) continue;
									}

									//if (item.GetHeader().id == 0) continue;
									if (row_layout)
									{
										using (var hash = GUI.ID<Depot.Data, Shipment.Item>.Push(i))
										using (var group_row = GUI.Group.New(size: new(GUI.RmX, 40), padding: new(0)))
										{
											if (group_row.IsVisible())
											{
												//group_item.DrawBackground(GUI.tex_slot_white, color: GUI.col_frame);
												//group_item.DrawBackground(GUI.tex_window_sidebar_c);
												//group_item.DrawBackground(GUI.tex_panel, inner: true);

												//if (item.IsValid())
												{
													//GUI.DrawResourceSmall()
													//GUI.DrawItem(item: ref item, size: new Vec2f(80, GUI.RmY).SubY(4), clip: false);

													var amount_multiplier = window.GetStoredData<int>(hash, 1);
													var amount_multiplier_abs = amount_multiplier.Abs();
													var amount_multiplier_max = (int)item.quantity;
													var base_market_price = item.GetUnitMarketPrice();
													var supply_ratio = Maths.Normalize01(item.quantity, item.max);

													var amount_multiplier_abs_clamped = Maths.Min(amount_multiplier_abs, Maths.Max(1, amount_multiplier_max));

													var req_buy = Crafting.Requirement.Money(base_market_price)
													.WithFlags(add: Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite)
													with
													{
														snapping = 1.00f,
													};

													var req_sell = item.ToRequirement()
													with
													{
														amount = 1.00f,
														flags = Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite
													};

													using (var group_row_item = GUI.Group.New(size: new(64, GUI.RmY), padding: new(4)))
													{
														group_row_item.DrawBackground(GUI.tex_slot_simple);
														GUI.DrawItem(item: ref item, size: GUI.Rm, clip: false);
													}
													var is_hovered = GUI.IsItemHovered();

													GUI.SameLine();

													using (var group_row_info = GUI.Group.New2(size: GUI.Rm.SubX(48 * 4), padding: new(0, 2, 4, 2)))
													{
														group_row_info.DrawBackground(GUI.tex_panel, inner: true);

														GUI.TitleCentered(item_name, pivot: new(0.00f, 0.00f), offset: new(4, 2));
														GUI.TextShadedCentered(item.AsItem2().WithQuantity(amount_multiplier_abs_clamped).GetMass(), format: "0.00' kg'", pivot: new(0.00f, 1.00f), offset: new(4, -2), color: GUI.font_color_desc);

														//{
														//	var str_supply = Utf8String.Empty;
														//	var col_supply = Color32BGRA.RedGreen(supply_ratio);

														//	if (supply_ratio < 0.100f) str_supply = "scarce"u8;
														//	else if (supply_ratio < 0.400f) str_supply = "understocked"u8;
														//	else if (supply_ratio < 0.800f) str_supply = "stocked"u8;
														//	else str_supply = "overstocked"u8;

														//	GUI.TextShadedCentered(str_supply, color: col_supply, pivot: new(0.00f, 1.00f), offset: new(6, -4));
														//}

														//{
														//	var col_supply = Color32BGRA.RedGreen(supply_ratio);
														//	GUI.TextShadedCentered(supply_ratio, format: "0%' stocked'", color: col_supply, pivot: new(0.00f, 1.00f), offset: new(6, -4));
														//}

														var is_selected = selected_stockpile_item_slot_cached == i;
														if (GUI.Selectable3(hash, rect: group_row.GetOuterRect(), selected: is_selected))
														{
															selected_stockpile_item_slot_cached.Toggle(i);
														}

														var unit_market_price_buy = depot.GetUnitBuyPrice(in item); // item.GetUnitMarketPrice();
														var unit_market_price_sell = depot.GetUnitSellPrice(in item); // item.GetUnitMarketPrice();

														if (false)
														{
															//if (selected_stockpile_item_amount_cached > 0)
															//{
															//	GUI.TextShadedCenteredRect(unit_market_price_buy * amount_multiplier_abs, pivot: new(0.50f, 1.00f), rect: group_item.GetOuterRect(),
															//		font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(0, -10),
															//		format: "0' Đk'", color: GUI.col_buy);
															//}
															//else if (selected_stockpile_item_amount_cached < 0)
															//{
															//	GUI.TextShadedCenteredRect(unit_market_price_sell * amount_multiplier_abs, pivot: new(0.50f, 1.00f), rect: group_item.GetOuterRect(),
															//		font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(0, -10),
															//		format: "0' Đk'", color: GUI.col_sell);
															//}
															//else
															//{
															//	GUI.TextShadedCenteredRect(unit_market_price_buy, pivot: new(0.50f, 1.00f), rect: group_item.GetOuterRect(),
															//		font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(0, -10),
															//		format: "0' Đk'", color: GUI.font_color_default);
															//}
														}
														else
														{
															var price_ratio = Maths.Normalize01(unit_market_price_sell, unit_market_price_buy);
															if (price_ratio < 0.95f)
															{
																var rect_text = GUI.TextShadedCenteredRect(-(1.00f - price_ratio), pivot: new(1.00f, 0.50f), rect: group_row_info.GetInnerRect(),
																	font: GUI.Font.Monaco, size: 12, box_shadow: false, offset: new(-80, 0), shadow: new(2, 2),
																	format: "P0", color: Color32BGRA.RedGreen(price_ratio.Pow3()).WithAlpha(180));

																GUI.DrawHoverTooltip("Profit is reduced due to high supply."u8, rect: rect_text);
															}

															GUI.TextShadedCenteredRect((unit_market_price_buy * amount_multiplier_abs).Ceil(), pivot: new(1.00f, 0.50f), rect: group_row_info.GetInnerRect(),
																font: GUI.Font.Superstar, size: 16, box_shadow: false, offset: new(-6, -7), shadow: new(2, 2),
																format: "0' Đk'", color: GUI.col_buy);

															GUI.TextShadedCenteredRect((unit_market_price_sell * amount_multiplier_abs).Ceil(), pivot: new(1.00f, 0.50f), rect: group_row_info.GetInnerRect(),
																font: GUI.Font.Superstar, size: 16, box_shadow: false, offset: new(-6, 7), shadow: new(2, 2),
																format: "0' Đk'", color: GUI.col_sell);
														}

														if (is_hovered) //GUI.IsHoveringRect(item_rect) group_item.IsHovered())
														{
															using (var tooltip = GUI.Tooltip.New())
															{
																//Span<Crafting.Requirement> reqs_buy = stackalloc[]
																//{
																//	Crafting.Requirement.Money(unit_market_price_sell)
																//	.WithFlags(add: Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite)
																//	with
																//	{
																//		snapping = 1.00f,
																//	}
																//};

																//Span<Crafting.Requirement> reqs_sell = stackalloc[]
																//{
																//	item.ToRequirement() with
																//	{
																//		amount = 1.00f,
																//		flags =  Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite
																//	}
																//};

																//var amount_multiplier_abs = item.quantity.Abs();

																GUI.DrawRequirements(context: ref context,
																	requirements: [req_buy],
																	amount_multiplier: amount_multiplier_abs,
																	evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
																	selectable: false,
																	highlight: true);

																GUI.SeparatorThick();

																GUI.DrawRequirements(context: ref context,
																	requirements: [req_sell],
																	amount_multiplier: amount_multiplier_abs,
																	evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
																	selectable: false,
																	highlight: true);

																//GUI.Separator(spacing: 24);

																//var availability = this.depot.CalculateStockAvailability(ref item.h_material.GetData(), ref h_location_depot.GetData());

																//GUI.LabelShaded("Score:"u8, availability.score, width: GUI.RmX);
																//GUI.LabelShaded("Score (Supply):"u8, availability.score_supply, width: GUI.RmX);
																//GUI.LabelShaded("Score (Demand):"u8, availability.score_demand, width: GUI.RmX);

																//GUI.LabelShaded("Base:"u8, availability.amount_base, width: GUI.RmX);
																//GUI.LabelShaded("Max:"u8, availability.amount_max, width: GUI.RmX);
															}
														}
													}

													GUI.SameLine();

													using (var group_row_buttons = GUI.Group.New(size: GUI.Rm))
													{
														//if (GUI.DrawButton())

														if (GUI.DrawCounter("input"u8,
														value: ref amount_multiplier,
														size: new(80, GUI.RmY),
														step: 1,
														min: 1,
														max: 1000,
														//max: amount_multiplier_max,
														format: Maths.NumberFormat.Int))
														{
															window.SetStoredData(hash, amount_multiplier);
														}

														GUI.SameLine();

														{
															var rm_x = GUI.RmX;

															if (GUI.DrawRequirementButton(ref context, requirements: [req_buy], text: "Buy"u8, size: new(rm_x * 0.50f, GUI.RmY), color: GUI.col_buy,
															amount_multiplier: amount_multiplier_abs,
															eval_flags: Crafting.EvaluateFlags.Prerequisite,
															error: amount_multiplier_abs == 0 || base_market_price <= 0.00f || amount_multiplier_max <= 0))
															{
																var rpc = new Depot.DEV_TradeRPC
																{
																	h_stockpile = h_stockpile,
																	stockpile_slot_index = i,
																	amount = amount_multiplier_abs
																};
																rpc.Send(ent_depot);
															}

															GUI.SameLine();

															if (GUI.DrawRequirementButton(ref context, requirements: [req_sell], text: "Sell"u8, size: new(rm_x * 0.50f, GUI.RmY), color: GUI.col_sell,
															amount_multiplier: amount_multiplier_abs,
															eval_flags: Crafting.EvaluateFlags.Prerequisite,
															error: amount_multiplier_abs == 0 || base_market_price <= 0.00f || item.quantity >= item.max))
															{
																var rpc = new Depot.DEV_TradeRPC
																{
																	h_stockpile = h_stockpile,
																	stockpile_slot_index = i,
																	amount = -amount_multiplier_abs
																};
																rpc.Send(ent_depot);
															}
														}
													}
												}
											}
										}

									}
									else
									{
										if (sameline) GUI.TrySameLine(item_cell_width);

										using (var hash = GUI.ID<Depot.Data, Shipment.Item>.Push(i))
										using (var group_item = GUI.Group.New(size: new(item_cell_width, item_cell_width + 12), padding: new(4)))
										{
											//group_item.DrawBackground(GUI.tex_slot_white, color: GUI.col_frame);
											//group_item.DrawBackground(GUI.tex_window_sidebar_c);
											group_item.DrawBackground(GUI.tex_panel, inner: true);

											//if (item.IsValid())
											{
												//GUI.DrawResourceSmall()
												GUI.DrawItem(item: ref item, size: new Vec2f(GUI.RmX).SubY(8), clip: false);
												var is_hovered = GUI.IsItemHovered();

												var is_selected = selected_stockpile_item_slot_cached == i;
												if (GUI.Selectable3(hash, rect: group_item.GetInnerRect(), selected: is_selected))
												{
													selected_stockpile_item_slot_cached.Toggle(i);
												}

												var unit_market_price_buy = depot.GetUnitBuyPrice(in item); // item.GetUnitMarketPrice();
												var unit_market_price_sell = depot.GetUnitSellPrice(in item); // item.GetUnitMarketPrice();

												if (false)
												{
													if (selected_stockpile_item_amount_cached > 0)
													{
														GUI.TextShadedCenteredRect(unit_market_price_buy * selected_amount_multiplier_abs, pivot: new(0.50f, 1.00f), rect: group_item.GetOuterRect(),
															font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(0, -10),
															format: "0' Đk'", color: GUI.col_buy);
													}
													else if (selected_stockpile_item_amount_cached < 0)
													{
														GUI.TextShadedCenteredRect(unit_market_price_sell * selected_amount_multiplier_abs, pivot: new(0.50f, 1.00f), rect: group_item.GetOuterRect(),
															font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(0, -10),
															format: "0' Đk'", color: GUI.col_sell);
													}
													else
													{
														GUI.TextShadedCenteredRect(unit_market_price_buy, pivot: new(0.50f, 1.00f), rect: group_item.GetOuterRect(),
															font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(0, -10),
															format: "0' Đk'", color: GUI.font_color_default);
													}
												}
												else
												{
													GUI.TextShadedCenteredRect(unit_market_price_buy * selected_amount_multiplier_abs, pivot: new(0.00f, 1.00f), rect: group_item.GetOuterRect(),
														font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(6, -14),
														format: "0' Đk'", color: GUI.col_buy);

													GUI.TextShadedCenteredRect(unit_market_price_sell * selected_amount_multiplier_abs, pivot: new(0.00f, 1.00f), rect: group_item.GetOuterRect(),
														font: GUI.Font.Monaco, size: 11, box_shadow: true, offset: new(6, -2),
														format: "0' Đk'", color: GUI.col_sell);
												}

												if (is_hovered) //GUI.IsHoveringRect(item_rect) group_item.IsHovered())
												{
													using (var tooltip = GUI.Tooltip.New())
													{
														var req_buy = Crafting.Requirement.Money(unit_market_price_sell)
														.WithFlags(add: Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite)
														with
														{
															snapping = 1.00f,
														};

														var req_sell = item.ToRequirement()
														with
														{
															amount = 1.00f,
															flags = Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite
														};

														//var amount_multiplier_abs = item.quantity.Abs();

														GUI.DrawRequirements(context: ref context,
															requirements: [req_buy],
															amount_multiplier: selected_amount_multiplier_abs,
															evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
															selectable: false,
															highlight: true);

														GUI.SeparatorThick();

														GUI.DrawRequirements(context: ref context,
															requirements: [req_sell],
															amount_multiplier: selected_amount_multiplier_abs,
															evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
															selectable: false,
															highlight: true);
													}
												}
											}
										}

										sameline = true;
									}
								}
							}

							if (!row_layout)
							{
								GUI.SeparatorThick();

								using (var group_trade = GUI.Group.New(size: new(GUI.RmX, 48)))
								{
									ref var selected_item = ref items_span.GetRefAtIndexOrNull(selected_stockpile_item_slot_cached);

									//Crafting.Context.NewFromCurrentCharacter(this.ent_depot, out var context, search_radius: 12.00f);
									//group_trade.DrawBackground(GUI.tex_window);

									//var amount_multiplier_abs = selected_stockpile_item_amount_cached.Abs();
									//var amount_multiplier_abs_clamped = amount_multiplier_abs;

									var amount_multiplier_max = 0;
									var base_market_price = 0.00f;
									if (selected_item.IsNotNull())
									{
										amount_multiplier_max = (int)selected_item.quantity;
										base_market_price = selected_item.GetUnitMarketPrice();
									}

									selected_amount_multiplier_abs_clamped = Maths.Min(selected_amount_multiplier_abs, Maths.Max(1, amount_multiplier_max));

									var req_buy = Crafting.Requirement.Money(base_market_price)
									.WithFlags(add: Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite)
									with
									{
										snapping = 1.00f,
									};

									var req_sell = selected_item.IsNotNull() ? selected_item.ToRequirement()
									with
									{
										amount = 1.00f,
										flags = Crafting.Requirement.Flags.Primary | Crafting.Requirement.Flags.Argument | Crafting.Requirement.Flags.Prerequisite
									} : default;

									using (var group_item_left = GUI.Group.New(size: new(GUI.RmX - 128 - 80, GUI.RmY), padding: new(6)))
									{
										group_item_left.DrawBackground(GUI.tex_window_popup_l, color: GUI.col_frame);
										var rm_x = GUI.RmX - GUI.RmY - 16;

										using (GUI.ID<Depot.Data, int>.Push(1))
										{
											using (var group_item = GUI.Group.New(size: new(rm_x * 0.50f, GUI.RmY)))
											{
												if (selected_item.IsNotNull())
												{
													var amount_new = (int)GUI.DrawRequirements(context: ref context,
														requirements: [req_sell],
														amount_multiplier: selected_amount_multiplier_abs,
														evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
														selectable: true).selected_value;

													if (amount_new != 0)
													{
														selected_stockpile_item_amount_cached = amount_new;
													}
												}
											}
										}

										{
											GUI.SameLine(8);

											using (var group_item = GUI.Group.New(size: new(GUI.RmY)))
											{
												GUI.TextShadedCentered("FOR"u8, font: GUI.Font.Editia, size: 16, pivot: new(0.50f, 0.50f));
											}
										}

										using (GUI.ID<Depot.Data, int>.Push(2))
										{
											GUI.SameLine(8);

											using (var group_item = GUI.Group.New(size: new(rm_x * 0.50f, GUI.RmY)))
											{
												if (selected_item.IsNotNull())
												{
													var amount_new = (int)GUI.DrawRequirements(context: ref context,
														requirements: [req_buy],
														amount_multiplier: selected_amount_multiplier_abs,
														evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
														selectable: true).selected_value;

													if (amount_new != 0)
													{
														selected_stockpile_item_amount_cached = (amount_new / base_market_price).RoundToInt();
													}
												}
											}
										}
									}

									GUI.SameLine();

									//if (GUI.ScrollInput(rect: group_amount.GetInnerRect(), ref selected_stockpile_item_amount_cached, step: 1, min: 1, max: 10))
									if (GUI.DrawCounter("input"u8,
									value: ref selected_stockpile_item_amount_cached,
									size: new(80, GUI.RmY),
									step: 1,
									min: 1,
									max: 1000,
									//max: amount_multiplier_max,
									format: Maths.NumberFormat.Int))
									{

									}

									GUI.SameLine();

									{
										if (GUI.DrawRequirementButton(ref context, requirements: [req_buy], text: "Buy"u8, size: new(64, GUI.RmY), color: GUI.col_buy,
										amount_multiplier: selected_amount_multiplier_abs,
										eval_flags: Crafting.EvaluateFlags.Prerequisite,
										error: selected_item.IsNull() || selected_amount_multiplier_abs == 0 || base_market_price <= 0.00f || amount_multiplier_max <= 0))
										{
											var rpc = new Depot.DEV_TradeRPC
											{
												h_stockpile = h_stockpile,
												stockpile_slot_index = selected_stockpile_item_slot_cached ?? -1,
												amount = selected_amount_multiplier_abs
											};
											rpc.Send(ent_depot);
										}

										if (selected_item.IsNotNull() && GUI.IsItemHovered())
										{
											using (var tooltip = GUI.Tooltip.New())
											{
												GUI.SeparatorThick();
												GUI.NewLine(8);

												var prd = selected_item.ToProduct()
												with
												{
													amount = 1.00f,
													amount_extra = 0.00f,
													flags = Crafting.Product.Flags.Primary
												};

												GUI.DrawProducts(context: ref context,
													products: [prd],
													evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
													amount_multiplier: selected_amount_multiplier_abs_clamped,
													selectable: false);
											}
										}
									}

									GUI.SameLine();

									{
										if (GUI.DrawRequirementButton(ref context, requirements: [req_sell], text: "Sell"u8, size: new(64, GUI.RmY), color: GUI.col_sell,
										amount_multiplier: selected_amount_multiplier_abs,
										eval_flags: Crafting.EvaluateFlags.Prerequisite,
										error: selected_item.IsNull() || selected_amount_multiplier_abs == 0 || base_market_price <= 0.00f || selected_item.quantity >= selected_item.max))
										{
											var rpc = new Depot.DEV_TradeRPC
											{
												h_stockpile = h_stockpile,
												stockpile_slot_index = selected_stockpile_item_slot_cached ?? -1,
												amount = -selected_amount_multiplier_abs
											};
											rpc.Send(ent_depot);
										}

										if (selected_item.IsNotNull() && GUI.IsItemHovered())
										{
											using (var tooltip = GUI.Tooltip.New())
											{
												GUI.SeparatorThick();
												GUI.NewLine(8);

												var unit_market_price_sell = depot.GetUnitSellPrice(in selected_item);
												var prd = Crafting.Product.Money(unit_market_price_sell)
												with
												{
													snapping = 1.00f,
													amount_extra = 0.00f,
													flags = Crafting.Product.Flags.Primary
												};

												GUI.DrawProducts(context: ref context,
													products: [prd],
													evaluation_flags: Crafting.EvaluateFlags.Prerequisite,
													amount_multiplier: selected_amount_multiplier_abs_clamped,
													selectable: false);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		[ISystem.GUI(ISystem.Mode.Single, ISystem.Scope.Region | ISystem.Scope.Global)]
		public static void OnGUI([Source.Owned] in Interactable.Data interactable, Entity ent_depot,
		[Source.Owned] in Depot.Data depot, [Source.Owned] in Transform.Data transform)
		//[Source.Owned] in Stockpile.Data stockpile)
		//[Source.Owned] in Entrance.Linkable.Data entrance_linkable,
		//[Source.Owned, Optional] in Faction.Data faction,
		//[Source.Owned, Optional] in Company.Data company)
		{
			if (interactable.IsActive())
			{
				var gui = new DepotGUI()
				{
					ent_depot = ent_depot,

					depot = depot,
					transform = transform,
					//stockpile = stockpile,
					//entrance_linkable = entrance_linkable,

					//h_faction = faction.id,
					//h_company = company.h_company,
				};
				gui.Submit();
			}
		}
#endif
	}
}
