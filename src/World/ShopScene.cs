using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_L;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_d;

[ScriptPath("res://src/World/ShopScene.cs")]
public partial class ShopScene : Node3D
{
	private enum Spot
	{
		None,
		Counter,
		Queue,
		Bench,
		Done
	}

	private sealed class Type2227_a
	{
		public Type863_A field18202_A;

		public string field18203_A;

		public Node3D field18204_A;

		public Node3D field18205_a;

		public Node3D field18206_B;

		public Node3D field18207_b;

		public MeshInstance3D field18208_A;

		public StandardMaterial3D field18209_A;

		public Label3D field18210_A;

		public Spot field18211_A;

		public int field18212_A = -1;

		public TicketState field18213_A = (TicketState)(-1);

		public bool field18214_A;

		public int field18215_a = int.MinValue;

		public bool field18216_a;

		public int field18217_B;

		public float field18218_A;

		public Aabb field18219_A;

		public float field18220_a = 1f;

		public int field18221_b;

		public float field18222_B;

		public Transform3D field18223_A = Transform3D.Identity;

		public bool field18224_B;
	}

	private sealed class Type2228_B
	{
		public string field18225_A;

		public string field18226_a;

		public string field18227_B;

		public Type1472_V.Kind field18228_A;

		public Aabb field18229_A;

		public MeshInstance3D field18230_A;

		public ShaderMaterial field18231_A;

		public float field18232_A;

		public float field18233_a;

		public int field18234_A;
	}

	private sealed class Type2229_b
	{
		public string field18235_A;

		public string field18236_a;

		public Node3D field18237_A;

		public Type1160_T field18238_A;

		public Type1309_U field18239_A;

		public bool field18240_A;

		public MeshInstance3D field18241_A;

		public MeshInstance3D field18242_a;

		public StandardMaterial3D field18243_A;

		public StandardMaterial3D field18244_a;

		public ShaderMaterial field18245_A;

		public Type2230_C field18246_A;

		public float field18247_A;

		public float field18248_a;

		public Node3D field18249_a;

		public float field18250_B;
	}

	private sealed class Type2230_C
	{
		public string field18251_A;

		public string field18252_a;

		public OmniLight3D[] field18253_A;

		public float[] field18254_A;

		public MeshInstance3D field18255_A;

		public StandardMaterial3D field18256_A;

		public Color field18257_A;

		public float field18258_A;

		public bool field18259_A;

		public float field18260_a = 1f;
	}

	public class Type2231_c : MethodName
	{
		public static readonly StringName field18261_A = "UpdateHudFraming";

		public static readonly StringName field18262_a = "BuildCamera";

		public static readonly StringName field18263_B = "RefreshView";

		public static readonly StringName field18264_b = "UnitsPerPixel";

		public static readonly StringName field18265_C = "MoveCamera";

		public static readonly StringName field18266_c = "SnapCamera";

		public static readonly StringName field18267_D = "UpdateCamera";

		public static readonly StringName field18268_d = "ApplyCamera";

		public static readonly StringName field18269_E = "CameraInputAllowed";

		public static readonly StringName field18270_e = "StopCameraInput";

		public static readonly StringName field18271_F = "ClampFocus";

		public static readonly StringName field18272_f = "StartFollow";

		public static readonly StringName field18273_G = "PanBy";

		public static readonly StringName field18274_g = "ZoomAt";

		public static readonly StringName field18275_H = "KeyboardPan";

		public static readonly StringName field18276_h = "CameraInput";

		public static readonly StringName field18277_I = "SetActive";

		public static readonly StringName field18278_i = "MarkerPos";

		public static readonly StringName field18279_J = "WorldToScreen";

		public static readonly StringName field18280_j = "FocusOn";

		public static readonly StringName field18281_K = "ResetCamera";

		public static readonly StringName field18282_k = "GoHotspot";

		public static readonly StringName field18283_L = "HotspotMarker";

		public static readonly StringName field18284_l = "OpenDoor";

		public static readonly StringName field18285_M = "_Ready";

		public static readonly StringName field18286_m = "_ExitTree";

		public static readonly StringName field18287_N = "_Process";

		public static readonly StringName field18288_n = "Subscribe";

		public static readonly StringName field18289_O = "Unsubscribe";

		public static readonly StringName field18290_o = "OnLoftChanged";

		public static readonly StringName field18291_P = "SnapLoftWeather";

		public static readonly StringName field18292_p = "UpdateLoftWeather";

		public static readonly StringName field18293_Q = "ApplyActive";

		public static readonly StringName field18294_q = "OnDayStarted";

		public static readonly StringName field18295_R = "OnSettingsChanged";

		public static readonly StringName field18296_r = "BuildStatic";

		public static readonly StringName field18297_S = "BuildPlaceholder";

		public static readonly StringName field18298_s = "UpdateDevices";

		public static readonly StringName field18299_T = "SyncDevices";

		public static readonly StringName field18300_t = "RoomOf";

		public static readonly StringName field18301_U = "ModelBounds";

		public static readonly StringName field18302_u = "BuildFx";

		public static readonly StringName field18303_V = "SetFxActive";

		public static readonly StringName field18304_v = "RefreshParticles";

		public static readonly StringName field18305_W = "ShowTrouble";

		public static readonly StringName field18306_w = "UpdateFx";

		public static readonly StringName field18307_X = "BuildScope";

		public static readonly StringName field18308_x = "OnScopeBought";

		public static readonly StringName field18309_Y = "BuildSmoke";

		public static readonly StringName field18310_y = "BuildDust";

		public static readonly StringName field18311_Z = "BuildTv";

		public static readonly StringName field18312_z = "RebuildHotspots";

		public static readonly StringName field18313_aA = "BuildHotspots";

		public static readonly StringName field18314_aa = "EnsureLabel";

		public static readonly StringName field18315_aB = "Box";

		public static readonly StringName field18316_ab = "AddShelf";

		public static readonly StringName field18317_aC = "AddHotspot";

		public static readonly StringName field18318_ac = "WorldInputAllowed";

		public static readonly StringName field18319_aD = "_Input";

		public static readonly StringName field18320_ad = "_UnhandledInput";

		public static readonly StringName field18321_aE = "OnHotspotActivated";

		public static readonly StringName field18322_ae = "StartDrink";

		public static readonly StringName field18323_aF = "UpdateDrink";

		public static readonly StringName field18324_af = "PlayerGesture";

		public static readonly StringName field18325_aG = "UpdateHover";

		public static readonly StringName field18326_ag = "ClearHover";

		public static readonly StringName field18327_aH = "ReleasePointer";

		public static readonly StringName field18328_ah = "HintFor";

		public static readonly StringName field18329_aI = "SpawnRipple";

		public static readonly StringName field18330_ai = "UpdateRipples";

		public static readonly StringName field18331_aJ = "OnCollectorCameUp";

		public static readonly StringName field18332_aj = "SyncCollector";

		public static readonly StringName field18333_aK = "RemoveCollector";

		public static readonly StringName field18334_ak = "AddCollectorHotspot";

		public static readonly StringName field18335_aL = "UpdateCollector";

		public static readonly StringName field18336_al = "BoardPhotoShown";

		public static readonly StringName field18337_aM = "BoardRibbonShown";

		public static readonly StringName field18338_am = "SyncBoard";

		public static readonly StringName field18339_aN = "SyncLoak";

		public static readonly StringName field18340_an = "PlaceLoak";

		public static readonly StringName field18341_aO = "RemoveLoak";

		public static readonly StringName field18342_ao = "AddLoakHotspot";

		public static readonly StringName field18343_aP = "UpdateLoak";

		public static readonly StringName field18344_ap = "LoftThingSpin";

		public static readonly StringName field18345_aQ = "LoftScreenGame";

		public static readonly StringName field18346_aq = "LoftThingNode";

		public static readonly StringName field18347_aR = "LoftThingGlow";

		public static readonly StringName field18348_ar = "LoftScreenLit";

		public static readonly StringName field18349_aS = "OnRestoChanged";

		public static readonly StringName field18350_as = "PropStands";

		public static readonly StringName field18351_aT = "SyncLoftThings";

		public static readonly StringName field18352_at = "RemoveThing";

		public static readonly StringName field18353_aU = "UpdateLoftThings";

		public static readonly StringName field18354_au = "SetRadio";

		public static readonly StringName field18355_aV = "SetTvHiss";

		public static readonly StringName field18356_av = "SetKonsol";

		public static readonly StringName field18357_aW = "SetFan";

		public static readonly StringName field18358_aw = "StopLoftSound";

		public static readonly StringName field18359_aX = "RackMarker";

		public static readonly StringName field18360_ax = "NightK";

		public static readonly StringName field18361_aY = "BuildLook";

		public static readonly StringName field18362_ay = "BuildRoof";

		public static readonly StringName field18363_aZ = "RemovePropLamps";

		public static readonly StringName field18364_az = "PrepareMeshes";

		public static readonly StringName field18365_BA = "ApplyQuality";

		public static readonly StringName field18366_Ba = "ApplyPost";

		public static readonly StringName field18367_BB = "UpdateLook";

		public static readonly StringName field18368_Bb = "ApplyLook";

		public static readonly StringName field18369_BC = "ApplyLamps";

		public static readonly StringName field18370_Bc = "FreeOverlays";

		public static readonly StringName field18371_BD = "HangPlaque";

		public static readonly StringName field18372_Bd = "SyncPlaque";

		public static readonly StringName field18373_BE = "SyncOldPlaque";

		public static readonly StringName field18374_Be = "SyncSobatPlaque";

		public static readonly StringName field18375_BF = "SyncCreatorPlaque";

		public static readonly StringName field18376_Bf = "WriteCreatorName";

		public static readonly StringName field18377_BG = "RevealPlaque";

		public static readonly StringName field18378_Bg = "BuildProps";

		public static readonly StringName field18379_BH = "PlaceProp";

		public static readonly StringName field18380_Bh = "WorldFlow";

		public static readonly StringName field18381_BI = "UpdateProps";

		public static readonly StringName field18382_Bi = "SnapDoor";

		public static readonly StringName field18383_BJ = "SomebodyInDoorway";

		public static readonly StringName field18384_Bj = "UpdateSign";

		public static readonly StringName field18385_BK = "OnShopOpenChanged";

		public static readonly StringName field18386_Bk = "UpdateClock";

		public static readonly StringName field18387_BL = "OnUpgradePurchased";

		public static readonly StringName field18388_Bl = "SyncProps";

		public static readonly StringName field18389_BM = "InOpenLane";

		public static readonly StringName field18390_Bm = "PopIn";

		public static readonly StringName field18391_BN = "TouchPress";

		public static readonly StringName field18392_Bn = "TouchInput";

		public static readonly StringName field18393_BO = "PinchBy";

		public static readonly StringName field18394_Bo = "WorldTap";

		public static readonly StringName field18395_BP = "ResetTouch";

		public static readonly StringName field18396_Bp = "SyncVlog";

		public static readonly StringName field18397_BQ = "PlaceVlog";

		public static readonly StringName field18398_Bq = "RemoveVlog";

		public static readonly StringName field18399_BR = "AddVlogHotspot";

		public static readonly StringName field18400_Br = "UpdateVlog";

		public static readonly StringName field18401_BS = "BuildWeather";

		public static readonly StringName field18402_Bs = "SnapWeather";

		public static readonly StringName field18403_BT = "UpdateWeather";

		public static readonly StringName field18404_Bt = "PowerCurve";

		public static readonly StringName field18405_BU = "FlashCurve";

		public static readonly StringName field18406_Bu = "OnLightning";

		public static readonly StringName field18407_BV = "ApplyWeather";

		public static readonly StringName field18408_Bv = "SetWeatherActive";

		public static readonly StringName field18409_BW = "EnsureRain";

		public static readonly StringName field18410_Bw = "SyncGenset";

		public static readonly StringName field18411_BX = "UpdateGenset";

		public static readonly StringName field18412_Bx = "UpdateSignDamage";

		public static readonly StringName field18413_BY = "EnsureSparks";
	}

	public class Type2232_D : PropertyName
	{
		public static readonly StringName field18414_A = "DefaultZoom";

		public static readonly StringName field18415_a = "DefaultFocus";

		public static readonly StringName field18416_B = "CameraAtDefault";

		public static readonly StringName field18417_b = "CameraZoomNow";

		public static readonly StringName field18418_C = "Camera";

		public static readonly StringName field18419_c = "Actors";

		public static readonly StringName field18420_D = "InputEnabled";

		public static readonly StringName field18421_d = "Active";

		public static readonly StringName field18422_E = "IsLoft";

		public static readonly StringName field18423_e = "Mine";

		public static readonly StringName field18424_F = "HoveredHotspot";

		public static readonly StringName field18425_f = "CameraSettled";

		public static readonly StringName field18426_G = "CameraZoom";

		public static readonly StringName field18427_g = "CameraFocusNow";

		public static readonly StringName field18428_H = "CameraFocusTarget";

		public static readonly StringName field18429_h = "CameraZoomTarget";

		public static readonly StringName field18430_I = "ParticlesAllowed";

		public static readonly StringName field18431_i = "Drinking";

		public static readonly StringName field18432_J = "DrinkStreamVisible";

		public static readonly StringName field18433_j = "CollectorMan";

		public static readonly StringName field18434_K = "CollectorRack";

		public static readonly StringName field18435_k = "CollectorStand";

		public static readonly StringName field18436_L = "BoardNode";

		public static readonly StringName field18437_l = "LoakShown";

		public static readonly StringName field18438_M = "LoakCart";

		public static readonly StringName field18439_m = "LoakMan";

		public static readonly StringName field18440_N = "KonsolPlaying";

		public static readonly StringName field18441_n = "FanTurning";

		public static readonly StringName field18442_O = "RadioPlaying";

		public static readonly StringName field18443_o = "ClickedRack";

		public static readonly StringName field18444_P = "LookMinute";

		public static readonly StringName field18445_p = "PlaqueShown";

		public static readonly StringName field18446_Q = "OldPlaqueShown";

		public static readonly StringName field18447_q = "CreatorPlaqueShown";

		public static readonly StringName field18448_R = "CreatorPlaqueText";

		public static readonly StringName field18449_r = "CreatorPlaqueTextWidth";

		public static readonly StringName field18450_S = "CreatorPlaquePos";

		public static readonly StringName field18451_s = "PlaqueRevealing";

		public static readonly StringName field18452_T = "VlogMan";

		public static readonly StringName field18453_t = "VlogShown";

		public static readonly StringName field18454_U = "RainLevel";

		public static readonly StringName field18455_u = "PowerLevel";

		public static readonly StringName field18456_V = "GensetShown";

		public static readonly StringName field18457_v = "LampEnergy";

		public static readonly StringName field18458_W = "_focus";

		public static readonly StringName field18459_w = "_focusFrom";

		public static readonly StringName field18460_X = "_focusTo";

		public static readonly StringName field18461_x = "_zoom";

		public static readonly StringName field18462_Y = "_zoomFrom";

		public static readonly StringName field18463_y = "_zoomTo";

		public static readonly StringName field18464_Z = "_tweenT";

		public static readonly StringName field18465_z = "_tweenDur";

		public static readonly StringName field18466_aA = "_follow";

		public static readonly StringName field18467_aa = "_camRight";

		public static readonly StringName field18468_aB = "_camUp";

		public static readonly StringName field18469_ab = "_camFwd";

		public static readonly StringName field18470_aC = "_viewSize";

		public static readonly StringName field18471_ac = "_fitSize";

		public static readonly StringName field18472_aD = "_panRect";

		public static readonly StringName field18473_ad = "_dragging";

		public static readonly StringName field18474_aE = "_dragButton";

		public static readonly StringName field18475_ae = "_hudFraming";

		public static readonly StringName field18476_aF = "_panKeysStale";

		public static readonly StringName field18477_af = "_lastFocusCallMs";

		public static readonly StringName field18478_aG = "_focusCalled";

		public static readonly StringName field18479_ag = "_built";

		public static readonly StringName field18480_aH = "_subscribed";

		public static readonly StringName field18481_ah = "_time";

		public static readonly StringName field18482_aI = "_static";

		public static readonly StringName field18483_ai = "_devPass";

		public static readonly StringName field18484_aJ = "_devPoll";

		public static readonly StringName field18485_aj = "_devDirty";

		public static readonly StringName field18486_aK = "_devSnap";

		public static readonly StringName field18487_ak = "_smoke";

		public static readonly StringName field18488_aL = "_dust";

		public static readonly StringName field18489_al = "_dustMat";

		public static readonly StringName field18490_aM = "_beam";

		public static readonly StringName field18491_am = "_beamMat";

		public static readonly StringName field18492_aN = "_tvMat";

		public static readonly StringName field18493_an = "_fx";

		public static readonly StringName field18494_aO = "_hoverByCustomer";

		public static readonly StringName field18495_ao = "_label";

		public static readonly StringName field18496_aP = "_mouse";

		public static readonly StringName field18497_ap = "_mouseKnown";

		public static readonly StringName field18498_aQ = "_handCursor";

		public static readonly StringName field18499_aq = "_flavourCooldown";

		public static readonly StringName field18500_aR = "_drinking";

		public static readonly StringName field18501_ar = "_drinkGlug";

		public static readonly StringName field18502_aS = "_drinkHasTap";

		public static readonly StringName field18503_as = "_drinkTap";

		public static readonly StringName field18504_aT = "_drinkLine";

		public static readonly StringName field18505_at = "_drinkStream";

		public static readonly StringName field18506_aU = "_collector";

		public static readonly StringName field18507_au = "_collectorId";

		public static readonly StringName field18508_aV = "_collectorBox";

		public static readonly StringName field18509_av = "_collectorComes";

		public static readonly StringName field18510_aW = "_boardNode";

		public static readonly StringName field18511_aw = "_loakCart";

		public static readonly StringName field18512_aX = "_loakMan";

		public static readonly StringName field18513_ax = "_loakBox";

		public static readonly StringName field18514_aY = "_radioOn";

		public static readonly StringName field18515_ay = "_tvOn";

		public static readonly StringName field18516_aZ = "_konsolOn";

		public static readonly StringName field18517_az = "_fanOn";

		public static readonly StringName field18518_BA = "_stoolBlocked";

		public static readonly StringName field18519_Ba = "_env";

		public static readonly StringName field18520_BB = "_key";

		public static readonly StringName field18521_Bb = "_fill";

		public static readonly StringName field18522_BC = "_sun";

		public static readonly StringName field18523_Bc = "_overlay";

		public static readonly StringName field18524_BD = "_vignetteMat";

		public static readonly StringName field18525_Bd = "_lookMinute";

		public static readonly StringName field18526_BE = "_quality";

		public static readonly StringName field18527_Be = "_saver";

		public static readonly StringName field18528_BF = "_sunOn";

		public static readonly StringName field18529_Bf = "_lampLights";

		public static readonly StringName field18530_BG = "_flicker";

		public static readonly StringName field18531_Bg = "_flickerBurst";

		public static readonly StringName field18532_BH = "_flickerWait";

		public static readonly StringName field18533_Bh = "_plaque";

		public static readonly StringName field18534_BI = "_sobat";

		public static readonly StringName field18535_Bi = "_creator";

		public static readonly StringName field18536_BJ = "_plaqueEn";

		public static readonly StringName field18537_Bj = "_creatorEn";

		public static readonly StringName field18538_BK = "_creatorLabel";

		public static readonly StringName field18539_Bk = "_creatorPos";

		public static readonly StringName field18540_BL = "_props";

		public static readonly StringName field18541_Bl = "_door";

		public static readonly StringName field18542_BM = "_doorSign";

		public static readonly StringName field18543_Bm = "_handHour";

		public static readonly StringName field18544_BN = "_handMinute";

		public static readonly StringName field18545_Bn = "_handSecond";

		public static readonly StringName field18546_BO = "_drawer";

		public static readonly StringName field18547_Bo = "_notchWall";

		public static readonly StringName field18548_BP = "_doorSignRest";

		public static readonly StringName field18549_Bp = "_handHourRest";

		public static readonly StringName field18550_BQ = "_handMinuteRest";

		public static readonly StringName field18551_Bq = "_handSecondRest";

		public static readonly StringName field18552_BR = "_drawerRest";

		public static readonly StringName field18553_Br = "_doorClosedYaw";

		public static readonly StringName field18554_BS = "_doorOpenYaw";

		public static readonly StringName field18555_Bs = "_doorOpen01";

		public static readonly StringName field18556_BT = "_doorSwing";

		public static readonly StringName field18557_Bt = "_doorHold";

		public static readonly StringName field18558_BU = "_propsPoll";

		public static readonly StringName field18559_Bu = "_signTarget";

		public static readonly StringName field18560_BV = "_signTurn";

		public static readonly StringName field18561_Bv = "_signAtRest";

		public static readonly StringName field18562_BW = "_signFront";

		public static readonly StringName field18563_Bw = "_drawerT";

		public static readonly StringName field18564_BX = "_clockMinute";

		public static readonly StringName field18565_Bx = "_clockSecond";

		public static readonly StringName field18566_BY = "_upgradeNodes";

		public static readonly StringName field18567_By = "_posMat";

		public static readonly StringName field18568_BZ = "_propsDirty";

		public static readonly StringName field18569_Bz = "_spotsDirty";

		public static readonly StringName field18570_bA = "_fingerA";

		public static readonly StringName field18571_ba = "_fingerB";

		public static readonly StringName field18572_bB = "_posA";

		public static readonly StringName field18573_bb = "_posB";

		public static readonly StringName field18574_bC = "_downA";

		public static readonly StringName field18575_bc = "_touchMoved";

		public static readonly StringName field18576_bD = "_tapByCustomer";

		public static readonly StringName field18577_bd = "_tapSpotUntil";

		public static readonly StringName field18578_bE = "_vlogMan";

		public static readonly StringName field18579_be = "_vlogBox";

		public static readonly StringName field18580_bF = "_rainK";

		public static readonly StringName field18581_bf = "_powerK";

		public static readonly StringName field18582_bG = "_fanK";

		public static readonly StringName field18583_bg = "_flash";

		public static readonly StringName field18584_bH = "_ledK";

		public static readonly StringName field18585_bh = "_powerOn";

		public static readonly StringName field18586_bI = "_powerT";

		public static readonly StringName field18587_bi = "_flashT";

		public static readonly StringName field18588_bJ = "_sparkIn";

		public static readonly StringName field18589_bj = "_rainRoot";

		public static readonly StringName field18590_bK = "_exhaust";

		public static readonly StringName field18591_bk = "_sparks";

		public static readonly StringName field18592_bL = "_rainMat";

		public static readonly StringName field18593_bl = "_wetMat";

		public static readonly StringName field18594_bM = "_paneMat";

		public static readonly StringName field18595_bm = "_scopeMat";

		public static readonly StringName field18596_bN = "_tvQuad";

		public static readonly StringName field18597_bn = "_genset";

		public static readonly StringName field18598_bO = "_gensetBody";

		public static readonly StringName field18599_bo = "_gensetBodyRest";
	}

	public class Type2233_d : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2235_e
	{
		public Node3D field18605_A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2236_F
	{
		public Node3D field18606_A;

		public Aabb field18607_A;

		public bool field18608_A;
	}

	[CompilerGenerated]
	private sealed class Type2238_G
	{
		public Type2213_D field18610_A;

		public ShopScene field18611_A;

		internal void Method19022_A(float P_0, float P_1, float P_2, float P_3)
		{
			(int cx, int cz) tuple = field18610_A.Method18681_A(new Vector3(P_0, 0f, P_1));
			int item = tuple.cx;
			int item2 = tuple.cz;
			(int cx, int cz) tuple2 = field18610_A.Method18681_A(new Vector3(P_2, 0f, P_3));
			int item3 = tuple2.cx;
			int item4 = tuple2.cz;
			for (int i = item2; i <= item4; i++)
			{
				for (int j = item; j <= item3; j++)
				{
					if (field18610_A.Method18679_a(j, i))
					{
						field18610_A.Method18680_A(j, i, false);
						field18611_A.field18053_a.Add((j, i));
					}
				}
			}
		}

		internal void Method19023_A()
		{
			if (GodotObject.IsInstanceValid(field18611_A) && field18611_A.LoakShown && field18611_A.Active)
			{
				Type841_x.Audio?.Method561_A("loak_call", -10f, 1f, 0f, 2f);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2239_g
	{
		public Node3D field18612_A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2240_H
	{
		public Font field18613_A;
	}

	private const float field17947_A = 45f;

	private const float field17948_a = -30f;

	private const float field17949_B = 40f;

	private const float field17950_b = 1.7777778f;

	public const float field17951_C = 0.75f;

	public const float field17952_c = 2.6f;

	private const float field17953_D = 14f;

	private Vector3 field17954_A;

	private Vector3 field17955_a;

	private Vector3 field17956_B;

	private float field17957_d = 1f;

	private float field17958_E = 1f;

	private float field17959_e = 1f;

	private float field17960_F = 1f;

	private float field17961_f = 0.6f;

	private bool field17962_A;

	private Vector3 field17963_b = Vector3.Right;

	private Vector3 field17964_C = Vector3.Up;

	private Vector3 field17965_c = Vector3.Forward;

	private Vector2 field17966_A = new Vector2(1920f, 1080f);

	private float field17967_G = 10.4f;

	private Rect2 field17968_A;

	private bool field17969_a;

	private MouseButton field17970_A;

	private bool field17971_B;

	private bool field17972_b;

	private const float field17973_g = 0.94f;

	private ulong field17974_A;

	private bool field17975_C;

	[CompilerGenerated]
	private Type2220_g field17976_A;

	[CompilerGenerated]
	private Camera3D field17977_A;

	[CompilerGenerated]
	private ActorManager field17978_A;

	[CompilerGenerated]
	private bool field17979_c = true;

	[CompilerGenerated]
	private bool field17980_D = true;

	[CompilerGenerated]
	private readonly bool field17981_d;

	[CompilerGenerated]
	private static bool field17982_E;

	[CompilerGenerated]
	private Vector2? field17983_A;

	private bool field17984_e;

	private bool field17985_F;

	private double field17986_A;

	private Node3D field17987_A;

	private const float field17988_H = 2.4f;

	private const float field17989_h = 0.15f;

	private const float field17990_I = 0.2f;

	private const float field17991_i = 0.34f;

	private readonly System.Collections.Generic.Dictionary<Type863_A, Type2227_a> field17992_A = new System.Collections.Generic.Dictionary<Type863_A, Type2227_a>();

	private readonly List<Type2227_a> field17993_A = new List<Type2227_a>();

	private readonly List<Type863_A> field17994_A = new List<Type863_A>();

	private readonly HashSet<Type863_A> field17995_A = new HashSet<Type863_A>();

	private int field17996_A;

	private float field17997_J;

	private bool field17998_f = true;

	private bool field17999_G;

	private static QuadMesh field18000_A;

	private static QuadMesh field18001_a;

	private static StandardMaterial3D field18002_A;

	private const float field18003_j = 0.2f;

	private const float field18004_K = 0.115f;

	private GpuParticles3D field18005_A;

	private GpuParticles3D field18006_a;

	private StandardMaterial3D field18007_a;

	private MeshInstance3D field18008_A;

	private ShaderMaterial field18009_A;

	private ShaderMaterial field18010_a;

	private Type2230_C field18011_A;

	private Node3D field18012_a;

	public static bool field18013_g;

	private readonly List<Type2228_B> field18014_A = new List<Type2228_B>();

	private Type2228_B field18015_A;

	private bool field18016_H;

	private Type2244_I field18017_A;

	private Vector2 field18018_a;

	private bool field18019_h;

	private bool field18020_I;

	private double field18021_a;

	private readonly List<(MeshInstance3D node, ShaderMaterial mat, float t)> field18022_A = new List<(MeshInstance3D, ShaderMaterial, float)>();

	private static BoxMesh field18023_A;

	private bool field18024_i;

	private bool field18025_J;

	private bool field18026_j;

	private Vector3 field18027_D;

	private string field18028_A;

	private MeshInstance3D field18029_a;

	private static PlaneMesh field18030_A;

	private static readonly string[] field18031_A = new string[3]
	{
		Type870_c.Method6860_d("Glek, glek... segar! Lanjut kerja."),
		Type870_c.Method6860_d("Minum dulu, biar fokus."),
		Type870_c.Method6860_d("Air putih memang paling mantap.")
	};

	private static readonly string[] field18032_a = new string[3]
	{
		Type870_c.Method6860_d("Es tehnya masih ada. Nanti saja, deh."),
		Type870_c.Method6860_d("Hmm... tinggal sambal sama telur."),
		Type870_c.Method6860_d("Dingin... enak juga berdiri di sini.")
	};

	public const string field18033_a = "kolektor_spot";

	private static readonly float[] field18034_A = new float[3] { 0.62f, 0.42f, 0.45f };

	private const float field18035_k = 0.72f;

	private Actor field18036_A;

	private string field18037_B;

	private Aabb field18038_A;

	private bool field18039_K;

	private readonly List<(int x, int z)> field18040_A = new List<(int, int)>();

	[CompilerGenerated]
	private int field18041_a = -1;

	[CompilerGenerated]
	private Vector3 field18042_d;

	private readonly System.Collections.Generic.Dictionary<int, StandardMaterial3D> field18043_A = new System.Collections.Generic.Dictionary<int, StandardMaterial3D>();

	private readonly System.Collections.Generic.Dictionary<int, StandardMaterial3D> field18044_a = new System.Collections.Generic.Dictionary<int, StandardMaterial3D>();

	private Node3D field18045_B;

	private static readonly Color[] field18046_A = new Color[4]
	{
		new Color("#6B5A47"),
		new Color("#A5662E"),
		new Color("#B9C0C8"),
		new Color("#E0B02A")
	};

	public const string field18047_b = "loak_spot";

	public static readonly Vector3 field18048_E = new Vector3(-2.12f, 0f, 5.55f);

	public const float field18049_L = 90f;

	private Node3D field18050_b;

	private Actor field18051_a;

	private Aabb field18052_a;

	private readonly List<(int x, int z)> field18053_a = new List<(int, int)>();

	public const string field18054_C = "music_radio";

	public const string field18055_c = "music_shop_b";

	public static readonly float field18056_l = -12f + Mathf.LinearToDb(1.32f);

	public static readonly string[] field18057_B = new string[2] { "music_radio_b", "music_radio_c" };

	public static int field18058_B = -1;

	public const string field18059_D = "music_konsol";

	public const string field18060_d = "fan_iron_loop";

	private readonly System.Collections.Generic.Dictionary<string, Type2229_b> field18061_A = new System.Collections.Generic.Dictionary<string, Type2229_b>();

	private readonly List<string> field18062_A = new List<string>();

	private bool field18063_k;

	private bool field18064_L;

	private bool field18065_l;

	private bool field18066_M;

	private readonly HashSet<int> field18067_A = new HashSet<int>();

	private bool field18068_m;

	[CompilerGenerated]
	private int field18069_b = -1;

	private Godot.Environment field18070_A;

	private DirectionalLight3D field18071_A;

	private DirectionalLight3D field18072_a;

	private DirectionalLight3D field18073_B;

	private CanvasLayer field18074_A;

	private ShaderMaterial field18075_B;

	private readonly List<Type2230_C> field18076_A = new List<Type2230_C>();

	private readonly List<StandardMaterial3D> field18077_A = new List<StandardMaterial3D>();

	private readonly System.Collections.Generic.Dictionary<Material, StandardMaterial3D> field18078_A = new System.Collections.Generic.Dictionary<Material, StandardMaterial3D>();

	private float field18079_M = -999f;

	private Type2249_J field18080_A;

	private int field18081_C = -1;

	private bool field18082_N;

	private bool field18083_n = true;

	private bool field18084_O = true;

	private float field18085_m = 1f;

	private float field18086_N;

	private float field18087_n = 4f;

	private const string field18088_E = "res://assets/models/hadiah/plakat_tamu.glb";

	private const string field18089_e = "res://assets/models/hadiah/plakat_tamu_en.glb";

	private const string field18090_F = "res://assets/models/hadiah/plakat_sobat.glb";

	private const string field18091_f = "res://assets/models/hadiah/plakat_kreator.glb";

	private const string field18092_G = "res://assets/models/hadiah/plakat_kreator_en.glb";

	private static readonly Vector3 field18093_e = new Vector3(0f, 1.78f, 4.9f);

	private static readonly Vector3 field18094_F = new Vector3(0f, 1.1f, 4.9f);

	private static readonly Vector3 field18095_f = new Vector3(0f, 2.41f, 4.9f);

	private const float field18096_O = 90f;

	private Node3D field18097_C;

	private Node3D field18098_c;

	private Node3D field18099_D;

	private bool field18100_o;

	private bool field18101_P;

	private Label3D field18102_A;

	private Vector3 field18103_G;

	private static readonly Vector3 field18104_g = new Vector3(0f, -0.092f, 0.0425f);

	private const float field18105_o = 0.288f;

	private const float field18106_P = 0.00084f;

	private const float field18107_p = 0.00054f;

	private const int field18108_c = 64;

	private static readonly Color field18109_A = new Color(0.118f, 0.133f, 0.349f);

	[CompilerGenerated]
	private float field18110_Q;

	private const float field18111_q = 5.5f;

	private const float field18112_R = 0.7f;

	private const float field18113_r = 4.5f;

	[CompilerGenerated]
	private bool field18114_p;

	private const double field18115_B = 1.0;

	private const double field18116_b = 0.25;

	private const float field18117_S = 0.13f;

	private Node3D field18118_d;

	private Node3D field18119_E;

	private Node3D field18120_e;

	private Node3D field18121_F;

	private Node3D field18122_f;

	private Node3D field18123_G;

	private Node3D field18124_g;

	private Node3D field18125_H;

	private Basis field18126_A;

	private Basis field18127_a;

	private Basis field18128_B;

	private Basis field18129_b;

	private Vector3 field18130_H;

	private float field18131_s;

	private float field18132_T;

	private float field18133_t;

	private float field18134_U;

	private double field18135_C;

	private double field18136_c;

	private int field18137_D = -1;

	private float field18138_u;

	private bool field18139_Q;

	private bool field18140_q;

	private float field18141_V = -1f;

	private float field18142_v = -999f;

	private int field18143_d = -1;

	private readonly List<Node3D> field18144_A = new List<Node3D>();

	private Node3D[] field18145_A = System.Array.Empty<Node3D>();

	private ShaderMaterial field18146_b;

	private bool field18147_R = true;

	private readonly HashSet<string> field18148_A = new HashSet<string>();

	private bool field18149_r;

	public const float field18150_W = 30f;

	private const double field18151_D = 1.8;

	private int field18152_E = -1;

	private int field18153_e = -1;

	private Vector2 field18154_B;

	private Vector2 field18155_b;

	private Vector2 field18156_C;

	private bool field18157_S;

	private Type2228_B field18158_a;

	private bool field18159_s;

	private double field18160_d;

	public const string field18161_g = "vlog_spot";

	public static readonly Vector3 field18162_h = new Vector3(-2.15f, 0f, 5.45f);

	public const float field18163_w = 78f;

	private Actor field18164_B;

	private Aabb field18165_B;

	private (int x, int z)? field18166_A;

	private const string field18167_H = "res://assets/models/events/genset.glb";

	private static readonly Vector3 field18168_I = new Vector3(-0.72f, -0.03f, 6.78f);

	private const float field18169_X = 38f;

	private const float field18170_x = 5f;

	private const float field18171_Y = 9.5f;

	private Type2202_b field18172_A;

	private float field18173_y;

	private float field18174_Z = 1f;

	private float field18175_z = 1f;

	private float field18176_aA;

	private float field18177_aa = 1f;

	private bool field18178_T = true;

	private double field18179_E = 99.0;

	private double field18180_e = -1.0;

	private double field18181_F = 2.0;

	private Node3D field18182_h;

	private GpuParticles3D field18183_B;

	private GpuParticles3D field18184_b;

	private ShaderMaterial field18185_C;

	private ShaderMaterial field18186_c;

	private ShaderMaterial field18187_D;

	private ShaderMaterial field18188_d;

	private MeshInstance3D field18189_B;

	private Node3D field18190_I;

	private Node3D field18191_i;

	private Vector3 field18192_i;

	private readonly List<(int cx, int cz)> field18193_B = new List<(int, int)>();

	private Type2230_C field18194_a;

	private readonly List<(StandardMaterial3D mat, float energy)> field18195_A = new List<(StandardMaterial3D, float)>();

	public float DefaultZoom
	{
		get
		{
			if (!field17971_B)
			{
				return 1f;
			}
			return 0.94f;
		}
	}

	public Vector3 DefaultFocus
	{
		get
		{
			if (!field17971_B)
			{
				return Layout.field17927_A;
			}
			float num = field17967_G * field17966_A.X / Mathf.Max(1f, field17966_A.Y);
			return Layout.field17927_A - field17963_b * (0.5f * num * 0.06382978f);
		}
	}

	public bool CameraAtDefault
	{
		get
		{
			if (field17956_B.DistanceSquaredTo(DefaultFocus) < 0.0004f)
			{
				return Mathf.Abs(field17959_e - DefaultZoom) < 0.005f;
			}
			return false;
		}
	}

	public float CameraZoomNow => field17957_d;

	public Type2220_g Layout
	{
		[CompilerGenerated]
		get
		{
			return field17976_A;
		}
		[CompilerGenerated]
		private set
		{
			field17976_A = value;
		}
	}

	public Camera3D Camera
	{
		[CompilerGenerated]
		get
		{
			return field17977_A;
		}
		[CompilerGenerated]
		private set
		{
			field17977_A = value;
		}
	}

	public ActorManager Actors
	{
		[CompilerGenerated]
		get
		{
			return field17978_A;
		}
		[CompilerGenerated]
		private set
		{
			field17978_A = value;
		}
	}

	public bool InputEnabled
	{
		[CompilerGenerated]
		get
		{
			return field17979_c;
		}
		[CompilerGenerated]
		set
		{
			field17979_c = value;
		}
	}

	public bool Active
	{
		[CompilerGenerated]
		get
		{
			return field17980_D;
		}
		[CompilerGenerated]
		private set
		{
			field17980_D = value;
		}
	}

	public bool IsLoft
	{
		[CompilerGenerated]
		get
		{
			return field17981_d;
		}
		[CompilerGenerated]
		init
		{
			field17981_d = value;
		}
	}

	private bool Mine
	{
		get
		{
			if (!IsLoft)
			{
				return Type841_x.Shop == this;
			}
			return Type841_x.Loft == this;
		}
	}

	public static bool EaseCameraInScenarios
	{
		[CompilerGenerated]
		get
		{
			return field17982_E;
		}
		[CompilerGenerated]
		set
		{
			field17982_E = value;
		}
	}

	public Vector2? HoverPointer
	{
		[CompilerGenerated]
		get
		{
			return field17983_A;
		}
		[CompilerGenerated]
		set
		{
			field17983_A = value;
		}
	}

	public string HoveredHotspot => field18015_A?.field18225_A;

	public bool CameraSettled
	{
		get
		{
			if (field17960_F >= 1f)
			{
				return !field17962_A;
			}
			return false;
		}
	}

	public float CameraZoom => field17957_d;

	public Vector3 CameraFocusNow => field17954_A;

	public Vector3 CameraFocusTarget => field17956_B;

	public float CameraZoomTarget => field17959_e;

	private Type1218_G Game
	{
		get
		{
			if (Type841_x.Sim != null)
			{
				bool num;
				if (!IsLoft)
				{
					if (Type841_x.Shop == this)
					{
						goto IL_0030;
					}
					num = Type841_x.Shop == null;
				}
				else
				{
					num = Type841_x.Loft == this;
				}
				if (num)
				{
					goto IL_0030;
				}
			}
			return null;
			IL_0030:
			return Type841_x.Sim;
		}
	}

	private bool ParticlesAllowed
	{
		get
		{
			if (!field18082_N && !field18013_g)
			{
				return !Type976_p.NoGpuParticles;
			}
			return false;
		}
	}

	public bool Drinking => field18024_i;

	public bool DrinkStreamVisible
	{
		get
		{
			if (field18029_a != null && GodotObject.IsInstanceValid(field18029_a))
			{
				return field18029_a.Visible;
			}
			return false;
		}
	}

	public Actor CollectorMan
	{
		get
		{
			if (field18036_A == null || !GodotObject.IsInstanceValid(field18036_A) || field18036_A.Removing)
			{
				return null;
			}
			return field18036_A;
		}
	}

	public int CollectorRack
	{
		[CompilerGenerated]
		get
		{
			return field18041_a;
		}
		[CompilerGenerated]
		private set
		{
			field18041_a = value;
		}
	}

	public Vector3 CollectorStand
	{
		[CompilerGenerated]
		get
		{
			return field18042_d;
		}
		[CompilerGenerated]
		private set
		{
			field18042_d = value;
		}
	}

	public Node3D BoardNode
	{
		get
		{
			for (int i = 0; i < field18145_A.Length && i < Layout.field17933_A.Count; i++)
			{
				if (Layout.field17933_A[i].field17910_A == "k_papankoleksi")
				{
					Node3D node3D = field18145_A[i];
					if (node3D != null && GodotObject.IsInstanceValid(node3D))
					{
						return node3D;
					}
				}
			}
			return null;
		}
	}

	public bool LoakShown
	{
		get
		{
			if (field18050_b != null)
			{
				return GodotObject.IsInstanceValid(field18050_b);
			}
			return false;
		}
	}

	public Node3D LoakCart
	{
		get
		{
			if (!LoakShown)
			{
				return null;
			}
			return field18050_b;
		}
	}

	public Actor LoakMan
	{
		get
		{
			if (field18051_a == null || !GodotObject.IsInstanceValid(field18051_a))
			{
				return null;
			}
			return field18051_a;
		}
	}

	public static string RadioSong
	{
		get
		{
			List<string> radioSongs = RadioSongs;
			return radioSongs[(field18058_B % radioSongs.Count + radioSongs.Count) % radioSongs.Count];
		}
	}

	public static List<string> RadioSongs
	{
		get
		{
			List<string> list = new List<string> { Method18999_J("music_radio") ? "music_radio" : "music_shop_b" };
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.Method11895_O("suara"))
			{
				string[] array = field18057_B;
				foreach (string text in array)
				{
					if (Method18999_J(text))
					{
						list.Add(text);
					}
				}
			}
			return list;
		}
	}

	public bool KonsolPlaying => field18065_l;

	public bool FanTurning => field18066_M;

	public bool RadioPlaying => field18063_k;

	public int ClickedRack
	{
		[CompilerGenerated]
		get
		{
			return field18069_b;
		}
		[CompilerGenerated]
		private set
		{
			field18069_b = value;
		}
	}

	private float LookMinute
	{
		get
		{
			// Night is a visual cue. Never advance orders, payments or the day clock.
			if (Game?.OutageNow == true && !IsLoft) return 1380f;
			if (!(Type2248_i.field18718_t >= 0f))
			{
				if (Game == null || Type841_x.State == null)
				{
					return 984f;
				}
				return Type841_x.State.Minute;
			}
			return Type2248_i.field18718_t;
		}
	}

	public bool PlaqueShown
	{
		get
		{
			if (field18098_c != null)
			{
				return GodotObject.IsInstanceValid(field18098_c);
			}
			return false;
		}
	}

	public bool OldPlaqueShown
	{
		get
		{
			if (field18097_C != null)
			{
				return GodotObject.IsInstanceValid(field18097_C);
			}
			return false;
		}
	}

	public bool CreatorPlaqueShown
	{
		get
		{
			if (field18099_D != null)
			{
				return GodotObject.IsInstanceValid(field18099_D);
			}
			return false;
		}
	}

	public string CreatorPlaqueText
	{
		get
		{
			if (!CreatorPlaqueShown || field18102_A == null)
			{
				return "";
			}
			return field18102_A.Text.Replace('\n', ' ');
		}
	}

	public float CreatorPlaqueTextWidth
	{
		[CompilerGenerated]
		get
		{
			return field18110_Q;
		}
		[CompilerGenerated]
		private set
		{
			field18110_Q = value;
		}
	}

	public Vector3 CreatorPlaquePos => field18103_G;

	public bool PlaqueRevealing
	{
		[CompilerGenerated]
		get
		{
			return field18114_p;
		}
		[CompilerGenerated]
		private set
		{
			field18114_p = value;
		}
	}

	public Vector3? PosScreenPoint
	{
		get
		{
			for (int i = 0; i < field18145_A.Length && i < Layout.field17933_A.Count; i++)
			{
				Type2218_f type2218_f = Layout.field17933_A[i];
				if (type2218_f.field17910_A != "komputer")
				{
					continue;
				}
				Node3D node3D = field18145_A[i];
				if (node3D != null && GodotObject.IsInstanceValid(node3D))
				{
					if (!(node3D.FindChild("Screen", recursive: true, owned: false) is Node3D node3D2))
					{
						return Method18833_D(type2218_f.field17910_A)?.GetCenter();
					}
					return new Transform3D(new Basis(Vector3.Up, Mathf.DegToRad(type2218_f.field17913_A)), type2218_f.field17912_A) * (node3D.GlobalTransform.AffineInverse() * node3D2.GlobalPosition);
				}
			}
			return null;
		}
	}

	public Actor VlogMan
	{
		get
		{
			if (field18164_B == null || !GodotObject.IsInstanceValid(field18164_B))
			{
				return null;
			}
			return field18164_B;
		}
	}

	public bool VlogShown => VlogMan != null;

	public float RainLevel => field18173_y;

	public float PowerLevel => field18174_Z;

	public bool GensetShown
	{
		get
		{
			if (field18190_I != null)
			{
				return GodotObject.IsInstanceValid(field18190_I);
			}
			return false;
		}
	}

	public float LampEnergy
	{
		get
		{
			float num = 0f;
			foreach (Type2230_C item in field18076_A)
			{
				OmniLight3D[] field18253_A = item.field18253_A;
				foreach (OmniLight3D omniLight3D in field18253_A)
				{
					if (GodotObject.IsInstanceValid(omniLight3D))
					{
						num += omniLight3D.LightEnergy;
					}
				}
			}
			return num;
		}
	}

	private void Method18733_A()
	{
		bool flag = Game != null && ShopHud.Showing;
		if (flag != field17971_B)
		{
			bool num = field17956_B.DistanceSquaredTo(DefaultFocus) < 0.0001f && Mathf.Abs(field17959_e - DefaultZoom) < 0.001f;
			field17971_B = flag;
			if (num)
			{
				Method18737_A(DefaultFocus, DefaultZoom, (field17986_A < 0.5) ? 0f : 0.45f);
			}
		}
	}

	private void Method18734_a()
	{
		Camera = new Camera3D
		{
			Name = "IsoCamera",
			Projection = Camera3D.ProjectionType.Orthogonal,
			KeepAspect = Camera3D.KeepAspectEnum.Height,
			Near = 1f,
			Far = 120f,
			RotationDegrees = new Vector3(-30f, 45f, 0f)
		};
		AddChild(Camera, forceReadableName: false, InternalMode.Disabled);
		Basis basis = Camera.GlobalTransform.Basis;
		field17963_b = basis.X.Normalized();
		field17964_C = basis.Y.Normalized();
		field17965_c = -basis.Z.Normalized();
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = -vector;
		Aabb field17926_A = Layout.field17926_A;
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector3 = field17926_A.GetEndpoint(i) - Layout.field17927_A;
			Vector2 with = new Vector2(vector3.Dot(field17963_b), vector3.Dot(field17964_C));
			vector = vector.Min(with);
			vector2 = vector2.Max(with);
		}
		field17968_A = new Rect2(vector, vector2 - vector);
		field17954_A = (field17956_B = (field17955_a = Layout.field17927_A));
		field17957_d = (field17959_e = (field17958_E = 1f));
		Method18735_B();
	}

	private void Method18735_B()
	{
		Viewport viewport = GetViewport();
		if (viewport != null)
		{
			Vector2 size = viewport.GetVisibleRect().Size;
			if (!(size.X < 2f) && !(size.Y < 2f))
			{
				field17966_A = size;
				float num = size.X / size.Y;
				field17967_G = Layout.field17928_A * Mathf.Max(1f, 1.7777778f / num);
			}
		}
	}

	private float Method18736_A(float P_0)
	{
		return field17967_G / Mathf.Max(0.05f, P_0) / Mathf.Max(1f, field17966_A.Y);
	}

	private void Method18737_A(Vector3 P_0, float P_1, float P_2)
	{
		field17974_A = Time.GetTicksMsec();
		field17975_C = true;
		field17962_A = false;
		field17969_a = false;
		if (P_2 <= 0f || Camera == null || !field17984_e || (Type1045_v.Active && Type1045_v.Fast && !EaseCameraInScenarios))
		{
			field17954_A = (field17956_B = P_0);
			field17957_d = (field17959_e = P_1);
			field17960_F = 1f;
			if (Camera != null)
			{
				Method18740_C();
			}
		}
		else
		{
			field17955_a = field17954_A;
			field17958_E = field17957_d;
			field17956_B = P_0;
			field17959_e = P_1;
			field17960_F = 0f;
			field17961_f = P_2;
		}
	}

	private void Method18738_b()
	{
		field17954_A = field17956_B;
		field17957_d = field17959_e;
		field17960_F = 1f;
		field17962_A = false;
		Method18735_B();
		Method18740_C();
	}

	private void Method18739_a(float P_0)
	{
		Method18735_B();
		Method18733_A();
		if (Method18741_c())
		{
			Method18748_B(P_0);
		}
		else
		{
			field17969_a = false;
			if (field18152_E >= 0)
			{
				Method18959_x();
			}
			field17972_b = true;
		}
		if (field17960_F < 1f)
		{
			field17960_F = Mathf.Min(1f, field17960_F + P_0 / Mathf.Max(0.01f, field17961_f));
			float weight = ((field17960_F < 0.5f) ? (4f * field17960_F * field17960_F * field17960_F) : (1f - Mathf.Pow(-2f * field17960_F + 2f, 3f) / 2f));
			field17954_A = field17955_a.Lerp(field17956_B, weight);
			field17957_d = Mathf.Exp(Mathf.Lerp(Mathf.Log(field17958_E), Mathf.Log(field17959_e), weight));
		}
		else if (field17962_A)
		{
			float weight2 = Type1078_Z.Method10151_A(14f, P_0);
			field17954_A = field17954_A.Lerp(field17956_B, weight2);
			field17957_d = 1f / Mathf.Lerp(1f / field17957_d, 1f / field17959_e, weight2);
			if (field17954_A.DistanceSquaredTo(field17956_B) < 1E-06f && Mathf.Abs(field17957_d - field17959_e) < 0.0001f)
			{
				field17954_A = field17956_B;
				field17957_d = field17959_e;
				field17962_A = false;
			}
		}
		Method18740_C();
	}

	private void Method18740_C()
	{
		if (Camera == null)
		{
			return;
		}
        if (Game != null && !IsLoft && Layout != null)
        {
            if (Actors?.Player != null) Actors.Player.Visible = false;
            Camera.Projection = Camera3D.ProjectionType.Perspective;
            Camera.Fov = 82f;
            Camera.Near = 0.035f;
            Camera.Far = 100f;
            if (!walkInitialized)
            {
                walkPosition = Layout.Method18698_A("player_counter").field17895_A + new Vector3(0, 1.55f, -0.48f);
                Camera.Position = walkPosition;
                Camera.LookAt(Layout.Method18698_A("queue_0").field17895_A + Vector3.Up * 1.3f, Vector3.Up);
                walkYaw = Camera.Rotation.Y;
                walkInitialized = true;
                BuildWalkControls();
                BuildSosyTheme();
                BuildCardReader();
                BuildBackYard();
                BuildBreaker();
                blackoutView = new SosyBlackout(this, Camera);
                BuildStreet();
            }
            Camera.Position = walkPosition;
            Camera.Rotation = new Vector3(walkPitch - SeatedTilt, walkYaw, 0);
            return;
        }
		Vector3 vector = field17954_A;
		float num = field17957_d;
		if (Game == null && (!field17975_C || Time.GetTicksMsec() - field17974_A > 500))
		{
			float num2 = (float)field17986_A;
			vector += field17963_b * (Mathf.Sin(num2 * 0.21f) * 0.11f) + field17964_C * (Mathf.Sin(num2 * 0.17f + 1.3f) * 0.05f);
			num *= 1f + 0.006f * Mathf.Sin(num2 * 0.13f + 0.6f);
		}
		Camera.Size = field17967_G / Mathf.Max(0.05f, num);
		Vector3 vector2 = vector - field17965_c * 40f;
		Camera.Position = vector2;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		Aabb field17926_A = Layout.field17926_A;
		for (int i = 0; i < 8; i++)
		{
			float num5 = (field17926_A.GetEndpoint(i) - vector2).Dot(field17965_c);
			if (num5 < num3)
			{
				num3 = num5;
			}
			if (num5 > num4)
			{
				num4 = num5;
			}
		}
		Camera.Near = Mathf.Max(0.5f, num3 - 2.5f);
		Camera.Far = Mathf.Max(Camera.Near + 10f, num4 + 2.5f);
		float directionalShadowMaxDistance = Camera.Far + 1f;
		if (field18071_A != null)
		{
			field18071_A.DirectionalShadowMaxDistance = directionalShadowMaxDistance;
		}
		if (field18073_B != null)
		{
			field18073_B.DirectionalShadowMaxDistance = directionalShadowMaxDistance;
		}
	}

    private void BuildSosyTheme()
    {
        var theme = new Node3D { Name = "SosyWorkshopTheme" }; AddChild(theme);
        var teal = new StandardMaterial3D { AlbedoColor = new Color("244b50"), Roughness = 0.84f };
        var oak = new StandardMaterial3D { AlbedoColor = new Color("b98a53"), Roughness = 0.72f };
        void Panel(string name, Vector3 pos, Vector3 size, Material mat)
        {
            theme.AddChild(new MeshInstance3D { Name = name, Position = pos,
                Mesh = new BoxMesh { Size = size }, MaterialOverride = mat,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        }
        var plaster=new StandardMaterial3D { AlbedoColor=new Color("d6c5a6"),Roughness=0.92f };
        Panel("WarmWall",new Vector3(3.25f,1.5f,6.35f),new Vector3(6.5f,3f,0.08f),plaster);
        if (Layout.IsKios) Panel("RightWall",new Vector3(6.45f,1.5f,3.2f),new Vector3(.08f,3f,6.4f),plaster);
        Panel("Ceiling",new Vector3(3.25f,3.04f,3.2f),new Vector3(6.5f,.08f,6.5f),new StandardMaterial3D {AlbedoColor=new Color("ebe4d2"),Roughness=1});
        // Surface-mounted panels preserve the original shop layout and walkways.
        for (int i=0;i<12;i++) Panel("WallPanel"+i, new Vector3(0.35f+i*0.53f,0.52f,6.18f), new Vector3(0.50f,1.04f,0.035f),teal);
        Panel("OakRail",new Vector3(3.25f,1.07f,6.14f),new Vector3(6.35f,0.07f,0.07f),oak);
        Panel("WorkshopSign",new Vector3(3.7f,2.1f,6.12f),new Vector3(2.6f,0.72f,0.07f),teal);
        var sign=new Label3D { Text="SOSY'S WORKBENCH", Font=Type1419_p.FontHeavy, FontSize=72, PixelSize=0.003f,
            Modulate=new Color("f5e6bf"), OutlineSize=0, Position=new Vector3(3.7f,2.17f,6.07f), Rotation=new Vector3(0,Mathf.Pi,0) };
        theme.AddChild(sign);
        var subtitle=new Label3D { Text="ELECTRONICS  •  REPAIR  •  CARE",Font=Type1419_p.FontBold,FontSize=32,PixelSize=0.0022f,
            Modulate=new Color("dfb866"), OutlineSize=0, Position=new Vector3(3.7f,1.97f,6.065f),Rotation=new Vector3(0,Mathf.Pi,0) };
        theme.AddChild(subtitle);
    }

    private readonly List<Node3D> streetCars = new();
    private float streetTime;
    private void BuildStreet()
    {
        var street=new Node3D {Name="SosyStreet"}; AddChild(street);
        StandardMaterial3D Mat(string color) => new StandardMaterial3D {AlbedoColor=new Color(color),Roughness=0.82f};
        var road=Mat("373d43"); var pavement=Mat("c0b9aa");var windows=Mat("527780");var rubber=Mat("20252b");
        void Box(Node3D parent,Vector3 pos,Vector3 size,Material material) => parent.AddChild(new MeshInstance3D {
            Position=pos,Mesh=new BoxMesh {Size=size},MaterialOverride=material });
        Box(street,new Vector3(-3.8f,-0.12f,3),new Vector3(5.5f,0.1f,48),road);
        Box(street,new Vector3(-0.8f,-0.035f,3),new Vector3(1.1f,0.1f,48),pavement);
        var stripe=Mat("e3d5a9");
        for(int i=-8;i<12;i++) Box(street,new Vector3(-3.7f,-0.062f,i*2.5f),new Vector3(0.09f,0.008f,1.25f),stripe);
        string[] facade={"c29c79","718c83","d2bf95","a87e70"};
        for(int b=0;b<8;b++)
        {
            float z=-15+b*5;
            Box(street,new Vector3(-7.5f,2.4f,z),new Vector3(2.6f,4.8f,4.5f),Mat(facade[b%4]));
            for(int floor=0;floor<2;floor++) for(int col=0;col<3;col++)
                Box(street,new Vector3(-6.18f,1.25f+floor*2.1f,z-1.4f+col*1.4f),new Vector3(0.04f,1.1f,0.85f),windows);
        }
        string[] paints={"bb4c38","d8bd6d","488a97"};
        for(int c=0;c<3;c++)
        {
            var car=new Node3D {Name="PassingCar"+c};street.AddChild(car);streetCars.Add(car);
            var paint=Mat(paints[c]);
            Box(car,new Vector3(0,.47f,0),new Vector3(1.45f,.47f,3f),paint);
            Box(car,new Vector3(0,.9f,-.12f),new Vector3(1.25f,.52f,1.55f),windows);
            Box(car,new Vector3(0,1.18f,-.12f),new Vector3(1.28f,.08f,1.6f),paint);
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)
                car.AddChild(new MeshInstance3D {Position=new Vector3(x*.71f,.3f,z*.96f),Rotation=new Vector3(0,0,Mathf.Pi/2),
                    Mesh=new CylinderMesh {TopRadius=.28f,BottomRadius=.28f,Height=.18f,RadialSegments=12},MaterialOverride=rubber});
            Box(car,new Vector3(0,.5f,-1.51f),new Vector3(1.12f,.14f,.035f),Mat("ffedb7"));
        }
    }
    private void UpdateStreet(float dt)
    {
        if (Game == null) return;
        if (walkInitialized && !IsLoft)
        {
            UpdateBackYardLight();
            UpdateBreaker(dt);
            UpdateReaderPower();
        }
        streetTime += dt * (Game.Speed > 0 ? 1 : 0);
        for(int c=0;c<streetCars.Count;c++)
        {
            float z=Mathf.PosMod(streetTime*(c==1?3.5f:4.2f)+c*16f,48f)-21;
            streetCars[c].Position=new Vector3(c==1?-4.7f:-2.65f,0,c==1?-z:z);
            streetCars[c].Rotation=new Vector3(0,c==1?0:Mathf.Pi,0);
        }
    }

    private SosyBlackout blackoutView;
    private bool walkInitialized;
    private Vector3 walkPosition;
    private float walkYaw, walkPitch;
    private Vector2 walkPad;
    private bool benchArrivalHandled;
    private float turnPad;
    private CanvasLayer walkLayer;
    private Control walkControls;
    public Type863_A CarriedTicket { get; set; }
    private Vector3 RegisterPoint => new Vector3(2.12f,1.25f,2.55f);
    public bool AtRegister => !walkInitialized || new Vector2(walkPosition.X-RegisterPoint.X,walkPosition.Z-RegisterPoint.Z).Length()<1.9f;
    private bool TryCounterTools(InputEvent input)
    {
        if (!WalkAllowed) return false;
        Vector2? press = input switch
        {
            InputEventScreenTouch { Pressed: true } t => t.Position,
            InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } m => m.Position,
            _ => null
        };
        if (!press.HasValue) return false;
        // Surface bounds of the two objects built into both S_Counter meshes.
        var plane = new Plane(Vector3.Up, 1.016f);
        var hit = plane.IntersectsRay(Camera.ProjectRayOrigin(press.Value), Camera.ProjectRayNormal(press.Value));
        if (hit == null || Camera.GlobalPosition.DistanceTo(hit.Value) > 1.95f) return false;
        var point = ToLocal(hit.Value);
        if (point.X is >= 3.699f and < 3.89f && point.Z is >= 2.20f and <= 2.48f)
            new Recovered_r.SosyCalculatorDialog().Method14110_B();
        else if (point.X is >= 3.89f and <= 4.15f && point.Z is >= 2.22f and <= 2.57f)
            new Recovered_r.SosyNotebookDialog().Method14110_B();
        else return false;
        GetViewport().SetInputAsHandled();
        return true;
    }

    private bool TryRegister(InputEvent e)
    {
        if(!WalkAllowed || !AtRegister || Camera.IsPositionBehind(RegisterPoint))return false;
        Vector2? click=e is InputEventMouseButton b && b.Pressed && b.ButtonIndex==MouseButton.Left ? b.Position : e is InputEventScreenTouch t && t.Pressed ? t.Position : null;
        if (click == null) return false;
        bool onRegister = click.Value.DistanceTo(Camera.UnprojectPosition(RegisterPoint)) <= 125;
        bool onReader = !Camera.IsPositionBehind(ReaderPoint) && click.Value.DistanceTo(Camera.UnprojectPosition(ReaderPoint)) <= 82;
        if (!onRegister && !onReader) return false;
        var ticket=Type841_x.State.Tickets.FirstOrDefault(t=>t.PaymentRequired && t.AdvancePaid==0 && t.State==TicketState.Queued);
        if(ticket==null)Type814_X.Method6302_A("No payment is waiting at the register.",ToastKind.Info);
        else new Recovered_r.SosyPaymentDialog(ticket).Method14110_B();
        GetViewport().SetInputAsHandled();return true;
    }
    private Vector3 ComputerPoint => PosScreenPoint ?? new Vector3(4.65f,1.3f,2.55f);
    public bool AtComputer => !walkInitialized || new Vector2(walkPosition.X-ComputerPoint.X,walkPosition.Z-ComputerPoint.Z).Length()<1.9f;
    private bool TryComputer(InputEvent e)
    {
        if(!WalkAllowed || !AtComputer || Camera.IsPositionBehind(ComputerPoint))return false;
        Vector2? click=e is InputEventMouseButton b && b.Pressed && b.ButtonIndex==MouseButton.Left ? b.Position : e is InputEventScreenTouch t && t.Pressed ? t.Position : null;
        if(click==null)return false;
        var screen=Camera.UnprojectPosition(ComputerPoint);
        if((click.Value-screen).Length()>85)return false;
        if (Game.OutageNow) Type814_X.Method6302_A("No power.",ToastKind.Bad);
        else new Recovered_r.SosyComputerDialog().Method14110_B();
        GetViewport().SetInputAsHandled();
        return true;
    }
    public bool AtCounter => !walkInitialized || NearWalkMarker("player_counter",1.05f);
    public bool AtWorkbench => !walkInitialized || NearWalkMarker("bench_stand",0.72f);
    private bool NearWalkMarker(string name,float distance)
    {
        var target=Layout.Method18698_A(name).field17895_A;
        return new Vector2(walkPosition.X-target.X,walkPosition.Z-target.Z).Length()<distance;
    }
    private bool WalkAllowed => Game != null && !IsLoft && Active && !FacingCounterCustomer && !chargingCard && !Type1422_Q.AnyOpen && Type841_x.Root != null && !Type841_x.Root.Transitioning;
    private void BuildWalkControls()
    {
        walkLayer = new CanvasLayer { Layer = 7 };
        AddChild(walkLayer);
        walkControls = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        walkControls.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        walkLayer.AddChild(walkControls);
        var joystick=new SosyJoystick {
            AnchorTop=1, AnchorBottom=1,
            Position=new Vector2(70, -SosyJoystick.Diameter-18)
        };
        joystick.Changed = value => walkPad=value;
        walkControls.AddChild(joystick);
    }
    private void UpdateWalk(float dt)
    {
        if (walkControls != null) walkControls.Visible = WalkAllowed;
        if (!walkInitialized || !WalkAllowed) { walkPad=Vector2.Zero; turnPad=0; return; }
        Vector2 move = walkPad;
        if (Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up)) move.Y -= 1;
        if (Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down)) move.Y += 1;
        if (Input.IsPhysicalKeyPressed(Key.A)) move.X -= 1;
        if (Input.IsPhysicalKeyPressed(Key.D)) move.X += 1;
        float turn = turnPad + (Input.IsPhysicalKeyPressed(Key.Left) ? 1 : 0) - (Input.IsPhysicalKeyPressed(Key.Right) ? 1 : 0);
        walkYaw += turn * dt * 1.5f;
        if (move.LengthSquared() > 1) move = move.Normalized();
        var shift = new Basis(Vector3.Up, walkYaw) * new Vector3(move.X,0,move.Y) * dt * 1.65f;
        var next = walkPosition + shift;
        // Keep the walkable aisle behind the counter clear of the counter and walls.
        var bench = Layout.Method18698_A("bench_stand").field17895_A;
        next = ClampBackYard(walkPosition, next, bench);
        walkPosition = next;
        // A rejected job stays queued. Attempt it once per approach, even if
        // the player keeps pushing the joystick against the workbench.
        float benchDistance = new Vector2(next.X-bench.X, next.Z-bench.Z).Length();
        if (benchDistance >= 0.72f) benchArrivalHandled = false;
        if (!benchArrivalHandled && CarriedTicket == null && move.LengthSquared() > 0.01f)
            CarriedTicket = Type841_x.State?.Tickets.FirstOrDefault(t => t.State == TicketState.Queued && !t.IsPc && !t.ByAssistant);
        if (CarriedTicket != null && benchDistance < 0.65f)
        {
            var ticket = CarriedTicket;
            CarriedTicket = null;
            benchArrivalHandled = true;
            Type841_x.Root.Method6478_A(ticket);
        }
    }

	public float SeatedTilt { get; set; }

	private bool Method18741_c()
	{
        if (Game != null && !IsLoft) return false;
		if (!Active || !InputEnabled || Type1422_Q.AnyOpen || Game == null || !Mine)
		{
			return false;
		}
		GameRoot root = Type841_x.Root;
		if (root != null && !root.Transitioning)
		{
			return root.Current == GameRoot.Screen.Shop;
		}
		return false;
	}

	private void Method18742_D()
	{
		field17969_a = false;
		Method18959_x();
	}

	private Vector3 Method18744_A(Vector3 P_0, float P_1)
	{
		Vector3 vector = P_0 - Layout.field17927_A;
		float num = vector.Dot(field17963_b);
		float num2 = vector.Dot(field17964_C);
		float num3 = field17967_G / P_1;
		float num4 = num3 * field17966_A.X / Mathf.Max(1f, field17966_A.Y);
		num = Method18996_A(num, field17968_A.Position.X, field17968_A.End.X, num4);
		num2 = Method18996_A(num2, field17968_A.Position.Y, field17968_A.End.Y, num3);
		return Layout.field17927_A + field17963_b * num + field17964_C * num2;
	}

	private void Method18745_d()
	{
		if (field17960_F < 1f)
		{
			field17960_F = 1f;
		}
		field17962_A = true;
	}

	private void Method18746_A(Vector2 P_0)
	{
		if (field17960_F < 1f)
		{
			field17956_B = field17954_A;
			field17959_e = field17957_d;
		}
		float num = Method18736_A(field17959_e);
		field17956_B = Method18744_A(field17956_B - field17963_b * (P_0.X * num) + field17964_C * (P_0.Y * num), field17959_e);
		Method18745_d();
	}

	private void Method18747_A(Vector2 P_0, float P_1)
	{
		if (field17960_F < 1f)
		{
			field17956_B = field17954_A;
			field17959_e = field17957_d;
		}
		float num = field17959_e;
		float num2 = Mathf.Clamp(num * P_1, 0.75f, 2.6f);
		if (!Mathf.IsEqualApprox(num, num2))
		{
			float num3 = Method18736_A(num);
			float num4 = Method18736_A(num2);
			Vector2 vector = P_0 - field17966_A * 0.5f;
			Vector3 vector2 = field17956_B + field17963_b * (vector.X * num3) - field17964_C * (vector.Y * num3);
			field17956_B = Method18744_A(vector2 - field17963_b * (vector.X * num4) + field17964_C * (vector.Y * num4), num2);
			field17959_e = num2;
			Method18745_d();
		}
	}

	private void Method18748_B(float P_0)
	{
		float num = 0f;
		float num2 = 0f;
		if (Input.IsPhysicalKeyPressed(Key.A) || Input.IsPhysicalKeyPressed(Key.Left))
		{
			num -= 1f;
		}
		if (Input.IsPhysicalKeyPressed(Key.D) || Input.IsPhysicalKeyPressed(Key.Right))
		{
			num += 1f;
		}
		if (Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up))
		{
			num2 += 1f;
		}
		if (Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down))
		{
			num2 -= 1f;
		}
		if (!Input.IsPhysicalKeyPressed(Key.A) && !Input.IsPhysicalKeyPressed(Key.D) && !Input.IsPhysicalKeyPressed(Key.W) && !Input.IsPhysicalKeyPressed(Key.S) && !Input.IsPhysicalKeyPressed(Key.Left) && !Input.IsPhysicalKeyPressed(Key.Right) && !Input.IsPhysicalKeyPressed(Key.Up) && !Input.IsPhysicalKeyPressed(Key.Down))
		{
			field17972_b = false;
		}
		if (!field17972_b && (num != 0f || num2 != 0f) && !Input.IsKeyPressed(Key.Ctrl) && !Input.IsKeyPressed(Key.Alt) && !Input.IsKeyPressed(Key.Meta))
		{
			if (field17960_F < 1f)
			{
				field17956_B = field17954_A;
				field17959_e = field17957_d;
			}
			float num3 = field17967_G / field17959_e * 0.85f;
			Vector2 vector = new Vector2(num, num2).Normalized();
			field17956_B = Method18744_A(field17956_B + (field17963_b * vector.X + field17964_C * vector.Y) * (num3 * P_0), field17959_e);
			Method18745_d();
		}
	}

	private bool Method18749_A(InputEvent P_0)
	{
		if (P_0 is InputEventMouseButton { ButtonIndex: var buttonIndex } inputEventMouseButton)
		{
			if (((ulong)(buttonIndex - 2) <= 1uL) ? true : false)
			{
				if (inputEventMouseButton.Pressed)
				{
					field17969_a = true;
					field17970_A = inputEventMouseButton.ButtonIndex;
					return true;
				}
				return false;
			}
			if (inputEventMouseButton.Pressed)
			{
				switch (inputEventMouseButton.ButtonIndex)
				{
				case MouseButton.WheelUp:
				{
					InputEventMouseButton inputEventMouseButton3 = inputEventMouseButton;
					Method18747_A(inputEventMouseButton3.Position, 1.14f);
					return true;
				}
				case MouseButton.WheelDown:
				{
					InputEventMouseButton inputEventMouseButton2 = inputEventMouseButton;
					Method18747_A(inputEventMouseButton2.Position, 50f / 57f);
					return true;
				}
				}
			}
		}
		else
		{
			if (P_0 is InputEventMagnifyGesture inputEventMagnifyGesture)
			{
				Method18747_A(inputEventMagnifyGesture.Position, Mathf.Clamp(inputEventMagnifyGesture.Factor, 0.8f, 1.25f));
				return true;
			}
			if (P_0 is InputEventPanGesture inputEventPanGesture)
			{
				Method18746_A(-inputEventPanGesture.Delta * 24f);
				return true;
			}
			if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && inputEventKey.Keycode == Key.Home)
			{
				Type841_x.Audio?.Method561_A("ui_tab", -10f);
				Method18767_b(0.5f);
				return true;
			}
		}
		return false;
	}

	public void Method18763_A(bool P_0)
	{
		bool flag = Active != P_0;
		Active = P_0;
		base.Visible = P_0;
		if (Camera != null && Camera.IsInsideTree())
		{
			if (P_0)
			{
				Camera.MakeCurrent();
			}
			else
			{
				Camera.ClearCurrent(enableNext: false);
			}
		}
		if (field17984_e)
		{
			Method18793_a(flag);
		}
	}

	public Vector3 Method18764_A(string P_0)
	{
		return Layout.Method18698_A(P_0).field17895_A;
	}

	public Vector2 Method18765_A(Vector3 P_0)
	{
		return Camera.UnprojectPosition(P_0);
	}

	public void Method18766_a(Vector3 P_0, float P_1 = 1f, float P_2 = 0.6f)
	{
		Method18737_A(P_0, Mathf.Clamp(P_1, 0.6f, 3f), P_2);
	}

	public void Method18767_b(float P_0 = 0.6f)
	{
		Method18766_a(DefaultFocus, DefaultZoom, P_0);
	}

	public void Method18768_a(string P_0)
	{
		if (Type841_x.Sim == null || Type841_x.Root == null || !Mine || IsLoft == Type841_x.Root.Upstairs)
		{
			Method18842_A(P_0, null);
		}
	}

	public void Method18769_A(string P_0, Action P_1)
	{
		if (!Active || Actors == null || !Layout.Method18699_a(P_0))
		{
			P_1?.Invoke();
		}
		else
		{
			Actors.Method142_A(P_0, P_1);
		}
	}

	public static string Method18770_B(string P_0)
	{
		return P_0 switch
		{
			"counter" => "player_counter", 
			"bench" => "bench_stand", 
			"shelf_queue" => "shelf_queue_spot", 
			"shelf_done" => "shelf_done_spot", 
			"door" => "door_in", 
			"dispenser" => "dispenser_spot", 
			"fridge" => "fridge_spot", 
			"komputer" => "player_counter", 
			"stairs" => "stairs_spot", 
			"bed" => "bed_spot", 
			"meja_proyek" => "desk_spot", 
			"rak_rongsok" => "junk_spot", 
			"rak_pajang" => "rack_spot", 
			"lemari_part" => "cabinet_spot", 
			"papan_koleksi" => "junk_spot", 
			"loak" => "loak_spot", 
			"vlog" => "vlog_spot", 
			"kolektor" => "kolektor_spot", 
			_ => "door_in", 
		};
	}

	public void Method18771_E()
	{
		bool flag = Active && Game != null;
		if (field18135_C <= 0.0 && flag)
		{
			Type841_x.Audio?.Method561_A("door_open", -8f);
		}
		if (flag)
		{
			Type841_x.Audio?.Method561_A("door_bell", -12f, 1f, 0.03f, 0.6f);
		}
		field18135_C = 1.0;
	}

	public Aabb? Method18777_b(string P_0)
	{
		return field18014_A.Find((Type2228_B type2228_B) => type2228_B.field18225_A == P_0)?.field18229_A;
	}

	public List<Aabb> Method18778_C(string P_0)
	{
		List<Aabb> list = new List<Aabb>();
		foreach (Type2228_B item in field18014_A)
		{
			if (item.field18225_A == P_0)
			{
				list.Add(item.field18229_A);
			}
		}
		return list;
	}

	public override void _Ready()
	{
		Layout = (IsLoft ? Type2220_g.Method18708_A("res://assets/data/shop_layout_loft.json", false) : Type2220_g.Method18709_c(Type2220_g.Method18695_A(Game?.State)));
		field18148_A.Clear();
		if (!IsLoft)
		{
			Game?.Method12358_A(Layout);
		}
		if (Type1045_v.Active || Type976_p.PhoneBuild)
		{
			Type2248_i.Method19055_A(Type2248_i.Method19054_A());
		}
		Method18796_H();
		Method18734_a();
		Method18909_S();
		Method18938_v();
		if (!IsLoft)
		{
			Method18815_h();
			Method18971_Z();
		}
		else
		{
			Method18791_G();
		}
		Actors = new ActorManager
		{
			Name = "Actors"
		};
		AddChild(Actors, forceReadableName: false, InternalMode.Disabled);
		Actors.Method140_A(this);
		Method18828_L();
		Method18788_e();
		field17984_e = true;
		base.Visible = Active;
		if (Active)
		{
			Camera.MakeCurrent();
		}
		Method18793_a(true);
		Method18738_b();
		Method18919_H(true);
		Method18949_K(false);
		if (!IsLoft)
		{
			Method18803_B(false);
		}
	}

	public override void _ExitTree()
	{
		Method18789_F();
		Method18902_r();
		Method18851_n();
		Method18921_u();
	}

	public override void _Process(double P_0)
	{
        blackoutView?.Update(Active && Camera.Current && Game?.OutageNow == true, (float)P_0);
        if (walkControls != null) walkControls.Visible = WalkAllowed;
        if (Active) UpdateStreet((float)P_0);
		if (field17984_e && Active)
		{
			float num = (float)P_0;
            UpdateWalk(num);
			field17986_A += P_0;
			Method18739_a(num);
			if (IsLoft)
			{
				Method18792_C(num);
			}
			else
			{
				Method18973_i(num);
			}
			Method18918_g(num);
			Method18941_H(num);
			if (!IsLoft)
			{
				Method18802_c(num);
				Method18820_D(num);
				Method18878_F(num);
				Method18966_I(num);
				Method18847_N();
			}
			else
			{
				Method18897_f(num);
				Method18866_e(num);
			}
			Method18849_d(num);
		}
	}

	private void Method18788_e()
	{
		if (!field17985_F)
		{
			field17985_F = true;
			Type814_X.D(Method18768_a);
			Type814_X.C(Method18843_d);
			Type814_X.B(Method18947_i);
			Type814_X.A(Method18945_J);
			Type814_X.B(Method18794_A);
			Type814_X.A(Method18799_A);
			Type814_X.B(Method18800_a);
			Type814_X.A(Method18948_A);
			Type814_X.B(Method18801_A);
			Type814_X.C(Method18801_A);
			Type814_X.M(Method18976_aA);
			Type814_X.E(Method18790_f);
			Type814_X.F(Method18891_R);
			Type814_X.D(Method18860_O);
			Type1039_U.A(Method18795_g);
		}
	}

	private void Method18789_F()
	{
		if (field17985_F)
		{
			field17985_F = false;
			Type814_X.a(Method18823_A);
			Type814_X.d(Method18768_a);
			Type814_X.c(Method18843_d);
			Type814_X.b(Method18947_i);
			Type814_X.a(Method18945_J);
			Type814_X.b(Method18794_A);
			Type814_X.a(Method18799_A);
			Type814_X.b(Method18800_a);
			Type814_X.a(Method18948_A);
			Type814_X.b(Method18801_A);
			Type814_X.c(Method18801_A);
			Type814_X.m(Method18976_aA);
			Type814_X.e(Method18790_f);
			Type814_X.f(Method18891_R);
			Type814_X.d(Method18860_O);
			Type1039_U.a(Method18795_g);
		}
	}

	private void Method18790_f()
	{
		if (Game != null)
		{
			field18147_R = true;
			field18149_r = true;
		}
	}

	private void Method18791_G()
	{
		field18172_A = Type2202_b.Method18625_A(Game);
		field18173_y = (field18172_A.field17837_A ? 1f : 0f);
		field18178_T = !field18172_A.field17838_a;
		field18174_Z = (field18175_z = (field18178_T ? 1f : 0f));
		field18079_M = -999f;
	}

	private void Method18792_C(float P_0)
	{
		field18172_A = Type2202_b.Method18625_A(Game);
		float num = Mathf.MoveToward(field18173_y, field18172_A.field17837_A ? 1f : 0f, P_0 / 2.5f);
		if (field18172_A.field17838_a == field18178_T)
		{
			field18178_T = !field18172_A.field17838_a;
			field18179_E = 0.0;
		}
		field18179_E += P_0;
		float num2 = Method18974_A(field18178_T, (float)field18179_E);
		if (num != field18173_y || num2 != field18174_Z)
		{
			field18173_y = num;
			field18174_Z = (field18175_z = num2);
			field18079_M = -999f;
		}
	}

	private void Method18793_a(bool P_0)
	{
		if (field18074_A != null && GodotObject.IsInstanceValid(field18074_A))
		{
			field18074_A.Visible = Active;
		}
		Method18817_b(Active);
		Method18978_l(Active);
		if (!Active)
		{
			Method18902_r();
			Method18742_D();
			Method18850_c(true);
			Method18851_n();
		}
		else if (P_0)
		{
			if (IsLoft)
			{
				Method18791_G();
			}
			else
			{
				Method18972_z();
			}
			Method18919_H(true);
			Method18949_K(false);
			if (!IsLoft)
			{
				Method18803_B(false);
			}
			Method18942_w();
		}
	}

	private void Method18794_A(int P_0)
	{
		if (Game != null)
		{
			field17999_G = true;
			field17998_f = true;
			field18147_R = true;
			field18079_M = -999f;
			field18149_r = true;
			if (IsLoft)
			{
				Method18791_G();
			}
			else
			{
				Method18972_z();
			}
		}
	}

	private void Method18795_g()
	{
		Method18915_T();
	}

	private void Method18796_H()
	{
		field17987_A = Type1080_A.Method10167_A(Layout.field17925_C);
		if (field17987_A == null)
		{
			field17987_A = new Node3D();
			Method18798_A(field17987_A);
		}
		field17987_A.Name = "Static";
		AddChild(field17987_A, forceReadableName: false, InternalMode.Disabled);
		foreach (MeshInstance3D item in field17987_A.Method10164_A<MeshInstance3D>())
		{
			string text = item.Name.ToString();
            if (Game != null && !IsLoft) PrepareBackDoorMesh(item);
            if (Game != null && text == "S_Glass") item.MaterialOverride = new StandardMaterial3D {
                AlbedoColor = new Color(0.72f,0.88f,0.94f,0.10f), Transparency=BaseMaterial3D.TransparencyEnum.Alpha,
                Roughness=0.12f, CullMode=BaseMaterial3D.CullModeEnum.Disabled };
			bool flag;
			switch (text)
			{
			case "S_Floor":
			case "S_Glass":
			case "S_Lamps":
			case "S_Conduits":
			case "S_Sidewalk":
			case "S_Base":
			case "S_Cables":
			case "S_Wall_Decor":
			case "S_Front_ShelfContent":
			case "S_Work_ShelfContent":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				item.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
			}
			else if ((text == "S_Walls" || text == "S_Brick") ? true : false)
			{
				item.CastShadow = GeometryInstance3D.ShadowCastingSetting.DoubleSided;
                if (Game != null && item.Mesh != null)
                    for (int surface=0; surface<item.Mesh.GetSurfaceCount();surface++)
                    {
                        var original=item.GetActiveMaterial(surface);
                        string paint=original?.ResourceName ?? "";
                        if (paint.Contains("wall") || paint.Contains("958E89") || paint.Contains("8D8681") || paint.Contains("B9AD98"))
                            item.SetSurfaceOverrideMaterial(surface,new StandardMaterial3D { AlbedoColor=new Color("d6c5a6"),Roughness=0.92f });
                    }
				if (Type2248_i.field18699_b == 0)
				{
					item.Layers = 2u;
				}
			}
		}
		Type2207_c.Method18659_A(field17987_A, $"{Layout.field17925_C} walls {Type2248_i.field18699_b} yard={Game != null && !IsLoft}");
		Method18914_A(field17987_A);
	}

	private Aabb? Method18797_c(string P_0)
	{
		if (field17987_A?.FindChild(P_0, recursive: true, owned: false) is MeshInstance3D { Mesh: not null } meshInstance3D)
		{
			return meshInstance3D.GlobalTransform * meshInstance3D.GetAabb();
		}
		return null;
	}

	private static void Method18798_A(Node3D P_0)
	{
		Type2235_e type2235_e = default(Type2235_e);
		type2235_e.field18605_A = P_0;
		Color color = new Color("#B7B4B0");
		Color color2 = new Color("#8F8883");
		Color color3 = new Color("#6B3F26");
		Method18997_A(new Vector3(0f, -0.3f, 0f), new Vector3(6.4f, 0f, 6.4f), color, ref type2235_e);
		Method18997_A(new Vector3(6.4f, -0.3f, -3f), new Vector3(12.4f, 0f, 4.4f), color, ref type2235_e);
		Method18997_A(new Vector3(-2.6f, -0.3f, -0.8f), new Vector3(-0.2f, -0.04f, 7.2f), new Color("#8E8C8A"), ref type2235_e);
		Method18997_A(new Vector3(-0.2f, 0f, -0.2f), new Vector3(0f, 3f, 3.5f), color2, ref type2235_e);
		Method18997_A(new Vector3(-0.2f, 0f, 4.5f), new Vector3(0f, 3f, 6.4f), color2, ref type2235_e);
		Method18997_A(new Vector3(-0.2f, 2.2f, 3.5f), new Vector3(0f, 3f, 4.5f), color2, ref type2235_e);
		Method18997_A(new Vector3(-0.2f, 0f, -0.2f), new Vector3(6.4f, 3f, 0f), color2, ref type2235_e);
		Method18997_A(new Vector3(6.2f, 0f, -3.2f), new Vector3(6.4f, 3f, -0.2f), color2, ref type2235_e);
		Method18997_A(new Vector3(6.2f, 0f, -3.2f), new Vector3(12.4f, 3f, -3f), new Color("#A8482F"), ref type2235_e);
		Method18997_A(new Vector3(1.6f, 0f, 2.2f), new Vector3(5f, 1f, 2.9f), color3, ref type2235_e);
		Method18997_A(new Vector3(8.5f, 0f, -2.98f), new Vector3(11.1f, 0.8f, -2.2f), new Color("#B9A88F"), ref type2235_e);
	}

	private void Method18799_A(Type863_A P_0)
	{
		if (Game != null)
		{
			field17998_f = true;
			if (Active && P_0 != null && field17995_A.Count < 8)
			{
				field17995_A.Add(P_0);
			}
		}
	}

	private void Method18800_a(Type863_A P_0)
	{
		if (Game != null)
		{
			field17998_f = true;
		}
	}

	private void Method18801_A(Type1279_k P_0)
	{
		if (Game != null)
		{
			field17998_f = true;
		}
	}

	private void Method18802_c(float P_0)
	{
		float num = P_0 * Mathf.Max(1f, Method18940_W());
		foreach (KeyValuePair<Type863_A, Type2227_a> item in field17992_A)
		{
			Type2227_a value = item.Value;
			if (value.field18218_A > 0f)
			{
				value.field18218_A -= num;
				if (value.field18218_A <= 0f)
				{
					field17998_f = true;
				}
			}
			if (value.field18221_b != 0)
			{
				Method18808_A(value, num);
			}
		}
		for (int num2 = field17993_A.Count - 1; num2 >= 0; num2--)
		{
			Type2227_a type2227_a = field17993_A[num2];
			if (!GodotObject.IsInstanceValid(type2227_a.field18204_A))
			{
				field17993_A.RemoveAt(num2);
			}
			else
			{
				Method18808_A(type2227_a, num);
				if (type2227_a.field18221_b == 0)
				{
					type2227_a.field18204_A.QueueFree();
					field17993_A.RemoveAt(num2);
				}
			}
		}
		field17997_J -= P_0;
		if (field17998_f || !(field17997_J > 0f))
		{
			field17997_J = 0.15f;
			bool flag = field17999_G;
			field17999_G = false;
			Method18803_B(!flag);
		}
	}

	private void Method18803_B(bool P_0)
	{
		field17998_f = false;
		if (field18118_d == null)
		{
			return;
		}
		Type1218_G game = Game;
		Type867_b type867_b = ((game != null) ? Type841_x.State : null);
		field17996_A++;
		Type863_A type863_A;
		bool flag;
		Type863_A type863_A2;
		object obj;
		if (type867_b != null)
		{
			type863_A = null;
			foreach (Type863_A ticket2 in type867_b.Tickets)
			{
				if (ticket2.State == TicketState.InRepair && ticket2.Device != null)
				{
					Type1198_z workerDef = ticket2.WorkerDef;
					if (workerDef == null || workerDef.WorkMarker == null || !Layout.Method18699_a(workerDef.WorkMarker))
					{
						type863_A = ticket2;
						break;
					}
				}
			}
			flag = Layout.Method18701_A("counter", 0) != null;
			Type1279_k counterVisit = game.CounterVisit;
			bool flag2 = counterVisit != null && counterVisit.Purpose == VisitPurpose.Pickup && counterVisit.Phase == VisitPhase.BeingServed && counterVisit.Ticket != null;
			if (flag2)
			{
				TicketState state = counterVisit.Ticket.State;
				bool flag3 = (uint)(state - 3) <= 1u;
				flag2 = flag3;
			}
			type863_A2 = (flag2 ? counterVisit.Ticket : null);
			if (flag && counterVisit != null && counterVisit.Purpose == VisitPurpose.DropOff)
			{
				Type863_A ticket = counterVisit.Ticket;
				if (ticket != null && ticket.State == TicketState.Offered && ticket.Device != null && !ticket.IsPc)
				{
					obj = counterVisit.Ticket;
					goto IL_0167;
				}
			}
			obj = null;
			goto IL_0167;
		}
		goto IL_04e9;
		IL_04e9:
		field17995_A.Clear();
		field17994_A.Clear();
		foreach (KeyValuePair<Type863_A, Type2227_a> item in field17992_A)
		{
			if (item.Value.field18217_B != field17996_A)
			{
				field17994_A.Add(item.Key);
			}
		}
		foreach (Type863_A item2 in field17994_A)
		{
			Type2227_a type2227_a = field17992_A[item2];
			field17992_A.Remove(item2);
			if (!GodotObject.IsInstanceValid(type2227_a.field18204_A))
			{
				continue;
			}
			type2227_a.field18204_A.Name = "Gone_" + type2227_a.field18204_A.GetInstanceId();
			if (!P_0 || !type2227_a.field18204_A.Visible || !Active)
			{
				type2227_a.field18204_A.QueueFree();
				continue;
			}
			type2227_a.field18221_b = 3;
			type2227_a.field18222_B = 0f;
			type2227_a.field18223_A = type2227_a.field18205_a.Transform;
			field17993_A.Add(type2227_a);
			if (Game != null && type2227_a.field18213_A != TicketState.Offered)
			{
				Type841_x.Audio?.Method561_A("device_pickup", -12f, 1f, 0.06f, 0.2f);
			}
		}
		return;
		IL_0167:
		Type863_A type863_A3 = (Type863_A)obj;
		if (flag)
		{
			foreach (Type1279_k visit in game.Visits)
			{
				if (visit.Purpose == VisitPurpose.DropOff)
				{
					Type863_A ticket = visit.Ticket;
					if (ticket != null && ticket.State == TicketState.Offered && !ticket.IsPc && visit.Phase != VisitPhase.Gone)
					{
						visit.CarryingDevice = visit.Ticket != type863_A3;
					}
				}
			}
		}
		bool flag4 = type863_A2 != null || type863_A3 != null;
		foreach (KeyValuePair<Type863_A, Type2227_a> item3 in field17992_A)
		{
			if (!(item3.Value.field18218_A <= 0f))
			{
				if (!P_0 || item3.Key.State != TicketState.Queued)
				{
					item3.Value.field18218_A = 0f;
				}
				else if (type863_A3 != null && item3.Key != type863_A3)
				{
					item3.Value.field18218_A = 0f;
				}
				else
				{
					flag4 = true;
				}
			}
		}
		if (type863_A3 != null)
		{
			if (!field17992_A.TryGetValue(type863_A3, out var value))
			{
				value = Method18811_b(type863_A3);
				field17992_A[type863_A3] = value;
			}
			value.field18217_B = field17996_A;
			if (value.field18211_A != Spot.Counter)
			{
				value.field18216_a = true;
				Method18806_A(value, Spot.Counter, 0, P_0);
			}
			Method18814_A(value, P_0);
		}
		foreach (Type863_A ticket3 in type867_b.Tickets)
		{
			if (!ticket3.IsActive || ticket3.Device == null)
			{
				continue;
			}
			bool flag2 = ticket3.IsPc;
			if (flag2)
			{
				TicketState state = ticket3.State;
				bool flag3 = (uint)(state - 1) <= 1u;
				flag2 = flag3;
			}
			if (flag2 && !game.Method12058_G(ticket3))
			{
				continue;
			}
			Type2227_a value2;
			bool flag5 = !field17992_A.TryGetValue(ticket3, out value2);
			if (!flag5 && value2.field18203_A != Method18810_B(ticket3))
			{
				if (GodotObject.IsInstanceValid(value2.field18204_A))
				{
					value2.field18204_A.QueueFree();
				}
				field17992_A.Remove(ticket3);
				flag5 = true;
			}
			if (flag5)
			{
				value2 = Method18811_b(ticket3);
				field17992_A[ticket3] = value2;
			}
			if (P_0 && field17995_A.Contains(ticket3) && ticket3.State == TicketState.Queued && flag && value2.field18218_A <= 0f && (value2.field18211_A == Spot.Counter || (flag5 && !flag4)))
			{
				value2.field18218_A = 2.4f;
				flag4 = true;
			}
			value2.field18217_B = field17996_A;
			int num = 0;
			Spot spot;
			if (value2.field18218_A > 0f || ticket3 == type863_A2)
			{
				spot = Spot.Counter;
			}
			else if (ticket3.State == TicketState.InRepair && ticket3 == type863_A && Layout.Method18701_A("bench", 0) != null)
			{
				spot = Spot.Bench;
			}
			else
			{
				TicketState state = ticket3.State;
				if ((uint)(state - 1) <= 1u)
				{
					spot = Spot.Queue;
					num = Type1218_G.Method12243_S(ticket3);
				}
				else
				{
					spot = Spot.Done;
					num = Type1218_G.Method12242_r(ticket3);
				}
			}
			if (value2.field18211_A != spot || value2.field18212_A != num)
			{
				value2.field18216_a = false;
				Method18806_A(value2, spot, num, P_0);
			}
			Method18814_A(value2, P_0);
		}
		goto IL_04e9;
	}

	private Type2216_e Method18804_A(Spot P_0, int P_1)
	{
		return P_0 switch
		{
			Spot.Counter => Layout.Method18701_A("counter", 0), 
			Spot.Bench => Layout.Method18701_A("bench", 0), 
			Spot.Queue => Layout.Method18701_A("queue", P_1), 
			Spot.Done => Layout.Method18701_A("done", P_1), 
			_ => null, 
		};
	}

	private static Vector3 Method18805_A(Spot P_0)
	{
		return P_0 switch
		{
			Spot.Counter => new Vector3(0.72f, 0.62f, 0.5f), 
			Spot.Bench => new Vector3(0.62f, 0.5f, 0.46f), 
			Spot.Queue => new Vector3(0.6f, 0.45f, 0.44f), 
			_ => new Vector3(0.6f, 0.43f, 0.44f), 
		};
	}

	private void Method18806_A(Type2227_a P_0, Spot P_1, int P_2, bool P_3)
	{
		Type2216_e type2216_e = Method18804_A(P_1, P_2);
		bool flag = P_0.field18204_A.Visible && P_0.field18211_A != Spot.None;
		Transform3D globalTransform = P_0.field18205_a.GlobalTransform;
		P_0.field18211_A = P_1;
		P_0.field18212_A = P_2;
		P_0.field18204_A.Visible = type2216_e != null;
		if (type2216_e == null)
		{
			P_0.field18221_b = 0;
			return;
		}
		P_0.field18204_A.Position = type2216_e.field17901_A;
		P_0.field18204_A.RotationDegrees = new Vector3(0f, type2216_e.field17902_A, 0f);
		Method18807_A(P_0, Method18805_A(P_1));
		if (!P_3 || !Active)
		{
			P_0.field18221_b = 0;
			P_0.field18205_a.Transform = Transform3D.Identity;
			return;
		}
		P_0.field18222_B = 0f;
		P_0.field18224_B = false;
		if (flag)
		{
			P_0.field18221_b = 1;
			P_0.field18223_A = P_0.field18204_A.GlobalTransform.AffineInverse() * globalTransform;
			P_0.field18205_a.Transform = P_0.field18223_A;
			if (Game != null)
			{
				Type841_x.Audio?.Method561_A("device_pickup", -12f, 1f, 0.06f, 0.1f);
			}
		}
		else
		{
			P_0.field18221_b = 2;
			Method18809_a(P_0, 0f);
		}
	}

	private static void Method18807_A(Type2227_a P_0, Vector3 P_1)
	{
		Vector3 size = P_0.field18219_A.Size;
		float num = 1f;
		if (size.X > 0.001f)
		{
			num = Mathf.Min(num, P_1.X / size.X);
		}
		if (size.Y > 0.001f)
		{
			num = Mathf.Min(num, P_1.Y / size.Y);
		}
		if (size.Z > 0.001f)
		{
			num = Mathf.Min(num, P_1.Z / size.Z);
		}
		float num2 = Mathf.Max(size.X, Mathf.Max(size.Y, size.Z));
		if (num2 < 0.2f && num2 > 0.01f)
		{
			num = Mathf.Min(1.35f, 0.21f / num2);
		}
		P_0.field18220_a = num;
		P_0.field18206_B.Scale = Vector3.One * num;
		P_0.field18206_B.Position = -new Vector3(P_0.field18219_A.GetCenter().X, P_0.field18219_A.Position.Y, P_0.field18219_A.GetCenter().Z) * num;
		float num3 = size.X * num;
		float num4 = size.Y * num;
		float num5 = size.Z * num * 0.5f;
		P_0.field18207_b.Position = new Vector3(Mathf.Min(0f, (0f - num3) * 0.5f + 0.1f + 0.015f), Mathf.Clamp(num4 - 0.0575f - 0.02f, 0.0615f, 0.36f), num5 + 0.006f);
	}

	private void Method18808_A(Type2227_a P_0, float P_1)
	{
		P_0.field18222_B += P_1;
		switch (P_0.field18221_b)
		{
		case 1:
		case 3:
		{
			float num2 = Mathf.Clamp(P_0.field18222_B / 0.2f, 0f, 1f);
			float num3 = num2 * num2;
			Transform3D field18223_A = P_0.field18223_A;
			field18223_A.Origin += Vector3.Up * (0.16f * num3);
			field18223_A.Basis = field18223_A.Basis.Scaled(Vector3.One * Mathf.Lerp(1f, 0.25f, num3));
			P_0.field18205_a.Transform = field18223_A;
			if (!(num2 < 1f))
			{
				if (P_0.field18221_b == 3)
				{
					P_0.field18221_b = 0;
					P_0.field18205_a.Visible = false;
					break;
				}
				P_0.field18221_b = 2;
				P_0.field18222_B = 0f;
				P_0.field18224_B = false;
				Method18809_a(P_0, 0f);
			}
			break;
		}
		case 2:
		{
			float num = Mathf.Clamp(P_0.field18222_B / 0.34f, 0f, 1f);
			Method18809_a(P_0, num);
			if (!P_0.field18224_B && num >= 0.55f)
			{
				P_0.field18224_B = true;
				if (Game != null && !P_0.field18216_a)
				{
					AudioManager audio = Type841_x.Audio;
					if (audio != null)
					{
						Spot field18211_A = P_0.field18211_A;
						bool flag = ((field18211_A == Spot.Counter || field18211_A == Spot.Bench) ? true : false);
						string text = (flag ? "device_place" : "box_drop");
						Spot field18211_A2 = P_0.field18211_A;
						bool flag2 = ((field18211_A2 == Spot.Counter || field18211_A2 == Spot.Bench) ? true : false);
						audio.Method561_A(text, flag2 ? (-10f) : (-15f), 1f, 0.06f, 0.25f);
					}
				}
			}
			if (num >= 1f)
			{
				P_0.field18221_b = 0;
				P_0.field18205_a.Transform = Transform3D.Identity;
			}
			break;
		}
		}
	}

	private static void Method18809_a(Type2227_a P_0, float P_1)
	{
		float num = Mathf.Clamp(P_1 / 0.55f, 0f, 1f);
		float y = 0.2f * (1f - num * num);
		float num2 = Mathf.Lerp(0.55f, 1f, Type1078_Z.Method10154_a(Mathf.Clamp(P_1 / 0.4f, 0f, 1f)));
		float num3 = Mathf.Clamp((P_1 - 0.55f) / 0.45f, 0f, 1f);
		float num4 = ((P_1 < 0.55f) ? 0f : (Mathf.Sin(num3 * (float)Math.PI) * 0.07f * (1f - num3)));
		Vector3 scale = new Vector3(num2 * (1f + num4 * 0.6f), num2 * (1f - num4), num2 * (1f + num4 * 0.6f));
		P_0.field18205_a.Transform = new Transform3D(Basis.Identity.Scaled(scale), new Vector3(0f, y, 0f));
	}

	private static string Method18810_B(Type863_A P_0)
	{
		bool flag = P_0.IsPc;
		if (flag)
		{
			TicketState state = P_0.State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = flag2;
		}
		if (!flag)
		{
			return P_0.Device.ShopModel;
		}
		return "res://assets/models/devices/pc_parcel.glb";
	}

	private Type2227_a Method18811_b(Type863_A P_0)
	{
		Type2227_a type2227_a = new Type2227_a
		{
			field18202_A = P_0
		};
		type2227_a.field18204_A = new Node3D
		{
			Name = ((P_0.State == TicketState.Offered) ? "Offered" : ("Device_" + P_0.No))
		};
		type2227_a.field18205_a = new Node3D
		{
			Name = "Lift"
		};
		type2227_a.field18204_A.AddChild(type2227_a.field18205_a, forceReadableName: false, InternalMode.Disabled);
		type2227_a.field18203_A = Method18810_B(P_0);
		type2227_a.field18206_B = Type1080_A.Method10167_A(type2227_a.field18203_A);
		if (type2227_a.field18206_B == null)
		{
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.32f, 0.2f, 0.22f)
				},
				Position = new Vector3(0f, 0.1f, 0f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#B58A5A"),
				Roughness = 0.9f
			};
			type2227_a.field18206_B = new Node3D();
			type2227_a.field18206_B.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			type2227_a.field18219_A = new Aabb(new Vector3(-0.16f, 0f, -0.11f), new Vector3(0.32f, 0.2f, 0.22f));
		}
		else
		{
			type2227_a.field18219_A = Method18812_a(type2227_a.field18206_B);
		}
		type2227_a.field18206_B.Name = "Model";
		type2227_a.field18205_a.AddChild(type2227_a.field18206_B, forceReadableName: false, InternalMode.Disabled);
		Type2207_c.Method18656_A(type2227_a.field18206_B);
		Method18914_A(type2227_a.field18206_B);
		type2227_a.field18207_b = Method18813_A(type2227_a, P_0);
		type2227_a.field18205_a.AddChild(type2227_a.field18207_b, forceReadableName: false, InternalMode.Disabled);
		field18118_d.AddChild(type2227_a.field18204_A, forceReadableName: false, InternalMode.Disabled);
		type2227_a.field18204_A.Visible = false;
		return type2227_a;
	}

	private static Aabb Method18812_a(Node3D P_0)
	{
		Type2236_F type2236_F = default(Type2236_F);
		type2236_F.field18606_A = P_0;
		type2236_F.field18608_A = false;
		type2236_F.field18607_A = default(Aabb);
		Method18998_A(type2236_F.field18606_A, Transform3D.Identity, ref type2236_F);
		if (!type2236_F.field18608_A)
		{
			return new Aabb(new Vector3(-0.15f, 0f, -0.1f), new Vector3(0.3f, 0.2f, 0.2f));
		}
		return type2236_F.field18607_A;
	}

	private Node3D Method18813_A(Type2227_a P_0, Type863_A P_1)
	{
		if (field18000_A == null)
		{
			field18000_A = new QuadMesh
			{
				Size = new Vector2(0.2f, 0.115f)
			};
		}
		if (field18001_a == null)
		{
			field18001_a = new QuadMesh
			{
				Size = new Vector2(0.2f, 0.0276f)
			};
		}
		if (field18002_A == null)
		{
			field18002_A = new StandardMaterial3D
			{
				AlbedoColor = new Color("#F6ECC9"),
				Roughness = 0.95f,
				CullMode = BaseMaterial3D.CullModeEnum.Disabled
			};
		}
		Node3D node3D = new Node3D();
		node3D.Name = "Tag";
		float z = (float)((P_1.No * 37 + P_1.Seed) % 11 - 5) * 1.3f;
		node3D.RotationDegrees = new Vector3(0f, 0f, z);
		MeshInstance3D node = new MeshInstance3D
		{
			Name = "Paper",
			Mesh = field18000_A,
			MaterialOverride = field18002_A,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		node3D.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		P_0.field18209_A = new StandardMaterial3D
		{
			AlbedoColor = Type1419_p.field13943_E,
			Roughness = 0.95f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
		P_0.field18208_A = new MeshInstance3D
		{
			Name = "Strip",
			Mesh = field18001_a,
			MaterialOverride = P_0.field18209_A,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Position = new Vector3(0f, 0.0437f, 0.0008f)
		};
		node3D.AddChild(P_0.field18208_A, forceReadableName: false, InternalMode.Disabled);
		Label3D label3D = new Label3D
		{
			Name = "No",
			Text = Type1077_y.Method10145_A(P_1.No),
			Font = Type1419_p.FontHeavy,
			FontSize = 96,
			PixelSize = 0.00078f,
			OutlineSize = 0,
			Modulate = Type1419_p.field13939_C,
			Shaded = false,
			DoubleSided = false,
			NoDepthTest = false,
			AlphaCut = Label3D.AlphaCutMode.Disabled,
			TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Position = new Vector3(0f, -0.01265f, 0.0016f),
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		node3D.AddChild(label3D, forceReadableName: false, InternalMode.Disabled);
		P_0.field18210_A = label3D;
		P_0.field18215_a = P_1.No;
		return node3D;
	}

	private void Method18814_A(Type2227_a P_0, bool P_1)
	{
		Type863_A field18202_A = P_0.field18202_A;
		if (P_0.field18215_a != field18202_A.No)
		{
			P_0.field18215_a = field18202_A.No;
			P_0.field18210_A.Text = Type1077_y.Method10145_A(field18202_A.No);
		}
		if (P_0.field18213_A == field18202_A.State && P_0.field18214_A == field18202_A.WaitInShop)
		{
			return;
		}
		bool flag = P_0.field18213_A == TicketState.Offered;
		P_0.field18213_A = field18202_A.State;
		P_0.field18214_A = field18202_A.WaitInShop;
		bool flag2 = field18202_A.State != TicketState.Offered;
		P_0.field18207_b.Visible = flag2;
		if (flag2 && flag)
		{
			P_0.field18204_A.Name = "Device_" + field18202_A.No;
			if (P_1 && Active)
			{
				P_0.field18207_b.Scale = Vector3.One * 0.2f;
				Tween tween = P_0.field18207_b.CreateTween();
				tween.TweenInterval(0.3499999940395355);
				tween.TweenProperty(P_0.field18207_b, "scale", Vector3.One, 0.25999999046325684).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
			}
		}
		StandardMaterial3D field18209_A = P_0.field18209_A;
		field18209_A.AlbedoColor = field18202_A.State switch
		{
			TicketState.Repaired => Type1419_p.field13945_F, 
			TicketState.Failed => Type1419_p.field13947_G, 
			TicketState.InRepair => Type1419_p.field13949_H, 
			_ => field18202_A.WaitInShop ? Type1419_p.field13950_h : Type1419_p.field13943_E, 
		};
	}

	private void Method18815_h()
	{
		field18012_a = new Node3D
		{
			Name = "Fx"
		};
		AddChild(field18012_a, forceReadableName: false, InternalMode.Disabled);
		Method18822_i();
		Method18824_J();
		Method18825_j();
		Method18826_K();
	}

	private void Method18817_b(bool P_0)
	{
		bool particlesAllowed = ParticlesAllowed;
		P_0 = P_0 && particlesAllowed;
		if (field18005_A != null && GodotObject.IsInstanceValid(field18005_A))
		{
			field18005_A.Emitting = P_0 && field18178_T;
			field18005_A.Visible = particlesAllowed;
		}
		if (field18006_a != null && GodotObject.IsInstanceValid(field18006_a))
		{
			field18006_a.Emitting = P_0;
			field18006_a.Visible = particlesAllowed;
		}
	}

	public void Method18818_I()
	{
		if (field17984_e)
		{
			Method18817_b(Active);
			Method18978_l(Active);
		}
	}

	public void Method18819_C(bool P_0)
	{
		if (!field17984_e)
		{
			return;
		}
		if (!P_0)
		{
			Method18977_aa();
			return;
		}
		try
		{
			Method18980_aB();
			if (field18182_h != null && GodotObject.IsInstanceValid(field18182_h))
			{
				field18182_h.Visible = true;
			}
			if (field18194_a != null && ParticlesAllowed)
			{
				Method18984_aC();
				field18184_b.Restart();
				field18184_b.Emitting = true;
			}
		}
		catch (Exception ex)
		{
			GD.Print("[Shop] trouble not shown for the warm-up: " + ex.Message);
		}
	}

	private void Method18820_D(float P_0)
	{
		if (field18011_A != null)
		{
			float num = (float)field17986_A;
			field18011_A.field18260_a = 0.72f + 0.2f * Mathf.Sin(num * 8.3f) * Mathf.Sin(num * 1.9f + 1f) + 0.08f * Mathf.Sin(num * 23f);
		}
	}

	private void Method18821_A(Type2249_J P_0, Vector3 P_1)
	{
		float num = Mathf.Clamp(P_0.field18728_C * Type2248_i.field18667_D, 0f, 3f);
		if (field18007_a != null)
		{
			Color color = P_0.field18727_b.Lerp(Colors.White, 0.35f);
			float num2 = Mathf.Clamp((num - 1.3f) / 0.9f, 0f, 1f);
			field18007_a.AlbedoColor = new Color(color.R, color.G, color.B, Mathf.Clamp(0.012f + 0.42f * num2 * num2, 0f, 0.6f) * Type2248_i.field18675_H);
		}
		if (field18008_A != null && field18009_A != null)
		{
			Vector3 vector = Type2243_h.field18625_A + new Vector3(0.12f, 0f, 0f);
			float num3 = Mathf.Min(4.2f, vector.Y / Mathf.Max(0.12f, 0f - P_1.Y));
			Vector3 vector2 = P_1.Normalized();
			Vector3 back = Vector3.Back;
			Vector3 column = vector2.Cross(back).Normalized();
			field18008_A.Basis = new Basis(back * Type2243_h.field18626_A.X, column, vector2 * num3);
			field18008_A.Position = vector + vector2 * (num3 * 0.5f);
			field18009_A.SetShaderParameter("color", P_0.field18727_b);
			field18009_A.SetShaderParameter("strength", Mathf.Clamp(0.05f * num, 0f, 0.2f) * Type2248_i.field18676_h);
			field18008_A.Visible = num * Type2248_i.field18676_h > 0.02f;
		}
	}

	private void Method18822_i()
	{
		Node3D node3D = field18118_d?.GetNodeOrNull<Node3D>("Dyn_oscilloscope");
		if (node3D != null)
		{
			node3D.Visible = Type841_x.Sim == null || Type841_x.Sim.Method12177_ad("osiloskop");
			Type814_X.a(Method18823_A);
			Type814_X.A(Method18823_A);
			if (node3D.FindChild("Screen", recursive: true, owned: false) is MeshInstance3D meshInstance3D)
			{
				ShaderMaterial obj = new ShaderMaterial
				{
					Shader = Type2250_j.Scope
				};
				ShaderMaterial materialOverride = obj;
				field18188_d = obj;
				meshInstance3D.MaterialOverride = materialOverride;
				meshInstance3D.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
			}
			if (node3D.FindChild("Trace", recursive: true, owned: false) is Node3D node3D2)
			{
				node3D2.Visible = false;
			}
		}
	}

	private void Method18823_A(string P_0, int P_1)
	{
		if (!(P_0 != "osiloskop") && GodotObject.IsInstanceValid(this) && field18118_d != null && GodotObject.IsInstanceValid(field18118_d))
		{
			Node3D nodeOrNull = field18118_d.GetNodeOrNull<Node3D>("Dyn_oscilloscope");
			if (nodeOrNull != null)
			{
				nodeOrNull.Visible = true;
			}
		}
	}

	private void Method18824_J()
	{
		Vector3 position;
		if (Layout.field17935_A.TryGetValue("solder_smoke", out var value))
		{
			position = value;
		}
		else
		{
			Node3D node3D = field18118_d?.GetNodeOrNull<Node3D>("Dyn_solder_station")?.Method10163_a("SmokePoint");
			if (node3D == null)
			{
				return;
			}
			position = node3D.GlobalPosition;
		}
		ParticleProcessMaterial particleProcessMaterial = new ParticleProcessMaterial
		{
			EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere,
			EmissionSphereRadius = 0.006f,
			Direction = Vector3.Up,
			Spread = 7f,
			InitialVelocityMin = 0.085f,
			InitialVelocityMax = 0.12f,
			Gravity = new Vector3(0.012f, 0.03f, 0.008f),
			DampingMin = 0.02f,
			DampingMax = 0.05f,
			ScaleMin = 0.75f,
			ScaleMax = 1.15f,
			AngleMin = -180f,
			AngleMax = 180f,
			AngularVelocityMin = -18f,
			AngularVelocityMax = 18f,
			TurbulenceEnabled = true,
			TurbulenceNoiseStrength = 0.28f,
			TurbulenceNoiseScale = 2.6f,
			TurbulenceNoiseSpeedRandom = 0.3f,
			TurbulenceInfluenceMin = 0.03f,
			TurbulenceInfluenceMax = 0.07f
		};
		Curve curve = new Curve();
		curve.AddPoint(new Vector2(0f, 0.25f), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
		curve.AddPoint(new Vector2(0.35f, 0.6f), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
		curve.AddPoint(new Vector2(1f, 1f), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
		particleProcessMaterial.ScaleCurve = new CurveTexture
		{
			Curve = curve
		};
		Gradient gradient = new Gradient();
		gradient.Offsets = new float[4] { 0f, 0.12f, 0.6f, 1f };
		gradient.Colors = new Color[4]
		{
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0.55f),
			new Color(1f, 1f, 1f, 0.26f),
			new Color(1f, 1f, 1f, 0f)
		};
		Gradient gradient2 = gradient;
		particleProcessMaterial.ColorRamp = new GradientTexture1D
		{
			Gradient = gradient2
		};
		StandardMaterial3D material = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
			AlbedoTexture = Type2250_j.SoftDot,
			AlbedoColor = new Color(0.93f, 0.92f, 0.9f, 0.5f),
			VertexColorUseAsAlbedo = true,
			DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
			DisableReceiveShadows = true,
			DisableFog = true
		};
		field18005_A = new GpuParticles3D
		{
			Name = "SolderSmoke",
			Position = position,
			Amount = 20,
			Lifetime = 3.4,
			Preprocess = 3.4,
			Randomness = 0.3f,
			ProcessMaterial = particleProcessMaterial,
			DrawPass1 = new QuadMesh
			{
				Size = new Vector2(0.11f, 0.11f),
				Material = material
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			FixedFps = 30,
			Interpolate = true,
			VisibilityAabb = new Aabb(new Vector3(-0.4f, -0.1f, -0.4f), new Vector3(0.8f, 1.2f, 0.8f)),
			LocalCoords = false
		};
		field18012_a.AddChild(field18005_A, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method18825_j()
	{
		Vector3 field18625_A = Type2243_h.field18625_A;
		Vector3 vector = new Vector3(1.8f, 1.5f, Type2243_h.field18626_A.X);
		Vector3 position = new Vector3(field18625_A.X + 0.25f + vector.X * 0.5f, 1.25f, field18625_A.Z + 0.35f);
		ParticleProcessMaterial particleProcessMaterial = new ParticleProcessMaterial
		{
			EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
			EmissionBoxExtents = vector * 0.5f,
			Direction = new Vector3(0.6f, -0.25f, 0.4f),
			Spread = 70f,
			InitialVelocityMin = 0.012f,
			InitialVelocityMax = 0.04f,
			Gravity = new Vector3(0f, -0.006f, 0f),
			ScaleMin = 0.5f,
			ScaleMax = 1.25f,
			TurbulenceEnabled = true,
			TurbulenceNoiseStrength = 0.12f,
			TurbulenceNoiseScale = 1.4f,
			TurbulenceInfluenceMin = 0.05f,
			TurbulenceInfluenceMax = 0.14f
		};
		Gradient gradient = new Gradient();
		gradient.Offsets = new float[4] { 0f, 0.25f, 0.75f, 1f };
		gradient.Colors = new Color[4]
		{
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0.8f),
			new Color(1f, 1f, 1f, 0f)
		};
		Gradient gradient2 = gradient;
		particleProcessMaterial.ColorRamp = new GradientTexture1D
		{
			Gradient = gradient2
		};
		field18007_a = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			BlendMode = BaseMaterial3D.BlendModeEnum.Add,
			BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
			AlbedoTexture = Type2250_j.SoftDot,
			AlbedoColor = new Color(1f, 0.95f, 0.85f, 0.25f),
			VertexColorUseAsAlbedo = true,
			DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
			DisableReceiveShadows = true,
			DisableFog = true
		};
		field18006_a = new GpuParticles3D
		{
			Name = "DustMotes",
			Position = position,
			Amount = 46,
			Lifetime = 9.0,
			Preprocess = 9.0,
			Randomness = 0.6f,
			ProcessMaterial = particleProcessMaterial,
			DrawPass1 = new QuadMesh
			{
				Size = new Vector2(0.026f, 0.026f),
				Material = field18007_a
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			FixedFps = 30,
			Interpolate = true,
			VisibilityAabb = new Aabb(-vector * 0.5f - Vector3.One * 0.5f, vector + Vector3.One),
			LocalCoords = false
		};
		field18012_a.AddChild(field18006_a, forceReadableName: false, InternalMode.Disabled);
		field18009_A = new ShaderMaterial
		{
			Shader = Type2250_j.Beam
		};
		field18008_A = new MeshInstance3D
		{
			Name = "WindowBeam",
			Mesh = new PlaneMesh
			{
				Size = Vector2.One
			},
			MaterialOverride = field18009_A,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		field18012_a.AddChild(field18008_A, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method18826_K()
	{
		if (field17987_A == null)
		{
			return;
		}
		Aabb? aabb = null;
		int num = int.MaxValue;
		foreach (MeshInstance3D item in field17987_A.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh == null || !item.Name.ToString().Contains("ShelfContent"))
			{
				continue;
			}
			int surfaceCount = item.Mesh.GetSurfaceCount();
			for (int i = 0; i < surfaceCount; i++)
			{
				Material material = item.Mesh.SurfaceGetMaterial(i);
				if (material == null || !material.ResourceName.Contains("screen_crt"))
				{
					continue;
				}
				Vector3[] array = item.Mesh.SurfaceGetArrays(i)[0].AsVector3Array();
				if (array.Length >= 8 && array.Length < num)
				{
					Vector3 vector = array[0];
					Vector3 vector2 = array[0];
					Vector3[] array2 = array;
					foreach (Vector3 with in array2)
					{
						vector = vector.Min(with);
						vector2 = vector2.Max(with);
					}
					Aabb value = item.GlobalTransform * new Aabb(vector, vector2 - vector);
					if (!(Mathf.Max(value.Size.X, value.Size.Z) > 0.75f) && !(value.Size.Y > 0.6f))
					{
						aabb = value;
						num = array.Length;
					}
				}
			}
		}
		if (aabb.HasValue)
		{
			Aabb value2 = aabb.Value;
			bool flag = value2.Size.X < value2.Size.Z;
			float x = (flag ? value2.Size.Z : value2.Size.X) * 0.96f;
			float y = value2.Size.Y * 0.96f;
			Vector3 center = value2.GetCenter();
			Vector3 vector3 = (flag ? Vector3.Right : Vector3.Back);
			center += vector3 * ((flag ? value2.Size.X : value2.Size.Z) * 0.5f + 0.004f);
			field18010_a = new ShaderMaterial
			{
				Shader = Type2250_j.TvStatic
			};
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Name = "ShelfTv",
				Mesh = new QuadMesh
				{
					Size = new Vector2(x, y)
				},
				MaterialOverride = field18010_a,
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
				Position = center,
				RotationDegrees = new Vector3(0f, flag ? 90f : 0f, 0f)
			};
			field18012_a.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			field18189_B = meshInstance3D;
			field18011_A = Method18912_A(meshInstance3D, "tv", new Vector3(0f, 0f, 0.3f), new Color("#8FB4FF"), 0.5f, 1.5f);
		}
	}

	private void Method18827_k()
	{
		Method18828_L();
	}

	private void Method18828_L()
	{
		Method18850_c(true);
		foreach (Type2228_B item in field18014_A)
		{
			if (item.field18230_A != null && GodotObject.IsInstanceValid(item.field18230_A))
			{
				RemoveChild(item.field18230_A);
				item.field18230_A.QueueFree();
			}
		}
		field18014_A.Clear();
		Type1218_G game = Game;
		if (game == null || !Mine)
		{
			return;
		}
		if (IsLoft)
		{
			Method18830_A(game);
			return;
		}
		Type2216_e type2216_e = Layout.Method18701_A("counter", 0);
		if (type2216_e != null)
		{
			Aabb aabb = Method18797_c("S_Counter") ?? Method18831_A(type2216_e.field17901_A.X - 1.7f, 0f, type2216_e.field17901_A.Z - 0.35f, type2216_e.field17901_A.X + 1.7f, type2216_e.field17901_A.Y + 0.12f, type2216_e.field17901_A.Z + 0.35f);
			aabb.Size = new Vector3(aabb.Size.X, Mathf.Min(aabb.Size.Y, type2216_e.field17901_A.Y + 0.14f), aabb.Size.Z);
			Method18834_A("counter", Type870_c.Method6860_d("Konter"), Type1472_V.Kind.Bell, aabb);
		}
		Type2216_e type2216_e2 = Layout.Method18701_A("bench", 0);
		if (type2216_e2 != null)
		{
			Method18834_A("bench", Type870_c.Method6860_d("Meja Kerja"), Type1472_V.Kind.Wrench, Method18831_A(type2216_e2.field17901_A.X - 1.18f, 0f, type2216_e2.field17901_A.Z - 0.55f, type2216_e2.field17901_A.X + 1.42f, type2216_e2.field17901_A.Y + 0.2f, type2216_e2.field17901_A.Z + 0.26f));
		}
		Method18832_A("shelf_queue", Type870_c.Method6860_d("Rak Antrian"), Type1472_V.Kind.List, "queue", "S_Work_Shelves");
		Method18832_A("shelf_done", Type870_c.Method6860_d("Rak Selesai"), Type1472_V.Kind.Check, "done", "S_Front_Shelves");
		Type2217_F type2217_F = Layout.Method18702_B("door");
		if (type2217_F != null)
		{
			float s = Mathf.DegToRad(type2217_F.field17907_A);
			Vector3 vector = new Vector3(Mathf.Cos(s), 0f, 0f - Mathf.Sin(s));
			Vector3 field17906_A = type2217_F.field17906_A;
			Vector3 vector2 = type2217_F.field17906_A + vector * 1f;
			Method18834_A("door", Type870_c.Method6860_d("Pintu (Buka/Tutup)"), Type1472_V.Kind.Door, Method18831_A(Mathf.Min(field17906_A.X, vector2.X) - 0.07f, field17906_A.Y, Mathf.Min(field17906_A.Z, vector2.Z) - 0.07f, Mathf.Max(field17906_A.X, vector2.X) + 0.07f, field17906_A.Y + 2.18f, Mathf.Max(field17906_A.Z, vector2.Z) + 0.07f));
			if (Layout.Method18699_a("door_in") && !Layout.Method18699_a("door_sign_spot"))
			{
				Type2214_d type2214_d = Layout.Method18698_A("door_in");
				Layout.field17929_A["door_sign_spot"] = new Type2214_d
				{
					field17894_A = "door_sign_spot",
					field17895_A = type2214_d.field17895_A,
					field17896_A = type2214_d.field17896_A + 180f
				};
			}
			if (Layout.Method18699_a("door_sign_spot"))
			{
				List<Type2228_B> list = field18014_A;
				list[list.Count - 1].field18227_B = "door_sign_spot";
			}
		}
		if (game.Method12350_aK("f_dispenser") && Layout.field17935_A.TryGetValue("dispenser_front", out var value))
		{
			Method18834_A("dispenser", Type870_c.Method6860_d("Dispenser"), Type1472_V.Kind.Heart, Method18831_A(value.X - 0.22f, 0f, value.Z - 0.03f, value.X + 0.16f, 1.43f, value.Z + 0.35f));
		}
		if (Layout.field17935_A.TryGetValue("dispenser_work", out var value2))
		{
			Method18834_A("dispenser", Type870_c.Method6860_d("Dispenser"), Type1472_V.Kind.Heart, Method18831_A(value2.X - 0.19f, 0f, value2.Z - 0.39f, value2.X + 0.19f, 1.43f, value2.Z + 0.03f));
			if (Layout.field17938_A != null && !Layout.Method18699_a("dispenser_work_spot"))
			{
				Vector3 vector3 = new Vector3(value2.X + 0.42f, 0f, value2.Z - 0.02f);
				Vector3 field17895_A = Layout.field17938_A.Method18685_A(vector3, 6);
				float field17896_A = Mathf.RadToDeg(Mathf.Atan2(value2.X - field17895_A.X, value2.Z - 0.2f - field17895_A.Z));
				Layout.field17929_A["dispenser_work_spot"] = new Type2214_d
				{
					field17894_A = "dispenser_work_spot",
					field17895_A = field17895_A,
					field17896_A = field17896_A
				};
			}
			if (Layout.Method18699_a("dispenser_work_spot"))
			{
				List<Type2228_B> list2 = field18014_A;
				list2[list2.Count - 1].field18227_B = "dispenser_work_spot";
			}
		}
		if (!Layout.IsKios && game.Method12350_aK("f_kulkas") && Layout.Method18699_a("fridge_spot"))
		{
			Type2214_d type2214_d2 = Layout.Method18698_A("fridge_spot");
			float s2 = Mathf.DegToRad(type2214_d2.field17896_A);
			Vector3 vector4 = new Vector3(Mathf.Sin(s2), 0f, Mathf.Cos(s2));
			Vector3 vector5 = new Vector3(0f - Mathf.Cos(s2), 0f, Mathf.Sin(s2));
			Vector3 vector6 = type2214_d2.field17895_A + vector4 * 0.7f + vector5 * 0.45f;
			Method18834_A("fridge", Type870_c.Method6860_d("Kulkas"), Type1472_V.Kind.Box, Method18831_A(vector6.X - 0.32f, 0f, vector6.Z - 0.32f, vector6.X + 0.32f, 1.58f, vector6.Z + 0.32f));
		}
		Aabb? aabb2 = Method18833_D("komputer");
		if (aabb2.HasValue)
		{
			Aabb valueOrDefault = aabb2.GetValueOrDefault();
			Method18834_A("komputer", Type870_c.Method6860_d("Komputer Kasir"), Type1472_V.Kind.Monitor, valueOrDefault);
			List<Type2228_B> list3 = field18014_A;
			list3[list3.Count - 1].field18234_A = 1;
		}
		if (game.LoftReady && Layout.field17936_A.TryGetValue("stairs", out var value3))
		{
			Method18834_A("stairs", Type870_c.Method6860_d("Tangga"), Type1472_V.Kind.ArrowUp, value3);
		}
		Method18877_q();
		Method18965_y();
		Method18829_l();
	}

	private void Method18829_l()
	{
		if (field18074_A != null && (field18017_A == null || !GodotObject.IsInstanceValid(field18017_A)))
		{
			field18017_A = new Type2244_I
			{
				Name = "HotspotLabel"
			};
			field18074_A.AddChild(field18017_A, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void Method18830_A(Type1218_G P_0)
	{
		if (Layout.field17936_A.TryGetValue("stairs", out var value))
		{
			Method18834_A("stairs", Type870_c.Method6860_d("Tangga"), Type1472_V.Kind.ArrowUp, value);
		}
		string loftBedProp = P_0.LoftBedProp;
		if (loftBedProp != null)
		{
			Aabb? aabb = Method18833_D(loftBedProp);
			if (aabb.HasValue)
			{
				Aabb valueOrDefault = aabb.GetValueOrDefault();
				Method18834_A("bed", Type870_c.Method6860_d("Kamar Mas Raka"), Type1472_V.Kind.Heart, valueOrDefault);
			}
		}
		Method18903_B(P_0);
		Method18865_P();
		Method18829_l();
	}

	private static Aabb Method18831_A(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
	{
		return new Aabb(new Vector3(P_0, P_1, P_2), new Vector3(P_3 - P_0, P_4 - P_1, P_5 - P_2));
	}

	private void Method18832_A(string P_0, string P_1, Type1472_V.Kind P_2, string P_3, string P_4)
	{
		Aabb? aabb = (Layout.IsKios ? ((Aabb?)null) : Method18797_c(P_4));
		if (!aabb.HasValue)
		{
			if (!Layout.field17931_A.TryGetValue(P_3, out var value) || value.Count == 0)
			{
				return;
			}
			Vector3 vector = value[0].field17901_A;
			Vector3 vector2 = value[0].field17901_A;
			foreach (Type2216_e item in value)
			{
				vector = vector.Min(item.field17901_A);
				vector2 = vector2.Max(item.field17901_A);
			}
			bool num = Mathf.Abs(Mathf.Sin(Mathf.DegToRad(value[0].field17902_A))) < 0.5f;
			float num2 = (num ? 0.42f : 0.28f);
			float num3 = (num ? 0.28f : 0.42f);
			aabb = (Layout.IsKios ? Method18831_A(vector.X - num2, vector.Y - 0.04f, vector.Z - num3, vector2.X + num2, vector2.Y + 0.38f, vector2.Z + num3) : Method18831_A(vector.X - num2, 0f, vector.Z - num3, vector2.X + num2, vector2.Y + 0.6f, vector2.Z + num3));
		}
		if (P_0 == "shelf_done")
		{
			Aabb? aabb2 = Method18833_D("f_rakpajang");
			if (aabb2.HasValue)
			{
				Aabb valueOrDefault = aabb2.GetValueOrDefault();
				aabb = aabb.Value.Merge(valueOrDefault);
			}
		}
		Method18834_A(P_0, P_1, P_2, aabb.Value);
	}

	private Aabb? Method18833_D(string P_0)
	{
		Aabb? result = null;
		for (int i = 0; i < field18145_A.Length && i < Layout.field17933_A.Count; i++)
		{
			Type2218_f type2218_f = Layout.field17933_A[i];
			if (type2218_f.field17910_A != P_0)
			{
				continue;
			}
			Node3D node3D = field18145_A[i];
			if (node3D == null || !GodotObject.IsInstanceValid(node3D))
			{
				continue;
			}
			Transform3D transform3D = new Transform3D(new Basis(Vector3.Up, Mathf.DegToRad(type2218_f.field17913_A)), type2218_f.field17912_A);
			Transform3D transform3D2 = node3D.GlobalTransform.AffineInverse();
			foreach (MeshInstance3D item in node3D.Method10164_A<MeshInstance3D>())
			{
				if (item.Mesh != null && !item.Name.ToString().Contains("NoShadow"))
				{
					Aabb aabb = transform3D * (transform3D2 * item.GlobalTransform) * item.GetAabb();
					result = ((!result.HasValue) ? aabb : result.Value.Merge(aabb));
				}
			}
		}
		return result;
	}

	private void Method18834_A(string P_0, string P_1, Type1472_V.Kind P_2, Aabb P_3)
	{
		P_3 = P_3.Grow(0.035f);
		if (P_3.Position.Y < 0.012f)
		{
			float y = P_3.End.Y;
			P_3.Position = new Vector3(P_3.Position.X, 0.012f, P_3.Position.Z);
			P_3.Size = new Vector3(P_3.Size.X, y - 0.012f, P_3.Size.Z);
		}
		Type2228_B type2228_B = new Type2228_B
		{
			field18225_A = P_0,
			field18226_a = P_1,
			field18228_A = P_2,
			field18229_A = P_3,
			field18227_B = Method18770_B(P_0)
		};
		if (field18023_A == null)
		{
			field18023_A = new BoxMesh
			{
				Size = Vector3.One
			};
		}
		type2228_B.field18231_A = new ShaderMaterial
		{
			Shader = Type2250_j.Highlight
		};
		type2228_B.field18231_A.SetShaderParameter("size", P_3.Size);
		type2228_B.field18231_A.SetShaderParameter("fade", 0f);
		type2228_B.field18231_A.SetShaderParameter("flash", 0f);
		type2228_B.field18230_A = new MeshInstance3D
		{
			Name = "Frame_" + P_0,
			Mesh = field18023_A,
			MaterialOverride = type2228_B.field18231_A,
			Position = P_3.GetCenter(),
			Scale = P_3.Size,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Visible = false
		};
		AddChild(type2228_B.field18230_A, forceReadableName: false, InternalMode.Disabled);
		field18014_A.Add(type2228_B);
	}

	private bool Method18835_M()
	{
		if (!Active || !InputEnabled || Camera == null || Layout == null)
		{
			return false;
		}
		if (!IsLoft && (Actors == null || !Actors.Live))
		{
			return false;
		}
		if (!Mine || Type841_x.Sim == null || !Type841_x.Sim.DayActive || Type1422_Q.AnyOpen)
		{
			return false;
		}
		GameRoot root = Type841_x.Root;
		if (root != null && !root.Transitioning)
		{
			return root.Current == GameRoot.Screen.Shop;
		}
		return false;
	}

	private Type2228_B Method18836_a(Vector2 P_0)
	{
		Vector3 vector = Camera.ProjectRayOrigin(P_0);
		Vector3 vector2 = Camera.ProjectRayNormal(P_0);
		Type2228_B type2228_B = null;
		float num = float.MaxValue;
		foreach (Type2228_B item in field18014_A)
		{
			if (Method18837_A(vector, vector2, item.field18229_A, out var num2) && (type2228_B == null || (item.field18234_A >= type2228_B.field18234_A && (item.field18234_A != type2228_B.field18234_A || !(num2 >= num)))))
			{
				num = num2;
				type2228_B = item;
			}
		}
		return type2228_B;
	}

	private static bool Method18837_A(Vector3 P_0, Vector3 P_1, Aabb P_2, out float P_3)
	{
		float num = 0f;
		float num2 = float.MaxValue;
		P_3 = 0f;
		Vector3 position = P_2.Position;
		Vector3 end = P_2.End;
		for (int i = 0; i < 3; i++)
		{
			float num3 = P_0[i];
			float num4 = P_1[i];
			if (Mathf.Abs(num4) < 1E-06f)
			{
				if (num3 < position[i] || num3 > end[i])
				{
					return false;
				}
				continue;
			}
			float num5 = (position[i] - num3) / num4;
			float num6 = (end[i] - num3) / num4;
			if (num5 > num6)
			{
				float num7 = num6;
				num6 = num5;
				num5 = num7;
			}
			num = Mathf.Max(num, num5);
			num2 = Mathf.Min(num2, num6);
			if (num > num2)
			{
				return false;
			}
		}
		P_3 = num;
		return true;
	}

	private Vector3? Method18838_B(Vector2 P_0)
	{
		Vector3 vector = Camera.ProjectRayOrigin(P_0);
		Vector3 vector2 = Camera.ProjectRayNormal(P_0);
		float num = (Layout.Method18699_a("door_in") ? Layout.Method18698_A("door_in").field17895_A.Y : 0f);
		if (Mathf.Abs(vector2.Y) < 0.0001f)
		{
			return null;
		}
		float num2 = (num - vector.Y) / vector2.Y;
		if (num2 <= 0f)
		{
			return null;
		}
		return vector + vector2 * num2;
	}

	public override void _Input(InputEvent P_0)
	{
		if (Type976_p.IsMobile)
		{
			Method18956_a(P_0);
		}
		if (P_0 is InputEventMouseMotion inputEventMouseMotion)
		{
			field18018_a = inputEventMouseMotion.Position;
			field18019_h = true;
			if (field17969_a)
			{
				if (Method18741_c() && (inputEventMouseMotion.ButtonMask & (MouseButtonMask.Right | MouseButtonMask.Middle)) != (MouseButtonMask)0L)
				{
					Method18746_A(inputEventMouseMotion.Relative);
				}
				else
				{
					field17969_a = false;
				}
			}
		}
		else if (P_0 is InputEventMouseButton { Pressed: false } inputEventMouseButton && field17969_a && inputEventMouseButton.ButtonIndex == field17970_A)
		{
			field17969_a = false;
		}
	}

	public override void _UnhandledInput(InputEvent P_0)
    {
        // A finger generates an extra mouse event on iOS. In the desktop
        // mobile preview the same conversion also happens in reverse.
        // Keep synthesized drags available to the touch camera.
        if (P_0.Device == InputEvent.DeviceIdEmulation && P_0 is InputEventMouse or InputEventScreenTouch) return;
        if (walkInitialized && !IsLoft && (TryBreaker(P_0) || TryBackDoor(P_0))) return;
        if(TryCounterTools(P_0) || TryRegister(P_0) || TryComputer(P_0))return;
        if(WalkAllowed && AtCounter && Game.CounterVisit != null)
        {
            Vector2? click=P_0 is InputEventMouseButton b && b.Pressed && b.ButtonIndex==MouseButton.Left ? b.Position : P_0 is InputEventScreenTouch touch && touch.Pressed ? touch.Position : null;
            var customerPoint=Layout.Method18698_A("queue_0").field17895_A+Vector3.Up*1.2f;
            if(click!=null && !Camera.IsPositionBehind(customerPoint) && (click.Value-Camera.UnprojectPosition(customerPoint)).Length()<120)
            {Type814_X.Method6301_b("counter");GetViewport().SetInputAsHandled();return;}
        }
        if (WalkAllowed && Game.OutageNow && blackoutView?.CenterTap(P_0, GetViewport().GetVisibleRect().Size) == true)
        {
            GetViewport().SetInputAsHandled();
            return;
        }
        if (WalkAllowed && P_0 is InputEventMouseMotion motion && Input.IsMouseButtonPressed(MouseButton.Right))
        {
            walkYaw -= motion.Relative.X * 0.004f;
            walkPitch = Mathf.Clamp(walkPitch - motion.Relative.Y * 0.004f, -0.8f, 0.7f);
            return;
        }
        if (WalkAllowed && P_0 is InputEventScreenDrag drag && drag.Position.X > GetViewport().GetVisibleRect().Size.X * 0.45f)
        {
            walkYaw -= drag.Relative.X * 0.004f;
            walkPitch = Mathf.Clamp(walkPitch - drag.Relative.Y * 0.004f, -0.8f, 0.7f);
            return;
        }
		if (!Method18741_c())
		{
			return;
		}
		if (Type976_p.IsMobile)
		{
			if (P_0 is InputEventScreenTouch { Pressed: not false } inputEventScreenTouch)
			{
				if (Method18955_A(inputEventScreenTouch))
				{
					GetViewport().SetInputAsHandled();
				}
				return;
			}
			if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
			{
				return;
			}
		}
		if (Method18749_A(P_0))
		{
			GetViewport().SetInputAsHandled();
		}
		else if (P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton2 && inputEventMouseButton2.ButtonIndex == MouseButton.Left && Method18835_M())
		{
			field18018_a = inputEventMouseButton2.Position;
			field18019_h = true;
			Method18841_A(inputEventMouseButton2.Position, out var _, out var _);
		}
	}

	private bool Method18841_A(Vector2 P_0, out Type2228_B P_1, out bool P_2)
	{
		P_1 = null;
		P_2 = false;
		Type1279_k type1279_k = Actors?.Method144_A(P_0);
		if (type1279_k != null)
		{
			if (type1279_k == Type841_x.Sim.CounterVisit)
			{
				P_1 = field18014_A.Find((Type2228_B type2228_B) => type2228_B.field18225_A == "counter");
				P_2 = true;
			}
			if (P_1 == null && type1279_k != Type841_x.Sim.CounterVisit)
			{
				return false;
			}
		}
		else
		{
			P_1 = Method18836_a(P_0);
		}
		if (P_1 != null || (type1279_k != null && type1279_k == Type841_x.Sim.CounterVisit))
		{
			GetViewport().SetInputAsHandled();
			Type841_x.Audio?.Method561_A("ui_click", -6f);
			if (P_1 != null)
			{
				P_1.field18233_a = 1f;
				if (P_1.field18225_A == "rak_pajang")
				{
					ClickedRack = Mathf.Max(0, System.Array.IndexOf(new string[3] { "rack_spot", "rack2_spot", "rack3_spot" }, P_1.field18227_B));
				}
				Method18842_A(P_1.field18225_A, P_1.field18227_B);
			}
			else
			{
				Method18842_A("counter", null);
			}
			return true;
		}
		if (Actors != null)
		{
			Vector3? vector = Method18838_B(P_0);
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				if (Layout.field17938_A != null && Layout.field17938_A.Method18683_a(valueOrDefault) && (Type2243_h.Method19028_A(valueOrDefault, 0.05f, !Layout.IsKios) || Method18951_B(valueOrDefault)))
				{
					GetViewport().SetInputAsHandled();
					Actors.Method143_A(valueOrDefault);
					Method18853_a(valueOrDefault);
					Type841_x.Audio?.Method561_A("ui_hover", -9f, 0.8f, 0.05f, 0.08f);
					return true;
				}
			}
		}
		return false;
	}

	private void Method18842_A(string P_0, string P_1)
	{
		if (!Active || Actors == null)
		{
			Type814_X.Method6300_B(P_0);
			return;
		}
		if (P_1 == null)
		{
			P_1 = field18014_A.Find((Type2228_B type2228_B) => type2228_B.field18225_A == P_0)?.field18227_B ?? Method18770_B(P_0);
		}
		if (!Layout.Method18699_a(P_1))
		{
			P_1 = Method18770_B(P_0);
		}
		Actors.Method142_A(P_1, delegate
		{
			Type814_X.Method6300_B(P_0);
		});
	}

	private void Method18843_d(string P_0)
	{
		Type1218_G game = Game;
		if (game == null || !Mine || !Active || !game.DayActive || Type1422_Q.AnyOpen)
		{
			return;
		}
		switch (P_0)
		{
		case "door":
			Type841_x.Audio?.Method561_A("sign_flip", -3f, 1f, 0.04f, 0.2f);
			Method18848_A(Anim.ReachShelf, 0.9f);
			game.Method12169_G(!game.ShopOpen);
			break;
		case "dispenser":
			if (!(field18021_a > field17986_A))
			{
				field18021_a = field17986_A + 3.0;
				Method18844_m();
			}
			break;
		case "fridge":
			if (!(field18021_a > field17986_A))
			{
				field18021_a = field17986_A + 3.0;
				Type841_x.Audio?.Method561_A("fridge_open", -6f);
				Method18848_A(Anim.ReachShelf, 1.5f);
				Type814_X.Method6296_A("player", field18032_a[Type841_x.field7594_A.Next(field18032_a.Length)]);
			}
			break;
		}
	}

	private void Method18844_m()
	{
		string text = field18031_A[Type841_x.field7594_A.Next(field18031_A.Length)];
		Type47_w type47_w = Actors?.Player;
		if (type47_w == null || !GodotObject.IsInstanceValid(type47_w) || type47_w.HasPath)
		{
			field18021_a = field17986_A + 3.0;
			Type841_x.Audio?.Method561_A("water_glug", -6f);
			Type814_X.Method6296_A("player", text);
			return;
		}
		field18021_a = field17986_A + 4.199999809265137 + 0.6;
		field18026_j = false;
		float num = 1.9599999f;
		string[] array = new string[2] { "dispenser_front", "dispenser_work" };
		foreach (string text2 in array)
		{
			if (!Layout.field17935_A.TryGetValue(text2, out var value))
			{
				continue;
			}
			if (text2 == "dispenser_front")
			{
				Type1218_G game = Game;
				if (game == null || !game.Method12350_aK("f_dispenser"))
				{
					continue;
				}
			}
			float num2 = new Vector2(value.X - type47_w.Pos.X, value.Z - type47_w.Pos.Z).LengthSquared();
			if (!(num2 >= num))
			{
				num = num2;
				field18027_D = ToGlobal(value);
				field18026_j = true;
			}
		}
		type47_w.Rig.field382_b = field18026_j;
		if (field18026_j)
		{
			type47_w.Rig.field383_a = type47_w.Rig.ToLocal(field18027_D);
		}
		type47_w.Rig.Method296_A(Anim.Drink, 4.2f, 0.22f);
		field18024_i = true;
		field18025_J = false;
		field18028_A = text;
	}

	private void Method18847_N()
	{
		if (!field18024_i)
		{
			return;
		}
		Type47_w type47_w = Actors?.Player;
		int num;
		float num2;
		if (type47_w != null && GodotObject.IsInstanceValid(type47_w) && !type47_w.HasPath && type47_w.Rig.ShotActive)
		{
			num = ((type47_w.Rig.Shot == Anim.Drink) ? 1 : 0);
			if (num != 0)
			{
				num2 = type47_w.Rig.ShotU;
				goto IL_0063;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 1f;
		goto IL_0063;
		IL_0063:
		float num3 = num2;
		if (num != 0 && !field18025_J && num3 >= 0.13f)
		{
			field18025_J = true;
			Type841_x.Audio?.Method561_A("water_glug", -6f);
		}
		bool visible = false;
		if (num != 0 && field18026_j && type47_w.Rig.CupVisible && type47_w.Rig.DrinkFill > 0.05f)
		{
			Vector3 cupRimWorld = type47_w.Rig.CupRimWorld;
			float num4 = new Vector2(cupRimWorld.X - field18027_D.X, cupRimWorld.Z - field18027_D.Z).Length();
			float num5 = field18027_D.Y - cupRimWorld.Y + 0.02f;
			if (num4 < 0.07f && num5 > 0.01f)
			{
				visible = true;
				if (field18029_a == null || !GodotObject.IsInstanceValid(field18029_a))
				{
					field18029_a = new MeshInstance3D
					{
						Name = "DrinkStream",
						Mesh = new CylinderMesh
						{
							TopRadius = 0.007f,
							BottomRadius = 0.005f,
							Height = 1f,
							RadialSegments = 6,
							Rings = 1
						},
						MaterialOverride = new StandardMaterial3D
						{
							AlbedoColor = new Color(0.62f, 0.86f, 0.97f, 0.85f),
							ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
							Transparency = BaseMaterial3D.TransparencyEnum.Alpha
						},
						CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
					};
					AddChild(field18029_a, forceReadableName: false, InternalMode.Disabled);
				}
				float num6 = Mathf.Clamp(type47_w.Rig.DrinkFill * 1.6f, 0f, 1f) * num5;
				float num7 = ((num3 < 0.25f) ? field18027_D.Y : (field18027_D.Y - (num5 - num6)));
				float num8 = 1f + 0.12f * Mathf.Sin((float)field17986_A * 31f);
				field18029_a.GlobalPosition = new Vector3(field18027_D.X, num7 - num6 * 0.5f, field18027_D.Z);
				field18029_a.Scale = new Vector3(num8, Mathf.Max(0.005f, num6), num8);
			}
		}
		if (field18029_a != null && GodotObject.IsInstanceValid(field18029_a))
		{
			field18029_a.Visible = visible;
		}
		if (num == 0)
		{
			field18024_i = false;
		}
		else if (num3 >= 0.85f)
		{
			field18024_i = false;
			Type814_X.Method6296_A("player", field18028_A);
		}
	}

	private void Method18848_A(Anim P_0, float P_1)
	{
		Type47_w type47_w = Actors?.Player;
		if (type47_w != null && GodotObject.IsInstanceValid(type47_w) && !type47_w.HasPath)
		{
			type47_w.Rig.Method296_A(P_0, P_1, 0.2f);
		}
	}

	private void Method18849_d(float P_0)
	{
		Type2228_B type2228_B = null;
		bool flag = false;
		if (Type976_p.IsMobile)
		{
			if (field18158_a != null && field17986_A < field18160_d && Method18835_M())
			{
				type2228_B = field18158_a;
				flag = field18159_s;
			}
			else
			{
				field18158_a = null;
			}
		}
		else if (field18014_A.Count > 0 && Method18835_M() && !field17969_a)
		{
			Vector2? vector = HoverPointer;
			if (!vector.HasValue)
			{
				Viewport viewport = GetViewport();
				if (Type1045_v.Active)
				{
					vector = null;
				}
				else if (viewport.GuiGetHoveredControl() == null)
				{
					vector = (field18019_h ? field18018_a : viewport.GetMousePosition());
				}
			}
			if (vector.HasValue)
			{
				Vector2 valueOrDefault = vector.GetValueOrDefault();
				if (valueOrDefault.X >= 0f && valueOrDefault.Y >= 0f && valueOrDefault.X <= field17966_A.X && valueOrDefault.Y <= field17966_A.Y)
				{
					Type1279_k type1279_k = Actors?.Method144_A(valueOrDefault);
					if (type1279_k != null)
					{
						if (type1279_k == Type841_x.Sim.CounterVisit)
						{
							type2228_B = field18014_A.Find((Type2228_B type2228_B3) => type2228_B3.field18225_A == "counter");
							flag = true;
						}
					}
					else
					{
						type2228_B = Method18836_a(valueOrDefault);
					}
				}
			}
		}
		if (type2228_B != field18015_A)
		{
			if (type2228_B != null)
			{
				Type841_x.Audio?.Method561_A("ui_hover", -15f, 1f, 0.03f, 0.06f);
			}
			field18015_A = type2228_B;
		}
		field18016_H = flag;
		bool flag2 = field18015_A != null;
		if (flag2 != field18020_I)
		{
			field18020_I = flag2;
			Input.SetDefaultCursorShape((Input.CursorShape)(flag2 ? 2 : 0));
		}
		for (int num = 0; num < field18014_A.Count; num++)
		{
			Type2228_B type2228_B2 = field18014_A[num];
			float num2 = ((type2228_B2 == field18015_A) ? 1f : 0f);
			if (Mathf.IsEqualApprox(type2228_B2.field18232_A, num2) && type2228_B2.field18233_a <= 0f)
			{
				if (num2 <= 0f && type2228_B2.field18230_A.Visible)
				{
					type2228_B2.field18230_A.Visible = false;
				}
			}
			else
			{
				type2228_B2.field18232_A = Mathf.MoveToward(type2228_B2.field18232_A, num2, P_0 / ((num2 > 0f) ? 0.12f : 0.2f));
				type2228_B2.field18233_a = Mathf.Max(0f, type2228_B2.field18233_a - P_0 / 0.35f);
				type2228_B2.field18230_A.Visible = type2228_B2.field18232_A > 0.001f || type2228_B2.field18233_a > 0f;
				type2228_B2.field18231_A.SetShaderParameter("fade", type2228_B2.field18232_A * type2228_B2.field18232_A * (3f - 2f * type2228_B2.field18232_A));
				type2228_B2.field18231_A.SetShaderParameter("flash", type2228_B2.field18233_a * type2228_B2.field18233_a);
			}
		}
		if (field18017_A != null && GodotObject.IsInstanceValid(field18017_A))
		{
			if (field18015_A != null && !field18016_H)
			{
				Aabb field18229_A = field18015_A.field18229_A;
				Vector3 vector2 = new Vector3(field18229_A.GetCenter().X, field18229_A.End.Y, field18229_A.GetCenter().Z);
				Vector2 vector3 = Method18765_A(vector2);
				float num3 = vector3.Y;
				for (int num4 = 4; num4 < 8; num4++)
				{
					num3 = Mathf.Min(num3, Method18765_A(field18229_A.GetEndpoint(num4)).Y);
				}
				for (int num5 = 0; num5 < 4; num5++)
				{
					num3 = Mathf.Min(num3, Method18765_A(field18229_A.GetEndpoint(num5)).Y);
				}
				field18017_A.Method19035_A(new Vector2(vector3.X, num3 - 10f), Type870_c.Method6855_b(field18015_A.field18226_a), Method18852_E(field18015_A.field18225_A), field18015_A.field18228_A);
			}
			else
			{
				field18017_A.Method19036_A();
			}
		}
		Method18854_E(P_0);
	}

	private void Method18850_c(bool P_0)
	{
		field18015_A = null;
		field18016_H = false;
		foreach (Type2228_B item in field18014_A)
		{
			if (P_0)
			{
				item.field18232_A = 0f;
				item.field18233_a = 0f;
			}
			if (P_0 && item.field18230_A != null && GodotObject.IsInstanceValid(item.field18230_A))
			{
				item.field18230_A.Visible = false;
			}
		}
		if (field18017_A != null && GodotObject.IsInstanceValid(field18017_A))
		{
			field18017_A.Method19036_A(P_0);
		}
		if (!P_0)
		{
			return;
		}
		foreach (var item2 in field18022_A)
		{
			item2.node.Visible = false;
		}
	}

	private void Method18851_n()
	{
		if (field18020_I)
		{
			field18020_I = false;
			Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
		}
	}

	private string Method18852_E(string P_0)
	{
		Type1218_G game = Game;
		Type867_b state = Type841_x.State;
		if (game == null || state == null)
		{
			return "";
		}
		switch (P_0)
		{
		case "counter":
		{
			Type1279_k counterVisit = game.CounterVisit;
			if (counterVisit == null)
			{
				return Type870_c.Method6855_b("Belum ada pelanggan");
			}
			if (counterVisit.Purpose != VisitPurpose.Scammer)
			{
				if (counterVisit.Purpose != VisitPurpose.Courier)
				{
					if (counterVisit.Purpose != VisitPurpose.DataBuyer)
					{
						if (counterVisit.Purpose != VisitPurpose.Child)
						{
							if (counterVisit.Purpose != VisitPurpose.DropOff)
							{
								return Type870_c.Method6859_A("{0} mau ambil barang", counterVisit.NameText);
							}
							Type863_A ticket = counterVisit.Ticket;
							if (ticket == null || !ticket.IsPc)
							{
								return Type870_c.Method6859_A("{0} mau servis", counterVisit.NameText);
							}
							return Type870_c.Method6859_A("{0} mau pesan PC", counterVisit.NameText);
						}
						return Type870_c.Method6859_A("{0} mau bertanya soal bapaknya", counterVisit.NameText);
					}
					return Type870_c.Method6859_A("{0} mau isi paket data", counterVisit.NameText);
				}
				return Type870_c.Method6855_b("Kurir membawa paket");
			}
			return Type870_c.Method6859_A("{0} mengaku dari tim Wong Baim", counterVisit.NameText);
		}
		case "shelf_queue":
		case "bench":
		{
			int num = 0;
			int num2 = 0;
			foreach (Type863_A ticket2 in state.Tickets)
			{
				TicketState state2 = ticket2.State;
				if ((uint)(state2 - 1) <= 1u)
				{
					num++;
					if (Type841_x.Sim == null || !Type841_x.Sim.AnyTech || Type841_x.Sim.Method12386_V(ticket2))
					{
						num2++;
					}
				}
			}
			if (P_0 == "bench")
			{
				if (num2 <= 0)
				{
					if (num <= 0)
					{
						return Type870_c.Method6855_b("Belum ada servisan");
					}
					return Type870_c.Method6855_b("Semua servisan sedang dipegang teknisi");
				}
				return Type870_c.Method6859_A("{0} servisan menunggu dikerjakan", num2);
			}
			if (num <= 0)
			{
				return Type870_c.Method6855_b("Rak masih kosong");
			}
			return Type870_c.Method6859_A("{0} perangkat antre", num);
		}
		case "shelf_done":
		{
			int num3 = 0;
			foreach (Type863_A ticket3 in state.Tickets)
			{
				TicketState state2 = ticket3.State;
				if ((uint)(state2 - 3) <= 1u)
				{
					num3++;
				}
			}
			if (num3 <= 0)
			{
				return Type870_c.Method6855_b("Belum ada yang selesai");
			}
			return Type870_c.Method6859_A("{0} perangkat siap diambil", num3);
		}
		case "door":
			if (!game.ShopOpen)
			{
				return Type870_c.Method6855_b("Toko sedang TUTUP");
			}
			return Type870_c.Method6855_b("Toko sedang BUKA");
		case "dispenser":
			return Type870_c.Method6855_b("Minum dulu sebentar");
		case "fridge":
			return Type870_c.Method6855_b("Intip isi kulkas");
		case "komputer":
			if (!game.OutageNow)
			{
				return Type870_c.Method6855_b("Buka Lapak POS");
			}
			return Type870_c.Method6855_b("Listrik padam: komputer mati");
		case "stairs":
			if (!IsLoft)
			{
				return Type870_c.Method6855_b("Naik ke lantai atas");
			}
			return Type870_c.Method6855_b("Turun ke toko");
		case "bed":
			return Type870_c.Method6855_b("Lihat dan beli perabot kamar");
		case "loak":
			return Type870_c.Method6855_b("Lihat bawaan pak loak");
		case "vlog":
			return Type870_c.Method6855_b("Keluar dan temui dia");
		case "kolektor":
		{
			Type1113_K collector = game.Collector;
			if (collector == null)
			{
				return "";
			}
			return Type870_c.Method6859_A("{0} mencari {1}", collector.Name, Type1161_t.Method11169_A(game.CollectorWant?.DefId)?.Name ?? "");
		}
		case "rak_rongsok":
		case "lemari_part":
		case "meja_proyek":
		case "rak_pajang":
		case "papan_koleksi":
			return Method18905_A(game, P_0);
		default:
			return "";
		}
	}

	private void Method18853_a(Vector3 P_0)
	{
		if (field18030_A == null)
		{
			field18030_A = new PlaneMesh
			{
				Size = new Vector2(1.1f, 1.1f)
			};
		}
		int num = -1;
		for (int i = 0; i < field18022_A.Count; i++)
		{
			if (field18022_A[i].t >= 1f)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			if (field18022_A.Count >= 4)
			{
				num = 0;
			}
			else
			{
				ShaderMaterial shaderMaterial = new ShaderMaterial
				{
					Shader = Type2250_j.Ripple
				};
				MeshInstance3D meshInstance3D = new MeshInstance3D
				{
					Name = "Ripple",
					Mesh = field18030_A,
					MaterialOverride = shaderMaterial,
					CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
					Visible = false
				};
				AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
				field18022_A.Add((meshInstance3D, shaderMaterial, 1f));
				num = field18022_A.Count - 1;
			}
		}
		(MeshInstance3D, ShaderMaterial, float) tuple = field18022_A[num];
		tuple.Item1.Position = new Vector3(P_0.X, P_0.Y + 0.012f, P_0.Z);
		tuple.Item1.Visible = true;
		tuple.Item2.SetShaderParameter("t", 0f);
		field18022_A[num] = (tuple.Item1, tuple.Item2, 0f);
	}

	private void Method18854_E(float P_0)
	{
		for (int i = 0; i < field18022_A.Count; i++)
		{
			(MeshInstance3D, ShaderMaterial, float) tuple = field18022_A[i];
			if (!(tuple.Item3 >= 1f))
			{
				float num = Mathf.Min(1f, tuple.Item3 + P_0 / 0.6f);
				tuple.Item2.SetShaderParameter("t", num);
				if (num >= 1f)
				{
					tuple.Item1.Visible = false;
				}
				field18022_A[i] = (tuple.Item1, tuple.Item2, num);
			}
		}
	}

	private void Method18860_O()
	{
		if (IsLoft)
		{
			field18039_K = Active;
			field18147_R = true;
		}
	}

	private bool Method18861_D(bool P_0)
	{
		if (!IsLoft || field18118_d == null)
		{
			return false;
		}
		Type1218_G game = Game;
		int num;
		if (game != null && Mine)
		{
			ActorManager actors = Actors;
			if (actors != null && actors.Loft)
			{
				num = (game.CollectorHere ? 1 : 0);
				goto IL_003f;
			}
		}
		num = 0;
		goto IL_003f;
		IL_003f:
		bool flag = (byte)num != 0;
		string text = (flag ? game.Collector.Id : null);
		if (text == field18037_B && (text == null || CollectorMan != null))
		{
			return false;
		}
		Method18864_o();
		if (flag)
		{
			Method18863_A(game, P_0);
		}
		return true;
	}

	private int Method18862_a(Type1218_G P_0)
	{
		string text = P_0.CollectorWant?.DefId;
		foreach (Type1309_U item in P_0.Shelf.OrderBy((Type1309_U type1309_U) => type1309_U.Slot))
		{
			int num = item.Slot / 3;
			if (item.DefId == text && num < Type1161_t.field11845_A.Length && Layout.field17936_A.ContainsKey("rak_pajang" + (num + 1)))
			{
				return num;
			}
		}
		return 0;
	}

	private void Method18863_A(Type1218_G P_0, bool P_1)
	{
		Type1113_K collector = P_0.Collector;
		int num = Method18862_a(P_0);
		if (!Layout.field17936_A.TryGetValue("rak_pajang" + (num + 1), out var value))
		{
			num = 0;
			value = new Aabb(new Vector3(7.01f, 0f, -2.98f), new Vector3(0.78f, 1.96f, 0.505f));
		}
		Vector3 center = value.GetCenter();
		float z = value.End.Z;
		Vector3 vector = new Vector3(center.X + field18034_A[Mathf.Clamp(num, 0, 2)], 0f, z + 0.72f);
		Type2213_D field17938_A = Layout.field17938_A;
		if (field17938_A != null)
		{
			vector = field17938_A.Method18685_A(vector, 6);
		}
		vector.Y = Actors.Method196_a(vector);
		float num2 = Mathf.RadToDeg(Mathf.Atan2(center.X - vector.X, z - vector.Z));
		CollectorRack = num;
		CollectorStand = vector;
		field18037_B = collector.Id;
		bool flag = P_1 && Active && field18039_K && Layout.Method18699_a("stairs_spot");
		field18039_K = false;
		Vector3 vector2 = (flag ? Layout.Method18698_A("stairs_spot").field17895_A : vector);
		field18036_A = Actors.Method166_A(collector.Model, collector.Seed, vector2, flag ? 180f : num2, collector.Name);
		field18036_A.Name = "Collector";
		field18036_A.field5_a = 1.15f;
		field18036_A.Rig.Method295_A(Anim.Idle, 0.01f);
		if (flag)
		{
			field18036_A.Method28_A(0.5f);
			field18036_A.Method32_A(vector, true);
			field18036_A.Method34_b(num2);
			Type841_x.Audio?.Method561_A("stairs_up", -10f);
		}
		else
		{
			field18036_A.Rig.Method299_a();
		}
		field18038_A = new Aabb(new Vector3(vector.X - 0.27f, vector.Y, vector.Z - 0.27f), new Vector3(0.54f, 1.72f, 0.54f));
		Type2213_D field17938_A2 = Layout.field17938_A;
		if (field17938_A2 == null)
		{
			return;
		}
		Vector3 vector3 = field17938_A2.Method18685_A(new Vector3(vector.X, 0f, vector.Z + 0.78f), 6);
		float field17896_A = Mathf.RadToDeg(Mathf.Atan2(vector.X - vector3.X, vector.Z - vector3.Z));
		Layout.field17929_A["kolektor_spot"] = new Type2214_d
		{
			field17894_A = "kolektor_spot",
			field17895_A = new Vector3(vector3.X, vector.Y, vector3.Z),
			field17896_A = field17896_A
		};
		field18040_A.Clear();
		(int cx, int cz) tuple = field17938_A2.Method18681_A(new Vector3(vector.X - 0.1f, 0f, vector.Z - 0.1f));
		int item = tuple.cx;
		int item2 = tuple.cz;
		(int cx, int cz) tuple2 = field17938_A2.Method18681_A(new Vector3(vector.X + 0.1f, 0f, vector.Z + 0.1f));
		int item3 = tuple2.cx;
		int item4 = tuple2.cz;
		(int, int) tuple3 = field17938_A2.Method18681_A(vector3);
		for (int i = item2; i <= item4; i++)
		{
			for (int j = item; j <= item3; j++)
			{
				if (field17938_A2.Method18679_a(j, i))
				{
					int num3 = j;
					int num4 = i;
					(int, int) tuple4 = tuple3;
					if (num3 != tuple4.Item1 || num4 != tuple4.Item2)
					{
						field17938_A2.Method18680_A(j, i, false);
						field18040_A.Add((j, i));
					}
				}
			}
		}
	}

	private void Method18864_o()
	{
		if (field18036_A != null && GodotObject.IsInstanceValid(field18036_A))
		{
			field18036_A.Method29_a(Active ? 0.5f : 0.01f);
		}
		field18036_A = null;
		field18037_B = null;
		CollectorRack = -1;
		Type2213_D type2213_D = Layout?.field17938_A;
		if (type2213_D != null)
		{
			foreach (var (num, num2) in field18040_A)
			{
				type2213_D.Method18680_A(num, num2, true);
			}
		}
		field18040_A.Clear();
		Layout?.field17929_A.Remove("kolektor_spot");
	}

	private void Method18865_P()
	{
		if (CollectorMan != null)
		{
			Method18834_A("kolektor", Type870_c.Method6860_d("Kolektor"), Type1472_V.Kind.Person, field18038_A);
			if (Layout.Method18699_a("kolektor_spot"))
			{
				List<Type2228_B> list = field18014_A;
				list[list.Count - 1].field18227_B = "kolektor_spot";
			}
		}
	}

	private void Method18866_e(float P_0)
	{
		Actor collectorMan = CollectorMan;
		if (collectorMan != null)
		{
			LoftOwnerActor loftOwnerActor = Actors?.Owner;
			if (loftOwnerActor == null || !GodotObject.IsInstanceValid(loftOwnerActor) || collectorMan.HasPath)
			{
				collectorMan.field11_A = null;
				return;
			}
			float num = loftOwnerActor.Pos.X - collectorMan.Pos.X;
			float num2 = loftOwnerActor.Pos.Z - collectorMan.Pos.Z;
			collectorMan.field11_A = ((num * num + num2 * num2 < 1.6899998f && !loftOwnerActor.HasPath) ? new Vector3?(loftOwnerActor.HeadAnchor) : ((Vector3?)null));
		}
	}

	public bool Method18868_a(int P_0)
	{
		return (BoardNode?.Method10163_a("Foto_" + P_0))?.Visible ?? false;
	}

	public bool Method18869_B(int P_0)
	{
		return (BoardNode?.Method10163_a("Pita_" + P_0))?.Visible ?? false;
	}

	private void Method18870_p()
	{
		Node3D boardNode = BoardNode;
		if (boardNode != field18045_B)
		{
			field18045_B = boardNode;
			field18043_A.Clear();
			field18044_a.Clear();
		}
		Type1218_G game = Game;
		if (boardNode == null || game == null)
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			Type1120_M type1120_M = game.Method11886_E(i);
			Type1160_T type1160_T = Type1161_t.Method11169_A(Type1122_N.Method10861_B(Type1122_N.Method10863_A(i)));
			if (boardNode.Method10163_a("Foto_" + i) is MeshInstance3D meshInstance3D)
			{
				meshInstance3D.Visible = type1120_M != null;
				meshInstance3D.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
				if (type1120_M != null && !field18043_A.ContainsKey(i))
				{
					StandardMaterial3D standardMaterial3D = new StandardMaterial3D
					{
						AlbedoColor = new Color("#EFE7D2"),
						Roughness = 0.8f
					};
					if (type1160_T != null)
					{
						Texture2D texture2D = Type1080_A.Method10170_b(Type1082_a.Method10182_A(type1160_T.Icon));
						if (texture2D != null)
						{
							standardMaterial3D.DetailEnabled = true;
							standardMaterial3D.DetailBlendMode = BaseMaterial3D.BlendModeEnum.Mix;
							standardMaterial3D.DetailAlbedo = texture2D;
						}
					}
					field18043_A[i] = standardMaterial3D;
					meshInstance3D.MaterialOverride = standardMaterial3D;
				}
			}
			if (!(boardNode.Method10163_a("Bingkai_" + i) is MeshInstance3D meshInstance3D2))
			{
				continue;
			}
			meshInstance3D2.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
			if (type1120_M == null)
			{
				meshInstance3D2.MaterialOverride = null;
				continue;
			}
			if (!field18044_a.TryGetValue(i, out var value))
			{
				System.Collections.Generic.Dictionary<int, StandardMaterial3D> dictionary = field18044_a;
				int key = i;
				StandardMaterial3D obj = new StandardMaterial3D
				{
					Roughness = 0.38f,
					Metallic = 0.55f
				};
				value = obj;
				dictionary[key] = obj;
			}
			value.AlbedoColor = field18046_A[Mathf.Clamp(type1120_M.Medal, 0, 3)];
			meshInstance3D2.MaterialOverride = value;
		}
		for (int j = 0; j < Type1122_N.field11652_A.Length; j++)
		{
			Node3D node3D = boardNode.Method10163_a("Pita_" + j);
			if (node3D != null)
			{
				node3D.Visible = game.Method11894_n(Type1122_N.field11652_A[j].Id);
			}
		}
	}

	private bool Method18874_d(bool P_0)
	{
		if (IsLoft || field18118_d == null)
		{
			return false;
		}
		Type1218_G game = Game;
		int num;
		if (game != null && Mine && !Layout.IsKios && !Layout.field17924_A)
		{
			ActorManager actors = Actors;
			if (actors != null && actors.Live)
			{
				num = (game.LoakHere ? 1 : 0);
				goto IL_0059;
			}
		}
		num = 0;
		goto IL_0059;
		IL_0059:
		bool flag = (byte)num != 0;
		if (flag == LoakShown)
		{
			return false;
		}
		if (flag)
		{
			Method18875_E(P_0);
		}
		else
		{
			Method18876_Q();
		}
		return true;
	}

	private void Method18875_E(bool P_0)
	{
		Type2238_G CS_0024_003C_003E8__locals9 = new Type2238_G();
		CS_0024_003C_003E8__locals9.field18611_A = this;
		Vector3 vector = field18048_E;
		vector.Y = Actors.Method196_a(vector);
		field18050_b = Method18939_A("res://assets/models/events/prop_gerobak_loak.glb", vector, 90f, "Loak_cart");
		Aabb? aabb = null;
		foreach (MeshInstance3D item in field18050_b.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh != null)
			{
				Aabb aabb2 = item.GlobalTransform * item.GetAabb();
				aabb = ((!aabb.HasValue) ? aabb2 : aabb.Value.Merge(aabb2));
			}
		}
		field18052_a = aabb ?? new Aabb(vector + new Vector3(-0.42f, 0f, -0.8f), new Vector3(0.84f, 0.94f, 1.6f));
		Vector3 vector2 = ((field18050_b.FindChild("StandPoint", recursive: true, owned: false) is Node3D node3D) ? node3D.GlobalPosition : (field18050_b.GlobalTransform * new Vector3(-1.195f, 0f, 0f)));
		vector2.Y = Actors.Method196_a(vector2);
		field18051_a = Actors.Method166_A("res://assets/models/chars/char_loak.glb", 7301, vector2, 78f, "Pak Loak");
		field18051_a.Name = "Loak";
		field18051_a.Rig.field369_A.field347_A = 5f;
		field18051_a.Rig.Method295_A(Anim.Idle, 0.01f);
		field18051_a.Rig.Method299_a();
		CS_0024_003C_003E8__locals9.field18610_A = Layout.field17938_A;
		if (CS_0024_003C_003E8__locals9.field18610_A != null)
		{
			field18053_a.Clear();
			CS_0024_003C_003E8__locals9.Method19022_A(field18052_a.Position.X + 0.02f, field18052_a.Position.Z + 0.02f, field18052_a.End.X - 0.02f, field18052_a.End.Z - 0.02f);
			CS_0024_003C_003E8__locals9.Method19022_A(vector2.X - 0.12f, vector2.Z - 0.12f, vector2.X + 0.12f, vector2.Z + 0.12f);
			Vector3 vector3 = CS_0024_003C_003E8__locals9.field18610_A.Method18685_A(new Vector3(field18052_a.End.X + 0.42f, 0f, field18052_a.GetCenter().Z - 0.1f), 6);
			Layout.field17929_A["loak_spot"] = new Type2214_d
			{
				field17894_A = "loak_spot",
				field17895_A = new Vector3(vector3.X, vector.Y, vector3.Z),
				field17896_A = 270f
			};
		}
		if (!P_0 || !Active)
		{
			return;
		}
		Method18954_A(field18050_b, 0f);
		field18051_a.Method28_A(0.6f);
		Type841_x.Audio?.Method561_A("loak_cart", -12f, 1f, 0f, 2f);
		GetTree().CreateTimer(1.8).Timeout += delegate
		{
			if (GodotObject.IsInstanceValid(CS_0024_003C_003E8__locals9.field18611_A) && CS_0024_003C_003E8__locals9.field18611_A.LoakShown && CS_0024_003C_003E8__locals9.field18611_A.Active)
			{
				Type841_x.Audio?.Method561_A("loak_call", -10f, 1f, 0f, 2f);
			}
		};
	}

	private void Method18876_Q()
	{
		if (field18050_b != null && GodotObject.IsInstanceValid(field18050_b))
		{
			field18050_b.QueueFree();
		}
		field18050_b = null;
		if (field18051_a != null && GodotObject.IsInstanceValid(field18051_a))
		{
			field18051_a.Method29_a(Active ? 0.5f : 0.01f);
		}
		field18051_a = null;
		Type2213_D field17938_A = Layout.field17938_A;
		if (field17938_A != null)
		{
			foreach (var (num, num2) in field18053_a)
			{
				field17938_A.Method18680_A(num, num2, true);
			}
		}
		field18053_a.Clear();
		Layout.field17929_A.Remove("loak_spot");
	}

	private void Method18877_q()
	{
		if (LoakShown)
		{
			Method18834_A("loak", Type870_c.Method6860_d("Pak Loak"), Type1472_V.Kind.Cart, field18052_a);
			if (Layout.Method18699_a("loak_spot"))
			{
				List<Type2228_B> list = field18014_A;
				list[list.Count - 1].field18227_B = "loak_spot";
			}
		}
	}

	private void Method18878_F(float P_0)
	{
		Type47_w type47_w = Actors?.Player;
		if (type47_w == null || !GodotObject.IsInstanceValid(type47_w) || Game == null)
		{
			return;
		}
		if (type47_w.HasPath && type47_w.Pos.X < 0.45f && field18135_C <= 0.0 && Layout.Method18699_a("door_out") && Layout.Method18699_a("door_in"))
		{
			Vector3 field17895_A = Layout.Method18698_A("door_out").field17895_A;
			Vector3 field17895_A2 = Layout.Method18698_A("door_in").field17895_A;
			float num = type47_w.Pos.X - (field17895_A.X + field17895_A2.X) * 0.5f;
			float num2 = type47_w.Pos.Z - (field17895_A.Z + field17895_A2.Z) * 0.5f;
			if (num * num + num2 * num2 < 0.9025f)
			{
				Method18771_E();
			}
		}
		Actor loakMan = LoakMan;
		if (loakMan != null)
		{
			float num3 = (type47_w.Pos.X - loakMan.Pos.X) * (type47_w.Pos.X - loakMan.Pos.X) + (type47_w.Pos.Z - loakMan.Pos.Z) * (type47_w.Pos.Z - loakMan.Pos.Z);
			loakMan.field11_A = ((num3 < 10.240001f) ? new Vector3?(type47_w.HeadAnchor) : ((Vector3?)null));
		}
	}

	public float Method18883_e(string P_0)
	{
		if (!field18061_A.TryGetValue(P_0, out var value))
		{
			return 0f;
		}
		return value.field18250_B;
	}

	public bool Method18884_F(string P_0)
	{
		if (field18061_A.TryGetValue(P_0, out var value) && value.field18239_A != null && Method18890_g(P_0))
		{
			return field18067_A.Contains(value.field18239_A.Slot / 3);
		}
		return false;
	}

	public Node3D Method18888_f(string P_0)
	{
		if (!field18061_A.TryGetValue(P_0, out var value) || !GodotObject.IsInstanceValid(value.field18237_A))
		{
			return null;
		}
		return value.field18237_A;
	}

	public float Method18889_G(string P_0)
	{
		if (!field18061_A.TryGetValue(P_0, out var value))
		{
			return 0f;
		}
		return value.field18247_A * field18174_Z;
	}

	public bool Method18890_g(string P_0)
	{
		if (field18061_A.TryGetValue(P_0, out var value) && value.field18242_a != null && GodotObject.IsInstanceValid(value.field18242_a) && value.field18242_a.MaterialOverride == value.field18245_A)
		{
			return value.field18245_A != null;
		}
		return false;
	}

	private void Method18891_R()
	{
		if (Game != null)
		{
			field18147_R = true;
			field18149_r = true;
			if (IsLoft)
			{
				Actors?.Owner?.Method386_c();
			}
		}
	}

	private bool Method18892_H(string P_0)
	{
		for (int i = 0; i < field18145_A.Length && i < Layout.field17933_A.Count; i++)
		{
			if (Layout.field17933_A[i].field17910_A == P_0)
			{
				Node3D node3D = field18145_A[i];
				if (node3D != null && GodotObject.IsInstanceValid(node3D))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Method18893_e(bool P_0)
	{
		if (!IsLoft || field18118_d == null)
		{
			return;
		}
		Type1218_G game = Game;
		field18062_A.Clear();
		foreach (string key in field18061_A.Keys)
		{
			field18062_A.Add(key);
		}
		if (game != null)
		{
			if (Method18892_H("k_mejaproyek"))
			{
				for (int i = 0; i < game.Junk.Count; i++)
				{
					Method18894_A("Junk_" + i, Layout.Method18701_A("junk", i), game.Junk[i].No, game.Junk[i].DefId, false, null, P_0);
				}
				Type1308_t project = game.Project;
				if (project != null)
				{
					Method18894_A("Project", Layout.Method18701_A("project", 0), project.Item.No, project.Item.DefId, project.Done, null, P_0);
				}
			}
			foreach (Type1309_U item in game.Shelf)
			{
				Type2216_e type2216_e = Layout.Method18701_A("display", item.Slot);
				if (type2216_e != null && (type2216_e.field17903_A == null || Method18892_H(type2216_e.field17903_A)))
				{
					Method18894_A("Display_" + item.Slot, type2216_e, item.No, item.DefId, true, item, P_0);
				}
			}
		}
		foreach (string item2 in field18062_A)
		{
			Method18896_h(item2);
		}
		field18062_A.Clear();
		bool flag = game != null && Method18892_H("k_mejaproyek") && Layout.field17935_A.ContainsKey("desk_seat");
		if (flag != field18068_m)
		{
			Type2213_D field17938_A = Layout.field17938_A;
			if (field17938_A != null && Layout.field17935_A.TryGetValue("desk_seat", out var value))
			{
				field17938_A.Method18684_A(value.X - 0.19f, value.Z - 0.19f, value.X + 0.19f, value.Z + 0.19f, !flag);
				field18068_m = flag;
			}
		}
	}

	private void Method18894_A(string P_0, Type2216_e P_1, int P_2, string P_3, bool P_4, Type1309_U P_5, bool P_6)
	{
		field18062_A.Remove(P_0);
		Type1160_T type1160_T = Type1161_t.Method11169_A(P_3);
		if (P_1 == null || type1160_T == null)
		{
			Method18896_h(P_0);
			return;
		}
		string text = P_2 + ":" + P_3 + ":" + (P_4 ? "ok" : "junk");
		if (field18061_A.TryGetValue(P_0, out var value))
		{
			if (value.field18236_a == text && GodotObject.IsInstanceValid(value.field18237_A))
			{
				value.field18239_A = P_5;
				return;
			}
			Method18896_h(P_0);
		}
		Type2229_b type2229_b = new Type2229_b
		{
			field18235_A = P_0,
			field18236_a = text,
			field18238_A = type1160_T,
			field18240_A = P_4,
			field18239_A = P_5,
			field18248_a = (float)P_2 * 1.37f + P_1.field17901_A.X
		};
		type2229_b.field18237_A = Method18939_A(type1160_T.Method11160_A(P_4), P_1.field17901_A, P_1.field17902_A, P_0);
		if (type2229_b.field18237_A.GetChildCount() == 0 && !(type2229_b.field18237_A is MeshInstance3D))
		{
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Name = "Fallback",
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.4f, 0.3f, 0.2f)
				},
				Position = new Vector3(0f, 0.15f, 0f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#8A6A4A"),
				Roughness = 0.9f
			};
			type2229_b.field18237_A.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		}
		if (P_4)
		{
			Method18895_A(type2229_b);
		}
		field18061_A[P_0] = type2229_b;
		if (P_6 && Active)
		{
			Method18954_A(type2229_b.field18237_A, 0f);
		}
	}

	private void Method18895_A(Type2229_b P_0)
	{
		P_0.field18241_A = P_0.field18237_A.FindChild("Glow", recursive: true, owned: false) as MeshInstance3D;
		P_0.field18242_a = P_0.field18237_A.FindChild("Screen", recursive: true, owned: false) as MeshInstance3D;
		P_0.field18249_a = P_0.field18237_A.FindChild("Blades", recursive: true, owned: false) as Node3D;
		if (P_0.field18241_A != null)
		{
			P_0.field18243_A = new StandardMaterial3D
			{
				AlbedoColor = new Color("#2B2620"),
				Roughness = 0.55f,
				EmissionEnabled = true,
				EmissionEnergyMultiplier = 0f,
				Emission = ((P_0.field18238_A.Play == "konsol") ? new Color("#FF4A3A") : ((P_0.field18238_A.Play == "kipas") ? new Color("#7CFF8A") : new Color("#FFC56A")))
			};
			P_0.field18241_A.MaterialOverride = P_0.field18243_A;
			P_0.field18241_A.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
		}
		if (P_0.field18242_a != null)
		{
			P_0.field18244_a = new StandardMaterial3D
			{
				AlbedoColor = new Color("#0B0E10"),
				Roughness = 0.22f,
				Metallic = 0.1f
			};
			P_0.field18245_A = new ShaderMaterial
			{
				Shader = Type2250_j.Broadcast
			};
			P_0.field18245_A.SetShaderParameter("seed", P_0.field18248_a);
			P_0.field18245_A.SetShaderParameter("energy", 0f);
			P_0.field18242_a.MaterialOverride = P_0.field18244_a;
			P_0.field18242_a.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
		}
		Transform3D transform3D = P_0.field18237_A.GlobalTransform.AffineInverse();
		if (P_0.field18242_a != null)
		{
			P_0.field18246_A = Method18912_A(P_0.field18237_A, "resto_tv", transform3D * P_0.field18242_a.GlobalPosition + new Vector3(0f, 0f, 0.28f), new Color("#A9C4FF"), 0.55f, 1.5f);
		}
		else if (P_0.field18241_A != null && P_0.field18238_A.Play == "radio")
		{
			P_0.field18246_A = Method18912_A(P_0.field18237_A, "resto_radio", transform3D * P_0.field18241_A.GlobalPosition + new Vector3(0f, 0.02f, 0.14f), new Color("#FFC56A"), 0.3f, 0.9f);
		}
		if (P_0.field18246_A != null)
		{
			P_0.field18246_A.field18260_a = 0f;
		}
	}

	private void Method18896_h(string P_0)
	{
		if (field18061_A.Remove(P_0, out var value) && value.field18237_A != null && GodotObject.IsInstanceValid(value.field18237_A))
		{
			Method18913_B(value.field18237_A);
			value.field18237_A.QueueFree();
		}
	}

	private void Method18897_f(float P_0)
	{
		Type1218_G game = Game;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		float num = (float)field17986_A;
		field18067_A.Clear();
		if (game != null && field18174_Z > 0.5f && game.Method11895_O("keluarga"))
		{
			foreach (Type2229_b value in field18061_A.Values)
			{
				if (value.field18240_A && value.field18238_A.Play == "konsol")
				{
					Type1309_U field18239_A = value.field18239_A;
					if (field18239_A != null && field18239_A.On && game.Shelf.Contains(field18239_A))
					{
						field18067_A.Add(field18239_A.Slot / 3);
					}
				}
			}
		}
		foreach (Type2229_b value2 in field18061_A.Values)
		{
			if (!value2.field18240_A || !GodotObject.IsInstanceValid(value2.field18237_A))
			{
				continue;
			}
			Type1309_U field18239_A2 = value2.field18239_A;
			bool flag5 = field18239_A2 != null && field18239_A2.On && game != null && game.Shelf.Contains(value2.field18239_A);
			value2.field18247_A = Mathf.MoveToward(value2.field18247_A, flag5 ? 1f : 0f, P_0 / (flag5 ? 0.45f : 0.2f));
			float num2 = value2.field18247_A * field18174_Z;
			if (value2.field18243_A != null)
			{
				value2.field18243_A.EmissionEnergyMultiplier = 2.4f * num2 * Type2248_i.field18678_i;
			}
			if (value2.field18242_a != null && GodotObject.IsInstanceValid(value2.field18242_a))
			{
				bool num3 = num2 > 0.02f;
				Material material = (num3 ? ((Material)value2.field18245_A) : ((Material)value2.field18244_a));
				if (value2.field18242_a.MaterialOverride != material)
				{
					value2.field18242_a.MaterialOverride = material;
				}
				if (num3)
				{
					value2.field18245_A.SetShaderParameter("energy", num2);
					value2.field18245_A.SetShaderParameter("game", (value2.field18239_A != null && field18067_A.Contains(value2.field18239_A.Slot / 3)) ? 1f : 0f);
				}
			}
			if (value2.field18249_a != null && GodotObject.IsInstanceValid(value2.field18249_a))
			{
				value2.field18250_B = Mathf.MoveToward(value2.field18250_B, (flag5 && field18174_Z > 0.5f) ? 1f : 0f, P_0 / (flag5 ? 1.6f : 3.2f));
				if (value2.field18250_B > 0.001f)
				{
					value2.field18249_a.RotateObjectLocal(Vector3.Back, value2.field18250_B * 19f * P_0);
				}
			}
			if (value2.field18246_A != null)
			{
				float num4 = ((value2.field18242_a != null) ? (0.8f + 0.14f * Mathf.Sin(num * 1.3f + value2.field18248_a) * Mathf.Sin(num * 0.7f + 1f) + 0.06f * Mathf.Sin(num * 4.6f + value2.field18248_a)) : 1f);
				value2.field18246_A.field18260_a = value2.field18247_A * num4;
			}
			if (flag5 && !(field18174_Z <= 0.5f))
			{
				switch (value2.field18238_A.Play)
				{
				case "tv":
					flag2 = true;
					break;
				case "konsol":
					flag3 = true;
					break;
				case "kipas":
					flag4 = true;
					break;
				default:
					flag = true;
					break;
				}
			}
		}
		int num5;
		if (game != null && game.DayActive && !game.InBench && !game.ShouldEndDay && Active)
		{
			GameRoot root = Type841_x.Root;
			num5 = ((root != null && root.Current == GameRoot.Screen.Shop && !root.Transitioning) ? 1 : 0);
		}
		else
		{
			num5 = 0;
		}
		bool flag6 = (byte)num5 != 0;
		Method18900_G(flag3 && !flag && flag6);
		Method18901_g(flag4 && flag6);
		Method18898_F(flag && game != null && game.DayActive && !game.InBench && Active);
		int num6;
		if (flag2 && game != null && game.DayActive && !game.InBench && !game.ShouldEndDay && Active)
		{
			GameRoot root = Type841_x.Root;
			num6 = ((root != null && root.Current == GameRoot.Screen.Shop && !root.Transitioning) ? 1 : 0);
		}
		else
		{
			num6 = 0;
		}
		Method18899_f((byte)num6 != 0);
	}

	private void Method18898_F(bool P_0)
	{
		AudioManager audio = Type841_x.Audio;
		if (P_0)
		{
			if (audio != null && GameRoot.Method6476_a(audio.MusicName))
			{
				GameRoot root = Type841_x.Root;
				if (root != null && root.Current == GameRoot.Screen.Shop)
				{
					goto IL_0030;
				}
			}
			P_0 = false;
		}
		goto IL_0030;
		IL_0030:
		if (P_0 != field18063_k)
		{
			field18063_k = P_0;
			if (P_0)
			{
				field18058_B++;
			}
			audio?.Method576_C(P_0 ? RadioSong : null, field18056_l);
		}
	}

	private void Method18899_f(bool P_0)
	{
		if (P_0 != field18064_L)
		{
			field18064_L = P_0;
			Type841_x.Audio?.Method574_A("tv", P_0 ? "tv_static_loop" : null, -3f, 0.5f, "sfx");
		}
	}

	private void Method18900_G(bool P_0)
	{
		if (P_0 != field18065_l)
		{
			field18065_l = P_0;
			Type841_x.Audio?.Method574_A("konsol", P_0 ? "music_konsol" : null, -15f, 0.4f, "music", "Radio");
		}
	}

	private void Method18901_g(bool P_0)
	{
		if (P_0 != field18066_M)
		{
			field18066_M = P_0;
			Type841_x.Audio?.Method574_A("kipas", P_0 ? "fan_iron_loop" : null, -9f, 1.2f, "sfx");
		}
	}

	private void Method18902_r()
	{
		Method18899_f(false);
		Method18900_G(false);
		Method18901_g(false);
		if (field18063_k)
		{
			field18063_k = false;
			Type841_x.Audio?.Method576_C(null, -12f, 0.3f);
		}
	}

	private void Method18903_B(Type1218_G P_0)
	{
		if (Method18892_H("k_mejaproyek"))
		{
			if (Layout.field17936_A.TryGetValue("meja_proyek", out var value))
			{
				Method18834_A("meja_proyek", Type870_c.Method6860_d("Meja Proyek"), Type1472_V.Kind.Wrench, value);
			}
			if (Layout.field17936_A.TryGetValue("rak_rongsok", out var value2))
			{
				Method18834_A("rak_rongsok", Type870_c.Method6860_d("Rak Rongsokan"), Type1472_V.Kind.Box, value2);
			}
		}
		for (int i = 0; i < Type1161_t.field11845_A.Length; i++)
		{
			if (Method18892_H(Type1161_t.field11845_A[i]) && Layout.field17936_A.TryGetValue("rak_pajang" + (i + 1), out var value3))
			{
				Method18834_A("rak_pajang", Type870_c.Method6860_d("Rak Pajang"), Type1472_V.Kind.Star, value3);
				string text = Method18904_b(i);
				if (Layout.Method18699_a(text))
				{
					List<Type2228_B> list = field18014_A;
					list[list.Count - 1].field18227_B = text;
				}
			}
		}
		if (Method18892_H("k_lemaripart") && Layout.field17936_A.TryGetValue("lemari_part", out var value4))
		{
			Method18834_A("lemari_part", Type870_c.Method6860_d("Part Lawas"), Type1472_V.Kind.List, value4);
		}
		if (Method18892_H("k_papankoleksi") && Layout.field17936_A.TryGetValue("papan_koleksi", out var value5))
		{
			Method18834_A("papan_koleksi", Type870_c.Method6860_d("Papan Koleksi"), Type1472_V.Kind.List, value5);
		}
	}

	public static string Method18904_b(int P_0)
	{
		if (P_0 > 0)
		{
			return "rack" + (P_0 + 1) + "_spot";
		}
		return "rack_spot";
	}

	private string Method18905_A(Type1218_G P_0, string P_1)
	{
		switch (P_1)
		{
		case "meja_proyek":
		{
			Type1308_t project = P_0.Project;
			if (project == null)
			{
				if (P_0.Junk.Count <= 0)
				{
					return Type870_c.Method6855_b("Belum ada barang di meja");
				}
				return Type870_c.Method6855_b("Pilih rongsokan untuk dikerjakan");
			}
			string text = Type1161_t.Method11169_A(project.Item.DefId)?.Name ?? "";
			if (!project.Done)
			{
				return Type870_c.Method6859_A("{0}: sedang dikerjakan", text);
			}
			return Type870_c.Method6859_A("{0}: selesai direstorasi", text);
		}
		case "rak_rongsok":
			if (P_0.Junk.Count <= 0)
			{
				return Type870_c.Method6855_b("Belum ada rongsokan");
			}
			return Type870_c.Method6859_A("{0} dari {1} tempat terisi", P_0.Junk.Count, 2);
		case "rak_pajang":
			if (P_0.Shelf.Count <= 0)
			{
				return Type870_c.Method6855_b("Rak masih kosong");
			}
			return Type870_c.Method6859_A("{0} barang dipajang", P_0.Shelf.Count);
		case "lemari_part":
			if (P_0.OldPartCount <= 0)
			{
				return Type870_c.Method6855_b("Belum ada part lawas");
			}
			return Type870_c.Method6859_A("{0} part lawas tersimpan", P_0.OldPartCount);
		case "papan_koleksi":
			return Type870_c.Method6859_A("Buku Koleksi: {0} dari {1} entri", P_0.Book.Count, 10);
		default:
			return "";
		}
	}

	private static Type2249_J Method18906_A(Type2249_J P_0, float P_1, bool P_2)
	{
		P_1 = Mathf.Clamp(P_1, 0f, 1f);
		if (!P_2)
		{
			P_0.field18725_B = P_0.field18725_B.Lerp(new Color("#B9AB9A"), 0.5f * P_1);
			P_0.field18726_b *= 1f + 0.35f * P_1;
			P_0.field18727_b = P_0.field18727_b.Lerp(new Color("#39457E"), P_1);
			P_0.field18728_C *= 1f - 0.88f * P_1;
			return P_0;
		}
		P_0.field18721_A = P_0.field18721_A.Lerp(new Color("#5E6AA6"), P_1);
		P_0.field18722_a *= 1f - 0.55f * P_1;
		P_0.field18724_B *= 1f - 0.3f * P_1;
		P_0.field18725_B = P_0.field18725_B.Lerp(new Color("#6A70A0"), P_1);
		P_0.field18726_b *= 1f - 0.18f * P_1;
		P_0.field18727_b = P_0.field18727_b.Lerp(new Color("#39457E"), P_1);
		P_0.field18728_C *= 1f - 0.88f * P_1;
		P_0.field18731_d *= 1f + 0.1f * P_1;
		return P_0;
	}

	private static float Method18907_G(float P_0)
	{
		return Mathf.SmoothStep(1092f, 1170f, P_0);
	}

	private void Method18909_S()
	{
		field18070_A = new Godot.Environment
		{
			BackgroundMode = Godot.Environment.BGMode.Color,
			AmbientLightSource = Godot.Environment.AmbientSource.Color,
			ReflectedLightSource = Godot.Environment.ReflectionSource.Bg,
			GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Screen,
			AdjustmentEnabled = true
		};
		Camera.Environment = field18070_A;
		field18071_A = new DirectionalLight3D
		{
			Name = "KeyLight",
			ShadowEnabled = true,
			DirectionalShadowMode = DirectionalLight3D.ShadowMode.Orthogonal,
			LightSpecular = 0.25f,
			ShadowBias = 0.035f,
			ShadowNormalBias = 1.4f,
			ShadowBlur = 1.6f,
			DirectionalShadowFadeStart = 1f,
			DirectionalShadowPancakeSize = 30f,
			ShadowCasterMask = 1u,
			LightBakeMode = Light3D.BakeMode.Disabled,
			SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly
		};
		AddChild(field18071_A, forceReadableName: false, InternalMode.Disabled);
		field18072_a = new DirectionalLight3D
		{
			Name = "FillLight",
			ShadowEnabled = false,
			LightSpecular = 0f,
			LightBakeMode = Light3D.BakeMode.Disabled,
			SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly
		};
		AddChild(field18072_a, forceReadableName: false, InternalMode.Disabled);
		field18073_B = new DirectionalLight3D
		{
			Name = "WindowLight",
			ShadowEnabled = true,
			DirectionalShadowMode = DirectionalLight3D.ShadowMode.Orthogonal,
			LightSpecular = 0.1f,
			ShadowBias = 0.04f,
			ShadowNormalBias = 1.2f,
			ShadowBlur = 1.2f,
			ShadowOpacity = 1f,
			DirectionalShadowFadeStart = 1f,
			DirectionalShadowPancakeSize = 30f,
			LightBakeMode = Light3D.BakeMode.Disabled,
			SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly
		};
		AddChild(field18073_B, forceReadableName: false, InternalMode.Disabled);
		Method18910_s();
		Node3D node3D = new Node3D
		{
			Name = "Lamps"
		};
		AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		int num = 0;
		foreach (Type2219_G item in Layout.field17934_A)
		{
			Type2230_C type2230_C = Method18911_A(node3D, item);
			if (type2230_C != null)
			{
				if (type2230_C.field18252_a == "tube" && ++num == 2 && !IsLoft)
				{
					type2230_C.field18259_A = true;
				}
				field18076_A.Add(type2230_C);
			}
		}
		field18074_A = new CanvasLayer
		{
			Name = "WorldOverlay",
			Layer = 1,
			Visible = Active
		};
		AddChild(field18074_A, forceReadableName: false, InternalMode.Disabled);
		field18075_B = new ShaderMaterial
		{
			Shader = Type2250_j.Vignette
		};
		ColorRect colorRect = new ColorRect
		{
			Name = "Vignette",
			MouseFilter = Control.MouseFilterEnum.Ignore,
			Material = field18075_B,
			Color = Colors.White
		};
		Type1419_p.Method14083_A(colorRect);
		field18074_A.AddChild(colorRect, forceReadableName: false, InternalMode.Disabled);
		Method18915_T();
	}

	private void Method18910_s()
	{
		Type2239_g type2239_g = default(Type2239_g);
		type2239_g.field18612_A = new Node3D
		{
			Name = "RoofShade"
		};
		AddChild(type2239_g.field18612_A, forceReadableName: false, InternalMode.Disabled);
		Method19000_A(Type2243_h.field18622_A, 0.05f, ref type2239_g);
		if (!Layout.IsKios)
		{
			Method19000_A(Type2243_h.field18623_a, 0.05f, ref type2239_g);
		}
		if (!Layout.IsKios)
		{
			Method19000_A(Type2243_h.field18624_B, 0.05f, ref type2239_g);
		}
	}

	private Type2230_C Method18911_A(Node3D P_0, Type2219_G P_1)
	{
		if (P_1 == null)
		{
			return null;
		}
		string text = P_1.field17915_a ?? "tube";
		Type2230_C type2230_C = new Type2230_C
		{
			field18251_A = P_1.field17914_A,
			field18252_a = text,
			field18257_A = P_1.field17917_A
		};
		Type2243_h.Method19029_A(P_1.field17916_A, out var vector, out var vector2);
		List<Vector3> list = new List<Vector3>();
		float omniRange;
		float omniAttenuation;
		float num;
		float x;
		float y;
		if (!(text == "tube"))
		{
			if (text == "strip")
			{
				for (int i = -1; i <= 1; i++)
				{
					list.Add(P_1.field17916_A + vector * ((float)i * 0.58f) + vector2 * 0.24f - Vector3.Up * 0.02f);
				}
				omniRange = Mathf.Clamp(P_1.field17919_a * 0.72f, 1.6f, 3.2f);
				omniAttenuation = 1.1f;
				num = P_1.field17918_A * 0.2f;
				x = 2.3f;
				y = 0.44f;
				type2230_C.field18258_A = 0.16f;
			}
			else
			{
				list.Add(P_1.field17916_A);
				omniRange = Mathf.Max(1.2f, P_1.field17919_a);
				omniAttenuation = 1.2f;
				num = P_1.field17918_A * 0.5f;
				x = 0.5f;
				y = 0.5f;
				type2230_C.field18258_A = 0.14f;
			}
		}
		else
		{
			list.Add(P_1.field17916_A + vector2 * 0.45f - Vector3.Up * 0.3f);
			omniRange = Mathf.Max(3f, P_1.field17919_a);
			omniAttenuation = 1.35f;
			num = P_1.field17918_A * 0.5f;
			x = 1.9f;
			y = 0.62f;
			type2230_C.field18258_A = 0.2f;
		}
		type2230_C.field18253_A = new OmniLight3D[list.Count];
		type2230_C.field18254_A = new float[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			OmniLight3D omniLight3D = new OmniLight3D
			{
				Name = $"Lamp_{P_1.field17914_A}_{j}",
				Position = list[j],
				LightColor = P_1.field17917_A,
				LightEnergy = num,
				OmniRange = omniRange,
				OmniAttenuation = omniAttenuation,
				ShadowEnabled = false,
				LightSpecular = 0.15f,
				LightBakeMode = Light3D.BakeMode.Disabled
			};
			P_0.AddChild(omniLight3D, forceReadableName: false, InternalMode.Disabled);
			type2230_C.field18253_A[j] = omniLight3D;
			type2230_C.field18254_A[j] = num;
		}
		Vector3 vector3 = -field17965_c;
		bool flag = ((text == "tube" || text == "strip") ? true : false);
		Vector3 vector4 = (flag ? vector : field17963_b);
		Vector3 vector5 = (vector3 - vector4 * vector3.Dot(vector4)).Normalized();
		Vector3 column = vector5.Cross(vector4).Normalized();
		type2230_C.field18256_A = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			BlendMode = BaseMaterial3D.BlendModeEnum.Add,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			AlbedoTexture = Type2250_j.SoftDot,
			AlbedoColor = new Color(P_1.field17917_A, 0f),
			CullMode = BaseMaterial3D.CullModeEnum.Disabled,
			DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
			DisableFog = true,
			DisableReceiveShadows = true
		};
		type2230_C.field18255_A = new MeshInstance3D
		{
			Name = "Halo_" + P_1.field17914_A,
			Mesh = new QuadMesh
			{
				Size = new Vector2(x, y)
			},
			MaterialOverride = type2230_C.field18256_A,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Basis = new Basis(vector4, column, vector5),
			Position = P_1.field17916_A + vector5 * 0.06f
		};
		P_0.AddChild(type2230_C.field18255_A, forceReadableName: false, InternalMode.Disabled);
		return type2230_C;
	}

	private Type2230_C Method18912_A(Node3D P_0, string P_1, Vector3 P_2, Color P_3, float P_4, float P_5)
	{
		OmniLight3D omniLight3D = new OmniLight3D
		{
			Name = "Light",
			Position = P_2,
			LightColor = P_3,
			LightEnergy = P_4,
			OmniRange = P_5,
			OmniAttenuation = 1.3f,
			ShadowEnabled = false,
			LightSpecular = 0.1f,
			LightBakeMode = Light3D.BakeMode.Disabled
		};
		P_0.AddChild(omniLight3D, forceReadableName: false, InternalMode.Disabled);
		Type2230_C type2230_C = new Type2230_C();
		type2230_C.field18251_A = P_1;
		type2230_C.field18252_a = "prop";
		type2230_C.field18257_A = P_3;
		type2230_C.field18253_A = new OmniLight3D[1] { omniLight3D };
		type2230_C.field18254_A = new float[1] { P_4 };
		Type2230_C type2230_C2 = type2230_C;
		field18076_A.Add(type2230_C2);
		field18079_M = -999f;
		return type2230_C2;
	}

	private void Method18913_B(Node3D P_0)
	{
		for (int num = field18076_A.Count - 1; num >= 0; num--)
		{
			Type2230_C type2230_C = field18076_A[num];
			if (!(type2230_C.field18252_a != "prop") && (type2230_C.field18253_A.Length == 0 || !GodotObject.IsInstanceValid(type2230_C.field18253_A[0]) || type2230_C.field18253_A[0].GetParent() == P_0))
			{
				field18076_A.RemoveAt(num);
			}
		}
	}

	private void Method18914_A(Node P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh == null)
			{
				continue;
			}
			item.LodBias = 8f;
			int surfaceCount = item.Mesh.GetSurfaceCount();
			for (int i = 0; i < surfaceCount; i++)
			{
				if (item.GetSurfaceOverrideMaterial(i) != null || !(item.Mesh.SurfaceGetMaterial(i) is StandardMaterial3D { EmissionEnabled: not false } standardMaterial3D))
				{
					continue;
				}
				if (!field18078_A.TryGetValue(standardMaterial3D, out var value))
				{
					value = (StandardMaterial3D)standardMaterial3D.Duplicate();
					Color emission = standardMaterial3D.Emission;
					if (standardMaterial3D.EmissionEnergyMultiplier >= 3.5f && emission.R > 0.9f && emission.G > 0.82f && emission.B > 0.6f)
					{
						field18077_A.Add(value);
					}
					else
					{
						value.EmissionEnergyMultiplier = Mathf.Min(standardMaterial3D.EmissionEnergyMultiplier, 3.2f) * Type2248_i.field18678_i;
						field18195_A.Add((value, value.EmissionEnergyMultiplier));
						field18177_aa = -1f;
					}
					field18078_A[standardMaterial3D] = value;
				}
				item.SetSurfaceOverrideMaterial(i, value);
			}
		}
	}

	private void Method18915_T()
	{
		int num = Type841_x.Settings?.Quality ?? 2;
		int num2 = Mathf.Clamp(num, 0, 2);
		if (Type2248_i.field18719_i >= 0)
		{
			num2 = Mathf.Clamp(Type2248_i.field18719_i, 0, 2);
		}
		field18081_C = num2;
		if (field18070_A == null)
		{
			return;
		}
		Viewport viewport = GetViewport();
		field18082_N = Type976_p.PhoneBuild && ((Type2248_i.field18703_D >= 0) ? (Type2248_i.field18703_D != 0) : (Type2248_i.field18719_i < 0 && num < 0));
		bool flag = field18082_N;
		bool phoneBuild = Type976_p.PhoneBuild;
		if (viewport != null)
		{
			if (phoneBuild)
			{
				viewport.Msaa3D = Viewport.Msaa.Disabled;
			}
			else
			{
				viewport.Msaa3D = num2 switch
				{
					1 => Viewport.Msaa.Msaa2X, 
					2 => Viewport.Msaa.Msaa4X, 
					_ => Viewport.Msaa.Disabled, 
				};
			}
			bool flag2 = ((Type2248_i.field18701_C >= 0) ? (Type2248_i.field18701_C != 0) : (!phoneBuild || !(RenderingServer.GetCurrentRenderingMethod() == "gl_compatibility")));
			viewport.ScreenSpaceAA = (Viewport.ScreenSpaceAAEnum)(flag2 ? 1 : 0);
			float value = ((Type2248_i.field18700_R > 0f) ? Type2248_i.field18700_R : 1f);
			if (Type2248_i.field18700_R <= 0f && phoneBuild)
			{
				int num3 = Mathf.Min(DisplayServer.WindowGetSize().X, DisplayServer.WindowGetSize().Y);
				value = Method18916_A(num2, flag, num3);
			}
			value = Mathf.Clamp(value, 0.25f, 1f);
			if (Type976_p.FullSize3D)
			{
				value = 1f;
			}
			if (!Mathf.IsEqualApprox(viewport.Scaling3DScale, value))
			{
				viewport.Scaling3DScale = value;
			}
		}
		if (field18074_A != null && GodotObject.IsInstanceValid(field18074_A))
		{
			CanvasItem nodeOrNull = field18074_A.GetNodeOrNull<CanvasItem>("Vignette");
			if (nodeOrNull != null)
			{
				nodeOrNull.Visible = !flag && !Type2250_j.Method19061_A("vignette");
			}
		}
		Method18817_b(Active);
		int num4 = ((Type2248_i.field18698_B > 0) ? Type2248_i.field18698_B : ((num2 == 0) ? 2048 : 4096));
		RenderingServer.DirectionalShadowAtlasSetSize(num4, is16Bits: true);
		RenderingServer.DirectionalSoftShadowFilterSetQuality(num2 switch
		{
			1 => RenderingServer.ShadowQuality.SoftMedium, 
			2 => RenderingServer.ShadowQuality.SoftHigh, 
			_ => RenderingServer.ShadowQuality.SoftLow, 
		});
		RenderingServer.EnvironmentSetSsaoQuality((RenderingServer.EnvironmentSsaoQuality)((num2 == 2) ? 3 : 2), halfSize: true, 0.5f, 2, 200f, 400f);
		RenderingServer.EnvironmentGlowSetUseBicubicUpscale(num2 == 2);
		bool flag3 = Type2248_i.field18697_a != 0 && num2 == 2;
		field18071_A.LightAngularDistance = (flag3 ? Type2248_i.field18670_e : 0f);
		field18073_B.LightAngularDistance = 0f;
		float num5 = 4096f / (float)num4;
		field18071_A.ShadowBlur = (flag3 ? 1.6f : (Type2248_i.field18695_Q / num5));
		field18073_B.ShadowBlur = Type2248_i.field18696_q / num5;
		bool shadowEnabled = ((Type2248_i.field18704_d >= 0) ? (Type2248_i.field18704_d != 0) : (!phoneBuild || num2 >= 1));
		bool shadowEnabled2 = ((Type2248_i.field18705_E >= 0) ? (Type2248_i.field18705_E != 0) : (!phoneBuild));
		if (Type976_p.NoShadows)
		{
			shadowEnabled = (shadowEnabled2 = false);
		}
		field18071_A.ShadowEnabled = shadowEnabled;
		field18083_n = shadowEnabled2;
		field18073_B.ShadowEnabled = shadowEnabled2;
		field18084_O = ((Type2248_i.field18706_e >= 0) ? (Type2248_i.field18706_e != 0) : (!phoneBuild));
		field18070_A.SsaoEnabled = num2 >= 1 && Type2248_i.field18689_n > 0f && !phoneBuild;
		bool flag4 = RenderingServer.GetCurrentRenderingMethod() == "gl_compatibility";
		Godot.Environment environment = field18070_A;
		bool num6;
		if (!phoneBuild)
		{
			num6 = num2 >= 1;
		}
		else
		{
			if (num2 != 2)
			{
				goto IL_03a6;
			}
			num6 = !flag4;
		}
		if (!num6)
		{
			goto IL_03a6;
		}
		int glowEnabled = ((Type2248_i.field18686_M > 0f) ? 1 : 0);
		goto IL_03a7;
		IL_03a6:
		glowEnabled = 0;
		goto IL_03a7;
		IL_03a7:
		environment.GlowEnabled = (byte)glowEnabled != 0;
		Method18917_t();
		field18079_M = -999f;
	}

	public static float Method18916_A(int P_0, bool P_1, int P_2, bool? P_3 = null)
	{
		if (P_2 <= 0)
		{
			return 1f;
		}
		if (Type2248_i.field18702_c > 0)
		{
			return Mathf.Min(1f, (float)Type2248_i.field18702_c / (float)P_2);
		}
		if (P_3 ?? Type976_p.IsIos)
		{
			int num = (P_1 ? 640 : ((P_0 >= 2) ? 1668 : ((P_0 == 1) ? 1180 : 860)));
			return Mathf.Min(P_1 ? 0.6f : ((P_0 >= 2) ? 1f : ((P_0 == 1) ? 0.9f : 0.75f)), (float)num / (float)P_2);
		}
		int num2 = (P_1 ? 480 : ((P_0 >= 2) ? 1000 : ((P_0 == 1) ? 860 : 640)));
		return Mathf.Min(P_1 ? 0.6f : ((P_0 >= 2) ? 1f : ((P_0 == 1) ? 0.85f : 0.7f)), (float)num2 / (float)P_2);
	}

	private void Method18917_t()
	{
		field18070_A.TonemapMode = (Godot.Environment.ToneMapper)(Type976_p.PlainLook ? 0 : ((Type2248_i.field18692_A != 0) ? 4 : 2));
		field18070_A.AdjustmentEnabled = !Type976_p.PlainLook;
		field18070_A.TonemapExposure = Type2248_i.field18681_j;
		field18070_A.TonemapWhite = Type2248_i.field18682_K;
		field18070_A.AdjustmentBrightness = Type2248_i.field18685_l;
		field18070_A.AdjustmentContrast = Type2248_i.field18683_k;
		field18070_A.AdjustmentSaturation = Type2248_i.field18684_L;
		field18070_A.SsaoRadius = Type2248_i.field18690_O;
		field18070_A.SsaoIntensity = Type2248_i.field18689_n;
		field18070_A.SsaoPower = 1.4f;
		field18070_A.SsaoDetail = 0.5f;
		field18070_A.SsaoHorizon = 0.06f;
		field18070_A.SsaoSharpness = 0.98f;
		field18070_A.SsaoLightAffect = Type2248_i.field18691_o;
		field18070_A.GlowIntensity = Type2248_i.field18686_M;
		field18070_A.GlowStrength = 1f;
		field18070_A.GlowBloom = 0f;
		field18070_A.GlowHdrThreshold = Type2248_i.field18687_m;
		field18070_A.GlowHdrScale = 2f;
		field18070_A.GlowHdrLuminanceCap = 12f;
		for (int i = 0; i < 7; i++)
		{
			field18070_A.SetGlowLevel(i, i switch
			{
				4 => 0.35f, 
				3 => 0.8f, 
				2 => 1f, 
				1 => 0.6f, 
				_ => 0f, 
			});
		}
		field18075_B?.SetShaderParameter("strength", Type2248_i.field18688_N);
		field18071_A.ShadowOpacity = Type2248_i.field18673_G;
		field18071_A.ShadowBias = Type2248_i.field18693_P;
		field18071_A.ShadowNormalBias = Type2248_i.field18694_p;
	}

	private void Method18918_g(float P_0)
	{
		field18087_n -= P_0;
		if (field18087_n <= 0f)
		{
			field18087_n = 5f + 7f * (float)Type841_x.field7594_A.NextDouble();
			field18086_N = 0.42f;
		}
		float num = 1f + 0.012f * Mathf.Sin((float)field17986_A * 43f);
		if (field18086_N > 0f)
		{
			field18086_N -= P_0;
			float num2 = Mathf.Clamp(field18086_N / 0.42f, 0f, 1f);
			num *= 1f - 0.26f * num2 * Mathf.Max(0f, Mathf.Sin(field18086_N * 46f));
		}
		bool flag = !Mathf.IsEqualApprox(num, field18085_m);
		field18085_m = num;
		if (Mathf.Abs(LookMinute - field18079_M) >= 0.2f)
		{
			Method18919_H(false);
		}
		else if (flag)
		{
			Method18920_U();
		}
	}

	private void Method18919_H(bool P_0)
	{
		if (field18070_A == null)
		{
			return;
		}
		float lookMinute = LookMinute;
		if (P_0 || !(Mathf.Abs(lookMinute - field18079_M) < 0.2f))
		{
			field18079_M = lookMinute;
			field18080_A = Type2249_J.Method19058_A(lookMinute);
			float num = field18173_y * Type2248_i.field18713_r;
			float num2 = (1f - field18174_Z) * Type2248_i.field18716_s;
			float num3 = field18176_aA;
			if (num > 0f)
			{
				field18080_A = Method18979_A(field18080_A, num);
			}
			if (IsLoft && lookMinute > 1092f)
			{
				field18080_A = Method18906_A(field18080_A, Method18907_G(lookMinute), field18084_O);
			}
			Type2249_J type2249_J = field18080_A;
			Color backgroundColor = Type2248_i.field18679_A * Type2248_i.field18680_J;
			if (num > 0f)
			{
				backgroundColor = backgroundColor.Lerp(new Color("#3E4352"), 0.55f * Mathf.Min(1f, num));
			}
			if (num3 > 0f)
			{
				backgroundColor = backgroundColor.Lerp(new Color("#B9C4E0"), 0.3f * num3);
			}
			field18070_A.BackgroundColor = Game != null ? new Color("101a30").Lerp(new Color("9fc9de"),Mathf.Clamp(Mathf.Sin((lookMinute-360)/720f*Mathf.Pi),0,1)) : backgroundColor;
			UpdateSosySky(lookMinute, num, num3);
			field18070_A.AmbientLightColor = type2249_J.field18725_B;
			field18070_A.AmbientLightEnergy = type2249_J.field18726_b * Type2248_i.field18663_B * (1f - 0.3f * num2) * (1f + 1.3f * num3);
			field18075_B?.SetShaderParameter("strength", Type2248_i.field18688_N + 0.16f * num2 + 0.05f * num);
			float s = Mathf.DegToRad(Type2248_i.field18668_d);
			float s2 = Mathf.DegToRad(Type2248_i.field18669_E);
			Vector3 target = new Vector3(Mathf.Sin(s2) * Mathf.Cos(s), 0f - Mathf.Sin(s), Mathf.Cos(s2) * Mathf.Cos(s));
			field18071_A.Basis = Basis.LookingAt(target, Vector3.Up);
			field18071_A.LightColor = type2249_J.field18721_A;
			field18071_A.LightEnergy = type2249_J.field18722_a * Type2248_i.field18661_A * (1f - 0.42f * num2);
			float s3 = Mathf.DegToRad(Type2248_i.field18671_F);
			float s4 = Mathf.DegToRad(45f + Type2248_i.field18672_f);
			Vector3 target2 = new Vector3((0f - Mathf.Sin(s4)) * Mathf.Cos(s3), 0f - Mathf.Sin(s3), (0f - Mathf.Cos(s4)) * Mathf.Cos(s3));
			field18072_a.Basis = Basis.LookingAt(target2, Vector3.Up);
			field18072_a.LightColor = type2249_J.field18723_a;
			field18072_a.LightEnergy = type2249_J.field18724_B * Type2248_i.field18662_a * (1f - 0.35f * num2);
			float s5 = Mathf.DegToRad(Mathf.Clamp(type2249_J.field18729_c, 4f, 85f));
			float s6 = Mathf.DegToRad(type2249_J.field18730_D);
			Vector3 vector = new Vector3(Mathf.Cos(s6) * Mathf.Cos(s5), 0f - Mathf.Sin(s5), Mathf.Sin(s6) * Mathf.Cos(s5));
			field18073_B.Basis = Basis.LookingAt(vector, Vector3.Up);
			field18073_B.LightColor = ((num3 > 0f) ? type2249_J.field18727_b.Lerp(new Color("#DCE6FF"), num3) : type2249_J.field18727_b);
			field18073_B.LightEnergy = type2249_J.field18728_C * Type2248_i.field18667_D + 2.6f * num3;
			if (Game?.OutageNow == true && !IsLoft)
			{
				field18070_A.AmbientLightColor = new Color("6685b5");
				field18070_A.AmbientLightEnergy = .15f;
				field18071_A.LightColor = new Color("a4c1ec");
				field18071_A.LightEnergy = .025f;
				field18072_a.LightEnergy = .01f;
				field18073_B.LightEnergy = 0;
			}
			field18073_B.Visible = field18083_n && field18073_B.LightEnergy > 0.01f;
			Method18920_U();
			Method18821_A(type2249_J, vector);
		}
	}

	private void Method18920_U()
	{
		float field18731_d = field18080_A.field18731_d;
		for (int i = 0; i < field18076_A.Count; i++)
		{
			Type2230_C type2230_C = field18076_A[i];
			string field18252_a = type2230_C.field18252_a;
			float num = ((field18252_a == "tube") ? Type2248_i.field18664_b : ((!(field18252_a == "strip")) ? Type2248_i.field18666_c : Type2248_i.field18665_C));
			float num2 = num;
			float num3 = (type2230_C.field18259_A ? field18085_m : 1f) * field18174_Z;
			for (int j = 0; j < type2230_C.field18253_A.Length; j++)
			{
				if (GodotObject.IsInstanceValid(type2230_C.field18253_A[j]))
				{
					type2230_C.field18253_A[j].LightEnergy = type2230_C.field18254_A[j] * num2 * field18731_d * num3 * type2230_C.field18260_a;
					if (type2230_C.field18253_A[j].Visible != field18084_O)
					{
						type2230_C.field18253_A[j].Visible = field18084_O;
					}
				}
			}
			if (type2230_C.field18256_A != null)
			{
				float value = type2230_C.field18258_A * Type2248_i.field18674_g * ((field18081_C == 0) ? 1.7f : 1f) * Mathf.Clamp(field18731_d, 0.6f, 1.5f) * num3 * Mathf.Min(1f, type2230_C.field18260_a);
				type2230_C.field18256_A.AlbedoColor = new Color(type2230_C.field18257_A.R, type2230_C.field18257_A.G, type2230_C.field18257_A.B, Mathf.Clamp(value, 0f, 1f));
			}
		}
		float emissionEnergyMultiplier = Type2248_i.field18677_I * Mathf.Lerp(1f, field18731_d, 0.6f) * Mathf.Lerp(0.04f, 1f, field18174_Z);
		for (int k = 0; k < field18077_A.Count; k++)
		{
			field18077_A[k].EmissionEnergyMultiplier = emissionEnergyMultiplier;
		}
	}

	private void Method18921_u()
	{
		field18017_A = null;
	}

	private Node3D Method18929_A(string P_0, Vector3 P_1, string P_2)
	{
		Node3D node3D = Method18939_A(P_0, P_1, 90f, P_2);
		foreach (MeshInstance3D item in node3D.Method10164_A<MeshInstance3D>())
		{
			item.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
		}
		return node3D;
	}

	private void Method18930_h(bool P_0)
	{
		Method18931_V();
		Method18932_I(P_0);
		Method18933_i(P_0);
	}

	private void Method18931_V()
	{
		if (field18097_C != null && !GodotObject.IsInstanceValid(field18097_C))
		{
			field18097_C = null;
		}
		bool flag = !IsLoft && Game != null && Game.HasPlaque;
		if (field18097_C != null && (!flag || field18100_o != Type870_c.English))
		{
			field18097_C.QueueFree();
			field18097_C = null;
		}
		if (flag && field18097_C == null)
		{
			field18100_o = Type870_c.English;
			field18097_C = Method18929_A(field18100_o ? "res://assets/models/hadiah/plakat_tamu_en.glb" : "res://assets/models/hadiah/plakat_tamu.glb", field18093_e, "Plaque");
		}
	}

	private void Method18932_I(bool P_0)
	{
		if (field18098_c != null && !GodotObject.IsInstanceValid(field18098_c))
		{
			field18098_c = null;
		}
		bool flag = !IsLoft && Game != null && Game.HasSobatPlaque;
		if (field18098_c != null && !flag)
		{
			field18098_c.QueueFree();
			field18098_c = null;
		}
		if (!flag)
		{
			return;
		}
		bool letterRevealPending = Game.LetterRevealPending;
		if (!letterRevealPending || (P_0 && Active && !Type1422_Q.AnyOpen && !PlaqueRevealing))
		{
			if (field18098_c == null)
			{
				field18098_c = Method18929_A("res://assets/models/hadiah/plakat_sobat.glb", field18094_F, "PlaqueSobat");
			}
			if (letterRevealPending)
			{
				Game.LetterRevealPending = false;
				Method18937_A(field18098_c, field18094_F);
			}
		}
	}

	private void Method18933_i(bool P_0)
	{
		if (field18099_D != null && !GodotObject.IsInstanceValid(field18099_D))
		{
			field18099_D = null;
			field18102_A = null;
		}
		string text = ((IsLoft || Game == null) ? null : Type946_m.Method7494_a("kreator_setia"));
		if (field18099_D != null && (text == null || field18101_P != Type870_c.English))
		{
			field18099_D.QueueFree();
			field18099_D = null;
			field18102_A = null;
		}
		if (text == null)
		{
			return;
		}
		Vector3 vector = (OldPlaqueShown ? field18095_f : field18093_e);
		bool flag = Type946_m.Method7495_B("kreator_setia");
		if (field18099_D == null)
		{
			if (flag && (!P_0 || !Active || Type1422_Q.AnyOpen || PlaqueRevealing))
			{
				return;
			}
			field18101_P = Type870_c.English;
			field18099_D = Method18929_A(field18101_P ? "res://assets/models/hadiah/plakat_kreator_en.glb" : "res://assets/models/hadiah/plakat_kreator.glb", vector, "PlaqueCreator");
			field18103_G = vector;
			field18102_A = new Label3D
			{
				Name = "Channel",
				Font = Type1419_p.FontHeavy,
				FontSize = 64,
				OutlineSize = 0,
				Modulate = field18109_A,
				Shaded = false,
				DoubleSided = false,
				NoDepthTest = false,
				Billboard = BaseMaterial3D.BillboardModeEnum.Disabled,
				AlphaCut = Label3D.AlphaCutMode.Disabled,
				TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				LineSpacing = -6f,
				Position = field18104_g + new Vector3(0f, 0f, 0.0012f),
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
			};
			field18099_D.AddChild(field18102_A, forceReadableName: false, InternalMode.Disabled);
		}
		else if (field18103_G != vector && !PlaqueRevealing)
		{
			field18099_D.Position = vector;
			field18103_G = vector;
		}
		Method18934_I(text);
		if (flag)
		{
			Type946_m.Method7496_b("kreator_setia");
			Method18937_A(field18099_D, vector);
		}
	}

	private void Method18934_I(string P_0)
	{
		if (field18102_A == null || field18102_A.Text.Replace('\n', ' ') == P_0)
		{
			return;
		}
		Type2240_H type2240_H = default(Type2240_H);
		type2240_H.field18613_A = Type1419_p.FontHeavy;
		string text = P_0;
		float num = 0.00084f;
		float num2 = Method19001_A(P_0, ref type2240_H);
		if (num2 * num > 0.39999998f)
		{
			int num3 = -1;
			for (int i = 1; i < P_0.Length - 1; i++)
			{
				if (P_0[i] == ' ' && (num3 < 0 || Mathf.Abs((float)i - (float)P_0.Length / 2f) < Mathf.Abs((float)num3 - (float)P_0.Length / 2f)))
				{
					num3 = i;
				}
			}
			if (num3 > 0)
			{
				string text2 = P_0.Substring(0, num3);
				string text3 = P_0.Substring(num3 + 1);
				text = text2 + "\n" + text3;
				num = 0.00054f;
				num2 = Mathf.Max(Method19001_A(text2, ref type2240_H), Method19001_A(text3, ref type2240_H));
			}
		}
		if (num2 * num > 0.288f)
		{
			num = 0.288f / num2;
		}
		field18102_A.PixelSize = num;
		field18102_A.Text = text;
		CreatorPlaqueTextWidth = num2 * num;
	}

	private void Method18937_A(Node3D P_0, Vector3 P_1)
	{
		bool field18616_A = CameraAtDefault;
		Vector3 field18617_a = CameraFocusTarget;
		float field18618_A = CameraZoomTarget;
		Vector3 field18615_A = P_1 + new Vector3(0.03f, 0f, 0f);
		Method18737_A(field18615_A, 5.5f, 0.7f);
		Method18954_A(P_0, CameraSettled ? 0.15f : 0.7f);
		PlaqueRevealing = true;
		Type841_x.Audio?.Method561_A("plaque_reveal", -2f, 1f, 0f);
		Tween tween = CreateTween();
		tween.TweenInterval(5.199999809265137);
		tween.TweenCallback(Callable.From(delegate
		{
			PlaqueRevealing = false;
			if (Active && !(CameraFocusTarget.DistanceTo(field18615_A) > 0.05f))
			{
				if (field18616_A)
				{
					Method18767_b(0.8f);
				}
				else
				{
					Method18766_a(field18617_a, field18618_A, 0.8f);
				}
			}
		}));
	}

	private void Method18938_v()
	{
		field18118_d = new Node3D
		{
			Name = "Props"
		};
		AddChild(field18118_d, forceReadableName: false, InternalMode.Disabled);
		field18097_C = null;
		foreach (Type2217_F item in Layout.field17932_A)
		{
			Node3D node3D = Method18939_A(item.field17905_a, item.field17906_A, item.field17907_A, "Dyn_" + item.field17904_A);
			switch (item.field17904_A)
			{
			case "door":
				field18119_E = node3D;
				field18131_s = item.field17907_A;
				field18132_T = item.field17908_a;
				field18120_e = node3D.Method10163_a("Sign");
				if (field18120_e != null)
				{
					field18126_A = field18120_e.Basis;
				}
				break;
			case "clock":
				field18121_F = node3D.Method10163_a("HandHour");
				field18122_f = node3D.Method10163_a("HandMinute");
				field18123_G = node3D.Method10163_a("HandSecond");
				if (field18121_F != null)
				{
					field18127_a = field18121_F.Basis;
				}
				if (field18122_f != null)
				{
					field18128_B = field18122_f.Basis;
				}
				if (field18123_G != null)
				{
					field18129_b = field18123_G.Basis;
				}
				break;
			case "register":
				field18124_g = node3D.Method10163_a("Drawer");
				if (field18124_g != null)
				{
					field18130_H = field18124_g.Position;
				}
				break;
			case "notch_wall":
				field18125_H = node3D;
				foreach (MeshInstance3D item2 in node3D.Method10164_A<MeshInstance3D>())
				{
					item2.CastShadow = GeometryInstance3D.ShadowCastingSetting.DoubleSided;
					if (Type2248_i.field18699_b == 0)
					{
						item2.Layers = 2u;
					}
				}
				break;
			}
			Node3D node3D2 = node3D.Method10163_a("Blades");
			if (node3D2 != null)
			{
				field18144_A.Add(node3D2);
			}
		}
		field18145_A = new Node3D[Layout.field17933_A.Count];
	}

	private Node3D Method18939_A(string P_0, Vector3 P_1, float P_2, string P_3)
	{
		Node3D node3D = Type1080_A.Method10167_A(P_0) ?? new Node3D();
		node3D.Name = P_3;
		node3D.Position = P_1;
		node3D.RotationDegrees = new Vector3(0f, P_2, 0f);
		field18118_d.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		Type2207_c.Method18656_A(node3D);
		Method18914_A(node3D);
		return node3D;
	}

	private float Method18940_W()
	{
		Type1218_G game = Game;
		if (game != null && Type1553_c.Showing)
		{
			return 0f;
		}
		if (game == null || !game.DayActive || game.InBench)
		{
			return 1f;
		}
		return Mathf.Clamp(game.Speed, 0f, 3f);
	}

	private void Method18941_H(float P_0)
	{
		if (field18118_d == null)
		{
			return;
		}
		float num = Method18940_W();
		if (field18147_R)
		{
			field18136_c = 0.25;
			Method18949_K(true);
		}
		if (field18135_C > 0.0)
		{
			field18135_C -= P_0 * num;
			if (field18135_C <= 0.0 && Method18943_X())
			{
				field18135_C = 0.2;
			}
			if (field18135_C <= 0.0 && Game != null)
			{
				Type841_x.Audio?.Method561_A("door_close", -13f);
			}
		}
		if (field18119_E != null)
		{
			float num2 = ((field18135_C > 0.0) ? 1f : 0f);
			float num3 = P_0 * Mathf.Max(num, 1f);
			field18133_t = Mathf.MoveToward(field18133_t, num2, num3 / ((num2 > 0.5f) ? 0.28f : 0.36f));
			float weight = field18133_t * field18133_t * (3f - 2f * field18133_t);
			field18119_E.RotationDegrees = new Vector3(0f, Mathf.Lerp(field18131_s, field18132_T, weight), 0f);
			float num4 = ((Mathf.Abs(num2 - field18133_t) > 0.001f) ? 1f : 0f);
			field18134_U = Mathf.Lerp(field18134_U, num4, Type1078_Z.Method10151_A((num4 > 0f) ? 10f : 2.2f, P_0));
		}
		Method18944_h(P_0);
		float num5 = P_0 * Mathf.Min(num, 1.5f) * 15f * field18175_z;
		if (num5 > 0f)
		{
			for (int num6 = field18144_A.Count - 1; num6 >= 0; num6--)
			{
				if (!GodotObject.IsInstanceValid(field18144_A[num6]))
				{
					field18144_A.RemoveAt(num6);
				}
				else
				{
					field18144_A[num6].RotateObjectLocal(Vector3.Back, num5);
				}
			}
		}
		if (field18141_V >= 0f && field18124_g != null && GodotObject.IsInstanceValid(field18124_g))
		{
			field18141_V += P_0;
			float num7;
			if (field18141_V < 0.16f)
			{
				num7 = Type1078_Z.Method10153_A(field18141_V / 0.16f);
			}
			else if (field18141_V < 1.41f)
			{
				num7 = 1f;
			}
			else if (field18141_V < 1.73f)
			{
				num7 = 1f - Type1078_Z.Method10155_B((field18141_V - 0.16f - 1.25f) / 0.32f);
			}
			else
			{
				num7 = 0f;
				field18141_V = -1f;
				if (Game != null)
				{
					Type841_x.Audio?.Method561_A("drawer_close", -12f, 0.9f, 0.04f, 0.1f);
				}
			}
			field18124_g.Position = field18130_H + new Vector3(0f, 0f, -0.13f * num7);
		}
		Method18946_j(false);
		field18136_c -= P_0;
		if (!(field18136_c > 0.0) || field18147_R)
		{
			field18136_c = 0.25;
			Method18949_K(true);
		}
	}

	private void Method18942_w()
	{
		field18135_C = 0.0;
		field18133_t = 0f;
		field18134_U = 0f;
		if (field18119_E != null)
		{
			field18119_E.RotationDegrees = new Vector3(0f, field18131_s, 0f);
		}
		if (field18137_D >= 0)
		{
			field18138_u = field18137_D;
		}
		Method18944_h(0f);
		field18141_V = -1f;
		if (field18124_g != null && GodotObject.IsInstanceValid(field18124_g))
		{
			field18124_g.Position = field18130_H;
		}
	}

	private bool Method18943_X()
	{
		if (Actors == null || !Layout.Method18699_a("door_out") || !Layout.Method18699_a("door_in"))
		{
			return false;
		}
		Vector3 field17895_A = Layout.Method18698_A("door_out").field17895_A;
		Vector3 field17895_A2 = Layout.Method18698_A("door_in").field17895_A;
		float num = (field17895_A.X + field17895_A2.X) * 0.5f;
		float num2 = (field17895_A.Z + field17895_A2.Z) * 0.5f;
		float num3 = 0.45f * new Vector2(field17895_A.X - field17895_A2.X, field17895_A.Z - field17895_A2.Z).Length();
		IReadOnlyList<Actor> actors = Actors.Actors;
		for (int i = 0; i < actors.Count; i++)
		{
			Vector3 pos = actors[i].Pos;
			float num4 = pos.X - num;
			float num5 = pos.Z - num2;
			if (num4 * num4 + num5 * num5 < num3 * num3)
			{
				return true;
			}
		}
		return false;
	}

	private void Method18944_h(float P_0)
	{
		if (field18120_e == null || !GodotObject.IsInstanceValid(field18120_e) || field18137_D < 0)
		{
			return;
		}
		field18138_u = Mathf.MoveToward(field18138_u, field18137_D, P_0 / 0.3f);
		bool flag = field18119_E != null && field18119_E.GlobalTransform.Basis.Z.Dot(field17965_c) < 0f;
		if (Mathf.IsEqualApprox(field18138_u, field18137_D) && field18134_U < 0.004f)
		{
			if (!field18139_Q || field18140_q != flag || !(P_0 > 0f))
			{
				field18139_Q = true;
				field18140_q = flag;
				field18120_e.Basis = ((field18137_D == 1 != flag) ? (field18126_A * new Basis(Vector3.Up, (float)Math.PI)) : field18126_A);
			}
		}
		else
		{
			field18139_Q = false;
			field18140_q = flag;
			float num = field18138_u * field18138_u * (3f - 2f * field18138_u);
			float angle = Mathf.Sin((float)field17986_A * 9f) * 0.11f * field18134_U + Mathf.Sin(num * (float)Math.PI) * 0.16f;
			field18120_e.Basis = field18126_A * new Basis(Vector3.Up, (float)Math.PI * (num + (flag ? 1f : 0f))) * new Basis(Vector3.Back, angle);
		}
	}

	private void Method18945_J(bool P_0)
	{
		if (Game != null)
		{
			field18147_R = true;
		}
	}

	private void Method18946_j(bool P_0)
	{
		float num = ((Game != null && Type841_x.State != null) ? Type841_x.State.Minute : 610f);
		if (P_0 || Mathf.Abs(num - field18142_v) > 0.04f)
		{
			field18142_v = num;
			if (field18122_f != null && GodotObject.IsInstanceValid(field18122_f))
			{
				field18122_f.Basis = field18128_B * new Basis(Vector3.Back, (float)Math.PI * -2f * (num % 60f) / 60f);
			}
			if (field18121_F != null && GodotObject.IsInstanceValid(field18121_F))
			{
				field18121_F.Basis = field18127_a * new Basis(Vector3.Back, (float)Math.PI * -2f * (num / 60f % 12f) / 12f);
			}
		}
		if (field18123_G != null && GodotObject.IsInstanceValid(field18123_G))
		{
			int num2 = (int)(field17986_A % 60.0);
			if (P_0 || num2 != field18143_d)
			{
				field18143_d = num2;
				field18123_G.Basis = field18129_b * new Basis(Vector3.Back, (float)Math.PI * -2f * (float)num2 / 60f);
			}
		}
	}

	private void Method18947_i(string P_0)
	{
		if (Game != null)
		{
			field18147_R = true;
		}
	}

	private void Method18948_A(Type863_A P_0, Type1284_m P_1)
	{
		if (Game != null)
		{
			field17998_f = true;
			if (P_1 != null && P_1.field12774_A + P_1.field12775_a > 0 && Active && field18124_g != null)
			{
				field18141_V = 0f;
			}
		}
	}

	private void Method18949_K(bool P_0)
	{
		field18147_R = false;
		if (field18118_d == null)
		{
			return;
		}
		Type1218_G game = Game;
		int num = ((game == null || (game.ShopOpen && game.DayActive)) ? 1 : 0);
		if (num != field18137_D)
		{
			bool flag = field18137_D < 0;
			field18137_D = num;
			if (!P_0 || flag)
			{
				field18138_u = num;
				Method18944_h(0f);
			}
		}
		if (field18125_H != null && GodotObject.IsInstanceValid(field18125_H))
		{
			bool flag2 = game == null || !game.LoftReady;
			if (field18125_H.Visible != flag2)
			{
				field18125_H.Visible = flag2;
			}
		}
		Method18950_b(game);
		int num2 = 0;
		bool flag3 = false;
		for (int i = 0; i < field18145_A.Length; i++)
		{
			Type2218_f type2218_f = Layout.field17933_A[i];
			int num3;
			if (!string.IsNullOrEmpty(type2218_f.field17910_A))
			{
				if (!(type2218_f.field17910_A == "komputer"))
				{
					if (game == null)
					{
						Type1095_e type1095_e = Type1082_a.Method10208_c(type2218_f.field17910_A);
						num3 = ((type1095_e != null && type1095_e.Category == UpgradeCategory.Perabot) ? 1 : 0);
					}
					else
					{
						num3 = (game.Method11934_q(type2218_f.field17910_A) ? 1 : 0);
					}
				}
				else
				{
					num3 = 1;
				}
			}
			else
			{
				num3 = 0;
			}
			bool flag4 = (byte)num3 != 0;
			Node3D node3D = field18145_A[i];
			if (flag4 && node3D == null)
			{
				node3D = Method18939_A(type2218_f.field17911_a, type2218_f.field17912_A, type2218_f.field17913_A, "Up_" + type2218_f.field17910_A + "_" + i);
				field18145_A[i] = node3D;
				Node3D node3D2 = node3D.Method10163_a("Blades");
				if (node3D2 != null)
				{
					field18144_A.Add(node3D2);
				}
				foreach (MeshInstance3D item in node3D.Method10164_A<MeshInstance3D>())
				{
					if (item.Name.ToString().Contains("NoShadow"))
					{
						item.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
					}
				}
				Method18952_A(node3D, type2218_f);
				if (P_0 && Active)
				{
					Method18954_A(node3D, (float)num2++ * 0.11f);
				}
				flag3 = true;
			}
			else if (!flag4 && node3D != null)
			{
				Method18913_B(node3D);
				if (type2218_f.field17910_A == "komputer")
				{
					field18146_b = null;
				}
				node3D.QueueFree();
				field18145_A[i] = null;
				flag3 = true;
			}
		}
		Method18930_h(P_0);
		if (IsLoft)
		{
			Method18893_e(P_0);
			Method18870_p();
			if (Method18861_D(P_0))
			{
				flag3 = true;
			}
		}
		else
		{
			if (Method18874_d(P_0))
			{
				flag3 = true;
			}
			if (Method18962_k(P_0))
			{
				flag3 = true;
			}
		}
		Method18946_j(true);
		if ((flag3 || field18149_r) && field17984_e)
		{
			Method18827_k();
		}
		field18149_r = false;
	}

	private void Method18950_b(Type1218_G P_0)
	{
		Type2213_D field17938_A = Layout.field17938_A;
		if (field17938_A == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<Rect2>> item in Layout.field17937_A)
		{
			item.Deconstruct(out var key, out var value);
			string text = key;
			List<Rect2> list = value;
			bool flag = P_0?.Method11934_q(text) ?? false;
			if (flag == field18148_A.Contains(text))
			{
				continue;
			}
			foreach (Rect2 item2 in list)
			{
				field17938_A.Method18684_A(item2.Position.X, item2.Position.Y, item2.End.X, item2.End.Y, flag);
			}
			if (flag)
			{
				field18148_A.Add(text);
			}
			else
			{
				field18148_A.Remove(text);
			}
		}
	}

	public bool Method18951_B(Vector3 P_0)
	{
		foreach (string item in field18148_A)
		{
			foreach (Rect2 item2 in Layout.field17937_A[item])
			{
				if (item2.HasPoint(new Vector2(P_0.X, P_0.Z)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Method18952_A(Node3D P_0, Type2218_f P_1)
	{
		if (P_0.GetChildCount() == 0)
		{
			return;
		}
		switch (P_1.field17910_A)
		{
		case "neon":
			Method18912_A(P_0, "neon", new Vector3(0f, 0f, 0.35f), new Color("#FF7A5C"), 0.55f, 2.6f);
			break;
		case "lampu":
			if (P_1.field17911_a != null && P_1.field17911_a.Contains("lamp"))
			{
				Method18912_A(P_0, "lampu", new Vector3(0f, 0.36f, 0.12f), new Color("#FFF4D8"), 0.75f, 1.7f);
			}
			break;
		case "k_lampuproyek":
		{
			if (Layout.field17935_A.TryGetValue("lampu_proyek", out var value))
			{
				Method18912_A(P_0, "k_lampuproyek", P_0.GlobalTransform.AffineInverse() * value, new Color("#FFF1D0"), 0.7f, 1.6f);
			}
			break;
		}
		case "komputer":
			if (P_0.FindChild("Screen", recursive: true, owned: false) is MeshInstance3D meshInstance3D)
			{
				field18146_b = new ShaderMaterial
				{
					Shader = Type2250_j.PosScreen
				};
				Texture2D mark = Type1872_l.Mark;
				field18146_b.SetShaderParameter("has_logo", mark != null);
				if (mark != null)
				{
					field18146_b.SetShaderParameter("logo", mark);
				}
				field18146_b.SetShaderParameter("power", field18174_Z);
				meshInstance3D.MaterialOverride = field18146_b;
				meshInstance3D.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
			}
			break;
		}
	}

	private void Method18954_A(Node3D P_0, float P_1)
	{
		Vector3 position = P_0.Position;
		P_0.Scale = Vector3.One * 0.02f;
		P_0.Position = position + Vector3.Up * 0.25f;
		Tween tween = P_0.CreateTween();
		if (P_1 > 0f)
		{
			tween.TweenInterval(P_1);
		}
		tween.TweenCallback(Callable.From(delegate
		{
			if (Active && Game != null)
			{
				Type841_x.Audio?.Method561_A("box_drop", -9f, 1f, 0.08f, 0.05f);
			}
		}));
		tween.TweenProperty(P_0, "scale", Vector3.One, 0.41999998688697815).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.Parallel().TweenProperty(P_0, "position", position, 0.30000001192092896).SetTrans(Tween.TransitionType.Cubic)
			.SetEase(Tween.EaseType.Out);
	}

	private bool Method18955_A(InputEventScreenTouch P_0)
	{
		if (field18152_E < 0)
		{
			field18152_E = P_0.Index;
			field18154_B = (field18156_C = P_0.Position);
			field18157_S = false;
			return true;
		}
		if (field18153_e < 0 && P_0.Index != field18152_E)
		{
			field18153_e = P_0.Index;
			field18155_b = P_0.Position;
			field18157_S = true;
			return true;
		}
		return false;
	}

	private void Method18956_a(InputEvent P_0)
	{
		if (field18152_E < 0)
		{
			return;
		}
		if (!(P_0 is InputEventScreenDrag inputEventScreenDrag))
		{
			if (!(P_0 is InputEventScreenTouch { Pressed: false } inputEventScreenTouch))
			{
				return;
			}
			if (inputEventScreenTouch.Index == field18152_E)
			{
				bool flag = !field18157_S && field18153_e < 0;
				field18152_E = -1;
				if (field18153_e >= 0)
				{
					field18152_E = field18153_e;
					field18154_B = field18155_b;
					field18153_e = -1;
					field18157_S = true;
				}
				else if (flag && Method18835_M())
				{
					Method18958_b(inputEventScreenTouch.Position);
				}
			}
			else if (inputEventScreenTouch.Index == field18153_e)
			{
				field18153_e = -1;
			}
			return;
		}
		if (inputEventScreenDrag.Index == field18152_E)
		{
			Vector2 vector = field18154_B;
			field18154_B = inputEventScreenDrag.Position;
			if (!Method18741_c())
			{
				Method18959_x();
			}
			else if (field18153_e >= 0)
			{
				Method18957_A(vector, field18155_b, field18154_B, field18155_b);
			}
			else if (!field18157_S)
			{
				if (!(field18154_B.DistanceTo(field18156_C) <= 30f))
				{
					field18157_S = true;
				}
			}
			else
			{
				Method18746_A(field18154_B - vector);
			}
			return;
		}
		InputEventScreenDrag inputEventScreenDrag2 = inputEventScreenDrag;
		if (inputEventScreenDrag2.Index == field18153_e)
		{
			Vector2 vector2 = field18155_b;
			field18155_b = inputEventScreenDrag2.Position;
			if (!Method18741_c())
			{
				Method18959_x();
			}
			else
			{
				Method18957_A(field18154_B, vector2, field18154_B, field18155_b);
			}
		}
	}

	private void Method18957_A(Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3)
	{
		float num = P_0.DistanceTo(P_1);
		float num2 = P_2.DistanceTo(P_3);
		Vector2 vector = (P_0 + P_1) * 0.5f;
		Vector2 vector2 = (P_2 + P_3) * 0.5f;
		if (num > 8f && num2 > 8f)
		{
			Method18747_A(vector2, Mathf.Clamp(num2 / num, 0.7f, 1.4f));
		}
		if (vector2.DistanceSquaredTo(vector) > 0.01f)
		{
			Method18746_A(vector2 - vector);
		}
	}

	private void Method18958_b(Vector2 P_0)
	{
		field18018_a = P_0;
		field18019_h = true;
		if (Method18841_A(P_0, out var type2228_B, out var flag))
		{
			field18158_a = type2228_B;
			field18159_s = flag;
			field18160_d = ((type2228_B != null) ? (field17986_A + 1.8) : 0.0);
		}
	}

	private void Method18959_x()
	{
		field18152_E = (field18153_e = -1);
		field18157_S = false;
	}

	private bool Method18962_k(bool P_0)
	{
		if (IsLoft || field18118_d == null)
		{
			return false;
		}
		Type1218_G game = Game;
		int num;
		if (game != null && Mine && !Layout.field17924_A)
		{
			ActorManager actors = Actors;
			if (actors != null && actors.Live)
			{
				num = (game.VlogHere ? 1 : 0);
				goto IL_004c;
			}
		}
		num = 0;
		goto IL_004c;
		IL_004c:
		bool flag = (byte)num != 0;
		if (flag == VlogShown)
		{
			return false;
		}
		if (flag)
		{
			Method18963_L(P_0);
		}
		else
		{
			Method18964_Y();
		}
		return true;
	}

	private void Method18963_L(bool P_0)
	{
		Vector3 vector = field18162_h;
		vector.Y = Actors.Method196_a(vector);
		field18164_B = Actors.Method166_A("res://assets/models/chars/char_wongbaim.glb", 7411, vector, 78f, "Wong Baim");
		field18164_B.Name = "WongBaim";
		field18164_B.Rig.field369_A.field353_D *= 1.2f;
		field18164_B.Rig.Method307_A("res://assets/models/devices/dev_smartphone.glb");
		field18164_B.Rig.Method295_A(Anim.Talk, 0.01f);
		field18164_B.Rig.Method299_a();
		field18165_B = new Aabb(vector + new Vector3(-0.3f, 0f, -0.3f), new Vector3(0.6f, 1.75f, 0.6f));
		Type2213_D field17938_A = Layout.field17938_A;
		if (field17938_A != null)
		{
			var (num, num2) = field17938_A.Method18681_A(vector);
			if (field17938_A.Method18679_a(num, num2))
			{
				field17938_A.Method18680_A(num, num2, false);
				field18166_A = (num, num2);
			}
			Vector3 vector2 = field17938_A.Method18685_A(new Vector3(vector.X + 0.95f, 0f, vector.Z - 0.15f), 6);
			Layout.field17929_A["vlog_spot"] = new Type2214_d
			{
				field17894_A = "vlog_spot",
				field17895_A = new Vector3(vector2.X, vector.Y, vector2.Z),
				field17896_A = 270f
			};
		}
		if (P_0 && Active)
		{
			field18164_B.Method28_A(0.6f);
		}
	}

	private void Method18964_Y()
	{
		if (field18164_B != null && GodotObject.IsInstanceValid(field18164_B))
		{
			field18164_B.Method29_a(Active ? 0.9f : 0.01f);
		}
		field18164_B = null;
		(int, int)? tuple = field18166_A;
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			Layout.field17938_A?.Method18680_A(valueOrDefault.Item1, valueOrDefault.Item2, true);
		}
		field18166_A = null;
		Layout.field17929_A.Remove("vlog_spot");
	}

	private void Method18965_y()
	{
		if (VlogShown)
		{
			Method18834_A("vlog", "Wong Baim", Type1472_V.Kind.Video, field18165_B);
			if (Layout.Method18699_a("vlog_spot"))
			{
				List<Type2228_B> list = field18014_A;
				list[list.Count - 1].field18227_B = "vlog_spot";
			}
		}
	}

	private void Method18966_I(float P_0)
	{
		Actor vlogMan = VlogMan;
		if (vlogMan != null)
		{
			Type47_w type47_w = Actors?.Player;
			if (type47_w != null && GodotObject.IsInstanceValid(type47_w))
			{
				float num = (type47_w.Pos.X - vlogMan.Pos.X) * (type47_w.Pos.X - vlogMan.Pos.X) + (type47_w.Pos.Z - vlogMan.Pos.Z) * (type47_w.Pos.Z - vlogMan.Pos.Z);
				vlogMan.field11_A = ((num < 4.84f) ? new Vector3?(type47_w.HeadAnchor) : ((Vector3?)null));
			}
		}
	}

	private void Method18971_Z()
	{
		field18194_a = field18076_A.Find((Type2230_C P_0) => P_0.field18251_A == "sign_lamp");
		Method18972_z();
	}

	private void Method18972_z()
	{
		field18172_A = Type2202_b.Method18625_A(Game);
		if (field18172_A.field17837_A)
		{
			Method18980_aB();
		}
		field18173_y = (field18172_A.field17837_A ? 1f : 0f);
		field18178_T = !field18172_A.field17838_a;
		field18179_E = 99.0;
		field18174_Z = (field18175_z = (field18178_T ? 1f : 0f));
		field18176_aA = 0f;
		field18180_e = -1.0;
		Method18981_M(false);
		Method18977_aa();
		field18079_M = -999f;
	}

	private void Method18973_i(float P_0)
	{
		Type2202_b type2202_b = Type2202_b.Method18625_A(Game);
		bool num = type2202_b.field17839_B != field18172_A.field17839_B;
		field18172_A = type2202_b;
		float num2 = field18173_y;
		float num3 = field18174_Z;
		float num4 = field18176_aA;
		if (type2202_b.field17837_A)
		{
			Method18980_aB();
		}
		field18173_y = Mathf.MoveToward(field18173_y, type2202_b.field17837_A ? 1f : 0f, P_0 / 2.5f);
		if (type2202_b.field17838_a == field18178_T)
		{
			field18178_T = !type2202_b.field17838_a;
			field18179_E = 0.0;
		}
		field18179_E += P_0;
		field18174_Z = Method18974_A(field18178_T, (float)field18179_E);
		field18175_z = Mathf.MoveToward(field18175_z, field18178_T ? 1f : 0f, P_0 / (field18178_T ? 1f : 2.8f));
		if (field18180_e >= 0.0)
		{
			field18180_e += P_0;
			field18176_aA = Method18975_J((float)field18180_e);
			if (field18180_e > 0.8)
			{
				field18180_e = -1.0;
				field18176_aA = 0f;
			}
		}
		if (Type2248_i.field18717_T >= 0f)
		{
			field18176_aA = Type2248_i.field18717_T;
		}
		if (num2 != field18173_y || num3 != field18174_Z || num4 != field18176_aA || field18177_aa != field18174_Z)
		{
			Method18977_aa();
			field18079_M = -999f;
		}
		if (num)
		{
			Method18981_M(true);
		}
		Method18982_ab();
		Method18983_j(P_0);
	}

	private static float Method18974_A(bool P_0, float P_1)
	{
		if (!P_0)
		{
			if (!(P_1 < 0.06f))
			{
				if (!(P_1 < 0.12f))
				{
					if (!(P_1 < 0.2f))
					{
						return 0f;
					}
					return 0.15f;
				}
				return 0.75f;
			}
			return 0.4f;
		}
		if (!(P_1 < 0.08f))
		{
			if (!(P_1 < 0.2f))
			{
				if (!(P_1 < 0.3f))
				{
					if (!(P_1 < 0.42f))
					{
						if (!(P_1 < 0.55f))
						{
							if (!(P_1 < 0.62f))
							{
								return 1f;
							}
							return 0.6f;
						}
						return 1f;
					}
					return 0.2f;
				}
				return 0.8f;
			}
			return 0.05f;
		}
		return 0.5f;
	}

	private static float Method18975_J(float P_0)
	{
		if (!(P_0 < 0.07f))
		{
			if (!(P_0 < 0.13f))
			{
				if (!(P_0 < 0.2f))
				{
					return 0.75f * Mathf.Exp((0f - (P_0 - 0.2f)) * 8f);
				}
				return 0.75f;
			}
			return 0.3f;
		}
		return 1f;
	}

	private void Method18976_aA()
	{
		if (field17984_e && Active && field18173_y > 0.3f)
		{
			field18180_e = 0.0;
		}
	}

	private void Method18977_aa()
	{
		if (field18182_h != null && GodotObject.IsInstanceValid(field18182_h))
		{
			bool visible = field18173_y > 0.01f;
			field18182_h.Visible = visible;
			field18185_C.SetShaderParameter("amount", Mathf.Clamp(field18173_y * Type2248_i.field18714_S, 0f, 1f));
			field18186_c.SetShaderParameter("amount", field18173_y);
			field18187_D.SetShaderParameter("amount", field18173_y);
		}
		if (field18177_aa != field18174_Z)
		{
			field18177_aa = field18174_Z;
			foreach (var item3 in field18195_A)
			{
				StandardMaterial3D item = item3.mat;
				float item2 = item3.energy;
				item.EmissionEnergyMultiplier = item2 * field18174_Z;
			}
		}
		field18188_d?.SetShaderParameter("power", field18174_Z);
		field18146_b?.SetShaderParameter("power", field18174_Z);
		field18010_a?.SetShaderParameter("energy", field18174_Z);
		if (field18189_B != null && GodotObject.IsInstanceValid(field18189_B))
		{
			field18189_B.Visible = field18174_Z > 0.03f;
		}
		if (field18005_A != null && GodotObject.IsInstanceValid(field18005_A))
		{
			field18005_A.Emitting = Active && field18178_T && ParticlesAllowed;
		}
	}

	private void Method18978_l(bool P_0)
	{
		if (field18183_B != null && GodotObject.IsInstanceValid(field18183_B))
		{
			field18183_B.Emitting = P_0 && field18172_A.field17840_b && ParticlesAllowed;
			field18183_B.Visible = ParticlesAllowed;
		}
	}

	private static Type2249_J Method18979_A(Type2249_J P_0, float P_1)
	{
		P_1 = Mathf.Clamp(P_1, 0f, 1f);
		P_0.field18721_A = P_0.field18721_A.Lerp(new Color("#B4C0D8"), 0.7f * P_1);
		P_0.field18722_a *= 1f - 0.4f * P_1;
		P_0.field18723_a = P_0.field18723_a.Lerp(new Color("#BCC6DC"), 0.6f * P_1);
		P_0.field18724_B *= 1f - 0.12f * P_1;
		P_0.field18725_B = P_0.field18725_B.Lerp(new Color("#98A4C2"), 0.6f * P_1);
		P_0.field18727_b = P_0.field18727_b.Lerp(new Color("#C4D2EE"), 0.8f * P_1);
		P_0.field18728_C *= 1f - 0.72f * P_1;
		P_0.field18731_d *= 1f + 0.12f * P_1;
		return P_0;
	}

	private void Method18980_aB()
	{
		if (field18182_h != null)
		{
			return;
		}
		Aabb aabb = Method18797_c("S_Sidewalk") ?? new Aabb(new Vector3(-2.6f, -0.3f, -0.8f), new Vector3(2.4f, 0.294f, 8f));
		float x = aabb.Position.X;
		float num = Mathf.Min(aabb.End.X, -0.2f);
		float z = aabb.Position.Z;
		float z2 = aabb.End.Z;
		float y = aabb.End.Y;
		Vector3 vector = new Vector3((x + num) * 0.5f, y, (z + z2) * 0.5f);
		Vector2 vector2 = new Vector2(num - x, z2 - z);
		field18182_h = new Node3D
		{
			Name = "Rain"
		};
		field18012_a.AddChild(field18182_h, forceReadableName: false, InternalMode.Disabled);
		Vector3 vector3 = new Vector3(0f, -1f, 0.1f).Normalized();
		Vector3 vector4 = vector3 * (5f / (0f - vector3.Y));
		field18185_C = new ShaderMaterial
		{
			Shader = Type2250_j.RainStreaks
		};
		field18185_C.SetShaderParameter("area", new Vector2(vector2.X - 0.1f, vector2.Y - vector4.Z));
		field18185_C.SetShaderParameter("fall", vector4);
		field18185_C.SetShaderParameter("rate", 9.5f / vector4.Length());
		int num2 = ((Type976_p.PhoneBuild || field18081_C == 0) ? 180 : 420);
		Vector3 vector5 = field17963_b * 0.008f;
		Vector3 vector6 = -vector3 * 0.46f;
		Vector3[] array = new Vector3[4]
		{
			-vector5,
			vector5,
			vector5 + vector6,
			-vector5 + vector6
		};
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		Vector3[] array3 = new Vector3[num2 * 4];
		Vector2[] array4 = new Vector2[num2 * 4];
		Vector2[] array5 = new Vector2[num2 * 4];
		int[] array6 = new int[num2 * 6];
		Random random = new Random(4711);
		for (int i = 0; i < num2; i++)
		{
			Vector2 vector7 = new Vector2((float)random.NextDouble(), ((float)i + 0.5f) / (float)num2);
			for (int j = 0; j < 4; j++)
			{
				array3[i * 4 + j] = array[j];
				array4[i * 4 + j] = array2[j];
				array5[i * 4 + j] = vector7;
			}
			int num3 = i * 4;
			int num4 = i * 6;
			array6[num4] = num3;
			array6[num4 + 1] = num3 + 1;
			array6[num4 + 2] = num3 + 2;
			array6[num4 + 3] = num3;
			array6[num4 + 4] = num3 + 2;
			array6[num4 + 5] = num3 + 3;
		}
		Godot.Collections.Array array7 = new Godot.Collections.Array();
		array7.Resize(13);
		array7[0] = array3;
		array7[4] = array4;
		array7[5] = array5;
		array7[12] = array6;
		ArrayMesh arrayMesh = new ArrayMesh();
		arrayMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, array7, null, null, (Mesh.ArrayFormat)0L);
		arrayMesh.CustomAabb = new Aabb(new Vector3((0f - vector2.X) * 0.5f - 0.2f, -5.3f, (0f - vector2.Y) * 0.5f - 0.3f), new Vector3(vector2.X + 0.4f, 6.2f, vector2.Y + 0.6f + Mathf.Abs(vector4.Z)));
		field18182_h.AddChild(new MeshInstance3D
		{
			Name = "Streaks",
			Mesh = arrayMesh,
			MaterialOverride = field18185_C,
			Position = vector + new Vector3(0f, 5f, (0f - vector4.Z) * 0.5f),
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Visible = ((Type2248_i.field18715_I & 1) != 0)
		}, forceReadableName: false, InternalMode.Disabled);
		field18186_c = new ShaderMaterial
		{
			Shader = Type2250_j.RainWet
		};
		field18186_c.SetShaderParameter("size", vector2);
		field18182_h.AddChild(new MeshInstance3D
		{
			Name = "Wet",
			Mesh = new PlaneMesh
			{
				Size = vector2
			},
			MaterialOverride = field18186_c,
			Position = vector + new Vector3(0f, 0.003f, 0f),
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Visible = ((Type2248_i.field18715_I & 2) != 0)
		}, forceReadableName: false, InternalMode.Disabled);
		field18187_D = new ShaderMaterial
		{
			Shader = Type2250_j.RainPanes
		};
		field18182_h.AddChild(new MeshInstance3D
		{
			Name = "Panes",
			Mesh = new QuadMesh
			{
				Size = Type2243_h.field18626_A
			},
			MaterialOverride = field18187_D,
			Position = Type2243_h.field18625_A + new Vector3(0.04f, 0f, 0f),
			RotationDegrees = new Vector3(0f, 90f, 0f),
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Visible = ((Type2248_i.field18715_I & 4) != 0)
		}, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method18981_M(bool P_0)
	{
		bool field17839_B = field18172_A.field17839_B;
		if (field17839_B == GensetShown)
		{
			return;
		}
		if (!field17839_B)
		{
			foreach (var (num, num2) in field18193_B)
			{
				Layout.field17938_A?.Method18680_A(num, num2, true);
			}
			field18193_B.Clear();
			field18190_I.QueueFree();
			field18190_I = (field18191_i = null);
			field18183_B = null;
		}
		else
		{
			if (field18118_d == null || !ResourceLoader.Exists("res://assets/models/events/genset.glb"))
			{
				return;
			}
			field18190_I = Method18939_A("res://assets/models/events/genset.glb", field18168_I, 38f, "Ev_genset");
			field18191_i = ((field18190_I.GetChildCount() > 0) ? (field18190_I.GetChild(0) as Node3D) : null);
			if (field18191_i != null)
			{
				field18192_i = field18191_i.Position;
			}
			Type2213_D field17938_A = Layout.field17938_A;
			if (field17938_A != null)
			{
				(int cx, int cz) tuple2 = field17938_A.Method18681_A(field18168_I - new Vector3(0.42f, 0f, 0.36f));
				int item = tuple2.cx;
				int item2 = tuple2.cz;
				(int cx, int cz) tuple3 = field17938_A.Method18681_A(field18168_I + new Vector3(0.42f, 0f, 0.36f));
				int item3 = tuple3.cx;
				int item4 = tuple3.cz;
				for (int i = item2; i <= item4; i++)
				{
					for (int j = item; j <= item3; j++)
					{
						if (field17938_A.Method18679_a(j, i))
						{
							field17938_A.Method18680_A(j, i, false);
							field18193_B.Add((j, i));
						}
					}
				}
			}
			Node3D node3D = field18190_I.Method10163_a("ExhaustPoint");
			Vector3 position = ((node3D != null) ? field18190_I.ToLocal(node3D.GlobalPosition) : new Vector3(-0.2f, 0.3f, -0.2f));
			ParticleProcessMaterial particleProcessMaterial = new ParticleProcessMaterial
			{
				EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere,
				EmissionSphereRadius = 0.01f,
				Direction = new Vector3(-0.5f, 1f, -0.3f),
				Spread = 16f,
				InitialVelocityMin = 0.45f,
				InitialVelocityMax = 0.7f,
				Gravity = new Vector3(0f, 0.3f, 0f),
				DampingMin = 0.2f,
				DampingMax = 0.4f,
				ScaleMin = 0.7f,
				ScaleMax = 1.2f
			};
			Curve curve = new Curve();
			curve.AddPoint(new Vector2(0f, 0.25f), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
			curve.AddPoint(new Vector2(1f, 1f), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
			particleProcessMaterial.ScaleCurve = new CurveTexture
			{
				Curve = curve
			};
			Gradient gradient = new Gradient();
			gradient.Offsets = new float[3] { 0f, 0.12f, 1f };
			gradient.Colors = new Color[3]
			{
				new Color(1f, 1f, 1f, 0f),
				new Color(1f, 1f, 1f, 0.85f),
				new Color(1f, 1f, 1f, 0f)
			};
			Gradient gradient2 = gradient;
			particleProcessMaterial.ColorRamp = new GradientTexture1D
			{
				Gradient = gradient2
			};
			StandardMaterial3D material = new StandardMaterial3D
			{
				ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
				Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
				BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
				AlbedoTexture = Type2250_j.SoftDot,
				AlbedoColor = new Color(0.46f, 0.46f, 0.5f, 0.7f),
				VertexColorUseAsAlbedo = true,
				DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
				DisableReceiveShadows = true,
				DisableFog = true
			};
			field18183_B = new GpuParticles3D
			{
				Name = "Exhaust",
				Position = position,
				Amount = 16,
				Lifetime = 1.6,
				Randomness = 0.4f,
				ProcessMaterial = particleProcessMaterial,
				DrawPass1 = new QuadMesh
				{
					Size = new Vector2(0.3f, 0.3f),
					Material = material
				},
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
				FixedFps = 30,
				Interpolate = true,
				LocalCoords = false,
				VisibilityAabb = new Aabb(new Vector3(-1f, -0.3f, -1f), new Vector3(2f, 1.8f, 2f)),
				Emitting = false
			};
			field18190_I.AddChild(field18183_B, forceReadableName: false, InternalMode.Disabled);
			if (P_0 && Active)
			{
				Method18954_A(field18190_I, 0f);
			}
		}
	}

	private void Method18982_ab()
	{
		if (!GensetShown)
		{
			return;
		}
		bool flag = field18172_A.field17840_b && Method18940_W() > 0f;
		bool flag2 = flag && ParticlesAllowed;
		if (field18183_B != null && GodotObject.IsInstanceValid(field18183_B))
		{
			if (field18183_B.Emitting != flag2)
			{
				field18183_B.Emitting = flag2;
			}
			if (field18183_B.Visible != ParticlesAllowed)
			{
				field18183_B.Visible = ParticlesAllowed;
			}
		}
		if (field18191_i == null || !GodotObject.IsInstanceValid(field18191_i))
		{
			return;
		}
		if (!flag)
		{
			if (field18191_i.Position != field18192_i)
			{
				field18191_i.Position = field18192_i;
			}
		}
		else
		{
			float num = (float)field17986_A;
			field18191_i.Position = field18192_i + new Vector3(Mathf.Sin(num * 61f) * 0.004f, Mathf.Abs(Mathf.Sin(num * 47f)) * 0.005f, Mathf.Cos(num * 53f) * 0.004f);
		}
	}

	private void Method18983_j(float P_0)
	{
		if (field18194_a == null)
		{
			return;
		}
		if (!field18172_A.field17841_C)
		{
			if (field18194_a.field18260_a != 1f)
			{
				field18194_a.field18260_a = 1f;
			}
			return;
		}
		float num = (float)field17986_A;
		float num2 = Mathf.Sin(num * 37f) * Mathf.Sin(num * 11.3f + 1.7f) + 0.35f * Mathf.Sin(num * 83f);
		field18194_a.field18260_a = ((num2 > 0.12f) ? 0.95f : 0.05f);
		field18181_F -= P_0 * Mathf.Min(1f, Method18940_W());
		if (!(field18181_F > 0.0))
		{
			field18181_F = 3.5 + 5.0 * Type841_x.field7594_A.NextDouble();
			if (ParticlesAllowed)
			{
				Method18984_aC();
				field18184_b.Restart();
				field18184_b.Emitting = true;
			}
			if (Game != null)
			{
				Type841_x.Audio?.Method561_A("spark_zap", -15f, 1f, 0.12f, 0.5f);
			}
		}
	}

	private void Method18984_aC()
	{
		if (field18184_b == null || !GodotObject.IsInstanceValid(field18184_b))
		{
			Vector3 vector = ((field18194_a.field18253_A.Length != 0 && GodotObject.IsInstanceValid(field18194_a.field18253_A[0])) ? field18194_a.field18253_A[0].Position : new Vector3(-0.65f, 2.8f, 6.18f));
			ParticleProcessMaterial particleProcessMaterial = new ParticleProcessMaterial
			{
				EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere,
				EmissionSphereRadius = 0.02f,
				Direction = Vector3.Down,
				Spread = 70f,
				InitialVelocityMin = 0.9f,
				InitialVelocityMax = 2.6f,
				Gravity = new Vector3(0f, -6.5f, 0f),
				ScaleMin = 0.5f,
				ScaleMax = 1.2f
			};
			Gradient gradient = new Gradient();
			gradient.Offsets = new float[3] { 0f, 0.5f, 1f };
			gradient.Colors = new Color[3]
			{
				new Color(1f, 0.97f, 0.8f),
				new Color(1f, 0.7f, 0.25f, 0.9f),
				new Color(1f, 0.35f, 0.1f, 0f)
			};
			Gradient gradient2 = gradient;
			particleProcessMaterial.ColorRamp = new GradientTexture1D
			{
				Gradient = gradient2
			};
			StandardMaterial3D material = new StandardMaterial3D
			{
				ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
				Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
				BlendMode = BaseMaterial3D.BlendModeEnum.Add,
				BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
				AlbedoTexture = Type2250_j.SoftDot,
				VertexColorUseAsAlbedo = true,
				DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
				DisableReceiveShadows = true,
				DisableFog = true
			};
			field18184_b = new GpuParticles3D
			{
				Name = "SignSparks",
				Position = vector + new Vector3(0f, -0.08f, 0f),
				Amount = 16,
				Lifetime = 0.7,
				OneShot = true,
				Explosiveness = 0.92f,
				Randomness = 0.6f,
				ProcessMaterial = particleProcessMaterial,
				DrawPass1 = new QuadMesh
				{
					Size = new Vector2(0.05f, 0.05f),
					Material = material
				},
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
				LocalCoords = false,
				Emitting = false,
				VisibilityAabb = new Aabb(new Vector3(-1.2f, -2.2f, -1.2f), new Vector3(2.4f, 2.6f, 2.4f))
			};
			field18012_a.AddChild(field18184_b, forceReadableName: false, InternalMode.Disabled);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(154)
		{
			new MethodInfo(Type2231_c.field18261_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18262_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18263_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18264_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18265_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18266_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18267_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18268_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18269_E, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18270_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18271_F, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18272_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18273_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pixels", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18274_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "mouse", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "factor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18275_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18276_h, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18277_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "active", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18278_i, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18279_J, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18280_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "zoom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18281_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18282_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18283_L, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18284_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18285_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18286_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18287_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18288_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18289_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18290_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18291_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18292_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18293_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "changed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18294_q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18295_R, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18296_r, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18297_S, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18298_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18299_T, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18300_t, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "spot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18301_U, new PropertyInfo(Variant.Type.Aabb, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "model", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18302_u, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18303_V, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18304_v, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18305_W, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18306_w, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18307_X, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18308_x, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "level", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18309_Y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18310_y, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18311_Z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18312_z, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18313_aA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18314_aa, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18315_aB, new PropertyInfo(Variant.Type.Aabb, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "x1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18316_ab, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "slotGroup", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "meshName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18317_aC, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Aabb, "box", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18318_ac, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18319_aD, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18320_ad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18282_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18321_aE, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18322_ae, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18323_aF, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18324_af, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "anim", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18325_aG, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18326_ag, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18327_aH, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18328_ah, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18329_aI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "floor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18330_ai, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18331_aJ, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18332_aj, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18333_aK, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18334_ak, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18335_aL, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18336_al, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "line", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18337_aM, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "set", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18338_am, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18339_aN, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18340_an, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18341_aO, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18342_ao, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18343_aP, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18344_ap, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18345_aQ, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18346_aq, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18347_aR, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18348_ar, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18349_aS, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18350_as, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "upgrade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18351_aT, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18352_at, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18353_aU, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18354_au, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18355_aV, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18356_av, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18357_aW, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18358_aw, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18359_aX, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "rack", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18360_ax, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "minute", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18361_aY, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18362_ay, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18363_aZ, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prop", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18364_az, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18365_BA, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18366_Ba, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18367_BB, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18368_Bb, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18369_BC, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18370_Bc, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18371_BD, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "model", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18372_Bd, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18373_BE, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18374_Be, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18375_BF, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18376_Bf, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18377_BG, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "plaque", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18378_Bg, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18379_BH, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "model", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18380_Bh, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18381_BI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18382_Bi, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18383_BJ, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18384_Bj, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18385_BK, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "open", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18386_Bk, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18387_BL, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18388_Bl, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18389_BM, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18390_Bm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "n", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18391_BN, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "t", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEventScreenTouch"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18392_Bn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18393_BO, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "a1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18394_Bo, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18395_BP, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18396_Bp, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18397_BQ, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18398_Bq, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18399_BR, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18400_Br, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18401_BS, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18402_Bs, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18403_BT, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18404_Bt, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18405_BU, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18406_Bu, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18407_BV, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18408_Bv, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18409_BW, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18410_Bw, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18411_BX, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2231_c.field18412_Bx, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2231_c.field18413_BY, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2231_c.field18261_A && P_1.Count == 0)
		{
			Method18733_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18262_a && P_1.Count == 0)
		{
			Method18734_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18263_B && P_1.Count == 0)
		{
			Method18735_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18264_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18736_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18265_C && P_1.Count == 3)
		{
			Method18737_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18266_c && P_1.Count == 0)
		{
			Method18738_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18267_D && P_1.Count == 1)
		{
			Method18739_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18268_d && P_1.Count == 0)
		{
			Method18740_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18269_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18741_c());
			return true;
		}
		if (method == Type2231_c.field18270_e && P_1.Count == 0)
		{
			Method18742_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18271_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method18744_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type2231_c.field18272_f && P_1.Count == 0)
		{
			Method18745_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18273_G && P_1.Count == 1)
		{
			Method18746_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18274_g && P_1.Count == 2)
		{
			Method18747_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18275_H && P_1.Count == 1)
		{
			Method18748_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18276_h && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18749_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18277_I && P_1.Count == 1)
		{
			Method18763_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18278_i && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method18764_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18279_J && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method18765_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18280_j && P_1.Count == 3)
		{
			Method18766_a(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18281_K && P_1.Count == 1)
		{
			Method18767_b(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18282_k && P_1.Count == 1)
		{
			Method18768_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18283_L && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18770_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18284_l && P_1.Count == 0)
		{
			Method18771_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18285_M && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18286_m && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18287_N && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18288_n && P_1.Count == 0)
		{
			Method18788_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18289_O && P_1.Count == 0)
		{
			Method18789_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18290_o && P_1.Count == 0)
		{
			Method18790_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18291_P && P_1.Count == 0)
		{
			Method18791_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18292_p && P_1.Count == 1)
		{
			Method18792_C(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18293_Q && P_1.Count == 1)
		{
			Method18793_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18294_q && P_1.Count == 1)
		{
			Method18794_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18295_R && P_1.Count == 0)
		{
			Method18795_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18296_r && P_1.Count == 0)
		{
			Method18796_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18297_S && P_1.Count == 1)
		{
			Method18798_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18298_s && P_1.Count == 1)
		{
			Method18802_c(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18299_T && P_1.Count == 1)
		{
			Method18803_B(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18300_t && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method18805_A(VariantUtils.ConvertTo<Spot>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18301_U && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method18812_a(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18302_u && P_1.Count == 0)
		{
			Method18815_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18303_V && P_1.Count == 1)
		{
			Method18817_b(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18304_v && P_1.Count == 0)
		{
			Method18818_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18305_W && P_1.Count == 1)
		{
			Method18819_C(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18306_w && P_1.Count == 1)
		{
			Method18820_D(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18307_X && P_1.Count == 0)
		{
			Method18822_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18308_x && P_1.Count == 2)
		{
			Method18823_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18309_Y && P_1.Count == 0)
		{
			Method18824_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18310_y && P_1.Count == 0)
		{
			Method18825_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18311_Z && P_1.Count == 0)
		{
			Method18826_K();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18312_z && P_1.Count == 0)
		{
			Method18827_k();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18313_aA && P_1.Count == 0)
		{
			Method18828_L();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18314_aa && P_1.Count == 0)
		{
			Method18829_l();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18315_aB && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method18831_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5])));
			return true;
		}
		if (method == Type2231_c.field18316_ab && P_1.Count == 5)
		{
			Method18832_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<string>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18317_aC && P_1.Count == 4)
		{
			Method18834_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[2]), VariantUtils.ConvertTo<Aabb>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18318_ac && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18835_M());
			return true;
		}
		if (method == Type2231_c.field18319_aD && P_1.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18320_ad && P_1.Count == 1)
		{
			_UnhandledInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18282_k && P_1.Count == 2)
		{
			Method18842_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18321_aE && P_1.Count == 1)
		{
			Method18843_d(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18322_ae && P_1.Count == 0)
		{
			Method18844_m();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18323_aF && P_1.Count == 0)
		{
			Method18847_N();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18324_af && P_1.Count == 2)
		{
			Method18848_A(VariantUtils.ConvertTo<Anim>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18325_aG && P_1.Count == 1)
		{
			Method18849_d(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18326_ag && P_1.Count == 1)
		{
			Method18850_c(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18327_aH && P_1.Count == 0)
		{
			Method18851_n();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18328_ah && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18852_E(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18329_aI && P_1.Count == 1)
		{
			Method18853_a(VariantUtils.ConvertTo<Vector3>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18330_ai && P_1.Count == 1)
		{
			Method18854_E(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18331_aJ && P_1.Count == 0)
		{
			Method18860_O();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18332_aj && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18861_D(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18333_aK && P_1.Count == 0)
		{
			Method18864_o();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18334_ak && P_1.Count == 0)
		{
			Method18865_P();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18335_aL && P_1.Count == 1)
		{
			Method18866_e(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18336_al && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18868_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18337_aM && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18869_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18338_am && P_1.Count == 0)
		{
			Method18870_p();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18339_aN && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18874_d(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18340_an && P_1.Count == 1)
		{
			Method18875_E(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18341_aO && P_1.Count == 0)
		{
			Method18876_Q();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18342_ao && P_1.Count == 0)
		{
			Method18877_q();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18343_aP && P_1.Count == 1)
		{
			Method18878_F(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18344_ap && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18883_e(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18345_aQ && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18884_F(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18346_aq && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method18888_f(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18347_aR && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18889_G(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18348_ar && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18890_g(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18349_aS && P_1.Count == 0)
		{
			Method18891_R();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18350_as && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18892_H(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18351_aT && P_1.Count == 1)
		{
			Method18893_e(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18352_at && P_1.Count == 1)
		{
			Method18896_h(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18353_aU && P_1.Count == 1)
		{
			Method18897_f(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18354_au && P_1.Count == 1)
		{
			Method18898_F(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18355_aV && P_1.Count == 1)
		{
			Method18899_f(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18356_av && P_1.Count == 1)
		{
			Method18900_G(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18357_aW && P_1.Count == 1)
		{
			Method18901_g(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18358_aw && P_1.Count == 0)
		{
			Method18902_r();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18359_aX && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18904_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18360_ax && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18907_G(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18361_aY && P_1.Count == 0)
		{
			Method18909_S();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18362_ay && P_1.Count == 0)
		{
			Method18910_s();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18363_aZ && P_1.Count == 1)
		{
			Method18913_B(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18364_az && P_1.Count == 1)
		{
			Method18914_A(VariantUtils.ConvertTo<Node>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18365_BA && P_1.Count == 0)
		{
			Method18915_T();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18366_Ba && P_1.Count == 0)
		{
			Method18917_t();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18367_BB && P_1.Count == 1)
		{
			Method18918_g(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18368_Bb && P_1.Count == 1)
		{
			Method18919_H(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18369_BC && P_1.Count == 0)
		{
			Method18920_U();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18370_Bc && P_1.Count == 0)
		{
			Method18921_u();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18371_BD && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method18929_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2])));
			return true;
		}
		if (method == Type2231_c.field18372_Bd && P_1.Count == 1)
		{
			Method18930_h(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18373_BE && P_1.Count == 0)
		{
			Method18931_V();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18374_Be && P_1.Count == 1)
		{
			Method18932_I(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18375_BF && P_1.Count == 1)
		{
			Method18933_i(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18376_Bf && P_1.Count == 1)
		{
			Method18934_I(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18377_BG && P_1.Count == 2)
		{
			Method18937_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18378_Bg && P_1.Count == 0)
		{
			Method18938_v();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18379_BH && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Node3D>(Method18939_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3])));
			return true;
		}
		if (method == Type2231_c.field18380_Bh && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18940_W());
			return true;
		}
		if (method == Type2231_c.field18381_BI && P_1.Count == 1)
		{
			Method18941_H(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18382_Bi && P_1.Count == 0)
		{
			Method18942_w();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18383_BJ && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18943_X());
			return true;
		}
		if (method == Type2231_c.field18384_Bj && P_1.Count == 1)
		{
			Method18944_h(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18385_BK && P_1.Count == 1)
		{
			Method18945_J(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18386_Bk && P_1.Count == 1)
		{
			Method18946_j(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18387_BL && P_1.Count == 1)
		{
			Method18947_i(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18388_Bl && P_1.Count == 1)
		{
			Method18949_K(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18389_BM && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18951_B(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18390_Bm && P_1.Count == 2)
		{
			Method18954_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18391_BN && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18955_A(VariantUtils.ConvertTo<InputEventScreenTouch>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18392_Bn && P_1.Count == 1)
		{
			Method18956_a(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18393_BO && P_1.Count == 4)
		{
			Method18957_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]), VariantUtils.ConvertTo<Vector2>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18394_Bo && P_1.Count == 1)
		{
			Method18958_b(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18395_BP && P_1.Count == 0)
		{
			Method18959_x();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18396_Bp && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18962_k(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18397_BQ && P_1.Count == 1)
		{
			Method18963_L(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18398_Bq && P_1.Count == 0)
		{
			Method18964_Y();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18399_BR && P_1.Count == 0)
		{
			Method18965_y();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18400_Br && P_1.Count == 1)
		{
			Method18966_I(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18401_BS && P_1.Count == 0)
		{
			Method18971_Z();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18402_Bs && P_1.Count == 0)
		{
			Method18972_z();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18403_BT && P_1.Count == 1)
		{
			Method18973_i(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18404_Bt && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18974_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type2231_c.field18405_BU && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18975_J(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18406_Bu && P_1.Count == 0)
		{
			Method18976_aA();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18407_BV && P_1.Count == 0)
		{
			Method18977_aa();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18408_Bv && P_1.Count == 1)
		{
			Method18978_l(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18409_BW && P_1.Count == 0)
		{
			Method18980_aB();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18410_Bw && P_1.Count == 1)
		{
			Method18981_M(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18411_BX && P_1.Count == 0)
		{
			Method18982_ab();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18412_Bx && P_1.Count == 1)
		{
			Method18983_j(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18413_BY && P_1.Count == 0)
		{
			Method18984_aC();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18987_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2231_c.field18283_L && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18770_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18297_S && P_1.Count == 1)
		{
			Method18798_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2231_c.field18300_t && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method18805_A(VariantUtils.ConvertTo<Spot>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18301_U && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method18812_a(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18315_aB && P_1.Count == 6)
		{
			P_2 = VariantUtils.CreateFrom<Aabb>(Method18831_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5])));
			return true;
		}
		if (method == Type2231_c.field18359_aX && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18904_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18360_ax && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18907_G(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type2231_c.field18404_Bt && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18974_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type2231_c.field18405_BU && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method18975_J(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2231_c.field18261_A)
		{
			return true;
		}
		if (method == Type2231_c.field18262_a)
		{
			return true;
		}
		if (method == Type2231_c.field18263_B)
		{
			return true;
		}
		if (method == Type2231_c.field18264_b)
		{
			return true;
		}
		if (method == Type2231_c.field18265_C)
		{
			return true;
		}
		if (method == Type2231_c.field18266_c)
		{
			return true;
		}
		if (method == Type2231_c.field18267_D)
		{
			return true;
		}
		if (method == Type2231_c.field18268_d)
		{
			return true;
		}
		if (method == Type2231_c.field18269_E)
		{
			return true;
		}
		if (method == Type2231_c.field18270_e)
		{
			return true;
		}
		if (method == Type2231_c.field18271_F)
		{
			return true;
		}
		if (method == Type2231_c.field18272_f)
		{
			return true;
		}
		if (method == Type2231_c.field18273_G)
		{
			return true;
		}
		if (method == Type2231_c.field18274_g)
		{
			return true;
		}
		if (method == Type2231_c.field18275_H)
		{
			return true;
		}
		if (method == Type2231_c.field18276_h)
		{
			return true;
		}
		if (method == Type2231_c.field18277_I)
		{
			return true;
		}
		if (method == Type2231_c.field18278_i)
		{
			return true;
		}
		if (method == Type2231_c.field18279_J)
		{
			return true;
		}
		if (method == Type2231_c.field18280_j)
		{
			return true;
		}
		if (method == Type2231_c.field18281_K)
		{
			return true;
		}
		if (method == Type2231_c.field18282_k)
		{
			return true;
		}
		if (method == Type2231_c.field18283_L)
		{
			return true;
		}
		if (method == Type2231_c.field18284_l)
		{
			return true;
		}
		if (method == Type2231_c.field18285_M)
		{
			return true;
		}
		if (method == Type2231_c.field18286_m)
		{
			return true;
		}
		if (method == Type2231_c.field18287_N)
		{
			return true;
		}
		if (method == Type2231_c.field18288_n)
		{
			return true;
		}
		if (method == Type2231_c.field18289_O)
		{
			return true;
		}
		if (method == Type2231_c.field18290_o)
		{
			return true;
		}
		if (method == Type2231_c.field18291_P)
		{
			return true;
		}
		if (method == Type2231_c.field18292_p)
		{
			return true;
		}
		if (method == Type2231_c.field18293_Q)
		{
			return true;
		}
		if (method == Type2231_c.field18294_q)
		{
			return true;
		}
		if (method == Type2231_c.field18295_R)
		{
			return true;
		}
		if (method == Type2231_c.field18296_r)
		{
			return true;
		}
		if (method == Type2231_c.field18297_S)
		{
			return true;
		}
		if (method == Type2231_c.field18298_s)
		{
			return true;
		}
		if (method == Type2231_c.field18299_T)
		{
			return true;
		}
		if (method == Type2231_c.field18300_t)
		{
			return true;
		}
		if (method == Type2231_c.field18301_U)
		{
			return true;
		}
		if (method == Type2231_c.field18302_u)
		{
			return true;
		}
		if (method == Type2231_c.field18303_V)
		{
			return true;
		}
		if (method == Type2231_c.field18304_v)
		{
			return true;
		}
		if (method == Type2231_c.field18305_W)
		{
			return true;
		}
		if (method == Type2231_c.field18306_w)
		{
			return true;
		}
		if (method == Type2231_c.field18307_X)
		{
			return true;
		}
		if (method == Type2231_c.field18308_x)
		{
			return true;
		}
		if (method == Type2231_c.field18309_Y)
		{
			return true;
		}
		if (method == Type2231_c.field18310_y)
		{
			return true;
		}
		if (method == Type2231_c.field18311_Z)
		{
			return true;
		}
		if (method == Type2231_c.field18312_z)
		{
			return true;
		}
		if (method == Type2231_c.field18313_aA)
		{
			return true;
		}
		if (method == Type2231_c.field18314_aa)
		{
			return true;
		}
		if (method == Type2231_c.field18315_aB)
		{
			return true;
		}
		if (method == Type2231_c.field18316_ab)
		{
			return true;
		}
		if (method == Type2231_c.field18317_aC)
		{
			return true;
		}
		if (method == Type2231_c.field18318_ac)
		{
			return true;
		}
		if (method == Type2231_c.field18319_aD)
		{
			return true;
		}
		if (method == Type2231_c.field18320_ad)
		{
			return true;
		}
		if (method == Type2231_c.field18321_aE)
		{
			return true;
		}
		if (method == Type2231_c.field18322_ae)
		{
			return true;
		}
		if (method == Type2231_c.field18323_aF)
		{
			return true;
		}
		if (method == Type2231_c.field18324_af)
		{
			return true;
		}
		if (method == Type2231_c.field18325_aG)
		{
			return true;
		}
		if (method == Type2231_c.field18326_ag)
		{
			return true;
		}
		if (method == Type2231_c.field18327_aH)
		{
			return true;
		}
		if (method == Type2231_c.field18328_ah)
		{
			return true;
		}
		if (method == Type2231_c.field18329_aI)
		{
			return true;
		}
		if (method == Type2231_c.field18330_ai)
		{
			return true;
		}
		if (method == Type2231_c.field18331_aJ)
		{
			return true;
		}
		if (method == Type2231_c.field18332_aj)
		{
			return true;
		}
		if (method == Type2231_c.field18333_aK)
		{
			return true;
		}
		if (method == Type2231_c.field18334_ak)
		{
			return true;
		}
		if (method == Type2231_c.field18335_aL)
		{
			return true;
		}
		if (method == Type2231_c.field18336_al)
		{
			return true;
		}
		if (method == Type2231_c.field18337_aM)
		{
			return true;
		}
		if (method == Type2231_c.field18338_am)
		{
			return true;
		}
		if (method == Type2231_c.field18339_aN)
		{
			return true;
		}
		if (method == Type2231_c.field18340_an)
		{
			return true;
		}
		if (method == Type2231_c.field18341_aO)
		{
			return true;
		}
		if (method == Type2231_c.field18342_ao)
		{
			return true;
		}
		if (method == Type2231_c.field18343_aP)
		{
			return true;
		}
		if (method == Type2231_c.field18344_ap)
		{
			return true;
		}
		if (method == Type2231_c.field18345_aQ)
		{
			return true;
		}
		if (method == Type2231_c.field18346_aq)
		{
			return true;
		}
		if (method == Type2231_c.field18347_aR)
		{
			return true;
		}
		if (method == Type2231_c.field18348_ar)
		{
			return true;
		}
		if (method == Type2231_c.field18349_aS)
		{
			return true;
		}
		if (method == Type2231_c.field18350_as)
		{
			return true;
		}
		if (method == Type2231_c.field18351_aT)
		{
			return true;
		}
		if (method == Type2231_c.field18352_at)
		{
			return true;
		}
		if (method == Type2231_c.field18353_aU)
		{
			return true;
		}
		if (method == Type2231_c.field18354_au)
		{
			return true;
		}
		if (method == Type2231_c.field18355_aV)
		{
			return true;
		}
		if (method == Type2231_c.field18356_av)
		{
			return true;
		}
		if (method == Type2231_c.field18357_aW)
		{
			return true;
		}
		if (method == Type2231_c.field18358_aw)
		{
			return true;
		}
		if (method == Type2231_c.field18359_aX)
		{
			return true;
		}
		if (method == Type2231_c.field18360_ax)
		{
			return true;
		}
		if (method == Type2231_c.field18361_aY)
		{
			return true;
		}
		if (method == Type2231_c.field18362_ay)
		{
			return true;
		}
		if (method == Type2231_c.field18363_aZ)
		{
			return true;
		}
		if (method == Type2231_c.field18364_az)
		{
			return true;
		}
		if (method == Type2231_c.field18365_BA)
		{
			return true;
		}
		if (method == Type2231_c.field18366_Ba)
		{
			return true;
		}
		if (method == Type2231_c.field18367_BB)
		{
			return true;
		}
		if (method == Type2231_c.field18368_Bb)
		{
			return true;
		}
		if (method == Type2231_c.field18369_BC)
		{
			return true;
		}
		if (method == Type2231_c.field18370_Bc)
		{
			return true;
		}
		if (method == Type2231_c.field18371_BD)
		{
			return true;
		}
		if (method == Type2231_c.field18372_Bd)
		{
			return true;
		}
		if (method == Type2231_c.field18373_BE)
		{
			return true;
		}
		if (method == Type2231_c.field18374_Be)
		{
			return true;
		}
		if (method == Type2231_c.field18375_BF)
		{
			return true;
		}
		if (method == Type2231_c.field18376_Bf)
		{
			return true;
		}
		if (method == Type2231_c.field18377_BG)
		{
			return true;
		}
		if (method == Type2231_c.field18378_Bg)
		{
			return true;
		}
		if (method == Type2231_c.field18379_BH)
		{
			return true;
		}
		if (method == Type2231_c.field18380_Bh)
		{
			return true;
		}
		if (method == Type2231_c.field18381_BI)
		{
			return true;
		}
		if (method == Type2231_c.field18382_Bi)
		{
			return true;
		}
		if (method == Type2231_c.field18383_BJ)
		{
			return true;
		}
		if (method == Type2231_c.field18384_Bj)
		{
			return true;
		}
		if (method == Type2231_c.field18385_BK)
		{
			return true;
		}
		if (method == Type2231_c.field18386_Bk)
		{
			return true;
		}
		if (method == Type2231_c.field18387_BL)
		{
			return true;
		}
		if (method == Type2231_c.field18388_Bl)
		{
			return true;
		}
		if (method == Type2231_c.field18389_BM)
		{
			return true;
		}
		if (method == Type2231_c.field18390_Bm)
		{
			return true;
		}
		if (method == Type2231_c.field18391_BN)
		{
			return true;
		}
		if (method == Type2231_c.field18392_Bn)
		{
			return true;
		}
		if (method == Type2231_c.field18393_BO)
		{
			return true;
		}
		if (method == Type2231_c.field18394_Bo)
		{
			return true;
		}
		if (method == Type2231_c.field18395_BP)
		{
			return true;
		}
		if (method == Type2231_c.field18396_Bp)
		{
			return true;
		}
		if (method == Type2231_c.field18397_BQ)
		{
			return true;
		}
		if (method == Type2231_c.field18398_Bq)
		{
			return true;
		}
		if (method == Type2231_c.field18399_BR)
		{
			return true;
		}
		if (method == Type2231_c.field18400_Br)
		{
			return true;
		}
		if (method == Type2231_c.field18401_BS)
		{
			return true;
		}
		if (method == Type2231_c.field18402_Bs)
		{
			return true;
		}
		if (method == Type2231_c.field18403_BT)
		{
			return true;
		}
		if (method == Type2231_c.field18404_Bt)
		{
			return true;
		}
		if (method == Type2231_c.field18405_BU)
		{
			return true;
		}
		if (method == Type2231_c.field18406_Bu)
		{
			return true;
		}
		if (method == Type2231_c.field18407_BV)
		{
			return true;
		}
		if (method == Type2231_c.field18408_Bv)
		{
			return true;
		}
		if (method == Type2231_c.field18409_BW)
		{
			return true;
		}
		if (method == Type2231_c.field18410_Bw)
		{
			return true;
		}
		if (method == Type2231_c.field18411_BX)
		{
			return true;
		}
		if (method == Type2231_c.field18412_Bx)
		{
			return true;
		}
		if (method == Type2231_c.field18413_BY)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2232_D.field18418_C)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18419_c)
		{
			Actors = VariantUtils.ConvertTo<ActorManager>(in value);
			return true;
		}
		if (name == Type2232_D.field18420_D)
		{
			InputEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18421_d)
		{
			Active = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18434_K)
		{
			CollectorRack = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18435_k)
		{
			CollectorStand = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18443_o)
		{
			ClickedRack = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18449_r)
		{
			CreatorPlaqueTextWidth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18451_s)
		{
			PlaqueRevealing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18458_W)
		{
			field17954_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18459_w)
		{
			field17955_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18460_X)
		{
			field17956_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18461_x)
		{
			field17957_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18462_Y)
		{
			field17958_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18463_y)
		{
			field17959_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18464_Z)
		{
			field17960_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18465_z)
		{
			field17961_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18466_aA)
		{
			field17962_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18467_aa)
		{
			field17963_b = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18468_aB)
		{
			field17964_C = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18469_ab)
		{
			field17965_c = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18470_aC)
		{
			field17966_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2232_D.field18471_ac)
		{
			field17967_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18472_aD)
		{
			field17968_A = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type2232_D.field18473_ad)
		{
			field17969_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18474_aE)
		{
			field17970_A = VariantUtils.ConvertTo<MouseButton>(in value);
			return true;
		}
		if (name == Type2232_D.field18475_ae)
		{
			field17971_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18476_aF)
		{
			field17972_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18477_af)
		{
			field17974_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type2232_D.field18478_aG)
		{
			field17975_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18479_ag)
		{
			field17984_e = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18480_aH)
		{
			field17985_F = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18481_ah)
		{
			field17986_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18482_aI)
		{
			field17987_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18483_ai)
		{
			field17996_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18484_aJ)
		{
			field17997_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18485_aj)
		{
			field17998_f = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18486_aK)
		{
			field17999_G = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18487_ak)
		{
			field18005_A = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18488_aL)
		{
			field18006_a = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18489_al)
		{
			field18007_a = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18490_aM)
		{
			field18008_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18491_am)
		{
			field18009_A = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18492_aN)
		{
			field18010_a = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18493_an)
		{
			field18012_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18494_aO)
		{
			field18016_H = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18495_ao)
		{
			field18017_A = VariantUtils.ConvertTo<Type2244_I>(in value);
			return true;
		}
		if (name == Type2232_D.field18496_aP)
		{
			field18018_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2232_D.field18497_ap)
		{
			field18019_h = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18498_aQ)
		{
			field18020_I = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18499_aq)
		{
			field18021_a = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18500_aR)
		{
			field18024_i = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18501_ar)
		{
			field18025_J = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18502_aS)
		{
			field18026_j = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18503_as)
		{
			field18027_D = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18504_aT)
		{
			field18028_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2232_D.field18505_at)
		{
			field18029_a = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18506_aU)
		{
			field18036_A = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type2232_D.field18507_au)
		{
			field18037_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2232_D.field18508_aV)
		{
			field18038_A = VariantUtils.ConvertTo<Aabb>(in value);
			return true;
		}
		if (name == Type2232_D.field18509_av)
		{
			field18039_K = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18510_aW)
		{
			field18045_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18511_aw)
		{
			field18050_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18512_aX)
		{
			field18051_a = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type2232_D.field18513_ax)
		{
			field18052_a = VariantUtils.ConvertTo<Aabb>(in value);
			return true;
		}
		if (name == Type2232_D.field18514_aY)
		{
			field18063_k = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18515_ay)
		{
			field18064_L = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18516_aZ)
		{
			field18065_l = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18517_az)
		{
			field18066_M = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18518_BA)
		{
			field18068_m = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18519_Ba)
		{
			field18070_A = VariantUtils.ConvertTo<Godot.Environment>(in value);
			return true;
		}
		if (name == Type2232_D.field18520_BB)
		{
			field18071_A = VariantUtils.ConvertTo<DirectionalLight3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18521_Bb)
		{
			field18072_a = VariantUtils.ConvertTo<DirectionalLight3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18522_BC)
		{
			field18073_B = VariantUtils.ConvertTo<DirectionalLight3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18523_Bc)
		{
			field18074_A = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == Type2232_D.field18524_BD)
		{
			field18075_B = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18525_Bd)
		{
			field18079_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18526_BE)
		{
			field18081_C = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18527_Be)
		{
			field18082_N = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18528_BF)
		{
			field18083_n = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18529_Bf)
		{
			field18084_O = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18530_BG)
		{
			field18085_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18531_Bg)
		{
			field18086_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18532_BH)
		{
			field18087_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18533_Bh)
		{
			field18097_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18534_BI)
		{
			field18098_c = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18535_Bi)
		{
			field18099_D = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18536_BJ)
		{
			field18100_o = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18537_Bj)
		{
			field18101_P = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18538_BK)
		{
			field18102_A = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18539_Bk)
		{
			field18103_G = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18540_BL)
		{
			field18118_d = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18541_Bl)
		{
			field18119_E = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18542_BM)
		{
			field18120_e = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18543_Bm)
		{
			field18121_F = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18544_BN)
		{
			field18122_f = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18545_Bn)
		{
			field18123_G = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18546_BO)
		{
			field18124_g = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18547_Bo)
		{
			field18125_H = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18548_BP)
		{
			field18126_A = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		if (name == Type2232_D.field18549_Bp)
		{
			field18127_a = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		if (name == Type2232_D.field18550_BQ)
		{
			field18128_B = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		if (name == Type2232_D.field18551_Bq)
		{
			field18129_b = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		if (name == Type2232_D.field18552_BR)
		{
			field18130_H = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type2232_D.field18553_Br)
		{
			field18131_s = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18554_BS)
		{
			field18132_T = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18555_Bs)
		{
			field18133_t = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18556_BT)
		{
			field18134_U = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18557_Bt)
		{
			field18135_C = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18558_BU)
		{
			field18136_c = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18559_Bu)
		{
			field18137_D = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18560_BV)
		{
			field18138_u = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18561_Bv)
		{
			field18139_Q = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18562_BW)
		{
			field18140_q = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18563_Bw)
		{
			field18141_V = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18564_BX)
		{
			field18142_v = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18565_Bx)
		{
			field18143_d = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18566_BY)
		{
			field18145_A = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18567_By)
		{
			field18146_b = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18568_BZ)
		{
			field18147_R = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18569_Bz)
		{
			field18149_r = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18570_bA)
		{
			field18152_E = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18571_ba)
		{
			field18153_e = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2232_D.field18572_bB)
		{
			field18154_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2232_D.field18573_bb)
		{
			field18155_b = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2232_D.field18574_bC)
		{
			field18156_C = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2232_D.field18575_bc)
		{
			field18157_S = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18576_bD)
		{
			field18159_s = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18577_bd)
		{
			field18160_d = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18578_bE)
		{
			field18164_B = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type2232_D.field18579_be)
		{
			field18165_B = VariantUtils.ConvertTo<Aabb>(in value);
			return true;
		}
		if (name == Type2232_D.field18580_bF)
		{
			field18173_y = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18581_bf)
		{
			field18174_Z = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18582_bG)
		{
			field18175_z = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18583_bg)
		{
			field18176_aA = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18584_bH)
		{
			field18177_aa = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2232_D.field18585_bh)
		{
			field18178_T = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2232_D.field18586_bI)
		{
			field18179_E = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18587_bi)
		{
			field18180_e = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18588_bJ)
		{
			field18181_F = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2232_D.field18589_bj)
		{
			field18182_h = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18590_bK)
		{
			field18183_B = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18591_bk)
		{
			field18184_b = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18592_bL)
		{
			field18185_C = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18593_bl)
		{
			field18186_c = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18594_bM)
		{
			field18187_D = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18595_bm)
		{
			field18188_d = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == Type2232_D.field18596_bN)
		{
			field18189_B = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18597_bn)
		{
			field18190_I = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18598_bO)
		{
			field18191_i = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type2232_D.field18599_bo)
		{
			field18192_i = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type2232_D.field18414_A)
		{
			from = DefaultZoom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector3 from2;
		if (name == Type2232_D.field18415_a)
		{
			from2 = DefaultFocus;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type2232_D.field18416_B)
		{
			from3 = CameraAtDefault;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18417_b)
		{
			from = CameraZoomNow;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18418_C)
		{
			value = VariantUtils.CreateFrom<Camera3D>(Camera);
			return true;
		}
		if (name == Type2232_D.field18419_c)
		{
			value = VariantUtils.CreateFrom<ActorManager>(Actors);
			return true;
		}
		if (name == Type2232_D.field18420_D)
		{
			from3 = InputEnabled;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18421_d)
		{
			from3 = Active;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18422_E)
		{
			from3 = IsLoft;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18423_e)
		{
			from3 = Mine;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		string from4;
		if (name == Type2232_D.field18424_F)
		{
			from4 = HoveredHotspot;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2232_D.field18425_f)
		{
			from3 = CameraSettled;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18426_G)
		{
			from = CameraZoom;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18427_g)
		{
			from2 = CameraFocusNow;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2232_D.field18428_H)
		{
			from2 = CameraFocusTarget;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2232_D.field18429_h)
		{
			from = CameraZoomTarget;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18430_I)
		{
			from3 = ParticlesAllowed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18431_i)
		{
			from3 = Drinking;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18432_J)
		{
			from3 = DrinkStreamVisible;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		Actor from5;
		if (name == Type2232_D.field18433_j)
		{
			from5 = CollectorMan;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		int from6;
		if (name == Type2232_D.field18434_K)
		{
			from6 = CollectorRack;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type2232_D.field18435_k)
		{
			from2 = CollectorStand;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Node3D from7;
		if (name == Type2232_D.field18436_L)
		{
			from7 = BoardNode;
			value = VariantUtils.CreateFrom(in from7);
			return true;
		}
		if (name == Type2232_D.field18437_l)
		{
			from3 = LoakShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18438_M)
		{
			from7 = LoakCart;
			value = VariantUtils.CreateFrom(in from7);
			return true;
		}
		if (name == Type2232_D.field18439_m)
		{
			from5 = LoakMan;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type2232_D.field18440_N)
		{
			from3 = KonsolPlaying;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18441_n)
		{
			from3 = FanTurning;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18442_O)
		{
			from3 = RadioPlaying;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18443_o)
		{
			from6 = ClickedRack;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type2232_D.field18444_P)
		{
			from = LookMinute;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18445_p)
		{
			from3 = PlaqueShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18446_Q)
		{
			from3 = OldPlaqueShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18447_q)
		{
			from3 = CreatorPlaqueShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18448_R)
		{
			from4 = CreatorPlaqueText;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type2232_D.field18449_r)
		{
			from = CreatorPlaqueTextWidth;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18450_S)
		{
			from2 = CreatorPlaquePos;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2232_D.field18451_s)
		{
			from3 = PlaqueRevealing;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18452_T)
		{
			from5 = VlogMan;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type2232_D.field18453_t)
		{
			from3 = VlogShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18454_U)
		{
			from = RainLevel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18455_u)
		{
			from = PowerLevel;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18456_V)
		{
			from3 = GensetShown;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type2232_D.field18457_v)
		{
			from = LampEnergy;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2232_D.field18458_W)
		{
			value = VariantUtils.CreateFrom(in field17954_A);
			return true;
		}
		if (name == Type2232_D.field18459_w)
		{
			value = VariantUtils.CreateFrom(in field17955_a);
			return true;
		}
		if (name == Type2232_D.field18460_X)
		{
			value = VariantUtils.CreateFrom(in field17956_B);
			return true;
		}
		if (name == Type2232_D.field18461_x)
		{
			value = VariantUtils.CreateFrom(in field17957_d);
			return true;
		}
		if (name == Type2232_D.field18462_Y)
		{
			value = VariantUtils.CreateFrom(in field17958_E);
			return true;
		}
		if (name == Type2232_D.field18463_y)
		{
			value = VariantUtils.CreateFrom(in field17959_e);
			return true;
		}
		if (name == Type2232_D.field18464_Z)
		{
			value = VariantUtils.CreateFrom(in field17960_F);
			return true;
		}
		if (name == Type2232_D.field18465_z)
		{
			value = VariantUtils.CreateFrom(in field17961_f);
			return true;
		}
		if (name == Type2232_D.field18466_aA)
		{
			value = VariantUtils.CreateFrom(in field17962_A);
			return true;
		}
		if (name == Type2232_D.field18467_aa)
		{
			value = VariantUtils.CreateFrom(in field17963_b);
			return true;
		}
		if (name == Type2232_D.field18468_aB)
		{
			value = VariantUtils.CreateFrom(in field17964_C);
			return true;
		}
		if (name == Type2232_D.field18469_ab)
		{
			value = VariantUtils.CreateFrom(in field17965_c);
			return true;
		}
		if (name == Type2232_D.field18470_aC)
		{
			value = VariantUtils.CreateFrom(in field17966_A);
			return true;
		}
		if (name == Type2232_D.field18471_ac)
		{
			value = VariantUtils.CreateFrom(in field17967_G);
			return true;
		}
		if (name == Type2232_D.field18472_aD)
		{
			value = VariantUtils.CreateFrom(in field17968_A);
			return true;
		}
		if (name == Type2232_D.field18473_ad)
		{
			value = VariantUtils.CreateFrom(in field17969_a);
			return true;
		}
		if (name == Type2232_D.field18474_aE)
		{
			value = VariantUtils.CreateFrom(in field17970_A);
			return true;
		}
		if (name == Type2232_D.field18475_ae)
		{
			value = VariantUtils.CreateFrom(in field17971_B);
			return true;
		}
		if (name == Type2232_D.field18476_aF)
		{
			value = VariantUtils.CreateFrom(in field17972_b);
			return true;
		}
		if (name == Type2232_D.field18477_af)
		{
			value = VariantUtils.CreateFrom(in field17974_A);
			return true;
		}
		if (name == Type2232_D.field18478_aG)
		{
			value = VariantUtils.CreateFrom(in field17975_C);
			return true;
		}
		if (name == Type2232_D.field18479_ag)
		{
			value = VariantUtils.CreateFrom(in field17984_e);
			return true;
		}
		if (name == Type2232_D.field18480_aH)
		{
			value = VariantUtils.CreateFrom(in field17985_F);
			return true;
		}
		if (name == Type2232_D.field18481_ah)
		{
			value = VariantUtils.CreateFrom(in field17986_A);
			return true;
		}
		if (name == Type2232_D.field18482_aI)
		{
			value = VariantUtils.CreateFrom(in field17987_A);
			return true;
		}
		if (name == Type2232_D.field18483_ai)
		{
			value = VariantUtils.CreateFrom(in field17996_A);
			return true;
		}
		if (name == Type2232_D.field18484_aJ)
		{
			value = VariantUtils.CreateFrom(in field17997_J);
			return true;
		}
		if (name == Type2232_D.field18485_aj)
		{
			value = VariantUtils.CreateFrom(in field17998_f);
			return true;
		}
		if (name == Type2232_D.field18486_aK)
		{
			value = VariantUtils.CreateFrom(in field17999_G);
			return true;
		}
		if (name == Type2232_D.field18487_ak)
		{
			value = VariantUtils.CreateFrom(in field18005_A);
			return true;
		}
		if (name == Type2232_D.field18488_aL)
		{
			value = VariantUtils.CreateFrom(in field18006_a);
			return true;
		}
		if (name == Type2232_D.field18489_al)
		{
			value = VariantUtils.CreateFrom(in field18007_a);
			return true;
		}
		if (name == Type2232_D.field18490_aM)
		{
			value = VariantUtils.CreateFrom(in field18008_A);
			return true;
		}
		if (name == Type2232_D.field18491_am)
		{
			value = VariantUtils.CreateFrom(in field18009_A);
			return true;
		}
		if (name == Type2232_D.field18492_aN)
		{
			value = VariantUtils.CreateFrom(in field18010_a);
			return true;
		}
		if (name == Type2232_D.field18493_an)
		{
			value = VariantUtils.CreateFrom(in field18012_a);
			return true;
		}
		if (name == Type2232_D.field18494_aO)
		{
			value = VariantUtils.CreateFrom(in field18016_H);
			return true;
		}
		if (name == Type2232_D.field18495_ao)
		{
			value = VariantUtils.CreateFrom(in field18017_A);
			return true;
		}
		if (name == Type2232_D.field18496_aP)
		{
			value = VariantUtils.CreateFrom(in field18018_a);
			return true;
		}
		if (name == Type2232_D.field18497_ap)
		{
			value = VariantUtils.CreateFrom(in field18019_h);
			return true;
		}
		if (name == Type2232_D.field18498_aQ)
		{
			value = VariantUtils.CreateFrom(in field18020_I);
			return true;
		}
		if (name == Type2232_D.field18499_aq)
		{
			value = VariantUtils.CreateFrom(in field18021_a);
			return true;
		}
		if (name == Type2232_D.field18500_aR)
		{
			value = VariantUtils.CreateFrom(in field18024_i);
			return true;
		}
		if (name == Type2232_D.field18501_ar)
		{
			value = VariantUtils.CreateFrom(in field18025_J);
			return true;
		}
		if (name == Type2232_D.field18502_aS)
		{
			value = VariantUtils.CreateFrom(in field18026_j);
			return true;
		}
		if (name == Type2232_D.field18503_as)
		{
			value = VariantUtils.CreateFrom(in field18027_D);
			return true;
		}
		if (name == Type2232_D.field18504_aT)
		{
			value = VariantUtils.CreateFrom(in field18028_A);
			return true;
		}
		if (name == Type2232_D.field18505_at)
		{
			value = VariantUtils.CreateFrom(in field18029_a);
			return true;
		}
		if (name == Type2232_D.field18506_aU)
		{
			value = VariantUtils.CreateFrom(in field18036_A);
			return true;
		}
		if (name == Type2232_D.field18507_au)
		{
			value = VariantUtils.CreateFrom(in field18037_B);
			return true;
		}
		if (name == Type2232_D.field18508_aV)
		{
			value = VariantUtils.CreateFrom(in field18038_A);
			return true;
		}
		if (name == Type2232_D.field18509_av)
		{
			value = VariantUtils.CreateFrom(in field18039_K);
			return true;
		}
		if (name == Type2232_D.field18510_aW)
		{
			value = VariantUtils.CreateFrom(in field18045_B);
			return true;
		}
		if (name == Type2232_D.field18511_aw)
		{
			value = VariantUtils.CreateFrom(in field18050_b);
			return true;
		}
		if (name == Type2232_D.field18512_aX)
		{
			value = VariantUtils.CreateFrom(in field18051_a);
			return true;
		}
		if (name == Type2232_D.field18513_ax)
		{
			value = VariantUtils.CreateFrom(in field18052_a);
			return true;
		}
		if (name == Type2232_D.field18514_aY)
		{
			value = VariantUtils.CreateFrom(in field18063_k);
			return true;
		}
		if (name == Type2232_D.field18515_ay)
		{
			value = VariantUtils.CreateFrom(in field18064_L);
			return true;
		}
		if (name == Type2232_D.field18516_aZ)
		{
			value = VariantUtils.CreateFrom(in field18065_l);
			return true;
		}
		if (name == Type2232_D.field18517_az)
		{
			value = VariantUtils.CreateFrom(in field18066_M);
			return true;
		}
		if (name == Type2232_D.field18518_BA)
		{
			value = VariantUtils.CreateFrom(in field18068_m);
			return true;
		}
		if (name == Type2232_D.field18519_Ba)
		{
			value = VariantUtils.CreateFrom(in field18070_A);
			return true;
		}
		if (name == Type2232_D.field18520_BB)
		{
			value = VariantUtils.CreateFrom(in field18071_A);
			return true;
		}
		if (name == Type2232_D.field18521_Bb)
		{
			value = VariantUtils.CreateFrom(in field18072_a);
			return true;
		}
		if (name == Type2232_D.field18522_BC)
		{
			value = VariantUtils.CreateFrom(in field18073_B);
			return true;
		}
		if (name == Type2232_D.field18523_Bc)
		{
			value = VariantUtils.CreateFrom(in field18074_A);
			return true;
		}
		if (name == Type2232_D.field18524_BD)
		{
			value = VariantUtils.CreateFrom(in field18075_B);
			return true;
		}
		if (name == Type2232_D.field18525_Bd)
		{
			value = VariantUtils.CreateFrom(in field18079_M);
			return true;
		}
		if (name == Type2232_D.field18526_BE)
		{
			value = VariantUtils.CreateFrom(in field18081_C);
			return true;
		}
		if (name == Type2232_D.field18527_Be)
		{
			value = VariantUtils.CreateFrom(in field18082_N);
			return true;
		}
		if (name == Type2232_D.field18528_BF)
		{
			value = VariantUtils.CreateFrom(in field18083_n);
			return true;
		}
		if (name == Type2232_D.field18529_Bf)
		{
			value = VariantUtils.CreateFrom(in field18084_O);
			return true;
		}
		if (name == Type2232_D.field18530_BG)
		{
			value = VariantUtils.CreateFrom(in field18085_m);
			return true;
		}
		if (name == Type2232_D.field18531_Bg)
		{
			value = VariantUtils.CreateFrom(in field18086_N);
			return true;
		}
		if (name == Type2232_D.field18532_BH)
		{
			value = VariantUtils.CreateFrom(in field18087_n);
			return true;
		}
		if (name == Type2232_D.field18533_Bh)
		{
			value = VariantUtils.CreateFrom(in field18097_C);
			return true;
		}
		if (name == Type2232_D.field18534_BI)
		{
			value = VariantUtils.CreateFrom(in field18098_c);
			return true;
		}
		if (name == Type2232_D.field18535_Bi)
		{
			value = VariantUtils.CreateFrom(in field18099_D);
			return true;
		}
		if (name == Type2232_D.field18536_BJ)
		{
			value = VariantUtils.CreateFrom(in field18100_o);
			return true;
		}
		if (name == Type2232_D.field18537_Bj)
		{
			value = VariantUtils.CreateFrom(in field18101_P);
			return true;
		}
		if (name == Type2232_D.field18538_BK)
		{
			value = VariantUtils.CreateFrom(in field18102_A);
			return true;
		}
		if (name == Type2232_D.field18539_Bk)
		{
			value = VariantUtils.CreateFrom(in field18103_G);
			return true;
		}
		if (name == Type2232_D.field18540_BL)
		{
			value = VariantUtils.CreateFrom(in field18118_d);
			return true;
		}
		if (name == Type2232_D.field18541_Bl)
		{
			value = VariantUtils.CreateFrom(in field18119_E);
			return true;
		}
		if (name == Type2232_D.field18542_BM)
		{
			value = VariantUtils.CreateFrom(in field18120_e);
			return true;
		}
		if (name == Type2232_D.field18543_Bm)
		{
			value = VariantUtils.CreateFrom(in field18121_F);
			return true;
		}
		if (name == Type2232_D.field18544_BN)
		{
			value = VariantUtils.CreateFrom(in field18122_f);
			return true;
		}
		if (name == Type2232_D.field18545_Bn)
		{
			value = VariantUtils.CreateFrom(in field18123_G);
			return true;
		}
		if (name == Type2232_D.field18546_BO)
		{
			value = VariantUtils.CreateFrom(in field18124_g);
			return true;
		}
		if (name == Type2232_D.field18547_Bo)
		{
			value = VariantUtils.CreateFrom(in field18125_H);
			return true;
		}
		if (name == Type2232_D.field18548_BP)
		{
			value = VariantUtils.CreateFrom(in field18126_A);
			return true;
		}
		if (name == Type2232_D.field18549_Bp)
		{
			value = VariantUtils.CreateFrom(in field18127_a);
			return true;
		}
		if (name == Type2232_D.field18550_BQ)
		{
			value = VariantUtils.CreateFrom(in field18128_B);
			return true;
		}
		if (name == Type2232_D.field18551_Bq)
		{
			value = VariantUtils.CreateFrom(in field18129_b);
			return true;
		}
		if (name == Type2232_D.field18552_BR)
		{
			value = VariantUtils.CreateFrom(in field18130_H);
			return true;
		}
		if (name == Type2232_D.field18553_Br)
		{
			value = VariantUtils.CreateFrom(in field18131_s);
			return true;
		}
		if (name == Type2232_D.field18554_BS)
		{
			value = VariantUtils.CreateFrom(in field18132_T);
			return true;
		}
		if (name == Type2232_D.field18555_Bs)
		{
			value = VariantUtils.CreateFrom(in field18133_t);
			return true;
		}
		if (name == Type2232_D.field18556_BT)
		{
			value = VariantUtils.CreateFrom(in field18134_U);
			return true;
		}
		if (name == Type2232_D.field18557_Bt)
		{
			value = VariantUtils.CreateFrom(in field18135_C);
			return true;
		}
		if (name == Type2232_D.field18558_BU)
		{
			value = VariantUtils.CreateFrom(in field18136_c);
			return true;
		}
		if (name == Type2232_D.field18559_Bu)
		{
			value = VariantUtils.CreateFrom(in field18137_D);
			return true;
		}
		if (name == Type2232_D.field18560_BV)
		{
			value = VariantUtils.CreateFrom(in field18138_u);
			return true;
		}
		if (name == Type2232_D.field18561_Bv)
		{
			value = VariantUtils.CreateFrom(in field18139_Q);
			return true;
		}
		if (name == Type2232_D.field18562_BW)
		{
			value = VariantUtils.CreateFrom(in field18140_q);
			return true;
		}
		if (name == Type2232_D.field18563_Bw)
		{
			value = VariantUtils.CreateFrom(in field18141_V);
			return true;
		}
		if (name == Type2232_D.field18564_BX)
		{
			value = VariantUtils.CreateFrom(in field18142_v);
			return true;
		}
		if (name == Type2232_D.field18565_Bx)
		{
			value = VariantUtils.CreateFrom(in field18143_d);
			return true;
		}
		if (name == Type2232_D.field18566_BY)
		{
			GodotObject[] array = field18145_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type2232_D.field18567_By)
		{
			value = VariantUtils.CreateFrom(in field18146_b);
			return true;
		}
		if (name == Type2232_D.field18568_BZ)
		{
			value = VariantUtils.CreateFrom(in field18147_R);
			return true;
		}
		if (name == Type2232_D.field18569_Bz)
		{
			value = VariantUtils.CreateFrom(in field18149_r);
			return true;
		}
		if (name == Type2232_D.field18570_bA)
		{
			value = VariantUtils.CreateFrom(in field18152_E);
			return true;
		}
		if (name == Type2232_D.field18571_ba)
		{
			value = VariantUtils.CreateFrom(in field18153_e);
			return true;
		}
		if (name == Type2232_D.field18572_bB)
		{
			value = VariantUtils.CreateFrom(in field18154_B);
			return true;
		}
		if (name == Type2232_D.field18573_bb)
		{
			value = VariantUtils.CreateFrom(in field18155_b);
			return true;
		}
		if (name == Type2232_D.field18574_bC)
		{
			value = VariantUtils.CreateFrom(in field18156_C);
			return true;
		}
		if (name == Type2232_D.field18575_bc)
		{
			value = VariantUtils.CreateFrom(in field18157_S);
			return true;
		}
		if (name == Type2232_D.field18576_bD)
		{
			value = VariantUtils.CreateFrom(in field18159_s);
			return true;
		}
		if (name == Type2232_D.field18577_bd)
		{
			value = VariantUtils.CreateFrom(in field18160_d);
			return true;
		}
		if (name == Type2232_D.field18578_bE)
		{
			value = VariantUtils.CreateFrom(in field18164_B);
			return true;
		}
		if (name == Type2232_D.field18579_be)
		{
			value = VariantUtils.CreateFrom(in field18165_B);
			return true;
		}
		if (name == Type2232_D.field18580_bF)
		{
			value = VariantUtils.CreateFrom(in field18173_y);
			return true;
		}
		if (name == Type2232_D.field18581_bf)
		{
			value = VariantUtils.CreateFrom(in field18174_Z);
			return true;
		}
		if (name == Type2232_D.field18582_bG)
		{
			value = VariantUtils.CreateFrom(in field18175_z);
			return true;
		}
		if (name == Type2232_D.field18583_bg)
		{
			value = VariantUtils.CreateFrom(in field18176_aA);
			return true;
		}
		if (name == Type2232_D.field18584_bH)
		{
			value = VariantUtils.CreateFrom(in field18177_aa);
			return true;
		}
		if (name == Type2232_D.field18585_bh)
		{
			value = VariantUtils.CreateFrom(in field18178_T);
			return true;
		}
		if (name == Type2232_D.field18586_bI)
		{
			value = VariantUtils.CreateFrom(in field18179_E);
			return true;
		}
		if (name == Type2232_D.field18587_bi)
		{
			value = VariantUtils.CreateFrom(in field18180_e);
			return true;
		}
		if (name == Type2232_D.field18588_bJ)
		{
			value = VariantUtils.CreateFrom(in field18181_F);
			return true;
		}
		if (name == Type2232_D.field18589_bj)
		{
			value = VariantUtils.CreateFrom(in field18182_h);
			return true;
		}
		if (name == Type2232_D.field18590_bK)
		{
			value = VariantUtils.CreateFrom(in field18183_B);
			return true;
		}
		if (name == Type2232_D.field18591_bk)
		{
			value = VariantUtils.CreateFrom(in field18184_b);
			return true;
		}
		if (name == Type2232_D.field18592_bL)
		{
			value = VariantUtils.CreateFrom(in field18185_C);
			return true;
		}
		if (name == Type2232_D.field18593_bl)
		{
			value = VariantUtils.CreateFrom(in field18186_c);
			return true;
		}
		if (name == Type2232_D.field18594_bM)
		{
			value = VariantUtils.CreateFrom(in field18187_D);
			return true;
		}
		if (name == Type2232_D.field18595_bm)
		{
			value = VariantUtils.CreateFrom(in field18188_d);
			return true;
		}
		if (name == Type2232_D.field18596_bN)
		{
			value = VariantUtils.CreateFrom(in field18189_B);
			return true;
		}
		if (name == Type2232_D.field18597_bn)
		{
			value = VariantUtils.CreateFrom(in field18190_I);
			return true;
		}
		if (name == Type2232_D.field18598_bO)
		{
			value = VariantUtils.CreateFrom(in field18191_i);
			return true;
		}
		if (name == Type2232_D.field18599_bo)
		{
			value = VariantUtils.CreateFrom(in field18192_i);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18458_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18459_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18460_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18461_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18462_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18463_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18464_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18465_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18466_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18467_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18468_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18469_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2232_D.field18470_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18471_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type2232_D.field18472_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18473_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18474_aE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18475_ae, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18476_aF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18414_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18415_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18416_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18477_af, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18478_aG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18417_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18418_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18419_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18420_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18421_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18422_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18423_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2232_D.field18424_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18425_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18426_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18427_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18428_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18429_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18479_ag, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18480_aH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18481_ah, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18482_aI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18483_ai, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18484_aJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18485_aj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18486_aK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18487_ak, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18488_aL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18489_al, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18490_aM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18491_am, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18492_aN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18493_an, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18430_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18494_aO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18495_ao, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2232_D.field18496_aP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18497_ap, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18498_aQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18499_aq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18500_aR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18501_ar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18502_aS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18503_as, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2232_D.field18504_aT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18505_at, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18431_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18432_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18506_aU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2232_D.field18507_au, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Aabb, Type2232_D.field18508_aV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18509_av, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18433_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18434_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18435_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18510_aW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18436_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18511_aw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18512_aX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Aabb, Type2232_D.field18513_ax, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18437_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18438_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18439_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18514_aY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18515_ay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18516_aZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18517_az, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18440_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18441_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18518_BA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18442_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18443_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18519_Ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18520_BB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18521_Bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18522_BC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18523_Bc, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18524_BD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18525_Bd, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18526_BE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18527_Be, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18528_BF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18529_Bf, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18530_BG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18531_Bg, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18532_BH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18444_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18533_Bh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18534_BI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18535_Bi, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18536_BJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18537_Bj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18538_BK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18539_Bk, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18445_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18446_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18447_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2232_D.field18448_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18449_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18450_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18451_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18540_BL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18541_Bl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18542_BM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18543_Bm, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18544_BN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18545_Bn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18546_BO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18547_Bo, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, Type2232_D.field18548_BP, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, Type2232_D.field18549_Bp, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, Type2232_D.field18550_BQ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, Type2232_D.field18551_Bq, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18552_BR, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18553_Br, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18554_BS, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18555_Bs, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18556_BT, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18557_Bt, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18558_BU, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18559_Bu, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18560_BV, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18561_Bv, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18562_BW, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18563_Bw, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18564_BX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18565_Bx, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type2232_D.field18566_BY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18567_By, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18568_BZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18569_Bz, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18570_bA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2232_D.field18571_ba, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2232_D.field18572_bB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2232_D.field18573_bb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2232_D.field18574_bC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18575_bc, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18576_bD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18577_bd, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18578_bE, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Aabb, Type2232_D.field18579_be, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18452_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18453_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18580_bF, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18581_bf, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18582_bG, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18583_bg, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18584_bH, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18585_bh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18586_bI, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18587_bi, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18588_bJ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18589_bj, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18590_bK, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18591_bk, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18592_bL, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18593_bl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18594_bM, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18595_bm, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18596_bN, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18597_bn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2232_D.field18598_bO, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type2232_D.field18599_bo, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18454_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18455_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2232_D.field18456_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2232_D.field18457_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2232_D.field18418_C, Variant.From<Camera3D>(Camera));
		P_0.AddProperty(Type2232_D.field18419_c, Variant.From<ActorManager>(Actors));
		P_0.AddProperty(Type2232_D.field18420_D, Variant.From<bool>(InputEnabled));
		P_0.AddProperty(Type2232_D.field18421_d, Variant.From<bool>(Active));
		P_0.AddProperty(Type2232_D.field18434_K, Variant.From<int>(CollectorRack));
		P_0.AddProperty(Type2232_D.field18435_k, Variant.From<Vector3>(CollectorStand));
		P_0.AddProperty(Type2232_D.field18443_o, Variant.From<int>(ClickedRack));
		P_0.AddProperty(Type2232_D.field18449_r, Variant.From<float>(CreatorPlaqueTextWidth));
		P_0.AddProperty(Type2232_D.field18451_s, Variant.From<bool>(PlaqueRevealing));
		P_0.AddProperty(Type2232_D.field18458_W, Variant.From(in field17954_A));
		P_0.AddProperty(Type2232_D.field18459_w, Variant.From(in field17955_a));
		P_0.AddProperty(Type2232_D.field18460_X, Variant.From(in field17956_B));
		P_0.AddProperty(Type2232_D.field18461_x, Variant.From(in field17957_d));
		P_0.AddProperty(Type2232_D.field18462_Y, Variant.From(in field17958_E));
		P_0.AddProperty(Type2232_D.field18463_y, Variant.From(in field17959_e));
		P_0.AddProperty(Type2232_D.field18464_Z, Variant.From(in field17960_F));
		P_0.AddProperty(Type2232_D.field18465_z, Variant.From(in field17961_f));
		P_0.AddProperty(Type2232_D.field18466_aA, Variant.From(in field17962_A));
		P_0.AddProperty(Type2232_D.field18467_aa, Variant.From(in field17963_b));
		P_0.AddProperty(Type2232_D.field18468_aB, Variant.From(in field17964_C));
		P_0.AddProperty(Type2232_D.field18469_ab, Variant.From(in field17965_c));
		P_0.AddProperty(Type2232_D.field18470_aC, Variant.From(in field17966_A));
		P_0.AddProperty(Type2232_D.field18471_ac, Variant.From(in field17967_G));
		P_0.AddProperty(Type2232_D.field18472_aD, Variant.From(in field17968_A));
		P_0.AddProperty(Type2232_D.field18473_ad, Variant.From(in field17969_a));
		P_0.AddProperty(Type2232_D.field18474_aE, Variant.From(in field17970_A));
		P_0.AddProperty(Type2232_D.field18475_ae, Variant.From(in field17971_B));
		P_0.AddProperty(Type2232_D.field18476_aF, Variant.From(in field17972_b));
		P_0.AddProperty(Type2232_D.field18477_af, Variant.From(in field17974_A));
		P_0.AddProperty(Type2232_D.field18478_aG, Variant.From(in field17975_C));
		P_0.AddProperty(Type2232_D.field18479_ag, Variant.From(in field17984_e));
		P_0.AddProperty(Type2232_D.field18480_aH, Variant.From(in field17985_F));
		P_0.AddProperty(Type2232_D.field18481_ah, Variant.From(in field17986_A));
		P_0.AddProperty(Type2232_D.field18482_aI, Variant.From(in field17987_A));
		P_0.AddProperty(Type2232_D.field18483_ai, Variant.From(in field17996_A));
		P_0.AddProperty(Type2232_D.field18484_aJ, Variant.From(in field17997_J));
		P_0.AddProperty(Type2232_D.field18485_aj, Variant.From(in field17998_f));
		P_0.AddProperty(Type2232_D.field18486_aK, Variant.From(in field17999_G));
		P_0.AddProperty(Type2232_D.field18487_ak, Variant.From(in field18005_A));
		P_0.AddProperty(Type2232_D.field18488_aL, Variant.From(in field18006_a));
		P_0.AddProperty(Type2232_D.field18489_al, Variant.From(in field18007_a));
		P_0.AddProperty(Type2232_D.field18490_aM, Variant.From(in field18008_A));
		P_0.AddProperty(Type2232_D.field18491_am, Variant.From(in field18009_A));
		P_0.AddProperty(Type2232_D.field18492_aN, Variant.From(in field18010_a));
		P_0.AddProperty(Type2232_D.field18493_an, Variant.From(in field18012_a));
		P_0.AddProperty(Type2232_D.field18494_aO, Variant.From(in field18016_H));
		P_0.AddProperty(Type2232_D.field18495_ao, Variant.From(in field18017_A));
		P_0.AddProperty(Type2232_D.field18496_aP, Variant.From(in field18018_a));
		P_0.AddProperty(Type2232_D.field18497_ap, Variant.From(in field18019_h));
		P_0.AddProperty(Type2232_D.field18498_aQ, Variant.From(in field18020_I));
		P_0.AddProperty(Type2232_D.field18499_aq, Variant.From(in field18021_a));
		P_0.AddProperty(Type2232_D.field18500_aR, Variant.From(in field18024_i));
		P_0.AddProperty(Type2232_D.field18501_ar, Variant.From(in field18025_J));
		P_0.AddProperty(Type2232_D.field18502_aS, Variant.From(in field18026_j));
		P_0.AddProperty(Type2232_D.field18503_as, Variant.From(in field18027_D));
		P_0.AddProperty(Type2232_D.field18504_aT, Variant.From(in field18028_A));
		P_0.AddProperty(Type2232_D.field18505_at, Variant.From(in field18029_a));
		P_0.AddProperty(Type2232_D.field18506_aU, Variant.From(in field18036_A));
		P_0.AddProperty(Type2232_D.field18507_au, Variant.From(in field18037_B));
		P_0.AddProperty(Type2232_D.field18508_aV, Variant.From(in field18038_A));
		P_0.AddProperty(Type2232_D.field18509_av, Variant.From(in field18039_K));
		P_0.AddProperty(Type2232_D.field18510_aW, Variant.From(in field18045_B));
		P_0.AddProperty(Type2232_D.field18511_aw, Variant.From(in field18050_b));
		P_0.AddProperty(Type2232_D.field18512_aX, Variant.From(in field18051_a));
		P_0.AddProperty(Type2232_D.field18513_ax, Variant.From(in field18052_a));
		P_0.AddProperty(Type2232_D.field18514_aY, Variant.From(in field18063_k));
		P_0.AddProperty(Type2232_D.field18515_ay, Variant.From(in field18064_L));
		P_0.AddProperty(Type2232_D.field18516_aZ, Variant.From(in field18065_l));
		P_0.AddProperty(Type2232_D.field18517_az, Variant.From(in field18066_M));
		P_0.AddProperty(Type2232_D.field18518_BA, Variant.From(in field18068_m));
		P_0.AddProperty(Type2232_D.field18519_Ba, Variant.From(in field18070_A));
		P_0.AddProperty(Type2232_D.field18520_BB, Variant.From(in field18071_A));
		P_0.AddProperty(Type2232_D.field18521_Bb, Variant.From(in field18072_a));
		P_0.AddProperty(Type2232_D.field18522_BC, Variant.From(in field18073_B));
		P_0.AddProperty(Type2232_D.field18523_Bc, Variant.From(in field18074_A));
		P_0.AddProperty(Type2232_D.field18524_BD, Variant.From(in field18075_B));
		P_0.AddProperty(Type2232_D.field18525_Bd, Variant.From(in field18079_M));
		P_0.AddProperty(Type2232_D.field18526_BE, Variant.From(in field18081_C));
		P_0.AddProperty(Type2232_D.field18527_Be, Variant.From(in field18082_N));
		P_0.AddProperty(Type2232_D.field18528_BF, Variant.From(in field18083_n));
		P_0.AddProperty(Type2232_D.field18529_Bf, Variant.From(in field18084_O));
		P_0.AddProperty(Type2232_D.field18530_BG, Variant.From(in field18085_m));
		P_0.AddProperty(Type2232_D.field18531_Bg, Variant.From(in field18086_N));
		P_0.AddProperty(Type2232_D.field18532_BH, Variant.From(in field18087_n));
		P_0.AddProperty(Type2232_D.field18533_Bh, Variant.From(in field18097_C));
		P_0.AddProperty(Type2232_D.field18534_BI, Variant.From(in field18098_c));
		P_0.AddProperty(Type2232_D.field18535_Bi, Variant.From(in field18099_D));
		P_0.AddProperty(Type2232_D.field18536_BJ, Variant.From(in field18100_o));
		P_0.AddProperty(Type2232_D.field18537_Bj, Variant.From(in field18101_P));
		P_0.AddProperty(Type2232_D.field18538_BK, Variant.From(in field18102_A));
		P_0.AddProperty(Type2232_D.field18539_Bk, Variant.From(in field18103_G));
		P_0.AddProperty(Type2232_D.field18540_BL, Variant.From(in field18118_d));
		P_0.AddProperty(Type2232_D.field18541_Bl, Variant.From(in field18119_E));
		P_0.AddProperty(Type2232_D.field18542_BM, Variant.From(in field18120_e));
		P_0.AddProperty(Type2232_D.field18543_Bm, Variant.From(in field18121_F));
		P_0.AddProperty(Type2232_D.field18544_BN, Variant.From(in field18122_f));
		P_0.AddProperty(Type2232_D.field18545_Bn, Variant.From(in field18123_G));
		P_0.AddProperty(Type2232_D.field18546_BO, Variant.From(in field18124_g));
		P_0.AddProperty(Type2232_D.field18547_Bo, Variant.From(in field18125_H));
		P_0.AddProperty(Type2232_D.field18548_BP, Variant.From(in field18126_A));
		P_0.AddProperty(Type2232_D.field18549_Bp, Variant.From(in field18127_a));
		P_0.AddProperty(Type2232_D.field18550_BQ, Variant.From(in field18128_B));
		P_0.AddProperty(Type2232_D.field18551_Bq, Variant.From(in field18129_b));
		P_0.AddProperty(Type2232_D.field18552_BR, Variant.From(in field18130_H));
		P_0.AddProperty(Type2232_D.field18553_Br, Variant.From(in field18131_s));
		P_0.AddProperty(Type2232_D.field18554_BS, Variant.From(in field18132_T));
		P_0.AddProperty(Type2232_D.field18555_Bs, Variant.From(in field18133_t));
		P_0.AddProperty(Type2232_D.field18556_BT, Variant.From(in field18134_U));
		P_0.AddProperty(Type2232_D.field18557_Bt, Variant.From(in field18135_C));
		P_0.AddProperty(Type2232_D.field18558_BU, Variant.From(in field18136_c));
		P_0.AddProperty(Type2232_D.field18559_Bu, Variant.From(in field18137_D));
		P_0.AddProperty(Type2232_D.field18560_BV, Variant.From(in field18138_u));
		P_0.AddProperty(Type2232_D.field18561_Bv, Variant.From(in field18139_Q));
		P_0.AddProperty(Type2232_D.field18562_BW, Variant.From(in field18140_q));
		P_0.AddProperty(Type2232_D.field18563_Bw, Variant.From(in field18141_V));
		P_0.AddProperty(Type2232_D.field18564_BX, Variant.From(in field18142_v));
		P_0.AddProperty(Type2232_D.field18565_Bx, Variant.From(in field18143_d));
		StringName field18566_BY = Type2232_D.field18566_BY;
		GodotObject[] array = field18145_A;
		P_0.AddProperty(field18566_BY, Variant.CreateFrom(array));
		P_0.AddProperty(Type2232_D.field18567_By, Variant.From(in field18146_b));
		P_0.AddProperty(Type2232_D.field18568_BZ, Variant.From(in field18147_R));
		P_0.AddProperty(Type2232_D.field18569_Bz, Variant.From(in field18149_r));
		P_0.AddProperty(Type2232_D.field18570_bA, Variant.From(in field18152_E));
		P_0.AddProperty(Type2232_D.field18571_ba, Variant.From(in field18153_e));
		P_0.AddProperty(Type2232_D.field18572_bB, Variant.From(in field18154_B));
		P_0.AddProperty(Type2232_D.field18573_bb, Variant.From(in field18155_b));
		P_0.AddProperty(Type2232_D.field18574_bC, Variant.From(in field18156_C));
		P_0.AddProperty(Type2232_D.field18575_bc, Variant.From(in field18157_S));
		P_0.AddProperty(Type2232_D.field18576_bD, Variant.From(in field18159_s));
		P_0.AddProperty(Type2232_D.field18577_bd, Variant.From(in field18160_d));
		P_0.AddProperty(Type2232_D.field18578_bE, Variant.From(in field18164_B));
		P_0.AddProperty(Type2232_D.field18579_be, Variant.From(in field18165_B));
		P_0.AddProperty(Type2232_D.field18580_bF, Variant.From(in field18173_y));
		P_0.AddProperty(Type2232_D.field18581_bf, Variant.From(in field18174_Z));
		P_0.AddProperty(Type2232_D.field18582_bG, Variant.From(in field18175_z));
		P_0.AddProperty(Type2232_D.field18583_bg, Variant.From(in field18176_aA));
		P_0.AddProperty(Type2232_D.field18584_bH, Variant.From(in field18177_aa));
		P_0.AddProperty(Type2232_D.field18585_bh, Variant.From(in field18178_T));
		P_0.AddProperty(Type2232_D.field18586_bI, Variant.From(in field18179_E));
		P_0.AddProperty(Type2232_D.field18587_bi, Variant.From(in field18180_e));
		P_0.AddProperty(Type2232_D.field18588_bJ, Variant.From(in field18181_F));
		P_0.AddProperty(Type2232_D.field18589_bj, Variant.From(in field18182_h));
		P_0.AddProperty(Type2232_D.field18590_bK, Variant.From(in field18183_B));
		P_0.AddProperty(Type2232_D.field18591_bk, Variant.From(in field18184_b));
		P_0.AddProperty(Type2232_D.field18592_bL, Variant.From(in field18185_C));
		P_0.AddProperty(Type2232_D.field18593_bl, Variant.From(in field18186_c));
		P_0.AddProperty(Type2232_D.field18594_bM, Variant.From(in field18187_D));
		P_0.AddProperty(Type2232_D.field18595_bm, Variant.From(in field18188_d));
		P_0.AddProperty(Type2232_D.field18596_bN, Variant.From(in field18189_B));
		P_0.AddProperty(Type2232_D.field18597_bn, Variant.From(in field18190_I));
		P_0.AddProperty(Type2232_D.field18598_bO, Variant.From(in field18191_i));
		P_0.AddProperty(Type2232_D.field18599_bo, Variant.From(in field18192_i));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2232_D.field18418_C, out var value))
		{
			Camera = value.As<Camera3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18419_c, out var value2))
		{
			Actors = value2.As<ActorManager>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18420_D, out var value3))
		{
			InputEnabled = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18421_d, out var value4))
		{
			Active = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18434_K, out var value5))
		{
			CollectorRack = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18435_k, out var value6))
		{
			CollectorStand = value6.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18443_o, out var value7))
		{
			ClickedRack = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18449_r, out var value8))
		{
			CreatorPlaqueTextWidth = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18451_s, out var value9))
		{
			PlaqueRevealing = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18458_W, out var value10))
		{
			field17954_A = value10.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18459_w, out var value11))
		{
			field17955_a = value11.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18460_X, out var value12))
		{
			field17956_B = value12.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18461_x, out var value13))
		{
			field17957_d = value13.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18462_Y, out var value14))
		{
			field17958_E = value14.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18463_y, out var value15))
		{
			field17959_e = value15.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18464_Z, out var value16))
		{
			field17960_F = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18465_z, out var value17))
		{
			field17961_f = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18466_aA, out var value18))
		{
			field17962_A = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18467_aa, out var value19))
		{
			field17963_b = value19.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18468_aB, out var value20))
		{
			field17964_C = value20.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18469_ab, out var value21))
		{
			field17965_c = value21.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18470_aC, out var value22))
		{
			field17966_A = value22.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18471_ac, out var value23))
		{
			field17967_G = value23.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18472_aD, out var value24))
		{
			field17968_A = value24.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18473_ad, out var value25))
		{
			field17969_a = value25.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18474_aE, out var value26))
		{
			field17970_A = value26.As<MouseButton>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18475_ae, out var value27))
		{
			field17971_B = value27.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18476_aF, out var value28))
		{
			field17972_b = value28.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18477_af, out var value29))
		{
			field17974_A = value29.As<ulong>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18478_aG, out var value30))
		{
			field17975_C = value30.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18479_ag, out var value31))
		{
			field17984_e = value31.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18480_aH, out var value32))
		{
			field17985_F = value32.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18481_ah, out var value33))
		{
			field17986_A = value33.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18482_aI, out var value34))
		{
			field17987_A = value34.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18483_ai, out var value35))
		{
			field17996_A = value35.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18484_aJ, out var value36))
		{
			field17997_J = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18485_aj, out var value37))
		{
			field17998_f = value37.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18486_aK, out var value38))
		{
			field17999_G = value38.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18487_ak, out var value39))
		{
			field18005_A = value39.As<GpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18488_aL, out var value40))
		{
			field18006_a = value40.As<GpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18489_al, out var value41))
		{
			field18007_a = value41.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18490_aM, out var value42))
		{
			field18008_A = value42.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18491_am, out var value43))
		{
			field18009_A = value43.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18492_aN, out var value44))
		{
			field18010_a = value44.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18493_an, out var value45))
		{
			field18012_a = value45.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18494_aO, out var value46))
		{
			field18016_H = value46.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18495_ao, out var value47))
		{
			field18017_A = value47.As<Type2244_I>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18496_aP, out var value48))
		{
			field18018_a = value48.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18497_ap, out var value49))
		{
			field18019_h = value49.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18498_aQ, out var value50))
		{
			field18020_I = value50.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18499_aq, out var value51))
		{
			field18021_a = value51.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18500_aR, out var value52))
		{
			field18024_i = value52.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18501_ar, out var value53))
		{
			field18025_J = value53.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18502_aS, out var value54))
		{
			field18026_j = value54.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18503_as, out var value55))
		{
			field18027_D = value55.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18504_aT, out var value56))
		{
			field18028_A = value56.As<string>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18505_at, out var value57))
		{
			field18029_a = value57.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18506_aU, out var value58))
		{
			field18036_A = value58.As<Actor>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18507_au, out var value59))
		{
			field18037_B = value59.As<string>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18508_aV, out var value60))
		{
			field18038_A = value60.As<Aabb>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18509_av, out var value61))
		{
			field18039_K = value61.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18510_aW, out var value62))
		{
			field18045_B = value62.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18511_aw, out var value63))
		{
			field18050_b = value63.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18512_aX, out var value64))
		{
			field18051_a = value64.As<Actor>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18513_ax, out var value65))
		{
			field18052_a = value65.As<Aabb>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18514_aY, out var value66))
		{
			field18063_k = value66.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18515_ay, out var value67))
		{
			field18064_L = value67.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18516_aZ, out var value68))
		{
			field18065_l = value68.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18517_az, out var value69))
		{
			field18066_M = value69.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18518_BA, out var value70))
		{
			field18068_m = value70.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18519_Ba, out var value71))
		{
			field18070_A = value71.As<Godot.Environment>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18520_BB, out var value72))
		{
			field18071_A = value72.As<DirectionalLight3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18521_Bb, out var value73))
		{
			field18072_a = value73.As<DirectionalLight3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18522_BC, out var value74))
		{
			field18073_B = value74.As<DirectionalLight3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18523_Bc, out var value75))
		{
			field18074_A = value75.As<CanvasLayer>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18524_BD, out var value76))
		{
			field18075_B = value76.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18525_Bd, out var value77))
		{
			field18079_M = value77.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18526_BE, out var value78))
		{
			field18081_C = value78.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18527_Be, out var value79))
		{
			field18082_N = value79.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18528_BF, out var value80))
		{
			field18083_n = value80.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18529_Bf, out var value81))
		{
			field18084_O = value81.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18530_BG, out var value82))
		{
			field18085_m = value82.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18531_Bg, out var value83))
		{
			field18086_N = value83.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18532_BH, out var value84))
		{
			field18087_n = value84.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18533_Bh, out var value85))
		{
			field18097_C = value85.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18534_BI, out var value86))
		{
			field18098_c = value86.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18535_Bi, out var value87))
		{
			field18099_D = value87.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18536_BJ, out var value88))
		{
			field18100_o = value88.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18537_Bj, out var value89))
		{
			field18101_P = value89.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18538_BK, out var value90))
		{
			field18102_A = value90.As<Label3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18539_Bk, out var value91))
		{
			field18103_G = value91.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18540_BL, out var value92))
		{
			field18118_d = value92.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18541_Bl, out var value93))
		{
			field18119_E = value93.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18542_BM, out var value94))
		{
			field18120_e = value94.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18543_Bm, out var value95))
		{
			field18121_F = value95.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18544_BN, out var value96))
		{
			field18122_f = value96.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18545_Bn, out var value97))
		{
			field18123_G = value97.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18546_BO, out var value98))
		{
			field18124_g = value98.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18547_Bo, out var value99))
		{
			field18125_H = value99.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18548_BP, out var value100))
		{
			field18126_A = value100.As<Basis>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18549_Bp, out var value101))
		{
			field18127_a = value101.As<Basis>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18550_BQ, out var value102))
		{
			field18128_B = value102.As<Basis>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18551_Bq, out var value103))
		{
			field18129_b = value103.As<Basis>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18552_BR, out var value104))
		{
			field18130_H = value104.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18553_Br, out var value105))
		{
			field18131_s = value105.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18554_BS, out var value106))
		{
			field18132_T = value106.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18555_Bs, out var value107))
		{
			field18133_t = value107.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18556_BT, out var value108))
		{
			field18134_U = value108.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18557_Bt, out var value109))
		{
			field18135_C = value109.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18558_BU, out var value110))
		{
			field18136_c = value110.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18559_Bu, out var value111))
		{
			field18137_D = value111.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18560_BV, out var value112))
		{
			field18138_u = value112.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18561_Bv, out var value113))
		{
			field18139_Q = value113.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18562_BW, out var value114))
		{
			field18140_q = value114.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18563_Bw, out var value115))
		{
			field18141_V = value115.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18564_BX, out var value116))
		{
			field18142_v = value116.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18565_Bx, out var value117))
		{
			field18143_d = value117.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18566_BY, out var value118))
		{
			field18145_A = value118.AsGodotObjectArray<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18567_By, out var value119))
		{
			field18146_b = value119.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18568_BZ, out var value120))
		{
			field18147_R = value120.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18569_Bz, out var value121))
		{
			field18149_r = value121.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18570_bA, out var value122))
		{
			field18152_E = value122.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18571_ba, out var value123))
		{
			field18153_e = value123.As<int>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18572_bB, out var value124))
		{
			field18154_B = value124.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18573_bb, out var value125))
		{
			field18155_b = value125.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18574_bC, out var value126))
		{
			field18156_C = value126.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18575_bc, out var value127))
		{
			field18157_S = value127.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18576_bD, out var value128))
		{
			field18159_s = value128.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18577_bd, out var value129))
		{
			field18160_d = value129.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18578_bE, out var value130))
		{
			field18164_B = value130.As<Actor>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18579_be, out var value131))
		{
			field18165_B = value131.As<Aabb>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18580_bF, out var value132))
		{
			field18173_y = value132.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18581_bf, out var value133))
		{
			field18174_Z = value133.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18582_bG, out var value134))
		{
			field18175_z = value134.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18583_bg, out var value135))
		{
			field18176_aA = value135.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18584_bH, out var value136))
		{
			field18177_aa = value136.As<float>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18585_bh, out var value137))
		{
			field18178_T = value137.As<bool>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18586_bI, out var value138))
		{
			field18179_E = value138.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18587_bi, out var value139))
		{
			field18180_e = value139.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18588_bJ, out var value140))
		{
			field18181_F = value140.As<double>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18589_bj, out var value141))
		{
			field18182_h = value141.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18590_bK, out var value142))
		{
			field18183_B = value142.As<GpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18591_bk, out var value143))
		{
			field18184_b = value143.As<GpuParticles3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18592_bL, out var value144))
		{
			field18185_C = value144.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18593_bl, out var value145))
		{
			field18186_c = value145.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18594_bM, out var value146))
		{
			field18187_D = value146.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18595_bm, out var value147))
		{
			field18188_d = value147.As<ShaderMaterial>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18596_bN, out var value148))
		{
			field18189_B = value148.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18597_bn, out var value149))
		{
			field18190_I = value149.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18598_bO, out var value150))
		{
			field18191_i = value150.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type2232_D.field18599_bo, out var value151))
		{
			field18192_i = value151.As<Vector3>();
		}
	}

	[CompilerGenerated]
	internal static float Method18996_A(float P_0, float P_1, float P_2, float P_3)
	{
		float num = P_1 + P_3 * 0.3f;
		float num2 = P_2 - P_3 * 0.3f;
		if (num > num2)
		{
			return Mathf.Clamp(P_0, Mathf.Min(0f, (P_1 + P_2) * 0.5f), Mathf.Max(0f, (P_1 + P_2) * 0.5f));
		}
		return Mathf.Clamp(P_0, Mathf.Min(num, 0f), Mathf.Max(num2, 0f));
	}

	[CompilerGenerated]
	private static void Method18997_A(Vector3 P_0, Vector3 P_1, Color P_2, ref Type2235_e P_3)
	{
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = P_1 - P_0
			},
			Position = (P_0 + P_1) * 0.5f
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			AlbedoColor = P_2,
			Roughness = 0.9f
		};
		P_3.field18605_A.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private static void Method18998_A(Node P_0, Transform3D P_1, ref Type2236_F P_2)
	{
		if (P_0 is Node3D node3D && P_0 != P_2.field18606_A)
		{
			P_1 *= node3D.Transform;
		}
		if (P_0 is MeshInstance3D { Mesh: not null } meshInstance3D)
		{
			Aabb aabb = P_1 * meshInstance3D.Mesh.GetAabb();
			P_2.field18607_A = (P_2.field18608_A ? P_2.field18607_A.Merge(aabb) : aabb);
			P_2.field18608_A = true;
		}
		foreach (Node child in P_0.GetChildren())
		{
			Method18998_A(child, P_1, ref P_2);
		}
	}

	[CompilerGenerated]
	internal static bool Method18999_J(string P_0)
	{
		return Type841_x.Audio?.Method556_A("music", P_0, true) != null;
	}

	[CompilerGenerated]
	private static void Method19000_A(Rect2 P_0, float P_1, ref Type2239_g P_2)
	{
		Rect2 rect = P_0.Grow(0.2f + P_1);
		MeshInstance3D node = new MeshInstance3D
		{
			Mesh = new BoxMesh
			{
				Size = new Vector3(rect.Size.X, 0.3f, rect.Size.Y)
			},
			Position = new Vector3(rect.Position.X + rect.Size.X * 0.5f, 3.1f, rect.Position.Y + rect.Size.Y * 0.5f),
			CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly,
			Layers = 2u
		};
		P_2.field18612_A.AddChild(node, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private static float Method19001_A(string P_0, ref Type2240_H P_1)
	{
		return P_1.field18613_A.GetStringSize(P_0, HorizontalAlignment.Left, -1f, 64, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
	}

	[CompilerGenerated]
	private void Method19002_ac()
	{
		if (Active && Game != null)
		{
			Type841_x.Audio?.Method561_A("box_drop", -9f, 1f, 0.08f, 0.05f);
		}
	}
}
