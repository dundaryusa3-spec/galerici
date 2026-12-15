using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_B;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class Type992_T : JsonSerializerContext, IJsonTypeInfoResolver
{

	private JsonTypeInfo<bool>? field8782_A;

	private JsonTypeInfo<double>? field8783_A;

	private JsonTypeInfo<float>? field8784_A;

	private JsonTypeInfo<Type1212_d>? field8785_A;

	private JsonTypeInfo<Type1211_D>? field8786_A;

	private JsonTypeInfo<Type1214_e>? field8787_A;

	private JsonTypeInfo<Type1327_B>? field8788_A;

	private JsonTypeInfo<Type1300_R>? field8789_A;

	private JsonTypeInfo<Type1114_k>? field8790_A;

	private JsonTypeInfo<Type1269_h>? field8791_A;

	private JsonTypeInfo<Type862_z>? field8792_A;

	private JsonTypeInfo<Type866_B>? field8793_A;

	private JsonTypeInfo<Type1104_i>? field8794_A;

	private JsonTypeInfo<Type1105_J>? field8795_A;

	private JsonTypeInfo<Type867_b>? field8796_A;

	private JsonTypeInfo<Type1307_T>? field8797_A;

	private JsonTypeInfo<Type1293_o>? field8798_A;

	private JsonTypeInfo<Type1291_n>? field8799_A;

	private JsonTypeInfo<Type1292_O>? field8800_A;

	private JsonTypeInfo<Type1301_r>? field8801_A;

	private JsonTypeInfo<Type1120_M>? field8802_A;

	private JsonTypeInfo<Type1213_E>? field8803_A;

	private JsonTypeInfo<Type1296_Q>? field8804_A;

	private JsonTypeInfo<Type1311_V>? field8805_A;

	private JsonTypeInfo<Type1304_s>? field8806_A;

	private JsonTypeInfo<Type1310_u>? field8807_A;

	private JsonTypeInfo<Type1329_C>? field8808_A;

	private JsonTypeInfo<Type1316_w>? field8809_A;

	private JsonTypeInfo<Type1319_X>? field8810_A;

	private JsonTypeInfo<Type1320_x>? field8811_A;

	private JsonTypeInfo<Type865_a>? field8812_A;

	private JsonTypeInfo<Type1324_z>? field8813_A;

	private JsonTypeInfo<PriceTier>? field8814_A;

	private JsonTypeInfo<Type987_S>? field8815_A;

	private JsonTypeInfo<Type989_s>? field8816_A;

	private JsonTypeInfo<Type1308_t>? field8817_A;

	private JsonTypeInfo<Type1331_D>? field8818_A;

	private JsonTypeInfo<Type1039_U>? field8819_A;

	private JsonTypeInfo<Type1309_U>? field8820_A;

	private JsonTypeInfo<Type1190_y>? field8821_A;

	private JsonTypeInfo<Type1201_B>? field8822_A;

	private JsonTypeInfo<Type863_A>? field8823_A;

	private JsonTypeInfo<TicketState>? field8824_A;

	private JsonTypeInfo<Type1346_K>? field8825_A;

	private JsonTypeInfo<Type1342_i>? field8826_A;

	private JsonTypeInfo<Type1348_L>? field8827_A;

	private JsonTypeInfo<Type1333_E>? field8828_A;

	private JsonTypeInfo<VlogKind>? field8829_A;

	private JsonTypeInfo<Type1352_M>? field8830_A;

	private JsonTypeInfo<Type1268_H>? field8831_A;

	private JsonTypeInfo<Dictionary<int, Type1342_i>>? field8832_A;

	private JsonTypeInfo<Dictionary<string, bool>>? field8833_A;

	private JsonTypeInfo<Dictionary<string, float>>? field8834_A;

	private JsonTypeInfo<Dictionary<string, Type1201_B>>? field8835_A;

	private JsonTypeInfo<Dictionary<string, int>>? field8836_A;

	private JsonTypeInfo<Dictionary<string, string>>? field8837_A;

	private JsonTypeInfo<List<float>>? field8838_A;

	private JsonTypeInfo<List<Type1212_d>>? field8839_A;

	private JsonTypeInfo<List<Type1211_D>>? field8840_A;

	private JsonTypeInfo<List<Type1327_B>>? field8841_A;

	private JsonTypeInfo<List<Type1300_R>>? field8842_A;

	private JsonTypeInfo<List<Type866_B>>? field8843_A;

	private JsonTypeInfo<List<Type1104_i>>? field8844_A;

	private JsonTypeInfo<List<Type1307_T>>? field8845_A;

	private JsonTypeInfo<List<Type1291_n>>? field8846_A;

	private JsonTypeInfo<List<Type1120_M>>? field8847_A;

	private JsonTypeInfo<List<Type1213_E>>? field8848_A;

	private JsonTypeInfo<List<Type1310_u>>? field8849_A;

	private JsonTypeInfo<List<Type1319_X>>? field8850_A;

	private JsonTypeInfo<List<Type865_a>>? field8851_A;

	private JsonTypeInfo<List<Type987_S>>? field8852_A;

	private JsonTypeInfo<List<Type1309_U>>? field8853_A;

	private JsonTypeInfo<List<Type863_A>>? field8854_A;

	private JsonTypeInfo<List<Type1346_K>>? field8855_A;

	private JsonTypeInfo<List<Type1333_E>>? field8856_A;

	private JsonTypeInfo<List<Type1268_H>>? field8857_A;

	private JsonTypeInfo<List<int>>? field8858_A;

	private JsonTypeInfo<List<long>>? field8859_A;

	private JsonTypeInfo<List<string>>? field8860_A;

	private JsonTypeInfo<int>? field8861_A;

	private JsonTypeInfo<long>? field8862_A;

	private JsonTypeInfo<string>? field8863_A;

	private static readonly JsonSerializerOptions field8864_A = new JsonSerializerOptions();

	private const BindingFlags field8865_A = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[CompilerGenerated]
	private static readonly Type992_T field8866_A = new Type992_T(new JsonSerializerOptions(field8864_A));

	[CompilerGenerated]
	private readonly JsonSerializerOptions? field8867_a = field8864_A;

	private static readonly JsonEncodedText field8868_A = JsonEncodedText.Encode("Day");

	private static readonly JsonEncodedText field8869_a = JsonEncodedText.Encode("Rows");

	private static readonly JsonEncodedText field8870_B = JsonEncodedText.Encode("Id");

	private static readonly JsonEncodedText field8871_b = JsonEncodedText.Encode("Status");

	private static readonly JsonEncodedText field8872_C = JsonEncodedText.Encode("LateMin");

	private static readonly JsonEncodedText field8873_c = JsonEncodedText.Encode("Wage");

	private static readonly JsonEncodedText field8874_D = JsonEncodedText.Encode("Lost");

	private static readonly JsonEncodedText field8875_d = JsonEncodedText.Encode("OtHours");

	private static readonly JsonEncodedText field8876_E = JsonEncodedText.Encode("OtPay");

	private static readonly JsonEncodedText field8877_e = JsonEncodedText.Encode("RolledDay");

	private static readonly JsonEncodedText field8878_F = JsonEncodedText.Encode("TroubleDay");

	private static readonly JsonEncodedText field8879_f = JsonEncodedText.Encode("TroubleId");

	private static readonly JsonEncodedText field8880_G = JsonEncodedText.Encode("TroubleAll");

	private static readonly JsonEncodedText field8881_g = JsonEncodedText.Encode("TroubleUntil");

	private static readonly JsonEncodedText field8882_H = JsonEncodedText.Encode("Arrived");

	private static readonly JsonEncodedText field8883_h = JsonEncodedText.Encode("LeaveRolledDay");

	private static readonly JsonEncodedText field8884_I = JsonEncodedText.Encode("KasirSlowDay");

	private static readonly JsonEncodedText field8885_i = JsonEncodedText.Encode("HiredDay");

	private static readonly JsonEncodedText field8886_J = JsonEncodedText.Encode("Leaves");

	private static readonly JsonEncodedText field8887_j = JsonEncodedText.Encode("Log");

	private static readonly JsonEncodedText field8888_K = JsonEncodedText.Encode("M");

	private static readonly JsonEncodedText field8889_k = JsonEncodedText.Encode("D");

	private static readonly JsonEncodedText field8890_L = JsonEncodedText.Encode("R");

	private static readonly JsonEncodedText field8891_l = JsonEncodedText.Encode("Who");

	private static readonly JsonEncodedText field8892_M = JsonEncodedText.Encode("Want");

	private static readonly JsonEncodedText field8893_m = JsonEncodedText.Encode("DueDay");

	private static readonly JsonEncodedText field8894_N = JsonEncodedText.Encode("Minute");

	private static readonly JsonEncodedText field8895_n = JsonEncodedText.Encode("DefId");

	private static readonly JsonEncodedText field8896_O = JsonEncodedText.Encode("MinAsli");

	private static readonly JsonEncodedText field8897_o = JsonEncodedText.Encode("MinFungsi");

	private static readonly JsonEncodedText field8898_P = JsonEncodedText.Encode("MinCond");

	private static readonly JsonEncodedText field8899_p = JsonEncodedText.Encode("Started");

	private static readonly JsonEncodedText field8900_Q = JsonEncodedText.Encode("DayPrepared");

	private static readonly JsonEncodedText field8901_q = JsonEncodedText.Encode("DebtBaseDay");

	private static readonly JsonEncodedText field8902_R = JsonEncodedText.Encode("DebtStep");

	private static readonly JsonEncodedText field8903_r = JsonEncodedText.Encode("DebtDueDay");

	private static readonly JsonEncodedText field8904_S = JsonEncodedText.Encode("DebtDueAmount");

	private static readonly JsonEncodedText field8905_s = JsonEncodedText.Encode("DebtOverdue");

	private static readonly JsonEncodedText field8906_T = JsonEncodedText.Encode("DebtCleared");

	private static readonly JsonEncodedText field8907_t = JsonEncodedText.Encode("DebtPaidTotal");

	private static readonly JsonEncodedText field8908_U = JsonEncodedText.Encode("RivalOpenDay");

	private static readonly JsonEncodedText field8909_u = JsonEncodedText.Encode("RivalRep");

	private static readonly JsonEncodedText field8910_V = JsonEncodedText.Encode("RivalPromoFrom");

	private static readonly JsonEncodedText field8911_v = JsonEncodedText.Encode("RivalPromoUntil");

	private static readonly JsonEncodedText field8912_W = JsonEncodedText.Encode("RivalNextPromoDay");

	private static readonly JsonEncodedText field8913_w = JsonEncodedText.Encode("PromoAnswered");

	private static readonly JsonEncodedText field8914_X = JsonEncodedText.Encode("MyDiscountUntil");

	private static readonly JsonEncodedText field8915_x = JsonEncodedText.Encode("BannerUntil");

	private static readonly JsonEncodedText field8916_Y = JsonEncodedText.Encode("WeekWins");

	private static readonly JsonEncodedText field8917_y = JsonEncodedText.Encode("WeekLosses");

	private static readonly JsonEncodedText field8918_Z = JsonEncodedText.Encode("Claims");

	private static readonly JsonEncodedText field8919_z = JsonEncodedText.Encode("ClaimsHonored");

	private static readonly JsonEncodedText field8920_aA = JsonEncodedText.Encode("ClaimsRefused");

	private static readonly JsonEncodedText field8921_aa = JsonEncodedText.Encode("ScamsCaught");

	private static readonly JsonEncodedText field8922_aB = JsonEncodedText.Encode("KwStock");

	private static readonly JsonEncodedText field8923_ab = JsonEncodedText.Encode("EventDay");

	private static readonly JsonEncodedText field8924_aC = JsonEncodedText.Encode("EventId");

	private static readonly JsonEncodedText field8925_ac = JsonEncodedText.Encode("LastEventId");

	private static readonly JsonEncodedText field8926_aD = JsonEncodedText.Encode("EventChoice");

	private static readonly JsonEncodedText field8927_ad = JsonEncodedText.Encode("OutageFrom");

	private static readonly JsonEncodedText field8928_aE = JsonEncodedText.Encode("OutageUntil");

	private static readonly JsonEncodedText field8929_ae = JsonEncodedText.Encode("Genset");

	private static readonly JsonEncodedText field8930_aF = JsonEncodedText.Encode("Shuttle");

	private static readonly JsonEncodedText field8931_af = JsonEncodedText.Encode("Damage");

	private static readonly JsonEncodedText field8932_aG = JsonEncodedText.Encode("PartPriceUpFrom");

	private static readonly JsonEncodedText field8933_ag = JsonEncodedText.Encode("PartPriceUpUntil");

	private static readonly JsonEncodedText field8934_aH = JsonEncodedText.Encode("PremanGone");

	private static readonly JsonEncodedText field8935_ah = JsonEncodedText.Encode("PremanNextDay");

	private static readonly JsonEncodedText field8936_aI = JsonEncodedText.Encode("PremanAsk");

	private static readonly JsonEncodedText field8937_ai = JsonEncodedText.Encode("AsistenHiredDay");

	private static readonly JsonEncodedText field8938_aJ = JsonEncodedText.Encode("AsistenNextAskDay");

	private static readonly JsonEncodedText field8939_aj = JsonEncodedText.Encode("AsistenSulkUntil");

	private static readonly JsonEncodedText field8940_aK = JsonEncodedText.Encode("AsistenRaises");

	private static readonly JsonEncodedText field8941_ak = JsonEncodedText.Encode("Seen");

	private static readonly JsonEncodedText field8942_aL = JsonEncodedText.Encode("Name");

	private static readonly JsonEncodedText field8943_al = JsonEncodedText.Encode("ArchetypeId");

	private static readonly JsonEncodedText field8944_aM = JsonEncodedText.Encode("Income");

	private static readonly JsonEncodedText field8945_am = JsonEncodedText.Encode("Tips");

	private static readonly JsonEncodedText field8946_aN = JsonEncodedText.Encode("PartsCost");

	private static readonly JsonEncodedText field8947_an = JsonEncodedText.Encode("UpgradeCost");

	private static readonly JsonEncodedText field8948_aO = JsonEncodedText.Encode("Rent");

	private static readonly JsonEncodedText field8949_ao = JsonEncodedText.Encode("Power");

	private static readonly JsonEncodedText field8950_aP = JsonEncodedText.Encode("Salaries");

	private static readonly JsonEncodedText field8951_ap = JsonEncodedText.Encode("Overtime");

	private static readonly JsonEncodedText field8952_aQ = JsonEncodedText.Encode("OvertimeHours");

	private static readonly JsonEncodedText field8953_aq = JsonEncodedText.Encode("Served");

	private static readonly JsonEncodedText field8954_aR = JsonEncodedText.Encode("Accepted");

	private static readonly JsonEncodedText field8955_ar = JsonEncodedText.Encode("Failed");

	private static readonly JsonEncodedText field8956_aS = JsonEncodedText.Encode("StarsSum");

	private static readonly JsonEncodedText field8957_as = JsonEncodedText.Encode("StarsCount");

	private static readonly JsonEncodedText field8958_aT = JsonEncodedText.Encode("RepStart");

	private static readonly JsonEncodedText field8959_at = JsonEncodedText.Encode("RepEnd");

	private static readonly JsonEncodedText field8960_aU = JsonEncodedText.Encode("XpGained");

	private static readonly JsonEncodedText field8961_au = JsonEncodedText.Encode("Perfects");

	private static readonly JsonEncodedText field8962_aV = JsonEncodedText.Encode("Installment");

	private static readonly JsonEncodedText field8963_av = JsonEncodedText.Encode("Unpaid");

	private static readonly JsonEncodedText field8964_aW = JsonEncodedText.Encode("RestoCost");

	private static readonly JsonEncodedText field8965_aw = JsonEncodedText.Encode("RestoSales");

	private static readonly JsonEncodedText field8966_aX = JsonEncodedText.Encode("EventCost");

	private static readonly JsonEncodedText field8967_ax = JsonEncodedText.Encode("NoTool");

	private static readonly JsonEncodedText field8968_aY = JsonEncodedText.Encode("NoToolValue");

	private static readonly JsonEncodedText field8969_ay = JsonEncodedText.Encode("NoPc");

	private static readonly JsonEncodedText field8970_aZ = JsonEncodedText.Encode("DataSales");

	private static readonly JsonEncodedText field8971_az = JsonEncodedText.Encode("DataSold");

	private static readonly JsonEncodedText field8972_BA = JsonEncodedText.Encode("DataCost");

	private static readonly JsonEncodedText field8973_Ba = JsonEncodedText.Encode("DataAsked");

	private static readonly JsonEncodedText field8974_BB = JsonEncodedText.Encode("QrisRefused");

	private static readonly JsonEncodedText field8975_Bb = JsonEncodedText.Encode("Sponsor");

	private static readonly JsonEncodedText field8976_BC = JsonEncodedText.Encode("SponsorAuto");

	private static readonly JsonEncodedText field8977_Bc = JsonEncodedText.Encode("PcDeposits");

	private static readonly JsonEncodedText field8978_BD = JsonEncodedText.Encode("Kasir");

	private static readonly JsonEncodedText field8979_Bd = JsonEncodedText.Encode("CashStart");

	private static readonly JsonEncodedText field8980_BE = JsonEncodedText.Encode("CashSince");

	private static readonly JsonEncodedText field8981_Be = JsonEncodedText.Encode("Cash");

	private static readonly JsonEncodedText field8982_BF = JsonEncodedText.Encode("Title");

	private static readonly JsonEncodedText field8983_Bf = JsonEncodedText.Encode("Key");

	private static readonly JsonEncodedText field8984_BG = JsonEncodedText.Encode("Score");

	private static readonly JsonEncodedText field8985_Bg = JsonEncodedText.Encode("Part");

	private static readonly JsonEncodedText field8986_BH = JsonEncodedText.Encode("CauseId");

	private static readonly JsonEncodedText field8987_Bh = JsonEncodedText.Encode("Guided");

	private static readonly JsonEncodedText field8988_BI = JsonEncodedText.Encode("CoverOff");

	private static readonly JsonEncodedText field8989_Bi = JsonEncodedText.Encode("Cleaned");

	private static readonly JsonEncodedText field8990_BJ = JsonEncodedText.Encode("PadsDone");

	private static readonly JsonEncodedText field8991_Bj = JsonEncodedText.Encode("Replaced");

	private static readonly JsonEncodedText field8992_BK = JsonEncodedText.Encode("Readings");

	private static readonly JsonEncodedText field8993_Bk = JsonEncodedText.Encode("Tests");

	private static readonly JsonEncodedText field8994_BL = JsonEncodedText.Encode("LastTest");

	private static readonly JsonEncodedText field8995_Bl = JsonEncodedText.Encode("Version");

	private static readonly JsonEncodedText field8996_BM = JsonEncodedText.Encode("Uji");

	private static readonly JsonEncodedText field8997_Bm = JsonEncodedText.Encode("Money");

	private static readonly JsonEncodedText field8998_BN = JsonEncodedText.Encode("Reputation");

	private static readonly JsonEncodedText field8999_Bn = JsonEncodedText.Encode("Xp");

	private static readonly JsonEncodedText field9000_BO = JsonEncodedText.Encode("Level");

	private static readonly JsonEncodedText field9001_Bo = JsonEncodedText.Encode("Inventory");

	private static readonly JsonEncodedText field9002_BP = JsonEncodedText.Encode("ToolLevels");

	private static readonly JsonEncodedText field9003_Bp = JsonEncodedText.Encode("Upgrades");

	private static readonly JsonEncodedText field9004_BQ = JsonEncodedText.Encode("Tickets");

	private static readonly JsonEncodedText field9005_Bq = JsonEncodedText.Encode("Pickups");

	private static readonly JsonEncodedText field9006_BR = JsonEncodedText.Encode("NextTicketNo");

	private static readonly JsonEncodedText field9007_Br = JsonEncodedText.Encode("NextCustomerId");

	private static readonly JsonEncodedText field9008_BS = JsonEncodedText.Encode("Today");

	private static readonly JsonEncodedText field9009_Bs = JsonEncodedText.Encode("History");

	private static readonly JsonEncodedText field9010_BT = JsonEncodedText.Encode("TotalIncome");

	private static readonly JsonEncodedText field9011_Bt = JsonEncodedText.Encode("TotalServed");

	private static readonly JsonEncodedText field9012_BU = JsonEncodedText.Encode("Flags");

	private static readonly JsonEncodedText field9013_Bu = JsonEncodedText.Encode("Seed");

	private static readonly JsonEncodedText field9014_BV = JsonEncodedText.Encode("PlaySeconds");

	private static readonly JsonEncodedText field9015_Bv = JsonEncodedText.Encode("Rintisan");

	private static readonly JsonEncodedText field9016_BW = JsonEncodedText.Encode("Stage");

	private static readonly JsonEncodedText field9017_Bw = JsonEncodedText.Encode("Difficulty");

	private static readonly JsonEncodedText field9018_BX = JsonEncodedText.Encode("Rank");

	private static readonly JsonEncodedText field9019_Bx = JsonEncodedText.Encode("Staff");

	private static readonly JsonEncodedText field9020_BY = JsonEncodedText.Encode("Absen");

	private static readonly JsonEncodedText field9021_By = JsonEncodedText.Encode("Conflict");

	private static readonly JsonEncodedText field9022_BZ = JsonEncodedText.Encode("Letter");

	private static readonly JsonEncodedText field9023_Bz = JsonEncodedText.Encode("Loft");

	private static readonly JsonEncodedText field9024_bA = JsonEncodedText.Encode("Pc");

	private static readonly JsonEncodedText field9025_ba = JsonEncodedText.Encode("Pos");

	private static readonly JsonEncodedText field9026_bB = JsonEncodedText.Encode("ParcelRushDay");

	private static readonly JsonEncodedText field9027_bb = JsonEncodedText.Encode("Lembur");

	private static readonly JsonEncodedText field9028_bC = JsonEncodedText.Encode("Resume");

	private static readonly JsonEncodedText field9029_bc = JsonEncodedText.Encode("Trx");

	private static readonly JsonEncodedText field9030_bD = JsonEncodedText.Encode("Vlog");

	private static readonly JsonEncodedText field9031_bd = JsonEncodedText.Encode("No");

	private static readonly JsonEncodedText field9032_bE = JsonEncodedText.Encode("Cond");

	private static readonly JsonEncodedText field9033_be = JsonEncodedText.Encode("Price");

	private static readonly JsonEncodedText field9034_bF = JsonEncodedText.Encode("Layers");

	private static readonly JsonEncodedText field9035_bf = JsonEncodedText.Encode("Taken");

	private static readonly JsonEncodedText field9036_bG = JsonEncodedText.Encode("Discounts");

	private static readonly JsonEncodedText field9037_bg = JsonEncodedText.Encode("Discount");

	private static readonly JsonEncodedText field9038_bH = JsonEncodedText.Encode("Turned");

	private static readonly JsonEncodedText field9039_bh = JsonEncodedText.Encode("Tomorrow");

	private static readonly JsonEncodedText field9040_bI = JsonEncodedText.Encode("Caught");

	private static readonly JsonEncodedText field9041_bi = JsonEncodedText.Encode("Calls");

	private static readonly JsonEncodedText field9042_bJ = JsonEncodedText.Encode("Held");

	private static readonly JsonEncodedText field9043_bj = JsonEncodedText.Encode("Walked");

	private static readonly JsonEncodedText field9044_bK = JsonEncodedText.Encode("Home");

	private static readonly JsonEncodedText field9045_bk = JsonEncodedText.Encode("LastDay");

	private static readonly JsonEncodedText field9046_bL = JsonEncodedText.Encode("Any");

	private static readonly JsonEncodedText field9047_bl = JsonEncodedText.Encode("DeviceId");

	private static readonly JsonEncodedText field9048_bM = JsonEncodedText.Encode("FaultId");

	private static readonly JsonEncodedText field9049_bm = JsonEncodedText.Encode("Complaint");

	private static readonly JsonEncodedText field9050_bN = JsonEncodedText.Encode("Customer");

	private static readonly JsonEncodedText field9051_bn = JsonEncodedText.Encode("Init");

	private static readonly JsonEncodedText field9052_bO = JsonEncodedText.Encode("Accept");

	private static readonly JsonEncodedText field9053_bo = JsonEncodedText.Encode("Haggle");

	private static readonly JsonEncodedText field9054_bP = JsonEncodedText.Encode("Claim");

	private static readonly JsonEncodedText field9055_bp = JsonEncodedText.Encode("Full");

	private static readonly JsonEncodedText field9056_bQ = JsonEncodedText.Encode("Reserve");

	private static readonly JsonEncodedText field9057_bq = JsonEncodedText.Encode("Teliti");

	private static readonly JsonEncodedText field9058_bR = JsonEncodedText.Encode("Tawar");

	private static readonly JsonEncodedText field9059_br = JsonEncodedText.Encode("Course");

	private static readonly JsonEncodedText field9060_bS = JsonEncodedText.Encode("CourseDay");

	private static readonly JsonEncodedText field9061_bs = JsonEncodedText.Encode("HomeFrom");

	private static readonly JsonEncodedText field9062_bT = JsonEncodedText.Encode("PaidDay");

	private static readonly JsonEncodedText field9063_bt = JsonEncodedText.Encode("BackDay");

	private static readonly JsonEncodedText field9064_bU = JsonEncodedText.Encode("HomeCount");

	private static readonly JsonEncodedText field9065_bu = JsonEncodedText.Encode("Fails");

	private static readonly JsonEncodedText field9066_bV = JsonEncodedText.Encode("HomeTold");

	private static readonly JsonEncodedText field9067_bv = JsonEncodedText.Encode("HomeSeen");

	private static readonly JsonEncodedText field9068_bW = JsonEncodedText.Encode("ChildDay");

	private static readonly JsonEncodedText field9069_bw = JsonEncodedText.Encode("Returns");

	private static readonly JsonEncodedText field9070_bX = JsonEncodedText.Encode("NextDay");

	private static readonly JsonEncodedText field9071_bx = JsonEncodedText.Encode("NextMinute");

	private static readonly JsonEncodedText field9072_bY = JsonEncodedText.Encode("Count");

	private static readonly JsonEncodedText field9073_by = JsonEncodedText.Encode("VisitDay");

	private static readonly JsonEncodedText field9074_bZ = JsonEncodedText.Encode("ForOrder");

	private static readonly JsonEncodedText field9075_bz = JsonEncodedText.Encode("Answer");

	private static readonly JsonEncodedText field9076_CA = JsonEncodedText.Encode("Over");

	private static readonly JsonEncodedText field9077_Ca = JsonEncodedText.Encode("LastWho");

	private static readonly JsonEncodedText field9078_CB = JsonEncodedText.Encode("Trust");

	private static readonly JsonEncodedText field9079_Cb = JsonEncodedText.Encode("Orders");

	private static readonly JsonEncodedText field9080_CC = JsonEncodedText.Encode("Known");

	private static readonly JsonEncodedText field9081_Cc = JsonEncodedText.Encode("NextWho");

	private static readonly JsonEncodedText field9082_CD = JsonEncodedText.Encode("Fungsi");

	private static readonly JsonEncodedText field9083_Cd = JsonEncodedText.Encode("Asli");

	private static readonly JsonEncodedText field9084_CE = JsonEncodedText.Encode("Medal");

	private static readonly JsonEncodedText field9085_Ce = JsonEncodedText.Encode("AskDay");

	private static readonly JsonEncodedText field9086_CF = JsonEncodedText.Encode("Reason");

	private static readonly JsonEncodedText field9087_Cf = JsonEncodedText.Encode("Choice");

	private static readonly JsonEncodedText field9088_CG = JsonEncodedText.Encode("Number");

	private static readonly JsonEncodedText field9089_Cg = JsonEncodedText.Encode("IssuedAt");

	private static readonly JsonEncodedText field9090_CH = JsonEncodedText.Encode("Tries");

	private static readonly JsonEncodedText field9091_Ch = JsonEncodedText.Encode("Owned");

	private static readonly JsonEncodedText field9092_CI = JsonEncodedText.Encode("OfferDay");

	private static readonly JsonEncodedText field9093_Ci = JsonEncodedText.Encode("Offer");

	private static readonly JsonEncodedText field9094_CJ = JsonEncodedText.Encode("Parts");

	private static readonly JsonEncodedText field9095_Cj = JsonEncodedText.Encode("Book");

	private static readonly JsonEncodedText field9096_CK = JsonEncodedText.Encode("SetsTold");

	private static readonly JsonEncodedText field9097_Ck = JsonEncodedText.Encode("BookVer");

	private static readonly JsonEncodedText field9098_CL = JsonEncodedText.Encode("BoughtDay");

	private static readonly JsonEncodedText field9099_Cl = JsonEncodedText.Encode("ReadyDay");

	private static readonly JsonEncodedText field9100_CM = JsonEncodedText.Encode("Announced");

	private static readonly JsonEncodedText field9101_Cm = JsonEncodedText.Encode("Visited");

	private static readonly JsonEncodedText field9102_CN = JsonEncodedText.Encode("Pick");

	private static readonly JsonEncodedText field9103_Cn = JsonEncodedText.Encode("Junk");

	private static readonly JsonEncodedText field9104_CO = JsonEncodedText.Encode("Project");

	private static readonly JsonEncodedText field9105_Co = JsonEncodedText.Encode("Shelf");

	private static readonly JsonEncodedText field9106_CP = JsonEncodedText.Encode("OldParts");

	private static readonly JsonEncodedText field9107_Cp = JsonEncodedText.Encode("Loak");

	private static readonly JsonEncodedText field9108_CQ = JsonEncodedText.Encode("ItemSeq");

	private static readonly JsonEncodedText field9109_Cq = JsonEncodedText.Encode("NightDay");

	private static readonly JsonEncodedText field9110_CR = JsonEncodedText.Encode("Restored");

	private static readonly JsonEncodedText field9111_Cr = JsonEncodedText.Encode("Klub");

	private static readonly JsonEncodedText field9112_CS = JsonEncodedText.Encode("PriceVer");

	private static readonly JsonEncodedText field9113_Cs = JsonEncodedText.Encode("Kind");

	private static readonly JsonEncodedText field9114_CT = JsonEncodedText.Encode("Active");

	private static readonly JsonEncodedText field9115_Ct = JsonEncodedText.Encode("Start");

	private static readonly JsonEncodedText field9116_CU = JsonEncodedText.Encode("Stay");

	private static readonly JsonEncodedText field9117_Cu = JsonEncodedText.Encode("BossHome");

	private static readonly JsonEncodedText field9118_CV = JsonEncodedText.Encode("Streak");

	private static readonly JsonEncodedText field9119_Cv = JsonEncodedText.Encode("BossHours");

	private static readonly JsonEncodedText field9120_CW = JsonEncodedText.Encode("Needs");

	private static readonly JsonEncodedText field9121_Cw = JsonEncodedText.Encode("Budget");

	private static readonly JsonEncodedText field9122_CX = JsonEncodedText.Encode("Brand");

	private static readonly JsonEncodedText field9123_Cx = JsonEncodedText.Encode("Ordered");

	private static readonly JsonEncodedText field9124_CY = JsonEncodedText.Encode("Have");

	private static readonly JsonEncodedText field9125_Cy = JsonEncodedText.Encode("Own");

	private static readonly JsonEncodedText field9126_CZ = JsonEncodedText.Encode("Fee");

	private static readonly JsonEncodedText field9127_Cz = JsonEncodedText.Encode("Deposit");

	private static readonly JsonEncodedText field9128_cA = JsonEncodedText.Encode("Billed");

	private static readonly JsonEncodedText field9129_ca = JsonEncodedText.Encode("Ask");

	private static readonly JsonEncodedText field9130_cB = JsonEncodedText.Encode("Fit");

	private static readonly JsonEncodedText field9131_cb = JsonEncodedText.Encode("ShelfDay");

	private static readonly JsonEncodedText field9132_cC = JsonEncodedText.Encode("TicketNo");

	private static readonly JsonEncodedText field9133_cc = JsonEncodedText.Encode("Express");

	private static readonly JsonEncodedText field9134_cD = JsonEncodedText.Encode("Late");

	private static readonly JsonEncodedText field9135_cd = JsonEncodedText.Encode("Shipments");

	private static readonly JsonEncodedText field9136_cE = JsonEncodedText.Encode("Spare");

	private static readonly JsonEncodedText field9137_ce = JsonEncodedText.Encode("NextShipmentId");

	private static readonly JsonEncodedText field9138_cF = JsonEncodedText.Encode("NextOwnNo");

	private static readonly JsonEncodedText field9139_cf = JsonEncodedText.Encode("Attempts");

	private static readonly JsonEncodedText field9140_cG = JsonEncodedText.Encode("MinStock");

	private static readonly JsonEncodedText field9141_cg = JsonEncodedText.Encode("ReturDay");

	private static readonly JsonEncodedText field9142_cH = JsonEncodedText.Encode("ReturCount");

	private static readonly JsonEncodedText field9143_ch = JsonEncodedText.Encode("N");

	private static readonly JsonEncodedText field9144_cI = JsonEncodedText.Encode("P");

	private static readonly JsonEncodedText field9145_ci = JsonEncodedText.Encode("H");

	private static readonly JsonEncodedText field9146_cJ = JsonEncodedText.Encode("F");

	private static readonly JsonEncodedText field9147_cj = JsonEncodedText.Encode("J");

	private static readonly JsonEncodedText field9148_cK = JsonEncodedText.Encode("Career");

	private static readonly JsonEncodedText field9149_ck = JsonEncodedText.Encode("BestWeek");

	private static readonly JsonEncodedText field9150_cL = JsonEncodedText.Encode("Jobs");

	private static readonly JsonEncodedText field9151_cl = JsonEncodedText.Encode("Hand");

	private static readonly JsonEncodedText field9152_cM = JsonEncodedText.Encode("Days");

	private static readonly JsonEncodedText field9153_cm = JsonEncodedText.Encode("Nets");

	private static readonly JsonEncodedText field9154_cN = JsonEncodedText.Encode("FromDay");

	private static readonly JsonEncodedText field9155_cn = JsonEncodedText.Encode("Marks");

	private static readonly JsonEncodedText field9156_cO = JsonEncodedText.Encode("Shop");

	private static readonly JsonEncodedText field9157_co = JsonEncodedText.Encode("Open");

	private static readonly JsonEncodedText field9158_cP = JsonEncodedText.Encode("Item");

	private static readonly JsonEncodedText field9159_cp = JsonEncodedText.Encode("StepIndex");

	private static readonly JsonEncodedText field9160_cQ = JsonEncodedText.Encode("StepScores");

	private static readonly JsonEncodedText field9161_cq = JsonEncodedText.Encode("UseOld");

	private static readonly JsonEncodedText field9162_cR = JsonEncodedText.Encode("Done");

	private static readonly JsonEncodedText field9163_cr = JsonEncodedText.Encode("Tear");

	private static readonly JsonEncodedText field9164_cS = JsonEncodedText.Encode("DayClosed");

	private static readonly JsonEncodedText field9165_cs = JsonEncodedText.Encode("ShopOpen");

	private static readonly JsonEncodedText field9166_cT = JsonEncodedText.Encode("Preparing");

	private static readonly JsonEncodedText field9167_ct = JsonEncodedText.Encode("DataBuyers");

	private static readonly JsonEncodedText field9168_cU = JsonEncodedText.Encode("MasterVolume");

	private static readonly JsonEncodedText field9169_cu = JsonEncodedText.Encode("MusicVolume");

	private static readonly JsonEncodedText field9170_cV = JsonEncodedText.Encode("SfxVolume");

	private static readonly JsonEncodedText field9171_cv = JsonEncodedText.Encode("AmbienceVolume");

	private static readonly JsonEncodedText field9172_cW = JsonEncodedText.Encode("VoiceVolume");

	private static readonly JsonEncodedText field9173_cw = JsonEncodedText.Encode("Fullscreen");

	private static readonly JsonEncodedText field9174_cX = JsonEncodedText.Encode("VSync");

	private static readonly JsonEncodedText field9175_cx = JsonEncodedText.Encode("Quality");

	private static readonly JsonEncodedText field9176_cY = JsonEncodedText.Encode("Fps30");

	private static readonly JsonEncodedText field9177_cy = JsonEncodedText.Encode("FpsRev");

	private static readonly JsonEncodedText field9178_cZ = JsonEncodedText.Encode("ScreenShake");

	private static readonly JsonEncodedText field9179_cz = JsonEncodedText.Encode("ShowTutorial");

	private static readonly JsonEncodedText field9180_DA = JsonEncodedText.Encode("BeginnerSeen");

	private static readonly JsonEncodedText field9181_Da = JsonEncodedText.Encode("SignInAsked");

	private static readonly JsonEncodedText field9182_DB = JsonEncodedText.Encode("SupportShown");

	private static readonly JsonEncodedText field9183_Db = JsonEncodedText.Encode("PullTabKeys");

	private static readonly JsonEncodedText field9184_DC = JsonEncodedText.Encode("UiScale");

	private static readonly JsonEncodedText field9185_Dc = JsonEncodedText.Encode("Language");

	private static readonly JsonEncodedText field9186_DD = JsonEncodedText.Encode("LanguageAsked");

	private static readonly JsonEncodedText field9187_Dd = JsonEncodedText.Encode("Slot");

	private static readonly JsonEncodedText field9188_DE = JsonEncodedText.Encode("On");

	private static readonly JsonEncodedText field9189_De = JsonEncodedText.Encode("Off");

	private static readonly JsonEncodedText field9190_DF = JsonEncodedText.Encode("Ever");

	private static readonly JsonEncodedText field9191_Df = JsonEncodedText.Encode("Seats");

	private static readonly JsonEncodedText field9192_DG = JsonEncodedText.Encode("Fixed");

	private static readonly JsonEncodedText field9193_Dg = JsonEncodedText.Encode("Scores");

	private static readonly JsonEncodedText field9194_DH = JsonEncodedText.Encode("Rub");

	private static readonly JsonEncodedText field9195_Dh = JsonEncodedText.Encode("Probed");

	private static readonly JsonEncodedText field9196_DI = JsonEncodedText.Encode("Charged");

	private static readonly JsonEncodedText field9197_Di = JsonEncodedText.Encode("Zaps");

	private static readonly JsonEncodedText field9198_DJ = JsonEncodedText.Encode("Loose");

	private static readonly JsonEncodedText field9199_Dj = JsonEncodedText.Encode("Melt");

	private static readonly JsonEncodedText field9200_DK = JsonEncodedText.Encode("Drop");

	private static readonly JsonEncodedText field9201_Dk = JsonEncodedText.Encode("Works");

	private static readonly JsonEncodedText field9202_DL = JsonEncodedText.Encode("Wrong");

	private static readonly JsonEncodedText field9203_Dl = JsonEncodedText.Encode("Hours");

	private static readonly JsonEncodedText field9204_DM = JsonEncodedText.Encode("Skills");

	private static readonly JsonEncodedText field9205_Dm = JsonEncodedText.Encode("SulkUntil");

	private static readonly JsonEncodedText field9206_DN = JsonEncodedText.Encode("Tier");

	private static readonly JsonEncodedText field9207_Dn = JsonEncodedText.Encode("WaitInShop");

	private static readonly JsonEncodedText field9208_DO = JsonEncodedText.Encode("DueMinute");

	private static readonly JsonEncodedText field9209_Do = JsonEncodedText.Encode("State");

	private static readonly JsonEncodedText field9210_DP = JsonEncodedText.Encode("Diagnosed");

	private static readonly JsonEncodedText field9211_Dp = JsonEncodedText.Encode("SlotIndex");

	private static readonly JsonEncodedText field9212_DQ = JsonEncodedText.Encode("AcceptedDay");

	private static readonly JsonEncodedText field9213_Dq = JsonEncodedText.Encode("AcceptedMinute");

	private static readonly JsonEncodedText field9214_DR = JsonEncodedText.Encode("ByAssistant");

	private static readonly JsonEncodedText field9215_Dr = JsonEncodedText.Encode("AssistProgress");

	private static readonly JsonEncodedText field9216_DS = JsonEncodedText.Encode("Stars");

	private static readonly JsonEncodedText field9217_Ds = JsonEncodedText.Encode("Tip");

	private static readonly JsonEncodedText field9218_DT = JsonEncodedText.Encode("Free");

	private static readonly JsonEncodedText field9219_Dt = JsonEncodedText.Encode("Worker");

	private static readonly JsonEncodedText field9220_DU = JsonEncodedText.Encode("Assign");

	private static readonly JsonEncodedText field9221_Du = JsonEncodedText.Encode("Rush");

	private static readonly JsonEncodedText field9222_DV = JsonEncodedText.Encode("RushDay");

	private static readonly JsonEncodedText field9223_Dv = JsonEncodedText.Encode("RushMinute");

	private static readonly JsonEncodedText field9224_DW = JsonEncodedText.Encode("FinishedDay");

	private static readonly JsonEncodedText field9225_Dw = JsonEncodedText.Encode("FinishedMinute");

	private static readonly JsonEncodedText field9226_DX = JsonEncodedText.Encode("KwParts");

	private static readonly JsonEncodedText field9227_Dx = JsonEncodedText.Encode("IsWarranty");

	private static readonly JsonEncodedText field9228_DY = JsonEncodedText.Encode("OriginNo");

	private static readonly JsonEncodedText field9229_Dy = JsonEncodedText.Encode("OriginPrice");

	private static readonly JsonEncodedText field9230_DZ = JsonEncodedText.Encode("OriginQuality");

	private static readonly JsonEncodedText field9231_Dz = JsonEncodedText.Encode("FakeClaim");

	private static readonly JsonEncodedText field9232_dA = JsonEncodedText.Encode("ClaimChecked");

	private static readonly JsonEncodedText field9233_da = JsonEncodedText.Encode("Extra");

	private static readonly JsonEncodedText field9234_dB = JsonEncodedText.Encode("ExtraText");

	private static readonly JsonEncodedText field9235_db = JsonEncodedText.Encode("ExtraPrice");

	private static readonly JsonEncodedText field9236_dC = JsonEncodedText.Encode("AdRetries");

	private static readonly JsonEncodedText field9237_dc = JsonEncodedText.Encode("AdHint");

	private static readonly JsonEncodedText PaymentRequiredName = JsonEncodedText.Encode(nameof(Type863_A.PaymentRequired));

	private static readonly JsonEncodedText AdvancePaidName = JsonEncodedText.Encode(nameof(Type863_A.AdvancePaid));

	private static readonly JsonEncodedText PaymentMethodName = JsonEncodedText.Encode(nameof(Type863_A.PaymentMethod));

	private static readonly JsonEncodedText field9238_dD = JsonEncodedText.Encode("Provider");

	private static readonly JsonEncodedText field9239_dd = JsonEncodedText.Encode("Pack");

	private static readonly JsonEncodedText field9240_dE = JsonEncodedText.Encode("Qris");

	private static readonly JsonEncodedText field9241_de = JsonEncodedText.Encode("ByKasir");

	private static readonly JsonEncodedText field9242_dF = JsonEncodedText.Encode("Amount");

	private static readonly JsonEncodedText field9243_df = JsonEncodedText.Encode("Cost");

	private static readonly JsonEncodedText field9244_dG = JsonEncodedText.Encode("Note");

	private static readonly JsonEncodedText field9245_dg = JsonEncodedText.Encode("Asks");

	private static readonly JsonEncodedText field9246_dH = JsonEncodedText.Encode("Need");

	private static readonly JsonEncodedText field9247_dh = JsonEncodedText.Encode("Saldo");

	private static readonly JsonEncodedText field9248_dI = JsonEncodedText.Encode("PreparedDay");

	private static readonly JsonEncodedText field9249_di = JsonEncodedText.Encode("AutoTopUpDay");

	private static readonly JsonEncodedText field9250_dJ = JsonEncodedText.Encode("Sold");

	private static readonly JsonEncodedText field9251_dj = JsonEncodedText.Encode("Forced");

	private static readonly JsonEncodedText field9252_dK = JsonEncodedText.Encode("Bought");

	private static readonly JsonEncodedText field9253_dk = JsonEncodedText.Encode("WalkDay");

	private static readonly JsonEncodedText field9254_dL = JsonEncodedText.Encode("WalkMinutes");

	private static readonly JsonEncodedText field9255_dl = JsonEncodedText.Encode("WalkRolls");

	private static readonly JsonEncodedText field9256_dM = JsonEncodedText.Encode("WalkDue");

	private static readonly JsonEncodedText field9257_dm = JsonEncodedText.Encode("WalkSeed");

	private static readonly JsonEncodedText field9258_dN = JsonEncodedText.Encode("RollDay");

	private static readonly JsonEncodedText field9259_dn = JsonEncodedText.Encode("Last1");

	private static readonly JsonEncodedText field9260_dO = JsonEncodedText.Encode("Last2");

	private static readonly JsonEncodedText field9261_do = JsonEncodedText.Encode("Code");

	private static readonly JsonEncodedText field9262_dP = JsonEncodedText.Encode("FakeCode");

	private static readonly JsonEncodedText field9263_dp = JsonEncodedText.Encode("ScamDay");

	private static readonly JsonEncodedText field9264_dQ = JsonEncodedText.Encode("ScamPaid");

	private static readonly JsonEncodedText field9265_dq = JsonEncodedText.Encode("Met");

	private static readonly JsonEncodedText field9266_dR = JsonEncodedText.Encode("Scammed");

	private static readonly JsonEncodedText field9267_dr = JsonEncodedText.Encode("Fake");

	public JsonTypeInfo<bool> Boolean => field8782_A ?? (field8782_A = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<double> Double => field8783_A ?? (field8783_A = (JsonTypeInfo<double>)base.Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<float> Single => field8784_A ?? (field8784_A = (JsonTypeInfo<float>)base.Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<Type1212_d> AbsenDay => field8785_A ?? (field8785_A = (JsonTypeInfo<Type1212_d>)base.Options.GetTypeInfo(typeof(Type1212_d)));

	public JsonTypeInfo<Type1211_D> AbsenRow => field8786_A ?? (field8786_A = (JsonTypeInfo<Type1211_D>)base.Options.GetTypeInfo(typeof(Type1211_D)));

	public JsonTypeInfo<Type1214_e> AbsenState => field8787_A ?? (field8787_A = (JsonTypeInfo<Type1214_e>)base.Options.GetTypeInfo(typeof(Type1214_e)));

	public JsonTypeInfo<Type1327_B> CashEntry => field8788_A ?? (field8788_A = (JsonTypeInfo<Type1327_B>)base.Options.GetTypeInfo(typeof(Type1327_B)));

	public JsonTypeInfo<Type1300_R> CollectorOrder => field8789_A ?? (field8789_A = (JsonTypeInfo<Type1300_R>)base.Options.GetTypeInfo(typeof(Type1300_R)));

	public JsonTypeInfo<Type1114_k> CollectorWant => field8790_A ?? (field8790_A = (JsonTypeInfo<Type1114_k>)base.Options.GetTypeInfo(typeof(Type1114_k)));

	public JsonTypeInfo<Type1269_h> ConflictState => field8791_A ?? (field8791_A = (JsonTypeInfo<Type1269_h>)base.Options.GetTypeInfo(typeof(Type1269_h)));

	public JsonTypeInfo<Type862_z> CustomerProfile => field8792_A ?? (field8792_A = (JsonTypeInfo<Type862_z>)base.Options.GetTypeInfo(typeof(Type862_z)));

	public JsonTypeInfo<Type866_B> DayStats => field8793_A ?? (field8793_A = (JsonTypeInfo<Type866_B>)base.Options.GetTypeInfo(typeof(Type866_B)));

	public JsonTypeInfo<Type1104_i> FreeAction => field8794_A ?? (field8794_A = (JsonTypeInfo<Type1104_i>)base.Options.GetTypeInfo(typeof(Type1104_i)));

	public JsonTypeInfo<Type1105_J> FreeRepair => field8795_A ?? (field8795_A = (JsonTypeInfo<Type1105_J>)base.Options.GetTypeInfo(typeof(Type1105_J)));

	public JsonTypeInfo<Type867_b> GameState => field8796_A ?? (field8796_A = (JsonTypeInfo<Type867_b>)base.Options.GetTypeInfo(typeof(Type867_b)));

	public JsonTypeInfo<Type1307_T> JunkItem => field8797_A ?? (field8797_A = (JsonTypeInfo<Type1307_T>)base.Options.GetTypeInfo(typeof(Type1307_T)));

	public JsonTypeInfo<Type1293_o> KasirDay => field8798_A ?? (field8798_A = (JsonTypeInfo<Type1293_o>)base.Options.GetTypeInfo(typeof(Type1293_o)));

	public JsonTypeInfo<Type1291_n> KasirReturn => field8799_A ?? (field8799_A = (JsonTypeInfo<Type1291_n>)base.Options.GetTypeInfo(typeof(Type1291_n)));

	public JsonTypeInfo<Type1292_O> KasirState => field8800_A ?? (field8800_A = (JsonTypeInfo<Type1292_O>)base.Options.GetTypeInfo(typeof(Type1292_O)));

	public JsonTypeInfo<Type1301_r> KlubState => field8801_A ?? (field8801_A = (JsonTypeInfo<Type1301_r>)base.Options.GetTypeInfo(typeof(Type1301_r)));

	public JsonTypeInfo<Type1120_M> KoleksiEntry => field8802_A ?? (field8802_A = (JsonTypeInfo<Type1120_M>)base.Options.GetTypeInfo(typeof(Type1120_M)));

	public JsonTypeInfo<Type1213_E> LeaveRecord => field8803_A ?? (field8803_A = (JsonTypeInfo<Type1213_E>)base.Options.GetTypeInfo(typeof(Type1213_E)));

	public JsonTypeInfo<Type1296_Q> LetterState => field8804_A ?? (field8804_A = (JsonTypeInfo<Type1296_Q>)base.Options.GetTypeInfo(typeof(Type1296_Q)));

	public JsonTypeInfo<Type1311_V> LoakState => field8805_A ?? (field8805_A = (JsonTypeInfo<Type1311_V>)base.Options.GetTypeInfo(typeof(Type1311_V)));

	public JsonTypeInfo<Type1304_s> LoftState => field8806_A ?? (field8806_A = (JsonTypeInfo<Type1304_s>)base.Options.GetTypeInfo(typeof(Type1304_s)));

	public JsonTypeInfo<Type1310_u> OldPartOrder => field8807_A ?? (field8807_A = (JsonTypeInfo<Type1310_u>)base.Options.GetTypeInfo(typeof(Type1310_u)));

	public JsonTypeInfo<Type1329_C> OvertimeState => field8808_A ?? (field8808_A = (JsonTypeInfo<Type1329_C>)base.Options.GetTypeInfo(typeof(Type1329_C)));

	public JsonTypeInfo<Type1316_w> PcJob => field8809_A ?? (field8809_A = (JsonTypeInfo<Type1316_w>)base.Options.GetTypeInfo(typeof(Type1316_w)));

	public JsonTypeInfo<Type1319_X> PcShipment => field8810_A ?? (field8810_A = (JsonTypeInfo<Type1319_X>)base.Options.GetTypeInfo(typeof(Type1319_X)));

	public JsonTypeInfo<Type1320_x> PcState => field8811_A ?? (field8811_A = (JsonTypeInfo<Type1320_x>)base.Options.GetTypeInfo(typeof(Type1320_x)));

	public JsonTypeInfo<Type865_a> PickupPlan => field8812_A ?? (field8812_A = (JsonTypeInfo<Type865_a>)base.Options.GetTypeInfo(typeof(Type865_a)));

	public JsonTypeInfo<Type1324_z> PosState => field8813_A ?? (field8813_A = (JsonTypeInfo<Type1324_z>)base.Options.GetTypeInfo(typeof(Type1324_z)));

	public JsonTypeInfo<PriceTier> PriceTier => field8814_A ?? (field8814_A = (JsonTypeInfo<PriceTier>)base.Options.GetTypeInfo(typeof(PriceTier)));

	public JsonTypeInfo<Type987_S> RankDay => field8815_A ?? (field8815_A = (JsonTypeInfo<Type987_S>)base.Options.GetTypeInfo(typeof(Type987_S)));

	public JsonTypeInfo<Type989_s> RankLedger => field8816_A ?? (field8816_A = (JsonTypeInfo<Type989_s>)base.Options.GetTypeInfo(typeof(Type989_s)));

	public JsonTypeInfo<Type1308_t> RestoProject => field8817_A ?? (field8817_A = (JsonTypeInfo<Type1308_t>)base.Options.GetTypeInfo(typeof(Type1308_t)));

	public JsonTypeInfo<Type1331_D> ResumePoint => field8818_A ?? (field8818_A = (JsonTypeInfo<Type1331_D>)base.Options.GetTypeInfo(typeof(Type1331_D)));

	public JsonTypeInfo<Type1039_U> Settings => field8819_A ?? (field8819_A = (JsonTypeInfo<Type1039_U>)base.Options.GetTypeInfo(typeof(Type1039_U)));

	public JsonTypeInfo<Type1309_U> ShelfItem => field8820_A ?? (field8820_A = (JsonTypeInfo<Type1309_U>)base.Options.GetTypeInfo(typeof(Type1309_U)));

	public JsonTypeInfo<Type1190_y> TearState => field8821_A ?? (field8821_A = (JsonTypeInfo<Type1190_y>)base.Options.GetTypeInfo(typeof(Type1190_y)));

	public JsonTypeInfo<Type1201_B> TechProgress => field8822_A ?? (field8822_A = (JsonTypeInfo<Type1201_B>)base.Options.GetTypeInfo(typeof(Type1201_B)));

	public JsonTypeInfo<Type863_A> Ticket => field8823_A ?? (field8823_A = (JsonTypeInfo<Type863_A>)base.Options.GetTypeInfo(typeof(Type863_A)));

	public JsonTypeInfo<TicketState> TicketState => field8824_A ?? (field8824_A = (JsonTypeInfo<TicketState>)base.Options.GetTypeInfo(typeof(TicketState)));

	public JsonTypeInfo<Type1346_K> TrxEntry => field8825_A ?? (field8825_A = (JsonTypeInfo<Type1346_K>)base.Options.GetTypeInfo(typeof(Type1346_K)));

	public JsonTypeInfo<Type1342_i> TrxForce => field8826_A ?? (field8826_A = (JsonTypeInfo<Type1342_i>)base.Options.GetTypeInfo(typeof(Type1342_i)));

	public JsonTypeInfo<Type1348_L> TrxState => field8827_A ?? (field8827_A = (JsonTypeInfo<Type1348_L>)base.Options.GetTypeInfo(typeof(Type1348_L)));

	public JsonTypeInfo<Type1333_E> TrxWalkIn => field8828_A ?? (field8828_A = (JsonTypeInfo<Type1333_E>)base.Options.GetTypeInfo(typeof(Type1333_E)));

	public JsonTypeInfo<VlogKind> VlogKind => field8829_A ?? (field8829_A = (JsonTypeInfo<VlogKind>)base.Options.GetTypeInfo(typeof(VlogKind)));

	public JsonTypeInfo<Type1352_M> VlogState => field8830_A ?? (field8830_A = (JsonTypeInfo<Type1352_M>)base.Options.GetTypeInfo(typeof(Type1352_M)));

	public JsonTypeInfo<Type1268_H> WarrantyClaim => field8831_A ?? (field8831_A = (JsonTypeInfo<Type1268_H>)base.Options.GetTypeInfo(typeof(Type1268_H)));

	public JsonTypeInfo<Dictionary<int, Type1342_i>> DictionaryInt32TrxForce => field8832_A ?? (field8832_A = (JsonTypeInfo<Dictionary<int, Type1342_i>>)base.Options.GetTypeInfo(typeof(Dictionary<int, Type1342_i>)));

	public JsonTypeInfo<Dictionary<string, bool>> DictionaryStringBoolean => field8833_A ?? (field8833_A = (JsonTypeInfo<Dictionary<string, bool>>)base.Options.GetTypeInfo(typeof(Dictionary<string, bool>)));

	public JsonTypeInfo<Dictionary<string, float>> DictionaryStringSingle => field8834_A ?? (field8834_A = (JsonTypeInfo<Dictionary<string, float>>)base.Options.GetTypeInfo(typeof(Dictionary<string, float>)));

	public JsonTypeInfo<Dictionary<string, Type1201_B>> DictionaryStringTechProgress => field8835_A ?? (field8835_A = (JsonTypeInfo<Dictionary<string, Type1201_B>>)base.Options.GetTypeInfo(typeof(Dictionary<string, Type1201_B>)));

	public JsonTypeInfo<Dictionary<string, int>> DictionaryStringInt32 => field8836_A ?? (field8836_A = (JsonTypeInfo<Dictionary<string, int>>)base.Options.GetTypeInfo(typeof(Dictionary<string, int>)));

	public JsonTypeInfo<Dictionary<string, string>> DictionaryStringString => field8837_A ?? (field8837_A = (JsonTypeInfo<Dictionary<string, string>>)base.Options.GetTypeInfo(typeof(Dictionary<string, string>)));

	public JsonTypeInfo<List<float>> ListSingle => field8838_A ?? (field8838_A = (JsonTypeInfo<List<float>>)base.Options.GetTypeInfo(typeof(List<float>)));

	public JsonTypeInfo<List<Type1212_d>> ListAbsenDay => field8839_A ?? (field8839_A = (JsonTypeInfo<List<Type1212_d>>)base.Options.GetTypeInfo(typeof(List<Type1212_d>)));

	public JsonTypeInfo<List<Type1211_D>> ListAbsenRow => field8840_A ?? (field8840_A = (JsonTypeInfo<List<Type1211_D>>)base.Options.GetTypeInfo(typeof(List<Type1211_D>)));

	public JsonTypeInfo<List<Type1327_B>> ListCashEntry => field8841_A ?? (field8841_A = (JsonTypeInfo<List<Type1327_B>>)base.Options.GetTypeInfo(typeof(List<Type1327_B>)));

	public JsonTypeInfo<List<Type1300_R>> ListCollectorOrder => field8842_A ?? (field8842_A = (JsonTypeInfo<List<Type1300_R>>)base.Options.GetTypeInfo(typeof(List<Type1300_R>)));

	public JsonTypeInfo<List<Type866_B>> ListDayStats => field8843_A ?? (field8843_A = (JsonTypeInfo<List<Type866_B>>)base.Options.GetTypeInfo(typeof(List<Type866_B>)));

	public JsonTypeInfo<List<Type1104_i>> ListFreeAction => field8844_A ?? (field8844_A = (JsonTypeInfo<List<Type1104_i>>)base.Options.GetTypeInfo(typeof(List<Type1104_i>)));

	public JsonTypeInfo<List<Type1307_T>> ListJunkItem => field8845_A ?? (field8845_A = (JsonTypeInfo<List<Type1307_T>>)base.Options.GetTypeInfo(typeof(List<Type1307_T>)));

	public JsonTypeInfo<List<Type1291_n>> ListKasirReturn => field8846_A ?? (field8846_A = (JsonTypeInfo<List<Type1291_n>>)base.Options.GetTypeInfo(typeof(List<Type1291_n>)));

	public JsonTypeInfo<List<Type1120_M>> ListKoleksiEntry => field8847_A ?? (field8847_A = (JsonTypeInfo<List<Type1120_M>>)base.Options.GetTypeInfo(typeof(List<Type1120_M>)));

	public JsonTypeInfo<List<Type1213_E>> ListLeaveRecord => field8848_A ?? (field8848_A = (JsonTypeInfo<List<Type1213_E>>)base.Options.GetTypeInfo(typeof(List<Type1213_E>)));

	public JsonTypeInfo<List<Type1310_u>> ListOldPartOrder => field8849_A ?? (field8849_A = (JsonTypeInfo<List<Type1310_u>>)base.Options.GetTypeInfo(typeof(List<Type1310_u>)));

	public JsonTypeInfo<List<Type1319_X>> ListPcShipment => field8850_A ?? (field8850_A = (JsonTypeInfo<List<Type1319_X>>)base.Options.GetTypeInfo(typeof(List<Type1319_X>)));

	public JsonTypeInfo<List<Type865_a>> ListPickupPlan => field8851_A ?? (field8851_A = (JsonTypeInfo<List<Type865_a>>)base.Options.GetTypeInfo(typeof(List<Type865_a>)));

	public JsonTypeInfo<List<Type987_S>> ListRankDay => field8852_A ?? (field8852_A = (JsonTypeInfo<List<Type987_S>>)base.Options.GetTypeInfo(typeof(List<Type987_S>)));

	public JsonTypeInfo<List<Type1309_U>> ListShelfItem => field8853_A ?? (field8853_A = (JsonTypeInfo<List<Type1309_U>>)base.Options.GetTypeInfo(typeof(List<Type1309_U>)));

	public JsonTypeInfo<List<Type863_A>> ListTicket => field8854_A ?? (field8854_A = (JsonTypeInfo<List<Type863_A>>)base.Options.GetTypeInfo(typeof(List<Type863_A>)));

	public JsonTypeInfo<List<Type1346_K>> ListTrxEntry => field8855_A ?? (field8855_A = (JsonTypeInfo<List<Type1346_K>>)base.Options.GetTypeInfo(typeof(List<Type1346_K>)));

	public JsonTypeInfo<List<Type1333_E>> ListTrxWalkIn => field8856_A ?? (field8856_A = (JsonTypeInfo<List<Type1333_E>>)base.Options.GetTypeInfo(typeof(List<Type1333_E>)));

	public JsonTypeInfo<List<Type1268_H>> ListWarrantyClaim => field8857_A ?? (field8857_A = (JsonTypeInfo<List<Type1268_H>>)base.Options.GetTypeInfo(typeof(List<Type1268_H>)));

	public JsonTypeInfo<List<int>> ListInt32 => field8858_A ?? (field8858_A = (JsonTypeInfo<List<int>>)base.Options.GetTypeInfo(typeof(List<int>)));

	public JsonTypeInfo<List<long>> ListInt64 => field8859_A ?? (field8859_A = (JsonTypeInfo<List<long>>)base.Options.GetTypeInfo(typeof(List<long>)));

	public JsonTypeInfo<List<string>> ListString => field8860_A ?? (field8860_A = (JsonTypeInfo<List<string>>)base.Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<int> Int32 => field8861_A ?? (field8861_A = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<long> Int64 => field8862_A ?? (field8862_A = (JsonTypeInfo<long>)base.Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<string> String => field8863_A ?? (field8863_A = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public static Type992_T Default
	{
		[CompilerGenerated]
		get
		{
			return field8866_A;
		}
	}

	protected override JsonSerializerOptions? GeneratedSerializerOptions
	{
		[CompilerGenerated]
		get
		{
			return field8867_a;
		}
	}

	public static JsonSerializerOptions Method7830_A(bool P_0)
	{
		return new JsonSerializerOptions
		{
			WriteIndented = P_0,
			IncludeFields = false,
			TypeInfoResolver = (JsonSerializer.IsReflectionEnabledByDefault ? null : Default)
		};
	}

	private JsonTypeInfo<bool> Method7832_A(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(P_0, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> Method7834_a(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(P_0, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> Method7836_B(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(P_0, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Type1212_d> Method7838_b(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1212_d> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1212_d> objectInfo = new JsonObjectInfoValues<Type1212_d>
			{
				ObjectCreator = () => new Type1212_d(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7839_C(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1212_d).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7840_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7839_C(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1212_d),
			Converter = null,
			Getter = (object obj) => ((Type1212_d)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1212_d)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1212_d).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<List<Type1211_D>> propertyInfo2 = new JsonPropertyInfoValues<List<Type1211_D>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1212_d),
			Converter = null,
			Getter = (object obj) => ((Type1212_d)obj).Rows,
			Setter = delegate(object obj, List<Type1211_D>? value)
			{
				((Type1212_d)obj).Rows = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rows",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1212_d).GetProperty("Rows", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1211_D>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		return array;
	}

	private void Method7840_A(Utf8JsonWriter P_0, Type1212_d? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WritePropertyName(field8869_a);
		Method8044_A(P_0, value.Rows);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1211_D> Method7842_c(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1211_D> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1211_D> objectInfo = new JsonObjectInfoValues<Type1211_D>
			{
				ObjectCreator = () => new Type1211_D(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7843_D(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1211_D).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7844_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7843_D(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).Id,
			Setter = delegate(object obj, string? value)
			{
				((Type1211_D)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).Status,
			Setter = delegate(object obj, int status)
			{
				((Type1211_D)obj).Status = status;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Status",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("Status", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).LateMin,
			Setter = delegate(object obj, int lateMin)
			{
				((Type1211_D)obj).LateMin = lateMin;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LateMin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("LateMin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).Wage,
			Setter = delegate(object obj, long wage)
			{
				((Type1211_D)obj).Wage = wage;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Wage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("Wage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).Lost,
			Setter = delegate(object obj, long lost)
			{
				((Type1211_D)obj).Lost = lost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Lost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("Lost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).OtHours,
			Setter = delegate(object obj, int otHours)
			{
				((Type1211_D)obj).OtHours = otHours;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OtHours",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("OtHours", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<long> propertyInfo7 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1211_D),
			Converter = null,
			Getter = (object obj) => ((Type1211_D)obj).OtPay,
			Setter = delegate(object obj, long otPay)
			{
				((Type1211_D)obj).OtPay = otPay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OtPay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1211_D).GetProperty("OtPay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		return array;
	}

	private void Method7844_A(Utf8JsonWriter P_0, Type1211_D? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8870_B, value.Id);
		P_0.WriteNumber(field8871_b, value.Status);
		P_0.WriteNumber(field8872_C, value.LateMin);
		P_0.WriteNumber(field8873_c, value.Wage);
		P_0.WriteNumber(field8874_D, value.Lost);
		P_0.WriteNumber(field8875_d, value.OtHours);
		P_0.WriteNumber(field8876_E, value.OtPay);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1214_e> Method7846_d(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1214_e> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1214_e> objectInfo = new JsonObjectInfoValues<Type1214_e>
			{
				ObjectCreator = () => new Type1214_e(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7847_E(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1214_e).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7848_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7847_E(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).RolledDay,
			Setter = delegate(object obj, int rolledDay)
			{
				((Type1214_e)obj).RolledDay = rolledDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RolledDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("RolledDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).TroubleDay,
			Setter = delegate(object obj, int troubleDay)
			{
				((Type1214_e)obj).TroubleDay = troubleDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TroubleDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("TroubleDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).TroubleId,
			Setter = delegate(object obj, string? value)
			{
				((Type1214_e)obj).TroubleId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TroubleId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("TroubleId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).TroubleAll,
			Setter = delegate(object obj, bool troubleAll)
			{
				((Type1214_e)obj).TroubleAll = troubleAll;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TroubleAll",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("TroubleAll", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<float> propertyInfo5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).TroubleUntil,
			Setter = delegate(object obj, float troubleUntil)
			{
				((Type1214_e)obj).TroubleUntil = troubleUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TroubleUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("TroubleUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).Arrived,
			Setter = delegate(object obj, bool arrived)
			{
				((Type1214_e)obj).Arrived = arrived;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Arrived",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("Arrived", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).LeaveRolledDay,
			Setter = delegate(object obj, int leaveRolledDay)
			{
				((Type1214_e)obj).LeaveRolledDay = leaveRolledDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LeaveRolledDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("LeaveRolledDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).KasirSlowDay,
			Setter = delegate(object obj, int kasirSlowDay)
			{
				((Type1214_e)obj).KasirSlowDay = kasirSlowDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KasirSlowDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("KasirSlowDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo9 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).HiredDay,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1214_e)obj).HiredDay = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HiredDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("HiredDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<List<Type1213_E>> propertyInfo10 = new JsonPropertyInfoValues<List<Type1213_E>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).Leaves,
			Setter = delegate(object obj, List<Type1213_E>? value)
			{
				((Type1214_e)obj).Leaves = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Leaves",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("Leaves", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1213_E>), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<List<Type1212_d>> propertyInfo11 = new JsonPropertyInfoValues<List<Type1212_d>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1214_e),
			Converter = null,
			Getter = (object obj) => ((Type1214_e)obj).Log,
			Setter = delegate(object obj, List<Type1212_d>? value)
			{
				((Type1214_e)obj).Log = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Log",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1214_e).GetProperty("Log", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1212_d>), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		return array;
	}

	private void Method7848_A(Utf8JsonWriter P_0, Type1214_e? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8877_e, value.RolledDay);
		P_0.WriteNumber(field8878_F, value.TroubleDay);
		P_0.WriteString(field8879_f, value.TroubleId);
		P_0.WriteBoolean(field8880_G, value.TroubleAll);
		P_0.WriteNumber(field8881_g, value.TroubleUntil);
		P_0.WriteBoolean(field8882_H, value.Arrived);
		P_0.WriteNumber(field8883_h, value.LeaveRolledDay);
		P_0.WriteNumber(field8884_I, value.KasirSlowDay);
		P_0.WritePropertyName(field8885_i);
		Method8032_A(P_0, value.HiredDay);
		P_0.WritePropertyName(field8886_J);
		Method8068_A(P_0, value.Leaves);
		P_0.WritePropertyName(field8887_j);
		Method8041_A(P_0, value.Log);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1327_B> Method7850_e(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1327_B> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1327_B> objectInfo = new JsonObjectInfoValues<Type1327_B>
			{
				ObjectCreator = () => new Type1327_B(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7851_F(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1327_B).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7852_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7851_F(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1327_B),
			Converter = null,
			Getter = (object obj) => ((Type1327_B)obj).Prop2627_M,
			Setter = delegate(object obj, int m)
			{
				((Type1327_B)obj).Prop2627_M = m;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "M",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1327_B).GetProperty("M", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1327_B),
			Converter = null,
			Getter = (object obj) => ((Type1327_B)obj).Prop2628_D,
			Setter = delegate(object obj, long d)
			{
				((Type1327_B)obj).Prop2628_D = d;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "D",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1327_B).GetProperty("D", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1327_B),
			Converter = null,
			Getter = (object obj) => ((Type1327_B)obj).Prop2629_R,
			Setter = delegate(object obj, string? value)
			{
				((Type1327_B)obj).Prop2629_R = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "R",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1327_B).GetProperty("R", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method7852_A(Utf8JsonWriter P_0, Type1327_B? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8888_K, value.Prop2627_M);
		P_0.WriteNumber(field8889_k, value.Prop2628_D);
		P_0.WriteString(field8890_L, value.Prop2629_R);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1300_R> Method7854_f(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1300_R> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1300_R> objectInfo = new JsonObjectInfoValues<Type1300_R>
			{
				ObjectCreator = () => new Type1300_R(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7855_G(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1300_R).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7856_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7855_G(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1300_R),
			Converter = null,
			Getter = (object obj) => ((Type1300_R)obj).Who,
			Setter = delegate(object obj, string? value)
			{
				((Type1300_R)obj).Who = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Who",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1300_R).GetProperty("Who", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<Type1114_k> propertyInfo2 = new JsonPropertyInfoValues<Type1114_k>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1300_R),
			Converter = null,
			Getter = (object obj) => ((Type1300_R)obj).Want,
			Setter = delegate(object obj, Type1114_k? value)
			{
				((Type1300_R)obj).Want = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Want",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1300_R).GetProperty("Want", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1114_k), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1300_R),
			Converter = null,
			Getter = (object obj) => ((Type1300_R)obj).DueDay,
			Setter = delegate(object obj, int dueDay)
			{
				((Type1300_R)obj).DueDay = dueDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DueDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1300_R).GetProperty("DueDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<float> propertyInfo4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1300_R),
			Converter = null,
			Getter = (object obj) => ((Type1300_R)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type1300_R)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1300_R).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method7856_A(Utf8JsonWriter P_0, Type1300_R? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8891_l, value.Who);
		P_0.WritePropertyName(field8892_M);
		Method7860_A(P_0, value.Want);
		P_0.WriteNumber(field8893_m, value.DueDay);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1114_k> Method7858_g(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1114_k> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1114_k> objectInfo = new JsonObjectInfoValues<Type1114_k>
			{
				ObjectCreator = () => new Type1114_k(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7859_H(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1114_k).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7860_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7859_H(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1114_k),
			Converter = null,
			Getter = (object obj) => ((Type1114_k)obj).DefId,
			Setter = delegate(object obj, string? value)
			{
				((Type1114_k)obj).DefId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DefId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1114_k).GetProperty("DefId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1114_k),
			Converter = null,
			Getter = (object obj) => ((Type1114_k)obj).MinAsli,
			Setter = delegate(object obj, int minAsli)
			{
				((Type1114_k)obj).MinAsli = minAsli;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MinAsli",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1114_k).GetProperty("MinAsli", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1114_k),
			Converter = null,
			Getter = (object obj) => ((Type1114_k)obj).MinFungsi,
			Setter = delegate(object obj, int minFungsi)
			{
				((Type1114_k)obj).MinFungsi = minFungsi;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MinFungsi",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1114_k).GetProperty("MinFungsi", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1114_k),
			Converter = null,
			Getter = (object obj) => ((Type1114_k)obj).MinCond,
			Setter = delegate(object obj, int minCond)
			{
				((Type1114_k)obj).MinCond = minCond;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MinCond",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1114_k).GetProperty("MinCond", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method7860_A(Utf8JsonWriter P_0, Type1114_k? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8895_n, value.DefId);
		P_0.WriteNumber(field8896_O, value.MinAsli);
		P_0.WriteNumber(field8897_o, value.MinFungsi);
		P_0.WriteNumber(field8898_P, value.MinCond);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1269_h> Method7862_h(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1269_h> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1269_h> objectInfo = new JsonObjectInfoValues<Type1269_h>
			{
				ObjectCreator = () => new Type1269_h(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7863_I(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1269_h).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7864_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7863_I(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[43];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).Started,
			Setter = delegate(object obj, bool started)
			{
				((Type1269_h)obj).Started = started;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Started",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("Started", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DayPrepared,
			Setter = delegate(object obj, int dayPrepared)
			{
				((Type1269_h)obj).DayPrepared = dayPrepared;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DayPrepared",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DayPrepared", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtBaseDay,
			Setter = delegate(object obj, int debtBaseDay)
			{
				((Type1269_h)obj).DebtBaseDay = debtBaseDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtBaseDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtBaseDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtStep,
			Setter = delegate(object obj, int debtStep)
			{
				((Type1269_h)obj).DebtStep = debtStep;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtStep",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtStep", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtDueDay,
			Setter = delegate(object obj, int debtDueDay)
			{
				((Type1269_h)obj).DebtDueDay = debtDueDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtDueDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtDueDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtDueAmount,
			Setter = delegate(object obj, long debtDueAmount)
			{
				((Type1269_h)obj).DebtDueAmount = debtDueAmount;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtDueAmount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtDueAmount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtOverdue,
			Setter = delegate(object obj, bool debtOverdue)
			{
				((Type1269_h)obj).DebtOverdue = debtOverdue;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtOverdue",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtOverdue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtCleared,
			Setter = delegate(object obj, bool debtCleared)
			{
				((Type1269_h)obj).DebtCleared = debtCleared;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtCleared",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtCleared", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<long> propertyInfo9 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).DebtPaidTotal,
			Setter = delegate(object obj, long debtPaidTotal)
			{
				((Type1269_h)obj).DebtPaidTotal = debtPaidTotal;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DebtPaidTotal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("DebtPaidTotal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).RivalOpenDay,
			Setter = delegate(object obj, int rivalOpenDay)
			{
				((Type1269_h)obj).RivalOpenDay = rivalOpenDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RivalOpenDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("RivalOpenDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<float> propertyInfo11 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).RivalRep,
			Setter = delegate(object obj, float rivalRep)
			{
				((Type1269_h)obj).RivalRep = rivalRep;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RivalRep",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("RivalRep", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).RivalPromoFrom,
			Setter = delegate(object obj, int rivalPromoFrom)
			{
				((Type1269_h)obj).RivalPromoFrom = rivalPromoFrom;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RivalPromoFrom",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("RivalPromoFrom", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).RivalPromoUntil,
			Setter = delegate(object obj, int rivalPromoUntil)
			{
				((Type1269_h)obj).RivalPromoUntil = rivalPromoUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RivalPromoUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("RivalPromoUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).RivalNextPromoDay,
			Setter = delegate(object obj, int rivalNextPromoDay)
			{
				((Type1269_h)obj).RivalNextPromoDay = rivalNextPromoDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RivalNextPromoDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("RivalNextPromoDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<bool> propertyInfo15 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).PromoAnswered,
			Setter = delegate(object obj, bool promoAnswered)
			{
				((Type1269_h)obj).PromoAnswered = promoAnswered;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PromoAnswered",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("PromoAnswered", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).MyDiscountUntil,
			Setter = delegate(object obj, int myDiscountUntil)
			{
				((Type1269_h)obj).MyDiscountUntil = myDiscountUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MyDiscountUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("MyDiscountUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).BannerUntil,
			Setter = delegate(object obj, int bannerUntil)
			{
				((Type1269_h)obj).BannerUntil = bannerUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BannerUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("BannerUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<int> propertyInfo18 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).WeekWins,
			Setter = delegate(object obj, int weekWins)
			{
				((Type1269_h)obj).WeekWins = weekWins;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WeekWins",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("WeekWins", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<int> propertyInfo19 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).WeekLosses,
			Setter = delegate(object obj, int weekLosses)
			{
				((Type1269_h)obj).WeekLosses = weekLosses;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WeekLosses",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("WeekLosses", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<List<Type1268_H>> propertyInfo20 = new JsonPropertyInfoValues<List<Type1268_H>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).Claims,
			Setter = delegate(object obj, List<Type1268_H>? value)
			{
				((Type1269_h)obj).Claims = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Claims",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("Claims", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1268_H>), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		JsonPropertyInfoValues<int> propertyInfo21 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).ClaimsHonored,
			Setter = delegate(object obj, int claimsHonored)
			{
				((Type1269_h)obj).ClaimsHonored = claimsHonored;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClaimsHonored",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("ClaimsHonored", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo21);
		JsonPropertyInfoValues<int> propertyInfo22 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).ClaimsRefused,
			Setter = delegate(object obj, int claimsRefused)
			{
				((Type1269_h)obj).ClaimsRefused = claimsRefused;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClaimsRefused",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("ClaimsRefused", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo22);
		JsonPropertyInfoValues<int> propertyInfo23 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).ScamsCaught,
			Setter = delegate(object obj, int scamsCaught)
			{
				((Type1269_h)obj).ScamsCaught = scamsCaught;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScamsCaught",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("ScamsCaught", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo23);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo24 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).KwStock,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1269_h)obj).KwStock = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KwStock",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("KwStock", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo24);
		JsonPropertyInfoValues<int> propertyInfo25 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).EventDay,
			Setter = delegate(object obj, int eventDay)
			{
				((Type1269_h)obj).EventDay = eventDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EventDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("EventDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo25);
		JsonPropertyInfoValues<string> propertyInfo26 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).EventId,
			Setter = delegate(object obj, string? value)
			{
				((Type1269_h)obj).EventId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EventId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("EventId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo26);
		JsonPropertyInfoValues<string> propertyInfo27 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).LastEventId,
			Setter = delegate(object obj, string? value)
			{
				((Type1269_h)obj).LastEventId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastEventId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("LastEventId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo27);
		JsonPropertyInfoValues<int> propertyInfo28 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).EventChoice,
			Setter = delegate(object obj, int eventChoice)
			{
				((Type1269_h)obj).EventChoice = eventChoice;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EventChoice",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("EventChoice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo28);
		JsonPropertyInfoValues<float> propertyInfo29 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).OutageFrom,
			Setter = delegate(object obj, float outageFrom)
			{
				((Type1269_h)obj).OutageFrom = outageFrom;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OutageFrom",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("OutageFrom", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo29);
		JsonPropertyInfoValues<float> propertyInfo30 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).OutageUntil,
			Setter = delegate(object obj, float outageUntil)
			{
				((Type1269_h)obj).OutageUntil = outageUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OutageUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("OutageUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo30);
		JsonPropertyInfoValues<bool> propertyInfo31 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).Genset,
			Setter = delegate(object obj, bool genset)
			{
				((Type1269_h)obj).Genset = genset;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Genset",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("Genset", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo31);
		JsonPropertyInfoValues<bool> propertyInfo32 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).Shuttle,
			Setter = delegate(object obj, bool shuttle)
			{
				((Type1269_h)obj).Shuttle = shuttle;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shuttle",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("Shuttle", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo32);
		JsonPropertyInfoValues<bool> propertyInfo33 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).Damage,
			Setter = delegate(object obj, bool damage)
			{
				((Type1269_h)obj).Damage = damage;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Damage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("Damage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo33);
		JsonPropertyInfoValues<int> propertyInfo34 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).PartPriceUpFrom,
			Setter = delegate(object obj, int partPriceUpFrom)
			{
				((Type1269_h)obj).PartPriceUpFrom = partPriceUpFrom;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PartPriceUpFrom",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("PartPriceUpFrom", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo34);
		JsonPropertyInfoValues<int> propertyInfo35 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).PartPriceUpUntil,
			Setter = delegate(object obj, int partPriceUpUntil)
			{
				((Type1269_h)obj).PartPriceUpUntil = partPriceUpUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PartPriceUpUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("PartPriceUpUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo35);
		JsonPropertyInfoValues<bool> propertyInfo36 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).PremanGone,
			Setter = delegate(object obj, bool premanGone)
			{
				((Type1269_h)obj).PremanGone = premanGone;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PremanGone",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("PremanGone", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo36);
		JsonPropertyInfoValues<int> propertyInfo37 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).PremanNextDay,
			Setter = delegate(object obj, int premanNextDay)
			{
				((Type1269_h)obj).PremanNextDay = premanNextDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PremanNextDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("PremanNextDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo37);
		JsonPropertyInfoValues<long> propertyInfo38 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).PremanAsk,
			Setter = delegate(object obj, long premanAsk)
			{
				((Type1269_h)obj).PremanAsk = premanAsk;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PremanAsk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("PremanAsk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo38);
		JsonPropertyInfoValues<int> propertyInfo39 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).AsistenHiredDay,
			Setter = delegate(object obj, int asistenHiredDay)
			{
				((Type1269_h)obj).AsistenHiredDay = asistenHiredDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AsistenHiredDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("AsistenHiredDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo39);
		JsonPropertyInfoValues<int> propertyInfo40 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).AsistenNextAskDay,
			Setter = delegate(object obj, int asistenNextAskDay)
			{
				((Type1269_h)obj).AsistenNextAskDay = asistenNextAskDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AsistenNextAskDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("AsistenNextAskDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo40);
		JsonPropertyInfoValues<int> propertyInfo41 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).AsistenSulkUntil,
			Setter = delegate(object obj, int asistenSulkUntil)
			{
				((Type1269_h)obj).AsistenSulkUntil = asistenSulkUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AsistenSulkUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("AsistenSulkUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo41);
		JsonPropertyInfoValues<int> propertyInfo42 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).AsistenRaises,
			Setter = delegate(object obj, int asistenRaises)
			{
				((Type1269_h)obj).AsistenRaises = asistenRaises;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AsistenRaises",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("AsistenRaises", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo42);
		JsonPropertyInfoValues<List<string>> propertyInfo43 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1269_h),
			Converter = null,
			Getter = (object obj) => ((Type1269_h)obj).Seen,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1269_h)obj).Seen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1269_h).GetProperty("Seen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo43);
		return array;
	}

	private void Method7864_A(Utf8JsonWriter P_0, Type1269_h? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteBoolean(field8899_p, value.Started);
		P_0.WriteNumber(field8900_Q, value.DayPrepared);
		P_0.WriteNumber(field8901_q, value.DebtBaseDay);
		P_0.WriteNumber(field8902_R, value.DebtStep);
		P_0.WriteNumber(field8903_r, value.DebtDueDay);
		P_0.WriteNumber(field8904_S, value.DebtDueAmount);
		P_0.WriteBoolean(field8905_s, value.DebtOverdue);
		P_0.WriteBoolean(field8906_T, value.DebtCleared);
		P_0.WriteNumber(field8907_t, value.DebtPaidTotal);
		P_0.WriteNumber(field8908_U, value.RivalOpenDay);
		P_0.WriteNumber(field8909_u, value.RivalRep);
		P_0.WriteNumber(field8910_V, value.RivalPromoFrom);
		P_0.WriteNumber(field8911_v, value.RivalPromoUntil);
		P_0.WriteNumber(field8912_W, value.RivalNextPromoDay);
		P_0.WriteBoolean(field8913_w, value.PromoAnswered);
		P_0.WriteNumber(field8914_X, value.MyDiscountUntil);
		P_0.WriteNumber(field8915_x, value.BannerUntil);
		P_0.WriteNumber(field8916_Y, value.WeekWins);
		P_0.WriteNumber(field8917_y, value.WeekLosses);
		P_0.WritePropertyName(field8918_Z);
		Method8095_A(P_0, value.Claims);
		P_0.WriteNumber(field8919_z, value.ClaimsHonored);
		P_0.WriteNumber(field8920_aA, value.ClaimsRefused);
		P_0.WriteNumber(field8921_aa, value.ScamsCaught);
		P_0.WritePropertyName(field8922_aB);
		Method8032_A(P_0, value.KwStock);
		P_0.WriteNumber(field8923_ab, value.EventDay);
		P_0.WriteString(field8924_aC, value.EventId);
		P_0.WriteString(field8925_ac, value.LastEventId);
		P_0.WriteNumber(field8926_aD, value.EventChoice);
		P_0.WriteNumber(field8927_ad, value.OutageFrom);
		P_0.WriteNumber(field8928_aE, value.OutageUntil);
		P_0.WriteBoolean(field8929_ae, value.Genset);
		P_0.WriteBoolean(field8930_aF, value.Shuttle);
		P_0.WriteBoolean(field8931_af, value.Damage);
		P_0.WriteNumber(field8932_aG, value.PartPriceUpFrom);
		P_0.WriteNumber(field8933_ag, value.PartPriceUpUntil);
		P_0.WriteBoolean(field8934_aH, value.PremanGone);
		P_0.WriteNumber(field8935_ah, value.PremanNextDay);
		P_0.WriteNumber(field8936_aI, value.PremanAsk);
		P_0.WriteNumber(field8937_ai, value.AsistenHiredDay);
		P_0.WriteNumber(field8938_aJ, value.AsistenNextAskDay);
		P_0.WriteNumber(field8939_aj, value.AsistenSulkUntil);
		P_0.WriteNumber(field8940_aK, value.AsistenRaises);
		P_0.WritePropertyName(field8941_ak);
		Method8104_A(P_0, value.Seen);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type862_z> Method7866_i(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type862_z> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type862_z> objectInfo = new JsonObjectInfoValues<Type862_z>
			{
				ObjectCreator = () => new Type862_z(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7867_J(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type862_z).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7868_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7867_J(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type862_z),
			Converter = null,
			Getter = (object obj) => ((Type862_z)obj).Id,
			Setter = delegate(object obj, int id)
			{
				((Type862_z)obj).Id = id;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type862_z).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type862_z),
			Converter = null,
			Getter = (object obj) => ((Type862_z)obj).Name,
			Setter = delegate(object obj, string? value)
			{
				((Type862_z)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type862_z).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type862_z),
			Converter = null,
			Getter = (object obj) => ((Type862_z)obj).ArchetypeId,
			Setter = delegate(object obj, string? value)
			{
				((Type862_z)obj).ArchetypeId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ArchetypeId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type862_z).GetProperty("ArchetypeId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<object> propertyInfo4 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type862_z),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Arch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type862_z),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Model",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type862_z).GetProperty("Model", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type862_z),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Voice",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type862_z).GetProperty("Voice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		return array;
	}

	private void Method7868_A(Utf8JsonWriter P_0, Type862_z? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8870_B, value.Id);
		P_0.WriteString(field8942_aL, value.Name);
		P_0.WriteString(field8943_al, value.ArchetypeId);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type866_B> Method7870_j(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type866_B> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type866_B> objectInfo = new JsonObjectInfoValues<Type866_B>
			{
				ObjectCreator = () => new Type866_B(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7871_K(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type866_B).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7872_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7871_K(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[43];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type866_B)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Income,
			Setter = delegate(object obj, long income)
			{
				((Type866_B)obj).Income = income;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Income",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Income", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Tips,
			Setter = delegate(object obj, long tips)
			{
				((Type866_B)obj).Tips = tips;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tips",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Tips", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).PartsCost,
			Setter = delegate(object obj, long partsCost)
			{
				((Type866_B)obj).PartsCost = partsCost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PartsCost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("PartsCost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).UpgradeCost,
			Setter = delegate(object obj, long upgradeCost)
			{
				((Type866_B)obj).UpgradeCost = upgradeCost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpgradeCost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("UpgradeCost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Rent,
			Setter = delegate(object obj, long rent)
			{
				((Type866_B)obj).Rent = rent;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rent",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Rent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<long> propertyInfo7 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Power,
			Setter = delegate(object obj, long power)
			{
				((Type866_B)obj).Power = power;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Power",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Power", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<long> propertyInfo8 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Salaries,
			Setter = delegate(object obj, long salaries)
			{
				((Type866_B)obj).Salaries = salaries;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Salaries",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Salaries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<long> propertyInfo9 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Overtime,
			Setter = delegate(object obj, long overtime)
			{
				((Type866_B)obj).Overtime = overtime;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Overtime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Overtime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).OvertimeHours,
			Setter = delegate(object obj, int overtimeHours)
			{
				((Type866_B)obj).OvertimeHours = overtimeHours;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OvertimeHours",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("OvertimeHours", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Served,
			Setter = delegate(object obj, int served)
			{
				((Type866_B)obj).Served = served;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Served",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Served", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Accepted,
			Setter = delegate(object obj, int accepted)
			{
				((Type866_B)obj).Accepted = accepted;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Accepted",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Accepted", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Lost,
			Setter = delegate(object obj, int lost)
			{
				((Type866_B)obj).Lost = lost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Lost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Lost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Failed,
			Setter = delegate(object obj, int failed)
			{
				((Type866_B)obj).Failed = failed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Failed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Failed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<float> propertyInfo15 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).StarsSum,
			Setter = delegate(object obj, float starsSum)
			{
				((Type866_B)obj).StarsSum = starsSum;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StarsSum",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("StarsSum", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).StarsCount,
			Setter = delegate(object obj, int starsCount)
			{
				((Type866_B)obj).StarsCount = starsCount;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StarsCount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("StarsCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<float> propertyInfo17 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).RepStart,
			Setter = delegate(object obj, float repStart)
			{
				((Type866_B)obj).RepStart = repStart;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RepStart",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("RepStart", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<float> propertyInfo18 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).RepEnd,
			Setter = delegate(object obj, float repEnd)
			{
				((Type866_B)obj).RepEnd = repEnd;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RepEnd",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("RepEnd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<int> propertyInfo19 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).XpGained,
			Setter = delegate(object obj, int xpGained)
			{
				((Type866_B)obj).XpGained = xpGained;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "XpGained",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("XpGained", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<int> propertyInfo20 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Perfects,
			Setter = delegate(object obj, int perfects)
			{
				((Type866_B)obj).Perfects = perfects;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Perfects",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Perfects", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		JsonPropertyInfoValues<long> propertyInfo21 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Installment,
			Setter = delegate(object obj, long installment)
			{
				((Type866_B)obj).Installment = installment;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Installment",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Installment", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo21);
		JsonPropertyInfoValues<long> propertyInfo22 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Unpaid,
			Setter = delegate(object obj, long unpaid)
			{
				((Type866_B)obj).Unpaid = unpaid;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Unpaid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Unpaid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo22);
		JsonPropertyInfoValues<long> propertyInfo23 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).RestoCost,
			Setter = delegate(object obj, long restoCost)
			{
				((Type866_B)obj).RestoCost = restoCost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RestoCost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("RestoCost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo23);
		JsonPropertyInfoValues<long> propertyInfo24 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).RestoSales,
			Setter = delegate(object obj, long restoSales)
			{
				((Type866_B)obj).RestoSales = restoSales;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RestoSales",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("RestoSales", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo24);
		JsonPropertyInfoValues<long> propertyInfo25 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).EventCost,
			Setter = delegate(object obj, long eventCost)
			{
				((Type866_B)obj).EventCost = eventCost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EventCost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("EventCost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo25);
		JsonPropertyInfoValues<int> propertyInfo26 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).NoTool,
			Setter = delegate(object obj, int noTool)
			{
				((Type866_B)obj).NoTool = noTool;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NoTool",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("NoTool", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo26);
		JsonPropertyInfoValues<long> propertyInfo27 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).NoToolValue,
			Setter = delegate(object obj, long noToolValue)
			{
				((Type866_B)obj).NoToolValue = noToolValue;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NoToolValue",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("NoToolValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo27);
		JsonPropertyInfoValues<int> propertyInfo28 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).NoPc,
			Setter = delegate(object obj, int noPc)
			{
				((Type866_B)obj).NoPc = noPc;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NoPc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("NoPc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo28);
		JsonPropertyInfoValues<long> propertyInfo29 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).DataSales,
			Setter = delegate(object obj, long dataSales)
			{
				((Type866_B)obj).DataSales = dataSales;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataSales",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("DataSales", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo29);
		JsonPropertyInfoValues<int> propertyInfo30 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).DataSold,
			Setter = delegate(object obj, int dataSold)
			{
				((Type866_B)obj).DataSold = dataSold;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataSold",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("DataSold", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo30);
		JsonPropertyInfoValues<long> propertyInfo31 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).DataCost,
			Setter = delegate(object obj, long dataCost)
			{
				((Type866_B)obj).DataCost = dataCost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataCost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("DataCost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo31);
		JsonPropertyInfoValues<int> propertyInfo32 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).DataAsked,
			Setter = delegate(object obj, int dataAsked)
			{
				((Type866_B)obj).DataAsked = dataAsked;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataAsked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("DataAsked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo32);
		JsonPropertyInfoValues<int> propertyInfo33 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).QrisRefused,
			Setter = delegate(object obj, int qrisRefused)
			{
				((Type866_B)obj).QrisRefused = qrisRefused;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "QrisRefused",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("QrisRefused", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo33);
		JsonPropertyInfoValues<long> propertyInfo34 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Sponsor,
			Setter = delegate(object obj, long sponsor)
			{
				((Type866_B)obj).Sponsor = sponsor;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sponsor",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Sponsor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo34);
		JsonPropertyInfoValues<bool> propertyInfo35 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).SponsorAuto,
			Setter = delegate(object obj, bool sponsorAuto)
			{
				((Type866_B)obj).SponsorAuto = sponsorAuto;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SponsorAuto",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("SponsorAuto", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo35);
		JsonPropertyInfoValues<long> propertyInfo36 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).PcDeposits,
			Setter = delegate(object obj, long pcDeposits)
			{
				((Type866_B)obj).PcDeposits = pcDeposits;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PcDeposits",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("PcDeposits", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo36);
		JsonPropertyInfoValues<Type1293_o> propertyInfo37 = new JsonPropertyInfoValues<Type1293_o>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Kasir,
			Setter = delegate(object obj, Type1293_o? value)
			{
				((Type866_B)obj).Kasir = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kasir",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Kasir", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1293_o), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo37);
		JsonPropertyInfoValues<long> propertyInfo38 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).CashStart,
			Setter = delegate(object obj, long cashStart)
			{
				((Type866_B)obj).CashStart = cashStart;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CashStart",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("CashStart", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo38);
		JsonPropertyInfoValues<float> propertyInfo39 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).CashSince,
			Setter = delegate(object obj, float cashSince)
			{
				((Type866_B)obj).CashSince = cashSince;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CashSince",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("CashSince", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo39);
		JsonPropertyInfoValues<List<Type1327_B>> propertyInfo40 = new JsonPropertyInfoValues<List<Type1327_B>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = (object obj) => ((Type866_B)obj).Cash,
			Setter = delegate(object obj, List<Type1327_B>? value)
			{
				((Type866_B)obj).Cash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Cash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1327_B>), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo40);
		JsonPropertyInfoValues<float> propertyInfo41 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AvgStars",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("AvgStars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo41);
		JsonPropertyInfoValues<long> propertyInfo42 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Expenses",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Expenses", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo42);
		JsonPropertyInfoValues<long> propertyInfo43 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type866_B),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Net",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type866_B).GetProperty("Net", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo43);
		return array;
	}

	private void Method7872_A(Utf8JsonWriter P_0, Type866_B? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field8944_aM, value.Income);
		P_0.WriteNumber(field8945_am, value.Tips);
		P_0.WriteNumber(field8946_aN, value.PartsCost);
		P_0.WriteNumber(field8947_an, value.UpgradeCost);
		P_0.WriteNumber(field8948_aO, value.Rent);
		P_0.WriteNumber(field8949_ao, value.Power);
		P_0.WriteNumber(field8950_aP, value.Salaries);
		P_0.WriteNumber(field8951_ap, value.Overtime);
		P_0.WriteNumber(field8952_aQ, value.OvertimeHours);
		P_0.WriteNumber(field8953_aq, value.Served);
		P_0.WriteNumber(field8954_aR, value.Accepted);
		P_0.WriteNumber(field8874_D, value.Lost);
		P_0.WriteNumber(field8955_ar, value.Failed);
		P_0.WriteNumber(field8956_aS, value.StarsSum);
		P_0.WriteNumber(field8957_as, value.StarsCount);
		P_0.WriteNumber(field8958_aT, value.RepStart);
		P_0.WriteNumber(field8959_at, value.RepEnd);
		P_0.WriteNumber(field8960_aU, value.XpGained);
		P_0.WriteNumber(field8961_au, value.Perfects);
		P_0.WriteNumber(field8962_aV, value.Installment);
		P_0.WriteNumber(field8963_av, value.Unpaid);
		P_0.WriteNumber(field8964_aW, value.RestoCost);
		P_0.WriteNumber(field8965_aw, value.RestoSales);
		P_0.WriteNumber(field8966_aX, value.EventCost);
		P_0.WriteNumber(field8967_ax, value.NoTool);
		P_0.WriteNumber(field8968_aY, value.NoToolValue);
		P_0.WriteNumber(field8969_ay, value.NoPc);
		P_0.WriteNumber(field8970_aZ, value.DataSales);
		P_0.WriteNumber(field8971_az, value.DataSold);
		P_0.WriteNumber(field8972_BA, value.DataCost);
		P_0.WriteNumber(field8973_Ba, value.DataAsked);
		P_0.WriteNumber(field8974_BB, value.QrisRefused);
		P_0.WriteNumber(field8975_Bb, value.Sponsor);
		P_0.WriteBoolean(field8976_BC, value.SponsorAuto);
		P_0.WriteNumber(field8977_Bc, value.PcDeposits);
		P_0.WritePropertyName(field8978_BD);
		Method7892_A(P_0, value.Kasir);
		P_0.WriteNumber(field8979_Bd, value.CashStart);
		P_0.WriteNumber(field8980_BE, value.CashSince);
		P_0.WritePropertyName(field8981_Be);
		Method8047_A(P_0, value.Cash);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1104_i> Method7874_k(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1104_i> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1104_i> objectInfo = new JsonObjectInfoValues<Type1104_i>
			{
				ObjectCreator = () => new Type1104_i(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7875_L(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1104_i).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7876_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7875_L(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1104_i),
			Converter = null,
			Getter = (object obj) => ((Type1104_i)obj).Title,
			Setter = delegate(object obj, string? value)
			{
				((Type1104_i)obj).Title = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Title",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1104_i).GetProperty("Title", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1104_i),
			Converter = null,
			Getter = (object obj) => ((Type1104_i)obj).Key,
			Setter = delegate(object obj, string? value)
			{
				((Type1104_i)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1104_i).GetProperty("Key", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<float> propertyInfo3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1104_i),
			Converter = null,
			Getter = (object obj) => ((Type1104_i)obj).Score,
			Setter = delegate(object obj, float score)
			{
				((Type1104_i)obj).Score = score;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Score",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1104_i).GetProperty("Score", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1104_i),
			Converter = null,
			Getter = (object obj) => ((Type1104_i)obj).Part,
			Setter = delegate(object obj, string? value)
			{
				((Type1104_i)obj).Part = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Part",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1104_i).GetProperty("Part", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method7876_A(Utf8JsonWriter P_0, Type1104_i? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8982_BF, value.Title);
		P_0.WriteString(field8983_Bf, value.Key);
		P_0.WriteNumber(field8984_BG, value.Score);
		P_0.WriteString(field8985_Bg, value.Part);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1105_J> Method7878_l(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1105_J> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1105_J> objectInfo = new JsonObjectInfoValues<Type1105_J>
			{
				ObjectCreator = () => new Type1105_J(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7879_M(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1105_J).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7880_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7879_M(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[10];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).CauseId,
			Setter = delegate(object obj, string? value)
			{
				((Type1105_J)obj).CauseId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CauseId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("CauseId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).Guided,
			Setter = delegate(object obj, bool guided)
			{
				((Type1105_J)obj).Guided = guided;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Guided",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("Guided", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).CoverOff,
			Setter = delegate(object obj, bool coverOff)
			{
				((Type1105_J)obj).CoverOff = coverOff;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CoverOff",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("CoverOff", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).Cleaned,
			Setter = delegate(object obj, bool cleaned)
			{
				((Type1105_J)obj).Cleaned = cleaned;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cleaned",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("Cleaned", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<List<int>> propertyInfo5 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).PadsDone,
			Setter = delegate(object obj, List<int>? value)
			{
				((Type1105_J)obj).PadsDone = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PadsDone",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("PadsDone", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<int>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<List<string>> propertyInfo6 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).Replaced,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1105_J)obj).Replaced = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Replaced",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("Replaced", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<List<Type1104_i>> propertyInfo7 = new JsonPropertyInfoValues<List<Type1104_i>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).Log,
			Setter = delegate(object obj, List<Type1104_i>? value)
			{
				((Type1105_J)obj).Log = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Log",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("Log", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1104_i>), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<List<float>> propertyInfo8 = new JsonPropertyInfoValues<List<float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).Readings,
			Setter = delegate(object obj, List<float>? value)
			{
				((Type1105_J)obj).Readings = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Readings",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("Readings", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<float>), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).Tests,
			Setter = delegate(object obj, int tests)
			{
				((Type1105_J)obj).Tests = tests;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tests",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("Tests", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1105_J),
			Converter = null,
			Getter = (object obj) => ((Type1105_J)obj).LastTest,
			Setter = delegate(object obj, int lastTest)
			{
				((Type1105_J)obj).LastTest = lastTest;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastTest",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1105_J).GetProperty("LastTest", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		return array;
	}

	private void Method7880_A(Utf8JsonWriter P_0, Type1105_J? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8986_BH, value.CauseId);
		P_0.WriteBoolean(field8987_Bh, value.Guided);
		P_0.WriteBoolean(field8988_BI, value.CoverOff);
		P_0.WriteBoolean(field8989_Bi, value.Cleaned);
		P_0.WritePropertyName(field8990_BJ);
		Method8098_A(P_0, value.PadsDone);
		P_0.WritePropertyName(field8991_Bj);
		Method8104_A(P_0, value.Replaced);
		P_0.WritePropertyName(field8887_j);
		Method8056_A(P_0, value.Log);
		P_0.WritePropertyName(field8992_BK);
		Method8038_A(P_0, value.Readings);
		P_0.WriteNumber(field8993_Bk, value.Tests);
		P_0.WriteNumber(field8994_BL, value.LastTest);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type867_b> Method7882_m(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type867_b> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type867_b> objectInfo = new JsonObjectInfoValues<Type867_b>
			{
				ObjectCreator = () => new Type867_b(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7883_N(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type867_b).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7884_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7883_N(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[43];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Version,
			Setter = delegate(object obj, int version)
			{
				((Type867_b)obj).Version = version;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type867_b)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Uji,
			Setter = delegate(object obj, bool uji)
			{
				((Type867_b)obj).Uji = uji;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Uji",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Uji", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<float> propertyInfo4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type867_b)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Money,
			Setter = delegate(object obj, long money)
			{
				((Type867_b)obj).Money = money;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Money",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Money", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<float> propertyInfo6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Reputation,
			Setter = delegate(object obj, float reputation)
			{
				((Type867_b)obj).Reputation = reputation;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reputation",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Reputation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Xp,
			Setter = delegate(object obj, int xp)
			{
				((Type867_b)obj).Xp = xp;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Xp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Xp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Level,
			Setter = delegate(object obj, int level)
			{
				((Type867_b)obj).Level = level;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Level",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Level", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo9 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Inventory,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type867_b)obj).Inventory = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Inventory",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Inventory", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo10 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).ToolLevels,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type867_b)obj).ToolLevels = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ToolLevels",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("ToolLevels", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<List<string>> propertyInfo11 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Upgrades,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type867_b)obj).Upgrades = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Upgrades",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Upgrades", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<List<Type863_A>> propertyInfo12 = new JsonPropertyInfoValues<List<Type863_A>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Tickets,
			Setter = delegate(object obj, List<Type863_A>? value)
			{
				((Type867_b)obj).Tickets = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tickets",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Tickets", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type863_A>), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<List<Type865_a>> propertyInfo13 = new JsonPropertyInfoValues<List<Type865_a>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Pickups,
			Setter = delegate(object obj, List<Type865_a>? value)
			{
				((Type867_b)obj).Pickups = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pickups",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Pickups", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type865_a>), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).NextTicketNo,
			Setter = delegate(object obj, int nextTicketNo)
			{
				((Type867_b)obj).NextTicketNo = nextTicketNo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextTicketNo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("NextTicketNo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).NextCustomerId,
			Setter = delegate(object obj, int nextCustomerId)
			{
				((Type867_b)obj).NextCustomerId = nextCustomerId;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextCustomerId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("NextCustomerId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<Type866_B> propertyInfo16 = new JsonPropertyInfoValues<Type866_B>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Today,
			Setter = delegate(object obj, Type866_B? value)
			{
				((Type867_b)obj).Today = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Today",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Today", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type866_B), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<List<Type866_B>> propertyInfo17 = new JsonPropertyInfoValues<List<Type866_B>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).History,
			Setter = delegate(object obj, List<Type866_B>? value)
			{
				((Type867_b)obj).History = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "History",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("History", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type866_B>), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<long> propertyInfo18 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).TotalIncome,
			Setter = delegate(object obj, long totalIncome)
			{
				((Type867_b)obj).TotalIncome = totalIncome;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalIncome",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("TotalIncome", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<int> propertyInfo19 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).TotalServed,
			Setter = delegate(object obj, int totalServed)
			{
				((Type867_b)obj).TotalServed = totalServed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalServed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("TotalServed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<Dictionary<string, bool>> propertyInfo20 = new JsonPropertyInfoValues<Dictionary<string, bool>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Flags,
			Setter = delegate(object obj, Dictionary<string, bool>? value)
			{
				((Type867_b)obj).Flags = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Flags",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Flags", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, bool>), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		JsonPropertyInfoValues<int> propertyInfo21 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Seed,
			Setter = delegate(object obj, int seed)
			{
				((Type867_b)obj).Seed = seed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Seed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo21);
		JsonPropertyInfoValues<double> propertyInfo22 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).PlaySeconds,
			Setter = delegate(object obj, double playSeconds)
			{
				((Type867_b)obj).PlaySeconds = playSeconds;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PlaySeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("PlaySeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo22);
		JsonPropertyInfoValues<bool> propertyInfo23 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Rintisan,
			Setter = delegate(object obj, bool rintisan)
			{
				((Type867_b)obj).Rintisan = rintisan;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rintisan",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Rintisan", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo23);
		JsonPropertyInfoValues<int> propertyInfo24 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Stage,
			Setter = delegate(object obj, int stage)
			{
				((Type867_b)obj).Stage = stage;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Stage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo24);
		JsonPropertyInfoValues<int> propertyInfo25 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Difficulty,
			Setter = delegate(object obj, int difficulty)
			{
				((Type867_b)obj).Difficulty = difficulty;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Difficulty",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Difficulty", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo25);
		JsonPropertyInfoValues<float> propertyInfo26 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stars",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Stars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo26);
		JsonPropertyInfoValues<object> propertyInfo27 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LevelDef",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo27);
		JsonPropertyInfoValues<int> propertyInfo28 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "XpForNext",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("XpForNext", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo28);
		JsonPropertyInfoValues<float> propertyInfo29 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LevelProgress",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("LevelProgress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo29);
		JsonPropertyInfoValues<Type989_s> propertyInfo30 = new JsonPropertyInfoValues<Type989_s>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Rank,
			Setter = delegate(object obj, Type989_s? value)
			{
				((Type867_b)obj).Rank = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rank",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Rank", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type989_s), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo30);
		JsonPropertyInfoValues<Dictionary<string, Type1201_B>> propertyInfo31 = new JsonPropertyInfoValues<Dictionary<string, Type1201_B>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Staff,
			Setter = delegate(object obj, Dictionary<string, Type1201_B>? value)
			{
				((Type867_b)obj).Staff = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Staff",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Staff", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, Type1201_B>), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo31);
		JsonPropertyInfoValues<Type1214_e> propertyInfo32 = new JsonPropertyInfoValues<Type1214_e>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Absen,
			Setter = delegate(object obj, Type1214_e? value)
			{
				((Type867_b)obj).Absen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Absen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Absen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1214_e), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo32);
		JsonPropertyInfoValues<Type1269_h> propertyInfo33 = new JsonPropertyInfoValues<Type1269_h>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Conflict,
			Setter = delegate(object obj, Type1269_h? value)
			{
				((Type867_b)obj).Conflict = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Conflict",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Conflict", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1269_h), Array.Empty<Type>(), null)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo33);
		JsonPropertyInfoValues<Type1292_O> propertyInfo34 = new JsonPropertyInfoValues<Type1292_O>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Kasir,
			Setter = delegate(object obj, Type1292_O? value)
			{
				((Type867_b)obj).Kasir = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kasir",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Kasir", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1292_O), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo34);
		JsonPropertyInfoValues<Type1296_Q> propertyInfo35 = new JsonPropertyInfoValues<Type1296_Q>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Letter,
			Setter = delegate(object obj, Type1296_Q? value)
			{
				((Type867_b)obj).Letter = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Letter",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Letter", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1296_Q), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo35);
		JsonPropertyInfoValues<Type1304_s> propertyInfo36 = new JsonPropertyInfoValues<Type1304_s>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Loft,
			Setter = delegate(object obj, Type1304_s? value)
			{
				((Type867_b)obj).Loft = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loft",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Loft", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1304_s), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo36);
		JsonPropertyInfoValues<Type1320_x> propertyInfo37 = new JsonPropertyInfoValues<Type1320_x>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Pc,
			Setter = delegate(object obj, Type1320_x? value)
			{
				((Type867_b)obj).Pc = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Pc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1320_x), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo37);
		JsonPropertyInfoValues<Type1324_z> propertyInfo38 = new JsonPropertyInfoValues<Type1324_z>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Pos,
			Setter = delegate(object obj, Type1324_z? value)
			{
				((Type867_b)obj).Pos = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pos",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Pos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1324_z), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo38);
		JsonPropertyInfoValues<int> propertyInfo39 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).ParcelRushDay,
			Setter = delegate(object obj, int parcelRushDay)
			{
				((Type867_b)obj).ParcelRushDay = parcelRushDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ParcelRushDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("ParcelRushDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo39);
		JsonPropertyInfoValues<Type1329_C> propertyInfo40 = new JsonPropertyInfoValues<Type1329_C>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Lembur,
			Setter = delegate(object obj, Type1329_C? value)
			{
				((Type867_b)obj).Lembur = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Lembur",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Lembur", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1329_C), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo40);
		JsonPropertyInfoValues<Type1331_D> propertyInfo41 = new JsonPropertyInfoValues<Type1331_D>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Resume,
			Setter = delegate(object obj, Type1331_D? value)
			{
				((Type867_b)obj).Resume = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Resume",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Resume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1331_D), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo41);
		JsonPropertyInfoValues<Type1348_L> propertyInfo42 = new JsonPropertyInfoValues<Type1348_L>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Trx,
			Setter = delegate(object obj, Type1348_L? value)
			{
				((Type867_b)obj).Trx = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Trx",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Trx", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1348_L), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo42);
		JsonPropertyInfoValues<Type1352_M> propertyInfo43 = new JsonPropertyInfoValues<Type1352_M>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type867_b),
			Converter = null,
			Getter = (object obj) => ((Type867_b)obj).Vlog,
			Setter = delegate(object obj, Type1352_M? value)
			{
				((Type867_b)obj).Vlog = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Vlog",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type867_b).GetProperty("Vlog", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1352_M), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo43);
		return array;
	}

	private void Method7884_A(Utf8JsonWriter P_0, Type867_b? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8995_Bl, value.Version);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteBoolean(field8996_BM, value.Uji);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteNumber(field8997_Bm, value.Money);
		P_0.WriteNumber(field8998_BN, value.Reputation);
		P_0.WriteNumber(field8999_Bn, value.Xp);
		P_0.WriteNumber(field9000_BO, value.Level);
		P_0.WritePropertyName(field9001_Bo);
		Method8032_A(P_0, value.Inventory);
		P_0.WritePropertyName(field9002_BP);
		Method8032_A(P_0, value.ToolLevels);
		P_0.WritePropertyName(field9003_Bp);
		Method8104_A(P_0, value.Upgrades);
		P_0.WritePropertyName(field9004_BQ);
		Method8086_A(P_0, value.Tickets);
		P_0.WritePropertyName(field9005_Bq);
		Method8077_A(P_0, value.Pickups);
		P_0.WriteNumber(field9006_BR, value.NextTicketNo);
		P_0.WriteNumber(field9007_Br, value.NextCustomerId);
		P_0.WritePropertyName(field9008_BS);
		Method7872_A(P_0, value.Today);
		P_0.WritePropertyName(field9009_Bs);
		Method8053_A(P_0, value.History);
		P_0.WriteNumber(field9010_BT, value.TotalIncome);
		P_0.WriteNumber(field9011_Bt, value.TotalServed);
		P_0.WritePropertyName(field9012_BU);
		Method8023_A(P_0, value.Flags);
		P_0.WriteNumber(field9013_Bu, value.Seed);
		P_0.WriteNumber(field9014_BV, value.PlaySeconds);
		P_0.WriteBoolean(field9015_Bv, value.Rintisan);
		P_0.WriteNumber(field9016_BW, value.Stage);
		P_0.WriteNumber(field9017_Bw, value.Difficulty);
		P_0.WritePropertyName(field9018_BX);
		Method7962_A(P_0, value.Rank);
		P_0.WritePropertyName(field9019_Bx);
		Method8029_A(P_0, value.Staff);
		P_0.WritePropertyName(field9020_BY);
		Method7848_A(P_0, value.Absen);
		P_0.WritePropertyName(field9021_By);
		Method7864_A(P_0, value.Conflict);
		P_0.WritePropertyName(field8978_BD);
		Method7900_A(P_0, value.Kasir);
		P_0.WritePropertyName(field9022_BZ);
		Method7916_A(P_0, value.Letter);
		P_0.WritePropertyName(field9023_Bz);
		Method7924_A(P_0, value.Loft);
		P_0.WritePropertyName(field9024_bA);
		Method7944_A(P_0, value.Pc);
		P_0.WritePropertyName(field9025_ba);
		Method7952_A(P_0, value.Pos);
		P_0.WriteNumber(field9026_bB, value.ParcelRushDay);
		P_0.WritePropertyName(field9027_bb);
		Method7932_A(P_0, value.Lembur);
		P_0.WritePropertyName(field9028_bC);
		Method7970_A(P_0, value.Resume);
		P_0.WritePropertyName(field9029_bc);
		Method8004_A(P_0, value.Trx);
		P_0.WritePropertyName(field9030_bD);
		Method8014_A(P_0, value.Vlog);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1307_T> Method7886_n(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1307_T> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1307_T> objectInfo = new JsonObjectInfoValues<Type1307_T>
			{
				ObjectCreator = () => new Type1307_T(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7887_O(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1307_T).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7888_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7887_O(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1307_T),
			Converter = null,
			Getter = (object obj) => ((Type1307_T)obj).No,
			Setter = delegate(object obj, int no)
			{
				((Type1307_T)obj).No = no;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "No",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1307_T).GetProperty("No", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1307_T),
			Converter = null,
			Getter = (object obj) => ((Type1307_T)obj).DefId,
			Setter = delegate(object obj, string? value)
			{
				((Type1307_T)obj).DefId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DefId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1307_T).GetProperty("DefId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1307_T),
			Converter = null,
			Getter = (object obj) => ((Type1307_T)obj).Seed,
			Setter = delegate(object obj, int seed)
			{
				((Type1307_T)obj).Seed = seed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1307_T).GetProperty("Seed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1307_T),
			Converter = null,
			Getter = (object obj) => ((Type1307_T)obj).Cond,
			Setter = delegate(object obj, int cond)
			{
				((Type1307_T)obj).Cond = cond;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cond",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1307_T).GetProperty("Cond", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1307_T),
			Converter = null,
			Getter = (object obj) => ((Type1307_T)obj).Price,
			Setter = delegate(object obj, long price)
			{
				((Type1307_T)obj).Price = price;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Price",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1307_T).GetProperty("Price", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<List<string>> propertyInfo6 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1307_T),
			Converter = null,
			Getter = (object obj) => ((Type1307_T)obj).Layers,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1307_T)obj).Layers = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Layers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1307_T).GetProperty("Layers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		return array;
	}

	private void Method7888_A(Utf8JsonWriter P_0, Type1307_T? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9031_bd, value.No);
		P_0.WriteString(field8895_n, value.DefId);
		P_0.WriteNumber(field9013_Bu, value.Seed);
		P_0.WriteNumber(field9032_bE, value.Cond);
		P_0.WriteNumber(field9033_be, value.Price);
		P_0.WritePropertyName(field9034_bF);
		Method8104_A(P_0, value.Layers);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1293_o> Method7890_o(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1293_o> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1293_o> objectInfo = new JsonObjectInfoValues<Type1293_o>
			{
				ObjectCreator = () => new Type1293_o(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7891_P(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1293_o).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7892_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7891_P(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Taken,
			Setter = delegate(object obj, int taken)
			{
				((Type1293_o)obj).Taken = taken;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Taken",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Taken", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Discounts,
			Setter = delegate(object obj, int discounts)
			{
				((Type1293_o)obj).Discounts = discounts;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Discounts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Discounts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Discount,
			Setter = delegate(object obj, long discount)
			{
				((Type1293_o)obj).Discount = discount;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Discount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Discount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Turned,
			Setter = delegate(object obj, int turned)
			{
				((Type1293_o)obj).Turned = turned;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Turned",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Turned", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Tomorrow,
			Setter = delegate(object obj, int tomorrow)
			{
				((Type1293_o)obj).Tomorrow = tomorrow;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tomorrow",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Tomorrow", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Claims,
			Setter = delegate(object obj, int claims)
			{
				((Type1293_o)obj).Claims = claims;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Claims",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Claims", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Caught,
			Setter = delegate(object obj, int caught)
			{
				((Type1293_o)obj).Caught = caught;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Caught",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Caught", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Calls,
			Setter = delegate(object obj, int calls)
			{
				((Type1293_o)obj).Calls = calls;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Calls",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Calls", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Held,
			Setter = delegate(object obj, int held)
			{
				((Type1293_o)obj).Held = held;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Held",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Held", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Walked,
			Setter = delegate(object obj, int walked)
			{
				((Type1293_o)obj).Walked = walked;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Walked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Walked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<bool> propertyInfo11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Home,
			Setter = delegate(object obj, bool home)
			{
				((Type1293_o)obj).Home = home;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Home",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Home", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).LastDay,
			Setter = delegate(object obj, bool lastDay)
			{
				((Type1293_o)obj).LastDay = lastDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("LastDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1293_o),
			Converter = null,
			Getter = (object obj) => ((Type1293_o)obj).Any,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Any",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1293_o).GetProperty("Any", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		return array;
	}

	private void Method7892_A(Utf8JsonWriter P_0, Type1293_o? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9035_bf, value.Taken);
		P_0.WriteNumber(field9036_bG, value.Discounts);
		P_0.WriteNumber(field9037_bg, value.Discount);
		P_0.WriteNumber(field9038_bH, value.Turned);
		P_0.WriteNumber(field9039_bh, value.Tomorrow);
		P_0.WriteNumber(field8918_Z, value.Claims);
		P_0.WriteNumber(field9040_bI, value.Caught);
		P_0.WriteNumber(field9041_bi, value.Calls);
		P_0.WriteNumber(field9042_bJ, value.Held);
		P_0.WriteNumber(field9043_bj, value.Walked);
		P_0.WriteBoolean(field9044_bK, value.Home);
		P_0.WriteBoolean(field9045_bk, value.LastDay);
		P_0.WriteBoolean(field9046_bL, value.Any);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1291_n> Method7894_p(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1291_n> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1291_n> objectInfo = new JsonObjectInfoValues<Type1291_n>
			{
				ObjectCreator = () => new Type1291_n(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7895_Q(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1291_n).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7896_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7895_Q(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).DeviceId,
			Setter = delegate(object obj, string? value)
			{
				((Type1291_n)obj).DeviceId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DeviceId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("DeviceId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).FaultId,
			Setter = delegate(object obj, string? value)
			{
				((Type1291_n)obj).FaultId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FaultId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("FaultId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).Complaint,
			Setter = delegate(object obj, string? value)
			{
				((Type1291_n)obj).Complaint = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Complaint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("Complaint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<Type862_z> propertyInfo4 = new JsonPropertyInfoValues<Type862_z>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).Customer,
			Setter = delegate(object obj, Type862_z? value)
			{
				((Type1291_n)obj).Customer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Customer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("Customer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type862_z), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).Seed,
			Setter = delegate(object obj, int seed)
			{
				((Type1291_n)obj).Seed = seed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("Seed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1291_n)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<float> propertyInfo7 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1291_n),
			Converter = null,
			Getter = (object obj) => ((Type1291_n)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type1291_n)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1291_n).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		return array;
	}

	private void Method7896_A(Utf8JsonWriter P_0, Type1291_n? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field9047_bl, value.DeviceId);
		P_0.WriteString(field9048_bM, value.FaultId);
		P_0.WriteString(field9049_bm, value.Complaint);
		P_0.WritePropertyName(field9050_bN);
		Method7868_A(P_0, value.Customer);
		P_0.WriteNumber(field9013_Bu, value.Seed);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1292_O> Method7898_q(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1292_O> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1292_O> objectInfo = new JsonObjectInfoValues<Type1292_O>
			{
				ObjectCreator = () => new Type1292_O(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7899_R(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1292_O).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7900_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7899_R(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[20];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Init,
			Setter = delegate(object obj, bool init)
			{
				((Type1292_O)obj).Init = init;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Init",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Init", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Accept,
			Setter = delegate(object obj, int accept)
			{
				((Type1292_O)obj).Accept = accept;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Accept",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Accept", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Haggle,
			Setter = delegate(object obj, int haggle)
			{
				((Type1292_O)obj).Haggle = haggle;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Haggle",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Haggle", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Claim,
			Setter = delegate(object obj, int claim)
			{
				((Type1292_O)obj).Claim = claim;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Claim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Claim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Full,
			Setter = delegate(object obj, int full)
			{
				((Type1292_O)obj).Full = full;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Full",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Full", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Reserve,
			Setter = delegate(object obj, int reserve)
			{
				((Type1292_O)obj).Reserve = reserve;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reserve",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Reserve", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Teliti,
			Setter = delegate(object obj, bool teliti)
			{
				((Type1292_O)obj).Teliti = teliti;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Teliti",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Teliti", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Tawar,
			Setter = delegate(object obj, bool tawar)
			{
				((Type1292_O)obj).Tawar = tawar;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tawar",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Tawar", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Course,
			Setter = delegate(object obj, string? value)
			{
				((Type1292_O)obj).Course = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Course",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Course", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).CourseDay,
			Setter = delegate(object obj, int courseDay)
			{
				((Type1292_O)obj).CourseDay = courseDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CourseDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("CourseDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<bool> propertyInfo11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Home,
			Setter = delegate(object obj, bool home)
			{
				((Type1292_O)obj).Home = home;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Home",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Home", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).HomeFrom,
			Setter = delegate(object obj, int homeFrom)
			{
				((Type1292_O)obj).HomeFrom = homeFrom;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeFrom",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("HomeFrom", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).PaidDay,
			Setter = delegate(object obj, int paidDay)
			{
				((Type1292_O)obj).PaidDay = paidDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PaidDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("PaidDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).BackDay,
			Setter = delegate(object obj, int backDay)
			{
				((Type1292_O)obj).BackDay = backDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BackDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("BackDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).HomeCount,
			Setter = delegate(object obj, int homeCount)
			{
				((Type1292_O)obj).HomeCount = homeCount;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeCount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("HomeCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Fails,
			Setter = delegate(object obj, int fails)
			{
				((Type1292_O)obj).Fails = fails;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fails",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Fails", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<bool> propertyInfo17 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).HomeTold,
			Setter = delegate(object obj, bool homeTold)
			{
				((Type1292_O)obj).HomeTold = homeTold;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeTold",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("HomeTold", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<bool> propertyInfo18 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).HomeSeen,
			Setter = delegate(object obj, bool homeSeen)
			{
				((Type1292_O)obj).HomeSeen = homeSeen;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeSeen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("HomeSeen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<int> propertyInfo19 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).ChildDay,
			Setter = delegate(object obj, int childDay)
			{
				((Type1292_O)obj).ChildDay = childDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ChildDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("ChildDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<List<Type1291_n>> propertyInfo20 = new JsonPropertyInfoValues<List<Type1291_n>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1292_O),
			Converter = null,
			Getter = (object obj) => ((Type1292_O)obj).Returns,
			Setter = delegate(object obj, List<Type1291_n>? value)
			{
				((Type1292_O)obj).Returns = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Returns",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1292_O).GetProperty("Returns", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1291_n>), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		return array;
	}

	private void Method7900_A(Utf8JsonWriter P_0, Type1292_O? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteBoolean(field9051_bn, value.Init);
		P_0.WriteNumber(field9052_bO, value.Accept);
		P_0.WriteNumber(field9053_bo, value.Haggle);
		P_0.WriteNumber(field9054_bP, value.Claim);
		P_0.WriteNumber(field9055_bp, value.Full);
		P_0.WriteNumber(field9056_bQ, value.Reserve);
		P_0.WriteBoolean(field9057_bq, value.Teliti);
		P_0.WriteBoolean(field9058_bR, value.Tawar);
		P_0.WriteString(field9059_br, value.Course);
		P_0.WriteNumber(field9060_bS, value.CourseDay);
		P_0.WriteBoolean(field9044_bK, value.Home);
		P_0.WriteNumber(field9061_bs, value.HomeFrom);
		P_0.WriteNumber(field9062_bT, value.PaidDay);
		P_0.WriteNumber(field9063_bt, value.BackDay);
		P_0.WriteNumber(field9064_bU, value.HomeCount);
		P_0.WriteNumber(field9065_bu, value.Fails);
		P_0.WriteBoolean(field9066_bV, value.HomeTold);
		P_0.WriteBoolean(field9067_bv, value.HomeSeen);
		P_0.WriteNumber(field9068_bW, value.ChildDay);
		P_0.WritePropertyName(field9069_bw);
		Method8062_A(P_0, value.Returns);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1301_r> Method7902_r(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1301_r> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1301_r> objectInfo = new JsonObjectInfoValues<Type1301_r>
			{
				ObjectCreator = () => new Type1301_r(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7903_S(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1301_r).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7904_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7903_S(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[14];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).NextDay,
			Setter = delegate(object obj, int nextDay)
			{
				((Type1301_r)obj).NextDay = nextDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("NextDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).NextMinute,
			Setter = delegate(object obj, float nextMinute)
			{
				((Type1301_r)obj).NextMinute = nextMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("NextMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Count,
			Setter = delegate(object obj, int count)
			{
				((Type1301_r)obj).Count = count;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).VisitDay,
			Setter = delegate(object obj, int visitDay)
			{
				((Type1301_r)obj).VisitDay = visitDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VisitDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("VisitDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Who,
			Setter = delegate(object obj, string? value)
			{
				((Type1301_r)obj).Who = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Who",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Who", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<Type1114_k> propertyInfo6 = new JsonPropertyInfoValues<Type1114_k>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Want,
			Setter = delegate(object obj, Type1114_k? value)
			{
				((Type1301_r)obj).Want = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Want",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Want", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1114_k), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).ForOrder,
			Setter = delegate(object obj, bool forOrder)
			{
				((Type1301_r)obj).ForOrder = forOrder;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ForOrder",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("ForOrder", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Answer,
			Setter = delegate(object obj, int answer)
			{
				((Type1301_r)obj).Answer = answer;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Answer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Answer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Over,
			Setter = delegate(object obj, bool over)
			{
				((Type1301_r)obj).Over = over;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Over",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Over", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).LastWho,
			Setter = delegate(object obj, string? value)
			{
				((Type1301_r)obj).LastWho = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastWho",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("LastWho", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo11 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Trust,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1301_r)obj).Trust = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Trust",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Trust", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<List<Type1300_R>> propertyInfo12 = new JsonPropertyInfoValues<List<Type1300_R>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Orders,
			Setter = delegate(object obj, List<Type1300_R>? value)
			{
				((Type1301_r)obj).Orders = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Orders",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Orders", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1300_R>), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<List<string>> propertyInfo13 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).Known,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1301_r)obj).Known = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Known",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("Known", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1301_r),
			Converter = null,
			Getter = (object obj) => ((Type1301_r)obj).NextWho,
			Setter = delegate(object obj, string? value)
			{
				((Type1301_r)obj).NextWho = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextWho",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1301_r).GetProperty("NextWho", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		return array;
	}

	private void Method7904_A(Utf8JsonWriter P_0, Type1301_r? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9070_bX, value.NextDay);
		P_0.WriteNumber(field9071_bx, value.NextMinute);
		P_0.WriteNumber(field9072_bY, value.Count);
		P_0.WriteNumber(field9073_by, value.VisitDay);
		P_0.WriteString(field8891_l, value.Who);
		P_0.WritePropertyName(field8892_M);
		Method7860_A(P_0, value.Want);
		P_0.WriteBoolean(field9074_bZ, value.ForOrder);
		P_0.WriteNumber(field9075_bz, value.Answer);
		P_0.WriteBoolean(field9076_CA, value.Over);
		P_0.WriteString(field9077_Ca, value.LastWho);
		P_0.WritePropertyName(field9078_CB);
		Method8032_A(P_0, value.Trust);
		P_0.WritePropertyName(field9079_Cb);
		Method8050_A(P_0, value.Orders);
		P_0.WritePropertyName(field9080_CC);
		Method8104_A(P_0, value.Known);
		P_0.WriteString(field9081_Cc, value.NextWho);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1120_M> Method7906_s(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1120_M> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1120_M> objectInfo = new JsonObjectInfoValues<Type1120_M>
			{
				ObjectCreator = () => new Type1120_M(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7907_T(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1120_M).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7908_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7907_T(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1120_M),
			Converter = null,
			Getter = (object obj) => ((Type1120_M)obj).Key,
			Setter = delegate(object obj, string? value)
			{
				((Type1120_M)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1120_M).GetProperty("Key", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1120_M),
			Converter = null,
			Getter = (object obj) => ((Type1120_M)obj).Fungsi,
			Setter = delegate(object obj, int fungsi)
			{
				((Type1120_M)obj).Fungsi = fungsi;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fungsi",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1120_M).GetProperty("Fungsi", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1120_M),
			Converter = null,
			Getter = (object obj) => ((Type1120_M)obj).Asli,
			Setter = delegate(object obj, int asli)
			{
				((Type1120_M)obj).Asli = asli;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Asli",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1120_M).GetProperty("Asli", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1120_M),
			Converter = null,
			Getter = (object obj) => ((Type1120_M)obj).Medal,
			Setter = delegate(object obj, int medal)
			{
				((Type1120_M)obj).Medal = medal;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Medal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1120_M).GetProperty("Medal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1120_M),
			Converter = null,
			Getter = (object obj) => ((Type1120_M)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1120_M)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1120_M).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1120_M),
			Converter = null,
			Getter = (object obj) => ((Type1120_M)obj).Count,
			Setter = delegate(object obj, int count)
			{
				((Type1120_M)obj).Count = count;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1120_M).GetProperty("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		return array;
	}

	private void Method7908_A(Utf8JsonWriter P_0, Type1120_M? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8983_Bf, value.Key);
		P_0.WriteNumber(field9082_CD, value.Fungsi);
		P_0.WriteNumber(field9083_Cd, value.Asli);
		P_0.WriteNumber(field9084_CE, value.Medal);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field9072_bY, value.Count);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1213_E> Method7910_t(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1213_E> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1213_E> objectInfo = new JsonObjectInfoValues<Type1213_E>
			{
				ObjectCreator = () => new Type1213_E(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7911_U(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1213_E).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7912_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7911_U(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1213_E),
			Converter = null,
			Getter = (object obj) => ((Type1213_E)obj).AskDay,
			Setter = delegate(object obj, int askDay)
			{
				((Type1213_E)obj).AskDay = askDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AskDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1213_E).GetProperty("AskDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1213_E),
			Converter = null,
			Getter = (object obj) => ((Type1213_E)obj).Id,
			Setter = delegate(object obj, string? value)
			{
				((Type1213_E)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1213_E).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1213_E),
			Converter = null,
			Getter = (object obj) => ((Type1213_E)obj).Reason,
			Setter = delegate(object obj, int reason)
			{
				((Type1213_E)obj).Reason = reason;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reason",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1213_E).GetProperty("Reason", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1213_E),
			Converter = null,
			Getter = (object obj) => ((Type1213_E)obj).Choice,
			Setter = delegate(object obj, int choice)
			{
				((Type1213_E)obj).Choice = choice;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Choice",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1213_E).GetProperty("Choice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method7912_A(Utf8JsonWriter P_0, Type1213_E? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9085_Ce, value.AskDay);
		P_0.WriteString(field8870_B, value.Id);
		P_0.WriteNumber(field9086_CF, value.Reason);
		P_0.WriteNumber(field9087_Cf, value.Choice);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1296_Q> Method7914_u(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1296_Q> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1296_Q> objectInfo = new JsonObjectInfoValues<Type1296_Q>
			{
				ObjectCreator = () => new Type1296_Q(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7915_V(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1296_Q).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7916_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7915_V(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).Number,
			Setter = delegate(object obj, string? value)
			{
				((Type1296_Q)obj).Number = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Number",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("Number", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).IssuedAt,
			Setter = delegate(object obj, long issuedAt)
			{
				((Type1296_Q)obj).IssuedAt = issuedAt;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IssuedAt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("IssuedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).Tries,
			Setter = delegate(object obj, int tries)
			{
				((Type1296_Q)obj).Tries = tries;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tries",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("Tries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).Count,
			Setter = delegate(object obj, int count)
			{
				((Type1296_Q)obj).Count = count;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).NextDay,
			Setter = delegate(object obj, int nextDay)
			{
				((Type1296_Q)obj).NextDay = nextDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("NextDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<float> propertyInfo6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).NextMinute,
			Setter = delegate(object obj, float nextMinute)
			{
				((Type1296_Q)obj).NextMinute = nextMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("NextMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<List<string>> propertyInfo7 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1296_Q),
			Converter = null,
			Getter = (object obj) => ((Type1296_Q)obj).Owned,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1296_Q)obj).Owned = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Owned",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1296_Q).GetProperty("Owned", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		return array;
	}

	private void Method7916_A(Utf8JsonWriter P_0, Type1296_Q? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field9088_CG, value.Number);
		P_0.WriteNumber(field9089_Cg, value.IssuedAt);
		P_0.WriteNumber(field9090_CH, value.Tries);
		P_0.WriteNumber(field9072_bY, value.Count);
		P_0.WriteNumber(field9070_bX, value.NextDay);
		P_0.WriteNumber(field9071_bx, value.NextMinute);
		P_0.WritePropertyName(field9091_Ch);
		Method8104_A(P_0, value.Owned);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1311_V> Method7918_v(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1311_V> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1311_V> objectInfo = new JsonObjectInfoValues<Type1311_V>
			{
				ObjectCreator = () => new Type1311_V(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7919_W(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1311_V).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7920_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7919_W(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1311_V),
			Converter = null,
			Getter = (object obj) => ((Type1311_V)obj).NextDay,
			Setter = delegate(object obj, int nextDay)
			{
				((Type1311_V)obj).NextDay = nextDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1311_V).GetProperty("NextDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1311_V),
			Converter = null,
			Getter = (object obj) => ((Type1311_V)obj).NextMinute,
			Setter = delegate(object obj, float nextMinute)
			{
				((Type1311_V)obj).NextMinute = nextMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1311_V).GetProperty("NextMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1311_V),
			Converter = null,
			Getter = (object obj) => ((Type1311_V)obj).Count,
			Setter = delegate(object obj, int count)
			{
				((Type1311_V)obj).Count = count;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1311_V).GetProperty("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1311_V),
			Converter = null,
			Getter = (object obj) => ((Type1311_V)obj).OfferDay,
			Setter = delegate(object obj, int offerDay)
			{
				((Type1311_V)obj).OfferDay = offerDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OfferDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1311_V).GetProperty("OfferDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<List<Type1307_T>> propertyInfo5 = new JsonPropertyInfoValues<List<Type1307_T>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1311_V),
			Converter = null,
			Getter = (object obj) => ((Type1311_V)obj).Offer,
			Setter = delegate(object obj, List<Type1307_T>? value)
			{
				((Type1311_V)obj).Offer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Offer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1311_V).GetProperty("Offer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1307_T>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<List<string>> propertyInfo6 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1311_V),
			Converter = null,
			Getter = (object obj) => ((Type1311_V)obj).Parts,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1311_V)obj).Parts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Parts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1311_V).GetProperty("Parts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		return array;
	}

	private void Method7920_A(Utf8JsonWriter P_0, Type1311_V? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9070_bX, value.NextDay);
		P_0.WriteNumber(field9071_bx, value.NextMinute);
		P_0.WriteNumber(field9072_bY, value.Count);
		P_0.WriteNumber(field9092_CI, value.OfferDay);
		P_0.WritePropertyName(field9093_Ci);
		Method8059_A(P_0, value.Offer);
		P_0.WritePropertyName(field9094_CJ);
		Method8104_A(P_0, value.Parts);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1304_s> Method7922_w(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1304_s> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1304_s> objectInfo = new JsonObjectInfoValues<Type1304_s>
			{
				ObjectCreator = () => new Type1304_s(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7923_X(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1304_s).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7924_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7923_X(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[19];
		JsonPropertyInfoValues<List<Type1120_M>> propertyInfo = new JsonPropertyInfoValues<List<Type1120_M>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Book,
			Setter = delegate(object obj, List<Type1120_M>? value)
			{
				((Type1304_s)obj).Book = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Book",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Book", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1120_M>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<List<string>> propertyInfo2 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).SetsTold,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1304_s)obj).SetsTold = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SetsTold",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("SetsTold", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).BookVer,
			Setter = delegate(object obj, int bookVer)
			{
				((Type1304_s)obj).BookVer = bookVer;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BookVer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("BookVer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).BoughtDay,
			Setter = delegate(object obj, int boughtDay)
			{
				((Type1304_s)obj).BoughtDay = boughtDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoughtDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("BoughtDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).ReadyDay,
			Setter = delegate(object obj, int readyDay)
			{
				((Type1304_s)obj).ReadyDay = readyDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReadyDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("ReadyDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Announced,
			Setter = delegate(object obj, bool announced)
			{
				((Type1304_s)obj).Announced = announced;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Announced",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Announced", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Visited,
			Setter = delegate(object obj, bool visited)
			{
				((Type1304_s)obj).Visited = visited;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Visited",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Visited", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo8 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Pick,
			Setter = delegate(object obj, Dictionary<string, string>? value)
			{
				((Type1304_s)obj).Pick = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pick",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Pick", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, string>), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<List<Type1307_T>> propertyInfo9 = new JsonPropertyInfoValues<List<Type1307_T>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Junk,
			Setter = delegate(object obj, List<Type1307_T>? value)
			{
				((Type1304_s)obj).Junk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Junk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Junk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1307_T>), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<Type1308_t> propertyInfo10 = new JsonPropertyInfoValues<Type1308_t>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Project,
			Setter = delegate(object obj, Type1308_t? value)
			{
				((Type1304_s)obj).Project = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Project",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Project", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1308_t), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<List<Type1309_U>> propertyInfo11 = new JsonPropertyInfoValues<List<Type1309_U>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Shelf,
			Setter = delegate(object obj, List<Type1309_U>? value)
			{
				((Type1304_s)obj).Shelf = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shelf",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Shelf", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1309_U>), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo12 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).OldParts,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1304_s)obj).OldParts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OldParts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("OldParts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<List<Type1310_u>> propertyInfo13 = new JsonPropertyInfoValues<List<Type1310_u>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Orders,
			Setter = delegate(object obj, List<Type1310_u>? value)
			{
				((Type1304_s)obj).Orders = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Orders",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Orders", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1310_u>), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<Type1311_V> propertyInfo14 = new JsonPropertyInfoValues<Type1311_V>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Loak,
			Setter = delegate(object obj, Type1311_V? value)
			{
				((Type1304_s)obj).Loak = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loak",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Loak", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1311_V), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).ItemSeq,
			Setter = delegate(object obj, int itemSeq)
			{
				((Type1304_s)obj).ItemSeq = itemSeq;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ItemSeq",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("ItemSeq", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).NightDay,
			Setter = delegate(object obj, int nightDay)
			{
				((Type1304_s)obj).NightDay = nightDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NightDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("NightDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Restored,
			Setter = delegate(object obj, int restored)
			{
				((Type1304_s)obj).Restored = restored;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Restored",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Restored", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<Type1301_r> propertyInfo18 = new JsonPropertyInfoValues<Type1301_r>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).Klub,
			Setter = delegate(object obj, Type1301_r? value)
			{
				((Type1304_s)obj).Klub = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Klub",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("Klub", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1301_r), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<int> propertyInfo19 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1304_s),
			Converter = null,
			Getter = (object obj) => ((Type1304_s)obj).PriceVer,
			Setter = delegate(object obj, int priceVer)
			{
				((Type1304_s)obj).PriceVer = priceVer;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PriceVer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1304_s).GetProperty("PriceVer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		return array;
	}

	private void Method7924_A(Utf8JsonWriter P_0, Type1304_s? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field9095_Cj);
		Method8065_A(P_0, value.Book);
		P_0.WritePropertyName(field9096_CK);
		Method8104_A(P_0, value.SetsTold);
		P_0.WriteNumber(field9097_Ck, value.BookVer);
		P_0.WriteNumber(field9098_CL, value.BoughtDay);
		P_0.WriteNumber(field9099_Cl, value.ReadyDay);
		P_0.WriteBoolean(field9100_CM, value.Announced);
		P_0.WriteBoolean(field9101_Cm, value.Visited);
		P_0.WritePropertyName(field9102_CN);
		Method8035_A(P_0, value.Pick);
		P_0.WritePropertyName(field9103_Cn);
		Method8059_A(P_0, value.Junk);
		P_0.WritePropertyName(field9104_CO);
		Method7966_A(P_0, value.Project);
		P_0.WritePropertyName(field9105_Co);
		Method8083_A(P_0, value.Shelf);
		P_0.WritePropertyName(field9106_CP);
		Method8032_A(P_0, value.OldParts);
		P_0.WritePropertyName(field9079_Cb);
		Method8071_A(P_0, value.Orders);
		P_0.WritePropertyName(field9107_Cp);
		Method7920_A(P_0, value.Loak);
		P_0.WriteNumber(field9108_CQ, value.ItemSeq);
		P_0.WriteNumber(field9109_Cq, value.NightDay);
		P_0.WriteNumber(field9110_CR, value.Restored);
		P_0.WritePropertyName(field9111_Cr);
		Method7904_A(P_0, value.Klub);
		P_0.WriteNumber(field9112_CS, value.PriceVer);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1310_u> Method7926_x(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1310_u> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1310_u> objectInfo = new JsonObjectInfoValues<Type1310_u>
			{
				ObjectCreator = () => new Type1310_u(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7927_Y(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1310_u).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7928_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7927_Y(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1310_u),
			Converter = null,
			Getter = (object obj) => ((Type1310_u)obj).Kind,
			Setter = delegate(object obj, string? value)
			{
				((Type1310_u)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1310_u).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1310_u),
			Converter = null,
			Getter = (object obj) => ((Type1310_u)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1310_u)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1310_u).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		return array;
	}

	private void Method7928_A(Utf8JsonWriter P_0, Type1310_u? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field9113_Cs, value.Kind);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1329_C> Method7930_y(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1329_C> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1329_C> objectInfo = new JsonObjectInfoValues<Type1329_C>
			{
				ObjectCreator = () => new Type1329_C(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7931_Z(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1329_C).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7932_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7931_Z(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).Active,
			Setter = delegate(object obj, bool active)
			{
				((Type1329_C)obj).Active = active;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Active",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("Active", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).Start,
			Setter = delegate(object obj, float start)
			{
				((Type1329_C)obj).Start = start;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Start",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("Start", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<List<string>> propertyInfo3 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).Stay,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1329_C)obj).Stay = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("Stay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).BossHome,
			Setter = delegate(object obj, bool bossHome)
			{
				((Type1329_C)obj).BossHome = bossHome;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BossHome",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("BossHome", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo5 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).Streak,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1329_C)obj).Streak = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Streak",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("Streak", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo6 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).LastDay,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1329_C)obj).LastDay = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("LastDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1329_C),
			Converter = null,
			Getter = (object obj) => ((Type1329_C)obj).BossHours,
			Setter = delegate(object obj, int bossHours)
			{
				((Type1329_C)obj).BossHours = bossHours;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BossHours",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1329_C).GetProperty("BossHours", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		return array;
	}

	private void Method7932_A(Utf8JsonWriter P_0, Type1329_C? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteBoolean(field9114_CT, value.Active);
		P_0.WriteNumber(field9115_Ct, value.Start);
		P_0.WritePropertyName(field9116_CU);
		Method8104_A(P_0, value.Stay);
		P_0.WriteBoolean(field9117_Cu, value.BossHome);
		P_0.WritePropertyName(field9118_CV);
		Method8032_A(P_0, value.Streak);
		P_0.WritePropertyName(field9045_bk);
		Method8032_A(P_0, value.LastDay);
		P_0.WriteNumber(field9119_Cv, value.BossHours);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1316_w> Method7934_z(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1316_w> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1316_w> objectInfo = new JsonObjectInfoValues<Type1316_w>
			{
				ObjectCreator = () => new Type1316_w(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7935_aA(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1316_w).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7936_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7935_aA(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<List<string>> propertyInfo = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Needs,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1316_w)obj).Needs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Needs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Needs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Budget,
			Setter = delegate(object obj, long budget)
			{
				((Type1316_w)obj).Budget = budget;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Budget",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Budget", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Brand,
			Setter = delegate(object obj, string? value)
			{
				((Type1316_w)obj).Brand = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brand",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Brand", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo4 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Parts,
			Setter = delegate(object obj, Dictionary<string, string>? value)
			{
				((Type1316_w)obj).Parts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Parts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Parts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, string>), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<List<string>> propertyInfo5 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Ordered,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1316_w)obj).Ordered = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ordered",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Ordered", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<List<string>> propertyInfo6 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Have,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1316_w)obj).Have = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Have",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Have", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Own,
			Setter = delegate(object obj, bool own)
			{
				((Type1316_w)obj).Own = own;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Own",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Own", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<long> propertyInfo8 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Fee,
			Setter = delegate(object obj, long fee)
			{
				((Type1316_w)obj).Fee = fee;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fee",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Fee", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<long> propertyInfo9 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Deposit,
			Setter = delegate(object obj, long deposit)
			{
				((Type1316_w)obj).Deposit = deposit;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Deposit",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Deposit", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<long> propertyInfo10 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).PartsCost,
			Setter = delegate(object obj, long partsCost)
			{
				((Type1316_w)obj).PartsCost = partsCost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PartsCost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("PartsCost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<long> propertyInfo11 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Billed,
			Setter = delegate(object obj, long billed)
			{
				((Type1316_w)obj).Billed = billed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Billed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Billed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<long> propertyInfo12 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Ask,
			Setter = delegate(object obj, long ask)
			{
				((Type1316_w)obj).Ask = ask;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ask",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Ask", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<float> propertyInfo13 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).Fit,
			Setter = delegate(object obj, float fit)
			{
				((Type1316_w)obj).Fit = fit;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fit",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("Fit", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = (object obj) => ((Type1316_w)obj).ShelfDay,
			Setter = delegate(object obj, int shelfDay)
			{
				((Type1316_w)obj).ShelfDay = shelfDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShelfDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1316_w).GetProperty("ShelfDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<object> propertyInfo15 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1316_w),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NeedDefs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		return array;
	}

	private void Method7936_A(Utf8JsonWriter P_0, Type1316_w? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field9120_CW);
		Method8104_A(P_0, value.Needs);
		P_0.WriteNumber(field9121_Cw, value.Budget);
		P_0.WriteString(field9122_CX, value.Brand);
		P_0.WritePropertyName(field9094_CJ);
		Method8035_A(P_0, value.Parts);
		P_0.WritePropertyName(field9123_Cx);
		Method8104_A(P_0, value.Ordered);
		P_0.WritePropertyName(field9124_CY);
		Method8104_A(P_0, value.Have);
		P_0.WriteBoolean(field9125_Cy, value.Own);
		P_0.WriteNumber(field9126_CZ, value.Fee);
		P_0.WriteNumber(field9127_Cz, value.Deposit);
		P_0.WriteNumber(field8946_aN, value.PartsCost);
		P_0.WriteNumber(field9128_cA, value.Billed);
		P_0.WriteNumber(field9129_ca, value.Ask);
		P_0.WriteNumber(field9130_cB, value.Fit);
		P_0.WriteNumber(field9131_cb, value.ShelfDay);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1319_X> Method7938_aa(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1319_X> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1319_X> objectInfo = new JsonObjectInfoValues<Type1319_X>
			{
				ObjectCreator = () => new Type1319_X(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7939_aB(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1319_X).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7940_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7939_aB(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).Id,
			Setter = delegate(object obj, int id)
			{
				((Type1319_X)obj).Id = id;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).TicketNo,
			Setter = delegate(object obj, int ticketNo)
			{
				((Type1319_X)obj).TicketNo = ticketNo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TicketNo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("TicketNo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<List<string>> propertyInfo3 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).Parts,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1319_X)obj).Parts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Parts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("Parts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1319_X)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<float> propertyInfo5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type1319_X)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).Express,
			Setter = delegate(object obj, bool express)
			{
				((Type1319_X)obj).Express = express;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Express",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("Express", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).Late,
			Setter = delegate(object obj, bool late)
			{
				((Type1319_X)obj).Late = late;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Late",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("Late", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1319_X),
			Converter = null,
			Getter = (object obj) => ((Type1319_X)obj).RolledDay,
			Setter = delegate(object obj, int rolledDay)
			{
				((Type1319_X)obj).RolledDay = rolledDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RolledDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1319_X).GetProperty("RolledDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		return array;
	}

	private void Method7940_A(Utf8JsonWriter P_0, Type1319_X? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8870_B, value.Id);
		P_0.WriteNumber(field9132_cC, value.TicketNo);
		P_0.WritePropertyName(field9094_CJ);
		Method8104_A(P_0, value.Parts);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteBoolean(field9133_cc, value.Express);
		P_0.WriteBoolean(field9134_cD, value.Late);
		P_0.WriteNumber(field8877_e, value.RolledDay);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1320_x> Method7942_ab(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1320_x> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1320_x> objectInfo = new JsonObjectInfoValues<Type1320_x>
			{
				ObjectCreator = () => new Type1320_x(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7943_aC(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1320_x).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7944_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7943_aC(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<List<Type1319_X>> propertyInfo = new JsonPropertyInfoValues<List<Type1319_X>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1320_x),
			Converter = null,
			Getter = (object obj) => ((Type1320_x)obj).Shipments,
			Setter = delegate(object obj, List<Type1319_X>? value)
			{
				((Type1320_x)obj).Shipments = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shipments",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1320_x).GetProperty("Shipments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1319_X>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<List<string>> propertyInfo2 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1320_x),
			Converter = null,
			Getter = (object obj) => ((Type1320_x)obj).Spare,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1320_x)obj).Spare = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Spare",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1320_x).GetProperty("Spare", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1320_x),
			Converter = null,
			Getter = (object obj) => ((Type1320_x)obj).NextShipmentId,
			Setter = delegate(object obj, int nextShipmentId)
			{
				((Type1320_x)obj).NextShipmentId = nextShipmentId;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextShipmentId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1320_x).GetProperty("NextShipmentId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1320_x),
			Converter = null,
			Getter = (object obj) => ((Type1320_x)obj).NextOwnNo,
			Setter = delegate(object obj, int nextOwnNo)
			{
				((Type1320_x)obj).NextOwnNo = nextOwnNo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NextOwnNo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1320_x).GetProperty("NextOwnNo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method7944_A(Utf8JsonWriter P_0, Type1320_x? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field9135_cd);
		Method8074_A(P_0, value.Shipments);
		P_0.WritePropertyName(field9136_cE);
		Method8104_A(P_0, value.Spare);
		P_0.WriteNumber(field9137_ce, value.NextShipmentId);
		P_0.WriteNumber(field9138_cF, value.NextOwnNo);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type865_a> Method7946_ac(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type865_a> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type865_a> objectInfo = new JsonObjectInfoValues<Type865_a>
			{
				ObjectCreator = () => new Type865_a(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7947_aD(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type865_a).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7948_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7947_aD(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type865_a),
			Converter = null,
			Getter = (object obj) => ((Type865_a)obj).TicketNo,
			Setter = delegate(object obj, int ticketNo)
			{
				((Type865_a)obj).TicketNo = ticketNo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TicketNo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type865_a).GetProperty("TicketNo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type865_a),
			Converter = null,
			Getter = (object obj) => ((Type865_a)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type865_a)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type865_a).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<float> propertyInfo3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type865_a),
			Converter = null,
			Getter = (object obj) => ((Type865_a)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type865_a)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type865_a).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type865_a),
			Converter = null,
			Getter = (object obj) => ((Type865_a)obj).Attempts,
			Setter = delegate(object obj, int attempts)
			{
				((Type865_a)obj).Attempts = attempts;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Attempts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type865_a).GetProperty("Attempts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method7948_A(Utf8JsonWriter P_0, Type865_a? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9132_cC, value.TicketNo);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteNumber(field9139_cf, value.Attempts);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1324_z> Method7950_ad(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1324_z> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1324_z> objectInfo = new JsonObjectInfoValues<Type1324_z>
			{
				ObjectCreator = () => new Type1324_z(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7951_aE(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1324_z).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7952_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7951_aE(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1324_z),
			Converter = null,
			Getter = (object obj) => ((Type1324_z)obj).MinStock,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1324_z)obj).MinStock = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MinStock",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1324_z).GetProperty("MinStock", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1324_z),
			Converter = null,
			Getter = (object obj) => ((Type1324_z)obj).ReturDay,
			Setter = delegate(object obj, int returDay)
			{
				((Type1324_z)obj).ReturDay = returDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReturDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1324_z).GetProperty("ReturDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1324_z),
			Converter = null,
			Getter = (object obj) => ((Type1324_z)obj).ReturCount,
			Setter = delegate(object obj, int returCount)
			{
				((Type1324_z)obj).ReturCount = returCount;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReturCount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1324_z).GetProperty("ReturCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method7952_A(Utf8JsonWriter P_0, Type1324_z? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field9140_cG);
		Method8032_A(P_0, value.MinStock);
		P_0.WriteNumber(field9141_cg, value.ReturDay);
		P_0.WriteNumber(field9142_cH, value.ReturCount);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<PriceTier> Method7954_ae(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<PriceTier> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PriceTier>(P_0, JsonMetadataServices.GetEnumConverter<PriceTier>(P_0));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Type987_S> Method7956_aF(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type987_S> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type987_S> objectInfo = new JsonObjectInfoValues<Type987_S>
			{
				ObjectCreator = () => new Type987_S(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7957_af(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type987_S).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7958_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7957_af(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = (object obj) => ((Type987_S)obj).Prop1419_D,
			Setter = delegate(object obj, int d)
			{
				((Type987_S)obj).Prop1419_D = d;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "D",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("D", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = (object obj) => ((Type987_S)obj).Prop1420_N,
			Setter = delegate(object obj, long n)
			{
				((Type987_S)obj).Prop1420_N = n;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "N",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("N", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = (object obj) => ((Type987_S)obj).Prop1421_P,
			Setter = delegate(object obj, long p)
			{
				((Type987_S)obj).Prop1421_P = p;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "P",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("P", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = (object obj) => ((Type987_S)obj).Prop1422_H,
			Setter = delegate(object obj, int h)
			{
				((Type987_S)obj).Prop1422_H = h;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "H",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("H", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = (object obj) => ((Type987_S)obj).Prop1423_F,
			Setter = delegate(object obj, int f)
			{
				((Type987_S)obj).Prop1423_F = f;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "F",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("F", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = (object obj) => ((Type987_S)obj).Prop1424_J,
			Setter = delegate(object obj, string? value)
			{
				((Type987_S)obj).Prop1424_J = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "J",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("J", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type987_S),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JobCount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type987_S).GetProperty("JobCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		return array;
	}

	private void Method7958_A(Utf8JsonWriter P_0, Type987_S? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8889_k, value.Prop1419_D);
		P_0.WriteNumber(field9143_ch, value.Prop1420_N);
		P_0.WriteNumber(field9144_cI, value.Prop1421_P);
		P_0.WriteNumber(field9145_ci, value.Prop1422_H);
		P_0.WriteNumber(field9146_cJ, value.Prop1423_F);
		P_0.WriteString(field9147_cj, value.Prop1424_J);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type989_s> Method7960_aG(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type989_s> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type989_s> objectInfo = new JsonObjectInfoValues<Type989_s>
			{
				ObjectCreator = () => new Type989_s(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7961_ag(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type989_s).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7962_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7961_ag(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<long> propertyInfo = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Career,
			Setter = delegate(object obj, long career)
			{
				((Type989_s)obj).Career = career;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Career",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Career", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Perfects,
			Setter = delegate(object obj, long perfects)
			{
				((Type989_s)obj).Perfects = perfects;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Perfects",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Perfects", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).BestWeek,
			Setter = delegate(object obj, long bestWeek)
			{
				((Type989_s)obj).BestWeek = bestWeek;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BestWeek",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("BestWeek", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Jobs,
			Setter = delegate(object obj, long jobs)
			{
				((Type989_s)obj).Jobs = jobs;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Jobs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Jobs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Hand,
			Setter = delegate(object obj, long hand)
			{
				((Type989_s)obj).Hand = hand;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hand",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Hand", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Days,
			Setter = delegate(object obj, long days)
			{
				((Type989_s)obj).Days = days;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Days",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Days", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<List<long>> propertyInfo7 = new JsonPropertyInfoValues<List<long>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Nets,
			Setter = delegate(object obj, List<long>? value)
			{
				((Type989_s)obj).Nets = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Nets",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Nets", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<long>), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).FromDay,
			Setter = delegate(object obj, int fromDay)
			{
				((Type989_s)obj).FromDay = fromDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FromDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("FromDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Marks,
			Setter = delegate(object obj, int marks)
			{
				((Type989_s)obj).Marks = marks;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Marks",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Marks", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Shop,
			Setter = delegate(object obj, string? value)
			{
				((Type989_s)obj).Shop = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shop",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Shop", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<List<Type987_S>> propertyInfo11 = new JsonPropertyInfoValues<List<Type987_S>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Log,
			Setter = delegate(object obj, List<Type987_S>? value)
			{
				((Type989_s)obj).Log = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Log",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Log", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type987_S>), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<Type987_S> propertyInfo12 = new JsonPropertyInfoValues<Type987_S>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = (object obj) => ((Type989_s)obj).Open,
			Setter = delegate(object obj, Type987_S? value)
			{
				((Type989_s)obj).Open = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Open",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Open", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type987_S), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type989_s),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Marked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type989_s).GetProperty("Marked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		return array;
	}

	private void Method7962_A(Utf8JsonWriter P_0, Type989_s? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9148_cK, value.Career);
		P_0.WriteNumber(field8961_au, value.Perfects);
		P_0.WriteNumber(field9149_ck, value.BestWeek);
		P_0.WriteNumber(field9150_cL, value.Jobs);
		P_0.WriteNumber(field9151_cl, value.Hand);
		P_0.WriteNumber(field9152_cM, value.Days);
		P_0.WritePropertyName(field9153_cm);
		Method8101_A(P_0, value.Nets);
		P_0.WriteNumber(field9154_cN, value.FromDay);
		P_0.WriteNumber(field9155_cn, value.Marks);
		P_0.WriteString(field9156_cO, value.Shop);
		P_0.WritePropertyName(field8887_j);
		Method8080_A(P_0, value.Log);
		P_0.WritePropertyName(field9157_co);
		Method7958_A(P_0, value.Open);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1308_t> Method7964_aH(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1308_t> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1308_t> objectInfo = new JsonObjectInfoValues<Type1308_t>
			{
				ObjectCreator = () => new Type1308_t(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7965_ah(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1308_t).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7966_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7965_ah(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<Type1307_T> propertyInfo = new JsonPropertyInfoValues<Type1307_T>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Item,
			Setter = delegate(object obj, Type1307_T? value)
			{
				((Type1308_t)obj).Item = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Item",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Item", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1307_T), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).StepIndex,
			Setter = delegate(object obj, int stepIndex)
			{
				((Type1308_t)obj).StepIndex = stepIndex;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StepIndex",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("StepIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<List<float>> propertyInfo3 = new JsonPropertyInfoValues<List<float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).StepScores,
			Setter = delegate(object obj, List<float>? value)
			{
				((Type1308_t)obj).StepScores = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StepScores",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("StepScores", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<float>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<List<int>> propertyInfo4 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Parts,
			Setter = delegate(object obj, List<int>? value)
			{
				((Type1308_t)obj).Parts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Parts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Parts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<int>), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).UseOld,
			Setter = delegate(object obj, bool useOld)
			{
				((Type1308_t)obj).UseOld = useOld;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UseOld",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("UseOld", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Tests,
			Setter = delegate(object obj, int tests)
			{
				((Type1308_t)obj).Tests = tests;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tests",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Tests", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Done,
			Setter = delegate(object obj, bool done)
			{
				((Type1308_t)obj).Done = done;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Done",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Done", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Fungsi,
			Setter = delegate(object obj, int fungsi)
			{
				((Type1308_t)obj).Fungsi = fungsi;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fungsi",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Fungsi", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Asli,
			Setter = delegate(object obj, int asli)
			{
				((Type1308_t)obj).Asli = asli;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Asli",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Asli", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Full,
			Setter = delegate(object obj, bool full)
			{
				((Type1308_t)obj).Full = full;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Full",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Full", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<Type1190_y> propertyInfo11 = new JsonPropertyInfoValues<Type1190_y>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1308_t),
			Converter = null,
			Getter = (object obj) => ((Type1308_t)obj).Tear,
			Setter = delegate(object obj, Type1190_y? value)
			{
				((Type1308_t)obj).Tear = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tear",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1308_t).GetProperty("Tear", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1190_y), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		return array;
	}

	private void Method7966_A(Utf8JsonWriter P_0, Type1308_t? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field9158_cP);
		Method7888_A(P_0, value.Item);
		P_0.WriteNumber(field9159_cp, value.StepIndex);
		P_0.WritePropertyName(field9160_cQ);
		Method8038_A(P_0, value.StepScores);
		P_0.WritePropertyName(field9094_CJ);
		Method8098_A(P_0, value.Parts);
		P_0.WriteBoolean(field9161_cq, value.UseOld);
		P_0.WriteNumber(field8993_Bk, value.Tests);
		P_0.WriteBoolean(field9162_cR, value.Done);
		P_0.WriteNumber(field9082_CD, value.Fungsi);
		P_0.WriteNumber(field9083_Cd, value.Asli);
		P_0.WriteBoolean(field9055_bp, value.Full);
		P_0.WritePropertyName(field9163_cr);
		Method7982_A(P_0, value.Tear);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1331_D> Method7968_aI(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1331_D> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1331_D> objectInfo = new JsonObjectInfoValues<Type1331_D>
			{
				ObjectCreator = () => new Type1331_D(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7969_ai(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1331_D).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7970_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7969_ai(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1331_D),
			Converter = null,
			Getter = (object obj) => ((Type1331_D)obj).DayClosed,
			Setter = delegate(object obj, bool dayClosed)
			{
				((Type1331_D)obj).DayClosed = dayClosed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DayClosed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1331_D).GetProperty("DayClosed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1331_D),
			Converter = null,
			Getter = (object obj) => ((Type1331_D)obj).ShopOpen,
			Setter = delegate(object obj, bool shopOpen)
			{
				((Type1331_D)obj).ShopOpen = shopOpen;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShopOpen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1331_D).GetProperty("ShopOpen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1331_D),
			Converter = null,
			Getter = (object obj) => ((Type1331_D)obj).Preparing,
			Setter = delegate(object obj, bool preparing)
			{
				((Type1331_D)obj).Preparing = preparing;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Preparing",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1331_D).GetProperty("Preparing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<List<Type1268_H>> propertyInfo4 = new JsonPropertyInfoValues<List<Type1268_H>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1331_D),
			Converter = null,
			Getter = (object obj) => ((Type1331_D)obj).Claims,
			Setter = delegate(object obj, List<Type1268_H>? value)
			{
				((Type1331_D)obj).Claims = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Claims",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1331_D).GetProperty("Claims", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1268_H>), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<List<Type1333_E>> propertyInfo5 = new JsonPropertyInfoValues<List<Type1333_E>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1331_D),
			Converter = null,
			Getter = (object obj) => ((Type1331_D)obj).DataBuyers,
			Setter = delegate(object obj, List<Type1333_E>? value)
			{
				((Type1331_D)obj).DataBuyers = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataBuyers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1331_D).GetProperty("DataBuyers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1333_E>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		return array;
	}

	private void Method7970_A(Utf8JsonWriter P_0, Type1331_D? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteBoolean(field9164_cS, value.DayClosed);
		P_0.WriteBoolean(field9165_cs, value.ShopOpen);
		P_0.WriteBoolean(field9166_cT, value.Preparing);
		P_0.WritePropertyName(field8918_Z);
		Method8095_A(P_0, value.Claims);
		P_0.WritePropertyName(field9167_ct);
		Method8092_A(P_0, value.DataBuyers);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1039_U> Method7972_aJ(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1039_U> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1039_U> objectInfo = new JsonObjectInfoValues<Type1039_U>
			{
				ObjectCreator = () => new Type1039_U(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7973_aj(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1039_U).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7974_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7973_aj(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[20];
		JsonPropertyInfoValues<float> propertyInfo = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).MasterVolume,
			Setter = delegate(object obj, float masterVolume)
			{
				((Type1039_U)obj).MasterVolume = masterVolume;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MasterVolume",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("MasterVolume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).MusicVolume,
			Setter = delegate(object obj, float musicVolume)
			{
				((Type1039_U)obj).MusicVolume = musicVolume;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MusicVolume",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("MusicVolume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<float> propertyInfo3 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).SfxVolume,
			Setter = delegate(object obj, float sfxVolume)
			{
				((Type1039_U)obj).SfxVolume = sfxVolume;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SfxVolume",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("SfxVolume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<float> propertyInfo4 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).AmbienceVolume,
			Setter = delegate(object obj, float ambienceVolume)
			{
				((Type1039_U)obj).AmbienceVolume = ambienceVolume;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AmbienceVolume",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("AmbienceVolume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<float> propertyInfo5 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).VoiceVolume,
			Setter = delegate(object obj, float voiceVolume)
			{
				((Type1039_U)obj).VoiceVolume = voiceVolume;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VoiceVolume",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("VoiceVolume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).Fullscreen,
			Setter = delegate(object obj, bool fullscreen)
			{
				((Type1039_U)obj).Fullscreen = fullscreen;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fullscreen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("Fullscreen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).VSync,
			Setter = delegate(object obj, bool vSync)
			{
				((Type1039_U)obj).VSync = vSync;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VSync",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("VSync", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).Quality,
			Setter = delegate(object obj, int quality)
			{
				((Type1039_U)obj).Quality = quality;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Quality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("Quality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).Fps30,
			Setter = delegate(object obj, bool fps)
			{
				((Type1039_U)obj).Fps30 = fps;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fps30",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("Fps30", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).FpsRev,
			Setter = delegate(object obj, int fpsRev)
			{
				((Type1039_U)obj).FpsRev = fpsRev;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FpsRev",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("FpsRev", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FrameCap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("FrameCap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).ScreenShake,
			Setter = delegate(object obj, bool screenShake)
			{
				((Type1039_U)obj).ScreenShake = screenShake;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScreenShake",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("ScreenShake", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).ShowTutorial,
			Setter = delegate(object obj, bool showTutorial)
			{
				((Type1039_U)obj).ShowTutorial = showTutorial;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShowTutorial",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("ShowTutorial", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<bool> propertyInfo14 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).BeginnerSeen,
			Setter = delegate(object obj, bool beginnerSeen)
			{
				((Type1039_U)obj).BeginnerSeen = beginnerSeen;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BeginnerSeen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("BeginnerSeen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<bool> propertyInfo15 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).SignInAsked,
			Setter = delegate(object obj, bool signInAsked)
			{
				((Type1039_U)obj).SignInAsked = signInAsked;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SignInAsked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("SignInAsked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<bool> propertyInfo16 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).SupportShown,
			Setter = delegate(object obj, bool supportShown)
			{
				((Type1039_U)obj).SupportShown = supportShown;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SupportShown",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("SupportShown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<bool> propertyInfo17 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).PullTabKeys,
			Setter = delegate(object obj, bool pullTabKeys)
			{
				((Type1039_U)obj).PullTabKeys = pullTabKeys;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PullTabKeys",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("PullTabKeys", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<float> propertyInfo18 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).UiScale,
			Setter = delegate(object obj, float uiScale)
			{
				((Type1039_U)obj).UiScale = uiScale;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UiScale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("UiScale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<string> propertyInfo19 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).Language,
			Setter = delegate(object obj, string? value)
			{
				((Type1039_U)obj).Language = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Language",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("Language", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<bool> propertyInfo20 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1039_U),
			Converter = null,
			Getter = (object obj) => ((Type1039_U)obj).LanguageAsked,
			Setter = delegate(object obj, bool languageAsked)
			{
				((Type1039_U)obj).LanguageAsked = languageAsked;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LanguageAsked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1039_U).GetProperty("LanguageAsked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		return array;
	}

	private void Method7974_A(Utf8JsonWriter P_0, Type1039_U? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9168_cU, value.MasterVolume);
		P_0.WriteNumber(field9169_cu, value.MusicVolume);
		P_0.WriteNumber(field9170_cV, value.SfxVolume);
		P_0.WriteNumber(field9171_cv, value.AmbienceVolume);
		P_0.WriteNumber(field9172_cW, value.VoiceVolume);
		P_0.WriteBoolean(field9173_cw, value.Fullscreen);
		P_0.WriteBoolean(field9174_cX, value.VSync);
		P_0.WriteNumber(field9175_cx, value.Quality);
		P_0.WriteBoolean(field9176_cY, value.Fps30);
		P_0.WriteNumber(field9177_cy, value.FpsRev);
		P_0.WriteBoolean(field9178_cZ, value.ScreenShake);
		P_0.WriteBoolean(field9179_cz, value.ShowTutorial);
		P_0.WriteBoolean(field9180_DA, value.BeginnerSeen);
		P_0.WriteBoolean(field9181_Da, value.SignInAsked);
		P_0.WriteBoolean(field9182_DB, value.SupportShown);
		P_0.WriteBoolean(field9183_Db, value.PullTabKeys);
		P_0.WriteNumber(field9184_DC, value.UiScale);
		P_0.WriteString(field9185_Dc, value.Language);
		P_0.WriteBoolean(field9186_DD, value.LanguageAsked);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1309_U> Method7976_aK(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1309_U> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1309_U> objectInfo = new JsonObjectInfoValues<Type1309_U>
			{
				ObjectCreator = () => new Type1309_U(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7977_ak(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1309_U).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7978_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7977_ak(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).No,
			Setter = delegate(object obj, int no)
			{
				((Type1309_U)obj).No = no;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "No",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("No", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).DefId,
			Setter = delegate(object obj, string? value)
			{
				((Type1309_U)obj).DefId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DefId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("DefId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).Cond,
			Setter = delegate(object obj, int cond)
			{
				((Type1309_U)obj).Cond = cond;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cond",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("Cond", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).Fungsi,
			Setter = delegate(object obj, int fungsi)
			{
				((Type1309_U)obj).Fungsi = fungsi;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fungsi",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("Fungsi", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).Asli,
			Setter = delegate(object obj, int asli)
			{
				((Type1309_U)obj).Asli = asli;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Asli",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("Asli", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1309_U)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).Slot,
			Setter = delegate(object obj, int slot)
			{
				((Type1309_U)obj).Slot = slot;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("Slot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).On,
			Setter = delegate(object obj, bool flag)
			{
				((Type1309_U)obj).On = flag;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "On",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("On", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1309_U),
			Converter = null,
			Getter = (object obj) => ((Type1309_U)obj).Full,
			Setter = delegate(object obj, bool full)
			{
				((Type1309_U)obj).Full = full;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Full",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1309_U).GetProperty("Full", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		return array;
	}

	private void Method7978_A(Utf8JsonWriter P_0, Type1309_U? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9031_bd, value.No);
		P_0.WriteString(field8895_n, value.DefId);
		P_0.WriteNumber(field9032_bE, value.Cond);
		P_0.WriteNumber(field9082_CD, value.Fungsi);
		P_0.WriteNumber(field9083_Cd, value.Asli);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field9187_Dd, value.Slot);
		P_0.WriteBoolean(field9188_DE, value.On);
		P_0.WriteBoolean(field9055_bp, value.Full);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1190_y> Method7980_aL(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1190_y> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1190_y> objectInfo = new JsonObjectInfoValues<Type1190_y>
			{
				ObjectCreator = () => new Type1190_y(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7981_al(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1190_y).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7982_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7981_al(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<List<string>> propertyInfo = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Off,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1190_y)obj).Off = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Off",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Off", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<List<string>> propertyInfo2 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Ever,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1190_y)obj).Ever = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ever",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Ever", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo3 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Seats,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type1190_y)obj).Seats = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seats",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Seats", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<List<string>> propertyInfo4 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Fixed,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1190_y)obj).Fixed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fixed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Fixed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<List<float>> propertyInfo5 = new JsonPropertyInfoValues<List<float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Scores,
			Setter = delegate(object obj, List<float>? value)
			{
				((Type1190_y)obj).Scores = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scores",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Scores", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<float>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<Dictionary<string, float>> propertyInfo6 = new JsonPropertyInfoValues<Dictionary<string, float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Rub,
			Setter = delegate(object obj, Dictionary<string, float>? value)
			{
				((Type1190_y)obj).Rub = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rub",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Rub", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, float>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<Dictionary<string, float>> propertyInfo7 = new JsonPropertyInfoValues<Dictionary<string, float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Over,
			Setter = delegate(object obj, Dictionary<string, float>? value)
			{
				((Type1190_y)obj).Over = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Over",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Over", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, float>), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<List<string>> propertyInfo8 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Probed,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1190_y)obj).Probed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Probed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Probed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Charged,
			Setter = delegate(object obj, bool charged)
			{
				((Type1190_y)obj).Charged = charged;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Charged",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Charged", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Zaps,
			Setter = delegate(object obj, int zaps)
			{
				((Type1190_y)obj).Zaps = zaps;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Zaps",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Zaps", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<List<string>> propertyInfo11 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Loose,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1190_y)obj).Loose = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loose",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Loose", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<Dictionary<string, float>> propertyInfo12 = new JsonPropertyInfoValues<Dictionary<string, float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Melt,
			Setter = delegate(object obj, Dictionary<string, float>? value)
			{
				((Type1190_y)obj).Melt = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Melt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Melt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, float>), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<Dictionary<string, float>> propertyInfo13 = new JsonPropertyInfoValues<Dictionary<string, float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Drop,
			Setter = delegate(object obj, Dictionary<string, float>? value)
			{
				((Type1190_y)obj).Drop = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Drop",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Drop", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, float>), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<bool> propertyInfo14 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Works,
			Setter = delegate(object obj, bool works)
			{
				((Type1190_y)obj).Works = works;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Works",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Works", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1190_y),
			Converter = null,
			Getter = (object obj) => ((Type1190_y)obj).Wrong,
			Setter = delegate(object obj, int wrong)
			{
				((Type1190_y)obj).Wrong = wrong;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Wrong",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1190_y).GetProperty("Wrong", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		return array;
	}

	private void Method7982_A(Utf8JsonWriter P_0, Type1190_y? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field9189_De);
		Method8104_A(P_0, value.Off);
		P_0.WritePropertyName(field9190_DF);
		Method8104_A(P_0, value.Ever);
		P_0.WritePropertyName(field9191_Df);
		Method8032_A(P_0, value.Seats);
		P_0.WritePropertyName(field9192_DG);
		Method8104_A(P_0, value.Fixed);
		P_0.WritePropertyName(field9193_Dg);
		Method8038_A(P_0, value.Scores);
		P_0.WritePropertyName(field9194_DH);
		Method8026_A(P_0, value.Rub);
		P_0.WritePropertyName(field9076_CA);
		Method8026_A(P_0, value.Over);
		P_0.WritePropertyName(field9195_Dh);
		Method8104_A(P_0, value.Probed);
		P_0.WriteBoolean(field9196_DI, value.Charged);
		P_0.WriteNumber(field9197_Di, value.Zaps);
		P_0.WritePropertyName(field9198_DJ);
		Method8104_A(P_0, value.Loose);
		P_0.WritePropertyName(field9199_Dj);
		Method8026_A(P_0, value.Melt);
		P_0.WritePropertyName(field9200_DK);
		Method8026_A(P_0, value.Drop);
		P_0.WriteBoolean(field9201_Dk, value.Works);
		P_0.WriteNumber(field9202_DL, value.Wrong);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1201_B> Method7984_aM(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1201_B> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1201_B> objectInfo = new JsonObjectInfoValues<Type1201_B>
			{
				ObjectCreator = () => new Type1201_B(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7985_am(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1201_B).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7986_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7985_am(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[10];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).Rank,
			Setter = delegate(object obj, int rank)
			{
				((Type1201_B)obj).Rank = rank;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rank",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("Rank", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).Hours,
			Setter = delegate(object obj, int hours)
			{
				((Type1201_B)obj).Hours = hours;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hours",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("Hours", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<List<string>> propertyInfo3 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).Skills,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type1201_B)obj).Skills = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Skills",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("Skills", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).Wage,
			Setter = delegate(object obj, long wage)
			{
				((Type1201_B)obj).Wage = wage;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Wage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("Wage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).Course,
			Setter = delegate(object obj, string? value)
			{
				((Type1201_B)obj).Course = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Course",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("Course", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).CourseDay,
			Setter = delegate(object obj, int courseDay)
			{
				((Type1201_B)obj).CourseDay = courseDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CourseDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("CourseDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).ReadyDay,
			Setter = delegate(object obj, int readyDay)
			{
				((Type1201_B)obj).ReadyDay = readyDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReadyDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("ReadyDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).AskDay,
			Setter = delegate(object obj, int askDay)
			{
				((Type1201_B)obj).AskDay = askDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AskDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("AskDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).SulkUntil,
			Setter = delegate(object obj, int sulkUntil)
			{
				((Type1201_B)obj).SulkUntil = sulkUntil;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SulkUntil",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("SulkUntil", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1201_B),
			Converter = null,
			Getter = (object obj) => ((Type1201_B)obj).Jobs,
			Setter = delegate(object obj, int jobs)
			{
				((Type1201_B)obj).Jobs = jobs;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Jobs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1201_B).GetProperty("Jobs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		return array;
	}

	private void Method7986_A(Utf8JsonWriter P_0, Type1201_B? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9018_BX, value.Rank);
		P_0.WriteNumber(field9203_Dl, value.Hours);
		P_0.WritePropertyName(field9204_DM);
		Method8104_A(P_0, value.Skills);
		P_0.WriteNumber(field8873_c, value.Wage);
		P_0.WriteString(field9059_br, value.Course);
		P_0.WriteNumber(field9060_bS, value.CourseDay);
		P_0.WriteNumber(field9099_Cl, value.ReadyDay);
		P_0.WriteNumber(field9085_Ce, value.AskDay);
		P_0.WriteNumber(field9205_Dm, value.SulkUntil);
		P_0.WriteNumber(field9150_cL, value.Jobs);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type863_A> Method7988_aN(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type863_A> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type863_A> objectInfo = new JsonObjectInfoValues<Type863_A>
			{
				ObjectCreator = () => new Type863_A(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7989_an(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type863_A).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7990_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7989_an(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[58];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).No,
			Setter = delegate(object obj, int no)
			{
				((Type863_A)obj).No = no;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "No",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("No", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).DeviceId,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).DeviceId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DeviceId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("DeviceId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).FaultId,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).FaultId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FaultId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("FaultId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Complaint,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).Complaint = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Complaint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Complaint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<Type862_z> propertyInfo5 = new JsonPropertyInfoValues<Type862_z>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Customer,
			Setter = delegate(object obj, Type862_z? value)
			{
				((Type863_A)obj).Customer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Customer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Customer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type862_z), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Price,
			Setter = delegate(object obj, long price)
			{
				((Type863_A)obj).Price = price;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Price",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Price", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<PriceTier> propertyInfo7 = new JsonPropertyInfoValues<PriceTier>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Tier,
			Setter = delegate(object obj, PriceTier tier)
			{
				((Type863_A)obj).Tier = tier;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tier",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Tier", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(PriceTier), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).WaitInShop,
			Setter = delegate(object obj, bool waitInShop)
			{
				((Type863_A)obj).WaitInShop = waitInShop;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WaitInShop",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("WaitInShop", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).DueDay,
			Setter = delegate(object obj, int dueDay)
			{
				((Type863_A)obj).DueDay = dueDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DueDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("DueDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<float> propertyInfo10 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).DueMinute,
			Setter = delegate(object obj, float dueMinute)
			{
				((Type863_A)obj).DueMinute = dueMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DueMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("DueMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<TicketState> propertyInfo11 = new JsonPropertyInfoValues<TicketState>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).State,
			Setter = delegate(object obj, TicketState state)
			{
				((Type863_A)obj).State = state;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("State", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(TicketState), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Diagnosed,
			Setter = delegate(object obj, bool diagnosed)
			{
				((Type863_A)obj).Diagnosed = diagnosed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Diagnosed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Diagnosed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).StepIndex,
			Setter = delegate(object obj, int stepIndex)
			{
				((Type863_A)obj).StepIndex = stepIndex;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StepIndex",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("StepIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<List<float>> propertyInfo14 = new JsonPropertyInfoValues<List<float>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).StepScores,
			Setter = delegate(object obj, List<float>? value)
			{
				((Type863_A)obj).StepScores = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StepScores",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("StepScores", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<float>), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		JsonPropertyInfoValues<float> propertyInfo15 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Quality,
			Setter = delegate(object obj, float quality)
			{
				((Type863_A)obj).Quality = quality;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Quality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Quality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Seed,
			Setter = delegate(object obj, int seed)
			{
				((Type863_A)obj).Seed = seed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Seed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).SlotIndex,
			Setter = delegate(object obj, int slotIndex)
			{
				((Type863_A)obj).SlotIndex = slotIndex;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SlotIndex",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("SlotIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo17);
		JsonPropertyInfoValues<int> propertyInfo18 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).AcceptedDay,
			Setter = delegate(object obj, int acceptedDay)
			{
				((Type863_A)obj).AcceptedDay = acceptedDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AcceptedDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("AcceptedDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo18);
		JsonPropertyInfoValues<float> propertyInfo19 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).AcceptedMinute,
			Setter = delegate(object obj, float acceptedMinute)
			{
				((Type863_A)obj).AcceptedMinute = acceptedMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AcceptedMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("AcceptedMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo19);
		JsonPropertyInfoValues<bool> propertyInfo20 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).ByAssistant,
			Setter = delegate(object obj, bool byAssistant)
			{
				((Type863_A)obj).ByAssistant = byAssistant;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ByAssistant",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("ByAssistant", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo20);
		JsonPropertyInfoValues<float> propertyInfo21 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).AssistProgress,
			Setter = delegate(object obj, float assistProgress)
			{
				((Type863_A)obj).AssistProgress = assistProgress;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AssistProgress",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("AssistProgress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo21);
		JsonPropertyInfoValues<float> propertyInfo22 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Stars,
			Setter = delegate(object obj, float stars)
			{
				((Type863_A)obj).Stars = stars;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stars",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Stars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo22);
		JsonPropertyInfoValues<long> propertyInfo23 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Tip,
			Setter = delegate(object obj, long tip)
			{
				((Type863_A)obj).Tip = tip;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tip",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Tip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo23);
		JsonPropertyInfoValues<object> propertyInfo24 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Device",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo24);
		JsonPropertyInfoValues<object> propertyInfo25 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fault",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo25);
		JsonPropertyInfoValues<object> propertyInfo26 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Steps",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo26);
		JsonPropertyInfoValues<bool> propertyInfo27 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsActive",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("IsActive", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo27);
		JsonPropertyInfoValues<string> propertyInfo28 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Title",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Title", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo28);
		JsonPropertyInfoValues<Type1105_J> propertyInfo29 = new JsonPropertyInfoValues<Type1105_J>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Free,
			Setter = delegate(object obj, Type1105_J? value)
			{
				((Type863_A)obj).Free = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Free",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Free", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1105_J), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo29);
		JsonPropertyInfoValues<string> propertyInfo30 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Worker,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).Worker = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Worker",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Worker", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo30);
		JsonPropertyInfoValues<string> propertyInfo31 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Assign,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).Assign = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Assign",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Assign", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo31);
		JsonPropertyInfoValues<string> propertyInfo32 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WorkerId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("WorkerId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo32);
		JsonPropertyInfoValues<object> propertyInfo33 = new JsonPropertyInfoValues<object>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WorkerDef",
			JsonPropertyName = null,
			AttributeProviderFactory = () => (ICustomAttributeProvider)null
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo33);
		JsonPropertyInfoValues<string> propertyInfo34 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WorkerName",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("WorkerName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo34);
		JsonPropertyInfoValues<bool> propertyInfo35 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Rush,
			Setter = delegate(object obj, bool rush)
			{
				((Type863_A)obj).Rush = rush;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rush",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Rush", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo35);
		JsonPropertyInfoValues<int> propertyInfo36 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).RushDay,
			Setter = delegate(object obj, int rushDay)
			{
				((Type863_A)obj).RushDay = rushDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RushDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("RushDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo36);
		JsonPropertyInfoValues<float> propertyInfo37 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).RushMinute,
			Setter = delegate(object obj, float rushMinute)
			{
				((Type863_A)obj).RushMinute = rushMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RushMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("RushMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo37);
		JsonPropertyInfoValues<int> propertyInfo38 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).FinishedDay,
			Setter = delegate(object obj, int finishedDay)
			{
				((Type863_A)obj).FinishedDay = finishedDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FinishedDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("FinishedDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo38);
		JsonPropertyInfoValues<float> propertyInfo39 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).FinishedMinute,
			Setter = delegate(object obj, float finishedMinute)
			{
				((Type863_A)obj).FinishedMinute = finishedMinute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FinishedMinute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("FinishedMinute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo39);
		JsonPropertyInfoValues<int> propertyInfo40 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).KwParts,
			Setter = delegate(object obj, int kwParts)
			{
				((Type863_A)obj).KwParts = kwParts;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KwParts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("KwParts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo40);
		JsonPropertyInfoValues<bool> propertyInfo41 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).IsWarranty,
			Setter = delegate(object obj, bool isWarranty)
			{
				((Type863_A)obj).IsWarranty = isWarranty;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsWarranty",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("IsWarranty", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo41);
		JsonPropertyInfoValues<int> propertyInfo42 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).OriginNo,
			Setter = delegate(object obj, int originNo)
			{
				((Type863_A)obj).OriginNo = originNo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OriginNo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("OriginNo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo42);
		JsonPropertyInfoValues<long> propertyInfo43 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).OriginPrice,
			Setter = delegate(object obj, long originPrice)
			{
				((Type863_A)obj).OriginPrice = originPrice;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OriginPrice",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("OriginPrice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo43);
		JsonPropertyInfoValues<float> propertyInfo44 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).OriginQuality,
			Setter = delegate(object obj, float originQuality)
			{
				((Type863_A)obj).OriginQuality = originQuality;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OriginQuality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("OriginQuality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[43] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo44);
		JsonPropertyInfoValues<bool> propertyInfo45 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).FakeClaim,
			Setter = delegate(object obj, bool fakeClaim)
			{
				((Type863_A)obj).FakeClaim = fakeClaim;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FakeClaim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("FakeClaim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[44] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo45);
		JsonPropertyInfoValues<bool> propertyInfo46 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).ClaimChecked,
			Setter = delegate(object obj, bool claimChecked)
			{
				((Type863_A)obj).ClaimChecked = claimChecked;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClaimChecked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("ClaimChecked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[45] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo46);
		JsonPropertyInfoValues<int> propertyInfo47 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Extra,
			Setter = delegate(object obj, int extra)
			{
				((Type863_A)obj).Extra = extra;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Extra",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Extra", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[46] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo47);
		JsonPropertyInfoValues<string> propertyInfo48 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).ExtraText,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).ExtraText = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExtraText",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("ExtraText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[47] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo48);
		JsonPropertyInfoValues<long> propertyInfo49 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).ExtraPrice,
			Setter = delegate(object obj, long extraPrice)
			{
				((Type863_A)obj).ExtraPrice = extraPrice;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExtraPrice",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("ExtraPrice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[48] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo49);
		JsonPropertyInfoValues<Type1308_t> propertyInfo50 = new JsonPropertyInfoValues<Type1308_t>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Resto",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Resto", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1308_t), Array.Empty<Type>(), null)
		};
		array[49] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo50);
		JsonPropertyInfoValues<Type1316_w> propertyInfo51 = new JsonPropertyInfoValues<Type1316_w>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).Pc,
			Setter = delegate(object obj, Type1316_w? value)
			{
				((Type863_A)obj).Pc = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Pc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type1316_w), Array.Empty<Type>(), null)
		};
		array[50] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo51);
		JsonPropertyInfoValues<bool> propertyInfo52 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsPc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("IsPc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[51] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo52);
		JsonPropertyInfoValues<int> propertyInfo53 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).AdRetries,
			Setter = delegate(object obj, int adRetries)
			{
				((Type863_A)obj).AdRetries = adRetries;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AdRetries",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("AdRetries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[52] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo53);
		JsonPropertyInfoValues<bool> propertyInfo54 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).AdHint,
			Setter = delegate(object obj, bool adHint)
			{
				((Type863_A)obj).AdHint = adHint;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AdHint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("AdHint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[53] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo54);
		JsonPropertyInfoValues<bool> propertyInfo55 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Aided",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty("Aided", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[54] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo55);
		JsonPropertyInfoValues<bool> propertyInfo56 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).PaymentRequired,
			Setter = delegate(object obj, bool value)
			{
				((Type863_A)obj).PaymentRequired = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = nameof(Type863_A.PaymentRequired),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty(nameof(Type863_A.PaymentRequired), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[55] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo56);
		JsonPropertyInfoValues<long> propertyInfo57 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).AdvancePaid,
			Setter = delegate(object obj, long value)
			{
				((Type863_A)obj).AdvancePaid = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = nameof(Type863_A.AdvancePaid),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty(nameof(Type863_A.AdvancePaid), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[56] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo57);
		JsonPropertyInfoValues<string> propertyInfo58 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type863_A),
			Converter = null,
			Getter = (object obj) => ((Type863_A)obj).PaymentMethod,
			Setter = delegate(object obj, string? value)
			{
				((Type863_A)obj).PaymentMethod = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = nameof(Type863_A.PaymentMethod),
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type863_A).GetProperty(nameof(Type863_A.PaymentMethod), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[57] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo58);
		return array;
	}

	private void Method7990_A(Utf8JsonWriter P_0, Type863_A? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9031_bd, value.No);
		P_0.WriteString(field9047_bl, value.DeviceId);
		P_0.WriteString(field9048_bM, value.FaultId);
		P_0.WriteString(field9049_bm, value.Complaint);
		P_0.WritePropertyName(field9050_bN);
		Method7868_A(P_0, value.Customer);
		P_0.WriteNumber(field9033_be, value.Price);
		P_0.WritePropertyName(field9206_DN);
		JsonSerializer.Serialize(P_0, value.Tier, PriceTier);
		P_0.WriteBoolean(field9207_Dn, value.WaitInShop);
		P_0.WriteNumber(field8893_m, value.DueDay);
		P_0.WriteNumber(field9208_DO, value.DueMinute);
		P_0.WritePropertyName(field9209_Do);
		JsonSerializer.Serialize(P_0, value.State, TicketState);
		P_0.WriteBoolean(field9210_DP, value.Diagnosed);
		P_0.WriteNumber(field9159_cp, value.StepIndex);
		P_0.WritePropertyName(field9160_cQ);
		Method8038_A(P_0, value.StepScores);
		P_0.WriteNumber(field9175_cx, value.Quality);
		P_0.WriteNumber(field9013_Bu, value.Seed);
		P_0.WriteNumber(field9211_Dp, value.SlotIndex);
		P_0.WriteNumber(field9212_DQ, value.AcceptedDay);
		P_0.WriteNumber(field9213_Dq, value.AcceptedMinute);
		P_0.WriteBoolean(field9214_DR, value.ByAssistant);
		P_0.WriteNumber(field9215_Dr, value.AssistProgress);
		P_0.WriteNumber(field9216_DS, value.Stars);
		P_0.WriteNumber(field9217_Ds, value.Tip);
		P_0.WritePropertyName(field9218_DT);
		Method7880_A(P_0, value.Free);
		P_0.WriteString(field9219_Dt, value.Worker);
		P_0.WriteString(field9220_DU, value.Assign);
		P_0.WriteBoolean(field9221_Du, value.Rush);
		P_0.WriteNumber(field9222_DV, value.RushDay);
		P_0.WriteNumber(field9223_Dv, value.RushMinute);
		P_0.WriteNumber(field9224_DW, value.FinishedDay);
		P_0.WriteNumber(field9225_Dw, value.FinishedMinute);
		P_0.WriteNumber(field9226_DX, value.KwParts);
		P_0.WriteBoolean(field9227_Dx, value.IsWarranty);
		P_0.WriteNumber(field9228_DY, value.OriginNo);
		P_0.WriteNumber(field9229_Dy, value.OriginPrice);
		P_0.WriteNumber(field9230_DZ, value.OriginQuality);
		P_0.WriteBoolean(field9231_Dz, value.FakeClaim);
		P_0.WriteBoolean(field9232_dA, value.ClaimChecked);
		P_0.WriteNumber(field9233_da, value.Extra);
		P_0.WriteString(field9234_dB, value.ExtraText);
		P_0.WriteNumber(field9235_db, value.ExtraPrice);
		P_0.WritePropertyName(field9024_bA);
		Method7936_A(P_0, value.Pc);
		P_0.WriteNumber(field9236_dC, value.AdRetries);
		P_0.WriteBoolean(field9237_dc, value.AdHint);
		P_0.WriteBoolean(PaymentRequiredName, value.PaymentRequired);
		P_0.WriteNumber(AdvancePaidName, value.AdvancePaid);
		P_0.WriteString(PaymentMethodName, value.PaymentMethod);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<TicketState> Method7992_aO(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<TicketState> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TicketState>(P_0, JsonMetadataServices.GetEnumConverter<TicketState>(P_0));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Type1346_K> Method7994_ao(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1346_K> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1346_K> objectInfo = new JsonObjectInfoValues<Type1346_K>
			{
				ObjectCreator = () => new Type1346_K(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7995_aP(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1346_K).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7996_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7995_aP(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[12];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1346_K)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type1346_K)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Kind,
			Setter = delegate(object obj, int kind)
			{
				((Type1346_K)obj).Kind = kind;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).No,
			Setter = delegate(object obj, int no)
			{
				((Type1346_K)obj).No = no;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "No",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("No", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Customer,
			Setter = delegate(object obj, string? value)
			{
				((Type1346_K)obj).Customer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Customer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Customer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Provider,
			Setter = delegate(object obj, int provider)
			{
				((Type1346_K)obj).Provider = provider;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Provider",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Provider", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Pack,
			Setter = delegate(object obj, int pack)
			{
				((Type1346_K)obj).Pack = pack;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pack",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Pack", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Qris,
			Setter = delegate(object obj, bool qris)
			{
				((Type1346_K)obj).Qris = qris;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Qris",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Qris", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).ByKasir,
			Setter = delegate(object obj, bool byKasir)
			{
				((Type1346_K)obj).ByKasir = byKasir;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ByKasir",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("ByKasir", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<long> propertyInfo10 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Amount,
			Setter = delegate(object obj, long amount)
			{
				((Type1346_K)obj).Amount = amount;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Amount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Amount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<long> propertyInfo11 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Cost,
			Setter = delegate(object obj, long cost)
			{
				((Type1346_K)obj).Cost = cost;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Cost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1346_K),
			Converter = null,
			Getter = (object obj) => ((Type1346_K)obj).Note,
			Setter = delegate(object obj, string? value)
			{
				((Type1346_K)obj).Note = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Note",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1346_K).GetProperty("Note", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		return array;
	}

	private void Method7996_A(Utf8JsonWriter P_0, Type1346_K? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteNumber(field9113_Cs, value.Kind);
		P_0.WriteNumber(field9031_bd, value.No);
		P_0.WriteString(field9050_bN, value.Customer);
		P_0.WriteNumber(field9238_dD, value.Provider);
		P_0.WriteNumber(field9239_dd, value.Pack);
		P_0.WriteBoolean(field9240_dE, value.Qris);
		P_0.WriteBoolean(field9241_de, value.ByKasir);
		P_0.WriteNumber(field9242_dF, value.Amount);
		P_0.WriteNumber(field9243_df, value.Cost);
		P_0.WriteString(field9244_dG, value.Note);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1342_i> Method7998_ap(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1342_i> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1342_i> objectInfo = new JsonObjectInfoValues<Type1342_i>
			{
				ObjectCreator = () => new Type1342_i(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7999_aQ(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1342_i).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method8000_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7999_aQ(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1342_i),
			Converter = null,
			Getter = (object obj) => ((Type1342_i)obj).Qris,
			Setter = delegate(object obj, int qris)
			{
				((Type1342_i)obj).Qris = qris;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Qris",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1342_i).GetProperty("Qris", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1342_i),
			Converter = null,
			Getter = (object obj) => ((Type1342_i)obj).Asks,
			Setter = delegate(object obj, int asks)
			{
				((Type1342_i)obj).Asks = asks;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Asks",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1342_i).GetProperty("Asks", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1342_i),
			Converter = null,
			Getter = (object obj) => ((Type1342_i)obj).Provider,
			Setter = delegate(object obj, int provider)
			{
				((Type1342_i)obj).Provider = provider;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Provider",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1342_i).GetProperty("Provider", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1342_i),
			Converter = null,
			Getter = (object obj) => ((Type1342_i)obj).Need,
			Setter = delegate(object obj, int need)
			{
				((Type1342_i)obj).Need = need;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Need",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1342_i).GetProperty("Need", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method8000_A(Utf8JsonWriter P_0, Type1342_i? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9240_dE, value.Qris);
		P_0.WriteNumber(field9245_dg, value.Asks);
		P_0.WriteNumber(field9238_dD, value.Provider);
		P_0.WriteNumber(field9246_dH, value.Need);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1348_L> Method8002_aq(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1348_L> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1348_L> objectInfo = new JsonObjectInfoValues<Type1348_L>
			{
				ObjectCreator = () => new Type1348_L(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method8003_aR(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1348_L).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method8004_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method8003_aR(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[14];
		JsonPropertyInfoValues<long> propertyInfo = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).Saldo,
			Setter = delegate(object obj, long saldo)
			{
				((Type1348_L)obj).Saldo = saldo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Saldo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("Saldo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).PreparedDay,
			Setter = delegate(object obj, int preparedDay)
			{
				((Type1348_L)obj).PreparedDay = preparedDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PreparedDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("PreparedDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).AutoTopUpDay,
			Setter = delegate(object obj, int autoTopUpDay)
			{
				((Type1348_L)obj).AutoTopUpDay = autoTopUpDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AutoTopUpDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("AutoTopUpDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<List<Type1346_K>> propertyInfo4 = new JsonPropertyInfoValues<List<Type1346_K>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).Log,
			Setter = delegate(object obj, List<Type1346_K>? value)
			{
				((Type1348_L)obj).Log = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Log",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("Log", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type1346_K>), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).QrisRefused,
			Setter = delegate(object obj, int qrisRefused)
			{
				((Type1348_L)obj).QrisRefused = qrisRefused;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "QrisRefused",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("QrisRefused", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).DataAsked,
			Setter = delegate(object obj, int dataAsked)
			{
				((Type1348_L)obj).DataAsked = dataAsked;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataAsked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("DataAsked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).Sold,
			Setter = delegate(object obj, int sold)
			{
				((Type1348_L)obj).Sold = sold;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sold",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("Sold", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<Dictionary<int, Type1342_i>> propertyInfo8 = new JsonPropertyInfoValues<Dictionary<int, Type1342_i>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).Forced,
			Setter = delegate(object obj, Dictionary<int, Type1342_i>? value)
			{
				((Type1348_L)obj).Forced = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Forced",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("Forced", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<int, Type1342_i>), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).Bought,
			Setter = delegate(object obj, bool bought)
			{
				((Type1348_L)obj).Bought = bought;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Bought",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("Bought", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).WalkDay,
			Setter = delegate(object obj, int walkDay)
			{
				((Type1348_L)obj).WalkDay = walkDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WalkDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("WalkDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<float> propertyInfo11 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).WalkMinutes,
			Setter = delegate(object obj, float walkMinutes)
			{
				((Type1348_L)obj).WalkMinutes = walkMinutes;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WalkMinutes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("WalkMinutes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).WalkRolls,
			Setter = delegate(object obj, int walkRolls)
			{
				((Type1348_L)obj).WalkRolls = walkRolls;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WalkRolls",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("WalkRolls", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<float> propertyInfo13 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).WalkDue,
			Setter = delegate(object obj, float walkDue)
			{
				((Type1348_L)obj).WalkDue = walkDue;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WalkDue",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("WalkDue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1348_L),
			Converter = null,
			Getter = (object obj) => ((Type1348_L)obj).WalkSeed,
			Setter = delegate(object obj, int walkSeed)
			{
				((Type1348_L)obj).WalkSeed = walkSeed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WalkSeed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1348_L).GetProperty("WalkSeed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		return array;
	}

	private void Method8004_A(Utf8JsonWriter P_0, Type1348_L? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9247_dh, value.Saldo);
		P_0.WriteNumber(field9248_dI, value.PreparedDay);
		P_0.WriteNumber(field9249_di, value.AutoTopUpDay);
		P_0.WritePropertyName(field8887_j);
		Method8089_A(P_0, value.Log);
		P_0.WriteNumber(field8974_BB, value.QrisRefused);
		P_0.WriteNumber(field8973_Ba, value.DataAsked);
		P_0.WriteNumber(field9250_dJ, value.Sold);
		P_0.WritePropertyName(field9251_dj);
		JsonSerializer.Serialize(P_0, value.Forced, DictionaryInt32TrxForce);
		P_0.WriteBoolean(field9252_dK, value.Bought);
		P_0.WriteNumber(field9253_dk, value.WalkDay);
		P_0.WriteNumber(field9254_dL, value.WalkMinutes);
		P_0.WriteNumber(field9255_dl, value.WalkRolls);
		P_0.WriteNumber(field9256_dM, value.WalkDue);
		P_0.WriteNumber(field9257_dm, value.WalkSeed);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1333_E> Method8006_ar(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1333_E> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1333_E> objectInfo = new JsonObjectInfoValues<Type1333_E>
			{
				ObjectCreator = () => new Type1333_E(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method8007_aS(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1333_E).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method8008_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method8007_aS(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1333_E),
			Converter = null,
			Getter = (object obj) => ((Type1333_E)obj).Seed,
			Setter = delegate(object obj, int seed)
			{
				((Type1333_E)obj).Seed = seed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1333_E).GetProperty("Seed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1333_E),
			Converter = null,
			Getter = (object obj) => ((Type1333_E)obj).Provider,
			Setter = delegate(object obj, int provider)
			{
				((Type1333_E)obj).Provider = provider;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Provider",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1333_E).GetProperty("Provider", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1333_E),
			Converter = null,
			Getter = (object obj) => ((Type1333_E)obj).Need,
			Setter = delegate(object obj, int need)
			{
				((Type1333_E)obj).Need = need;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Need",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1333_E).GetProperty("Need", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method8008_A(Utf8JsonWriter P_0, Type1333_E? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9013_Bu, value.Seed);
		P_0.WriteNumber(field9238_dD, value.Provider);
		P_0.WriteNumber(field9246_dH, value.Need);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<VlogKind> Method8010_as(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<VlogKind> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<VlogKind>(P_0, JsonMetadataServices.GetEnumConverter<VlogKind>(P_0));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Type1352_M> Method8012_aT(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1352_M> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1352_M> objectInfo = new JsonObjectInfoValues<Type1352_M>
			{
				ObjectCreator = () => new Type1352_M(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method8013_at(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1352_M).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method8014_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method8013_at(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).RollDay,
			Setter = delegate(object obj, int rollDay)
			{
				((Type1352_M)obj).RollDay = rollDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RollDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("RollDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<VlogKind> propertyInfo2 = new JsonPropertyInfoValues<VlogKind>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Kind,
			Setter = delegate(object obj, VlogKind kind)
			{
				((Type1352_M)obj).Kind = kind;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(VlogKind), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Done,
			Setter = delegate(object obj, bool done)
			{
				((Type1352_M)obj).Done = done;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Done",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Done", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<VlogKind> propertyInfo4 = new JsonPropertyInfoValues<VlogKind>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Last1,
			Setter = delegate(object obj, VlogKind last)
			{
				((Type1352_M)obj).Last1 = last;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Last1",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Last1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(VlogKind), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<VlogKind> propertyInfo5 = new JsonPropertyInfoValues<VlogKind>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Last2,
			Setter = delegate(object obj, VlogKind last)
			{
				((Type1352_M)obj).Last2 = last;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Last2",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Last2", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(VlogKind), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Code,
			Setter = delegate(object obj, string? value)
			{
				((Type1352_M)obj).Code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).FakeCode,
			Setter = delegate(object obj, string? value)
			{
				((Type1352_M)obj).FakeCode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FakeCode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("FakeCode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).ScamDay,
			Setter = delegate(object obj, int scamDay)
			{
				((Type1352_M)obj).ScamDay = scamDay;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScamDay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("ScamDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<long> propertyInfo9 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).ScamPaid,
			Setter = delegate(object obj, long scamPaid)
			{
				((Type1352_M)obj).ScamPaid = scamPaid;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScamPaid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("ScamPaid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Met,
			Setter = delegate(object obj, int met)
			{
				((Type1352_M)obj).Met = met;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Met",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Met", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1352_M),
			Converter = null,
			Getter = (object obj) => ((Type1352_M)obj).Scammed,
			Setter = delegate(object obj, int scammed)
			{
				((Type1352_M)obj).Scammed = scammed;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scammed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1352_M).GetProperty("Scammed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		return array;
	}

	private void Method8014_A(Utf8JsonWriter P_0, Type1352_M? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9258_dN, value.RollDay);
		P_0.WritePropertyName(field9113_Cs);
		JsonSerializer.Serialize(P_0, value.Kind, VlogKind);
		P_0.WriteBoolean(field9162_cR, value.Done);
		P_0.WritePropertyName(field9259_dn);
		JsonSerializer.Serialize(P_0, value.Last1, VlogKind);
		P_0.WritePropertyName(field9260_dO);
		JsonSerializer.Serialize(P_0, value.Last2, VlogKind);
		P_0.WriteString(field9261_do, value.Code);
		P_0.WriteString(field9262_dP, value.FakeCode);
		P_0.WriteNumber(field9263_dp, value.ScamDay);
		P_0.WriteNumber(field9264_dQ, value.ScamPaid);
		P_0.WriteNumber(field9265_dq, value.Met);
		P_0.WriteNumber(field9266_dR, value.Scammed);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type1268_H> Method8016_aU(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Type1268_H> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type1268_H> objectInfo = new JsonObjectInfoValues<Type1268_H>
			{
				ObjectCreator = () => new Type1268_H(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method8017_au(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type1268_H).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method8018_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method8017_au(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).OriginNo,
			Setter = delegate(object obj, int originNo)
			{
				((Type1268_H)obj).OriginNo = originNo;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OriginNo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("OriginNo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).DeviceId,
			Setter = delegate(object obj, string? value)
			{
				((Type1268_H)obj).DeviceId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DeviceId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("DeviceId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).FaultId,
			Setter = delegate(object obj, string? value)
			{
				((Type1268_H)obj).FaultId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FaultId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("FaultId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<Type862_z> propertyInfo4 = new JsonPropertyInfoValues<Type862_z>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).Customer,
			Setter = delegate(object obj, Type862_z? value)
			{
				((Type1268_H)obj).Customer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Customer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("Customer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Type862_z), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).OriginPrice,
			Setter = delegate(object obj, long originPrice)
			{
				((Type1268_H)obj).OriginPrice = originPrice;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OriginPrice",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("OriginPrice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<float> propertyInfo6 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).OriginQuality,
			Setter = delegate(object obj, float originQuality)
			{
				((Type1268_H)obj).OriginQuality = originQuality;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OriginQuality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("OriginQuality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).Day,
			Setter = delegate(object obj, int day)
			{
				((Type1268_H)obj).Day = day;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Day",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("Day", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<float> propertyInfo8 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).Minute,
			Setter = delegate(object obj, float minute)
			{
				((Type1268_H)obj).Minute = minute;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Minute",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("Minute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(float), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type1268_H),
			Converter = null,
			Getter = (object obj) => ((Type1268_H)obj).Fake,
			Setter = delegate(object obj, bool fake)
			{
				((Type1268_H)obj).Fake = fake;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fake",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type1268_H).GetProperty("Fake", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		return array;
	}

	private void Method8018_A(Utf8JsonWriter P_0, Type1268_H? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteNumber(field9228_DY, value.OriginNo);
		P_0.WriteString(field9047_bl, value.DeviceId);
		P_0.WriteString(field9048_bM, value.FaultId);
		P_0.WritePropertyName(field9050_bN);
		Method7868_A(P_0, value.Customer);
		P_0.WriteNumber(field9229_Dy, value.OriginPrice);
		P_0.WriteNumber(field9230_DZ, value.OriginQuality);
		P_0.WriteNumber(field8868_A, value.Day);
		P_0.WriteNumber(field8894_N, value.Minute);
		P_0.WriteBoolean(field9267_dr, value.Fake);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<int, Type1342_i>> Method8020_aV(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Dictionary<int, Type1342_i>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, Type1342_i>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, Type1342_i>>
			{
				ObjectCreator = () => new Dictionary<int, Type1342_i>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, Type1342_i>, int, Type1342_i>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, bool>> Method8022_av(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Dictionary<string, bool>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, bool>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, bool>>
			{
				ObjectCreator = () => new Dictionary<string, bool>(),
				SerializeHandler = Method8023_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, bool>, string, bool>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8023_A(Utf8JsonWriter P_0, Dictionary<string, bool>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, bool> item in value)
		{
			P_0.WriteBoolean(item.Key, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, float>> Method8025_aW(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Dictionary<string, float>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, float>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, float>>
			{
				ObjectCreator = () => new Dictionary<string, float>(),
				SerializeHandler = Method8026_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, float>, string, float>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8026_A(Utf8JsonWriter P_0, Dictionary<string, float>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, float> item in value)
		{
			P_0.WriteNumber(item.Key, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, Type1201_B>> Method8028_aw(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Dictionary<string, Type1201_B>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, Type1201_B>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, Type1201_B>>
			{
				ObjectCreator = () => new Dictionary<string, Type1201_B>(),
				SerializeHandler = Method8029_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, Type1201_B>, string, Type1201_B>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8029_A(Utf8JsonWriter P_0, Dictionary<string, Type1201_B>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, Type1201_B> item in value)
		{
			P_0.WritePropertyName(item.Key);
			Method7986_A(P_0, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, int>> Method8031_aX(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Dictionary<string, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, int>>
			{
				ObjectCreator = () => new Dictionary<string, int>(),
				SerializeHandler = Method8032_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, int>, string, int>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8032_A(Utf8JsonWriter P_0, Dictionary<string, int>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, int> item in value)
		{
			P_0.WriteNumber(item.Key, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, string>> Method8034_ax(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<Dictionary<string, string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, string>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, string>>
			{
				ObjectCreator = () => new Dictionary<string, string>(),
				SerializeHandler = Method8035_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, string>, string, string>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8035_A(Utf8JsonWriter P_0, Dictionary<string, string>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, string> item in value)
		{
			P_0.WriteString(item.Key, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<List<float>> Method8037_aY(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<float>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<float>> collectionInfo = new JsonCollectionInfoValues<List<float>>
			{
				ObjectCreator = () => new List<float>(),
				SerializeHandler = Method8038_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<float>, float>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8038_A(Utf8JsonWriter P_0, List<float>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			P_0.WriteNumberValue(value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1212_d>> Method8040_ay(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1212_d>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1212_d>> collectionInfo = new JsonCollectionInfoValues<List<Type1212_d>>
			{
				ObjectCreator = () => new List<Type1212_d>(),
				SerializeHandler = Method8041_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1212_d>, Type1212_d>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8041_A(Utf8JsonWriter P_0, List<Type1212_d>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7840_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1211_D>> Method8043_aZ(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1211_D>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1211_D>> collectionInfo = new JsonCollectionInfoValues<List<Type1211_D>>
			{
				ObjectCreator = () => new List<Type1211_D>(),
				SerializeHandler = Method8044_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1211_D>, Type1211_D>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8044_A(Utf8JsonWriter P_0, List<Type1211_D>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7844_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1327_B>> Method8046_az(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1327_B>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1327_B>> collectionInfo = new JsonCollectionInfoValues<List<Type1327_B>>
			{
				ObjectCreator = () => new List<Type1327_B>(),
				SerializeHandler = Method8047_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1327_B>, Type1327_B>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8047_A(Utf8JsonWriter P_0, List<Type1327_B>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7852_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1300_R>> Method8049_BA(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1300_R>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1300_R>> collectionInfo = new JsonCollectionInfoValues<List<Type1300_R>>
			{
				ObjectCreator = () => new List<Type1300_R>(),
				SerializeHandler = Method8050_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1300_R>, Type1300_R>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8050_A(Utf8JsonWriter P_0, List<Type1300_R>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7856_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type866_B>> Method8052_Ba(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type866_B>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type866_B>> collectionInfo = new JsonCollectionInfoValues<List<Type866_B>>
			{
				ObjectCreator = () => new List<Type866_B>(),
				SerializeHandler = Method8053_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type866_B>, Type866_B>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8053_A(Utf8JsonWriter P_0, List<Type866_B>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7872_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1104_i>> Method8055_BB(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1104_i>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1104_i>> collectionInfo = new JsonCollectionInfoValues<List<Type1104_i>>
			{
				ObjectCreator = () => new List<Type1104_i>(),
				SerializeHandler = Method8056_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1104_i>, Type1104_i>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8056_A(Utf8JsonWriter P_0, List<Type1104_i>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7876_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1307_T>> Method8058_Bb(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1307_T>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1307_T>> collectionInfo = new JsonCollectionInfoValues<List<Type1307_T>>
			{
				ObjectCreator = () => new List<Type1307_T>(),
				SerializeHandler = Method8059_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1307_T>, Type1307_T>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8059_A(Utf8JsonWriter P_0, List<Type1307_T>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7888_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1291_n>> Method8061_BC(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1291_n>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1291_n>> collectionInfo = new JsonCollectionInfoValues<List<Type1291_n>>
			{
				ObjectCreator = () => new List<Type1291_n>(),
				SerializeHandler = Method8062_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1291_n>, Type1291_n>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8062_A(Utf8JsonWriter P_0, List<Type1291_n>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7896_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1120_M>> Method8064_Bc(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1120_M>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1120_M>> collectionInfo = new JsonCollectionInfoValues<List<Type1120_M>>
			{
				ObjectCreator = () => new List<Type1120_M>(),
				SerializeHandler = Method8065_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1120_M>, Type1120_M>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8065_A(Utf8JsonWriter P_0, List<Type1120_M>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7908_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1213_E>> Method8067_BD(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1213_E>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1213_E>> collectionInfo = new JsonCollectionInfoValues<List<Type1213_E>>
			{
				ObjectCreator = () => new List<Type1213_E>(),
				SerializeHandler = Method8068_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1213_E>, Type1213_E>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8068_A(Utf8JsonWriter P_0, List<Type1213_E>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7912_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1310_u>> Method8070_Bd(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1310_u>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1310_u>> collectionInfo = new JsonCollectionInfoValues<List<Type1310_u>>
			{
				ObjectCreator = () => new List<Type1310_u>(),
				SerializeHandler = Method8071_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1310_u>, Type1310_u>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8071_A(Utf8JsonWriter P_0, List<Type1310_u>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7928_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1319_X>> Method8073_BE(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1319_X>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1319_X>> collectionInfo = new JsonCollectionInfoValues<List<Type1319_X>>
			{
				ObjectCreator = () => new List<Type1319_X>(),
				SerializeHandler = Method8074_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1319_X>, Type1319_X>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8074_A(Utf8JsonWriter P_0, List<Type1319_X>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7940_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type865_a>> Method8076_Be(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type865_a>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type865_a>> collectionInfo = new JsonCollectionInfoValues<List<Type865_a>>
			{
				ObjectCreator = () => new List<Type865_a>(),
				SerializeHandler = Method8077_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type865_a>, Type865_a>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8077_A(Utf8JsonWriter P_0, List<Type865_a>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7948_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type987_S>> Method8079_BF(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type987_S>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type987_S>> collectionInfo = new JsonCollectionInfoValues<List<Type987_S>>
			{
				ObjectCreator = () => new List<Type987_S>(),
				SerializeHandler = Method8080_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type987_S>, Type987_S>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8080_A(Utf8JsonWriter P_0, List<Type987_S>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7958_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1309_U>> Method8082_Bf(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1309_U>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1309_U>> collectionInfo = new JsonCollectionInfoValues<List<Type1309_U>>
			{
				ObjectCreator = () => new List<Type1309_U>(),
				SerializeHandler = Method8083_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1309_U>, Type1309_U>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8083_A(Utf8JsonWriter P_0, List<Type1309_U>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7978_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type863_A>> Method8085_BG(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type863_A>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type863_A>> collectionInfo = new JsonCollectionInfoValues<List<Type863_A>>
			{
				ObjectCreator = () => new List<Type863_A>(),
				SerializeHandler = Method8086_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type863_A>, Type863_A>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8086_A(Utf8JsonWriter P_0, List<Type863_A>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7990_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1346_K>> Method8088_Bg(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1346_K>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1346_K>> collectionInfo = new JsonCollectionInfoValues<List<Type1346_K>>
			{
				ObjectCreator = () => new List<Type1346_K>(),
				SerializeHandler = Method8089_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1346_K>, Type1346_K>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8089_A(Utf8JsonWriter P_0, List<Type1346_K>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7996_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1333_E>> Method8091_BH(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1333_E>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1333_E>> collectionInfo = new JsonCollectionInfoValues<List<Type1333_E>>
			{
				ObjectCreator = () => new List<Type1333_E>(),
				SerializeHandler = Method8092_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1333_E>, Type1333_E>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8092_A(Utf8JsonWriter P_0, List<Type1333_E>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method8008_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type1268_H>> Method8094_Bh(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<Type1268_H>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type1268_H>> collectionInfo = new JsonCollectionInfoValues<List<Type1268_H>>
			{
				ObjectCreator = () => new List<Type1268_H>(),
				SerializeHandler = Method8095_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type1268_H>, Type1268_H>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8095_A(Utf8JsonWriter P_0, List<Type1268_H>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method8018_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<int>> Method8097_BI(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<int>> collectionInfo = new JsonCollectionInfoValues<List<int>>
			{
				ObjectCreator = () => new List<int>(),
				SerializeHandler = Method8098_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<int>, int>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8098_A(Utf8JsonWriter P_0, List<int>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			P_0.WriteNumberValue(value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<long>> Method8100_Bi(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<long>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<long>> collectionInfo = new JsonCollectionInfoValues<List<long>>
			{
				ObjectCreator = () => new List<long>(),
				SerializeHandler = Method8101_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<long>, long>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8101_A(Utf8JsonWriter P_0, List<long>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			P_0.WriteNumberValue(value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<string>> Method8103_BJ(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> collectionInfo = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = Method8104_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method8104_A(Utf8JsonWriter P_0, List<string>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			P_0.WriteStringValue(value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<int> Method8106_Bj(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(P_0, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Method8108_BK(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(P_0, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Method8110_Bk(JsonSerializerOptions P_0)
	{
		if (!Method8115_A(P_0, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(P_0, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public Type992_T()
		: base(null)
	{
	}

	public Type992_T(JsonSerializerOptions P_0)
		: base(P_0)
	{
	}

	private static bool Method8115_A<TJsonMetadataType>(JsonSerializerOptions P_0, out JsonTypeInfo<TJsonMetadataType> P_1)
	{
		JsonConverter jsonConverter = Method8116_A(typeof(TJsonMetadataType), P_0);
		if (jsonConverter != null)
		{
			P_1 = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(P_0, jsonConverter);
			return true;
		}
		P_1 = null;
		return false;
	}

	private static JsonConverter? Method8116_A(Type P_0, JsonSerializerOptions P_1)
	{
		for (int i = 0; i < P_1.Converters.Count; i++)
		{
			JsonConverter jsonConverter = P_1.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(P_0))
			{
				return Method8117_A(P_0, jsonConverter, P_1, false);
			}
		}
		return null;
	}

	private static JsonConverter Method8117_A(Type P_0, JsonConverter P_1, JsonSerializerOptions P_2, bool P_3 = true)
	{
		if (P_3 && !P_1.CanConvert(P_0))
		{
			throw new InvalidOperationException($"The converter '{P_1.GetType()}' is not compatible with the type '{P_0}'.");
		}
		if (P_1 is JsonConverterFactory jsonConverterFactory)
		{
			P_1 = jsonConverterFactory.CreateConverter(P_0, P_2);
			if (P_1 == null || P_1 is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return P_1;
	}

	public override JsonTypeInfo? GetTypeInfo(Type P_0)
	{
		base.Options.TryGetTypeInfo(P_0, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	private JsonTypeInfo? Virtual_a(Type P_0, JsonSerializerOptions P_1)
	{
		if (P_0 == typeof(bool))
		{
			return Method7832_A(P_1);
		}
		if (P_0 == typeof(double))
		{
			return Method7834_a(P_1);
		}
		if (P_0 == typeof(float))
		{
			return Method7836_B(P_1);
		}
		if (P_0 == typeof(Type1212_d))
		{
			return Method7838_b(P_1);
		}
		if (P_0 == typeof(Type1211_D))
		{
			return Method7842_c(P_1);
		}
		if (P_0 == typeof(Type1214_e))
		{
			return Method7846_d(P_1);
		}
		if (P_0 == typeof(Type1327_B))
		{
			return Method7850_e(P_1);
		}
		if (P_0 == typeof(Type1300_R))
		{
			return Method7854_f(P_1);
		}
		if (P_0 == typeof(Type1114_k))
		{
			return Method7858_g(P_1);
		}
		if (P_0 == typeof(Type1269_h))
		{
			return Method7862_h(P_1);
		}
		if (P_0 == typeof(Type862_z))
		{
			return Method7866_i(P_1);
		}
		if (P_0 == typeof(Type866_B))
		{
			return Method7870_j(P_1);
		}
		if (P_0 == typeof(Type1104_i))
		{
			return Method7874_k(P_1);
		}
		if (P_0 == typeof(Type1105_J))
		{
			return Method7878_l(P_1);
		}
		if (P_0 == typeof(Type867_b))
		{
			return Method7882_m(P_1);
		}
		if (P_0 == typeof(Type1307_T))
		{
			return Method7886_n(P_1);
		}
		if (P_0 == typeof(Type1293_o))
		{
			return Method7890_o(P_1);
		}
		if (P_0 == typeof(Type1291_n))
		{
			return Method7894_p(P_1);
		}
		if (P_0 == typeof(Type1292_O))
		{
			return Method7898_q(P_1);
		}
		if (P_0 == typeof(Type1301_r))
		{
			return Method7902_r(P_1);
		}
		if (P_0 == typeof(Type1120_M))
		{
			return Method7906_s(P_1);
		}
		if (P_0 == typeof(Type1213_E))
		{
			return Method7910_t(P_1);
		}
		if (P_0 == typeof(Type1296_Q))
		{
			return Method7914_u(P_1);
		}
		if (P_0 == typeof(Type1311_V))
		{
			return Method7918_v(P_1);
		}
		if (P_0 == typeof(Type1304_s))
		{
			return Method7922_w(P_1);
		}
		if (P_0 == typeof(Type1310_u))
		{
			return Method7926_x(P_1);
		}
		if (P_0 == typeof(Type1329_C))
		{
			return Method7930_y(P_1);
		}
		if (P_0 == typeof(Type1316_w))
		{
			return Method7934_z(P_1);
		}
		if (P_0 == typeof(Type1319_X))
		{
			return Method7938_aa(P_1);
		}
		if (P_0 == typeof(Type1320_x))
		{
			return Method7942_ab(P_1);
		}
		if (P_0 == typeof(Type865_a))
		{
			return Method7946_ac(P_1);
		}
		if (P_0 == typeof(Type1324_z))
		{
			return Method7950_ad(P_1);
		}
		if (P_0 == typeof(PriceTier))
		{
			return Method7954_ae(P_1);
		}
		if (P_0 == typeof(Type987_S))
		{
			return Method7956_aF(P_1);
		}
		if (P_0 == typeof(Type989_s))
		{
			return Method7960_aG(P_1);
		}
		if (P_0 == typeof(Type1308_t))
		{
			return Method7964_aH(P_1);
		}
		if (P_0 == typeof(Type1331_D))
		{
			return Method7968_aI(P_1);
		}
		if (P_0 == typeof(Type1039_U))
		{
			return Method7972_aJ(P_1);
		}
		if (P_0 == typeof(Type1309_U))
		{
			return Method7976_aK(P_1);
		}
		if (P_0 == typeof(Type1190_y))
		{
			return Method7980_aL(P_1);
		}
		if (P_0 == typeof(Type1201_B))
		{
			return Method7984_aM(P_1);
		}
		if (P_0 == typeof(Type863_A))
		{
			return Method7988_aN(P_1);
		}
		if (P_0 == typeof(TicketState))
		{
			return Method7992_aO(P_1);
		}
		if (P_0 == typeof(Type1346_K))
		{
			return Method7994_ao(P_1);
		}
		if (P_0 == typeof(Type1342_i))
		{
			return Method7998_ap(P_1);
		}
		if (P_0 == typeof(Type1348_L))
		{
			return Method8002_aq(P_1);
		}
		if (P_0 == typeof(Type1333_E))
		{
			return Method8006_ar(P_1);
		}
		if (P_0 == typeof(VlogKind))
		{
			return Method8010_as(P_1);
		}
		if (P_0 == typeof(Type1352_M))
		{
			return Method8012_aT(P_1);
		}
		if (P_0 == typeof(Type1268_H))
		{
			return Method8016_aU(P_1);
		}
		if (P_0 == typeof(Dictionary<int, Type1342_i>))
		{
			return Method8020_aV(P_1);
		}
		if (P_0 == typeof(Dictionary<string, bool>))
		{
			return Method8022_av(P_1);
		}
		if (P_0 == typeof(Dictionary<string, float>))
		{
			return Method8025_aW(P_1);
		}
		if (P_0 == typeof(Dictionary<string, Type1201_B>))
		{
			return Method8028_aw(P_1);
		}
		if (P_0 == typeof(Dictionary<string, int>))
		{
			return Method8031_aX(P_1);
		}
		if (P_0 == typeof(Dictionary<string, string>))
		{
			return Method8034_ax(P_1);
		}
		if (P_0 == typeof(List<float>))
		{
			return Method8037_aY(P_1);
		}
		if (P_0 == typeof(List<Type1212_d>))
		{
			return Method8040_ay(P_1);
		}
		if (P_0 == typeof(List<Type1211_D>))
		{
			return Method8043_aZ(P_1);
		}
		if (P_0 == typeof(List<Type1327_B>))
		{
			return Method8046_az(P_1);
		}
		if (P_0 == typeof(List<Type1300_R>))
		{
			return Method8049_BA(P_1);
		}
		if (P_0 == typeof(List<Type866_B>))
		{
			return Method8052_Ba(P_1);
		}
		if (P_0 == typeof(List<Type1104_i>))
		{
			return Method8055_BB(P_1);
		}
		if (P_0 == typeof(List<Type1307_T>))
		{
			return Method8058_Bb(P_1);
		}
		if (P_0 == typeof(List<Type1291_n>))
		{
			return Method8061_BC(P_1);
		}
		if (P_0 == typeof(List<Type1120_M>))
		{
			return Method8064_Bc(P_1);
		}
		if (P_0 == typeof(List<Type1213_E>))
		{
			return Method8067_BD(P_1);
		}
		if (P_0 == typeof(List<Type1310_u>))
		{
			return Method8070_Bd(P_1);
		}
		if (P_0 == typeof(List<Type1319_X>))
		{
			return Method8073_BE(P_1);
		}
		if (P_0 == typeof(List<Type865_a>))
		{
			return Method8076_Be(P_1);
		}
		if (P_0 == typeof(List<Type987_S>))
		{
			return Method8079_BF(P_1);
		}
		if (P_0 == typeof(List<Type1309_U>))
		{
			return Method8082_Bf(P_1);
		}
		if (P_0 == typeof(List<Type863_A>))
		{
			return Method8085_BG(P_1);
		}
		if (P_0 == typeof(List<Type1346_K>))
		{
			return Method8088_Bg(P_1);
		}
		if (P_0 == typeof(List<Type1333_E>))
		{
			return Method8091_BH(P_1);
		}
		if (P_0 == typeof(List<Type1268_H>))
		{
			return Method8094_Bh(P_1);
		}
		if (P_0 == typeof(List<int>))
		{
			return Method8097_BI(P_1);
		}
		if (P_0 == typeof(List<long>))
		{
			return Method8100_Bi(P_1);
		}
		if (P_0 == typeof(List<string>))
		{
			return Method8103_BJ(P_1);
		}
		if (P_0 == typeof(int))
		{
			return Method8106_Bj(P_1);
		}
		if (P_0 == typeof(long))
		{
			return Method8108_BK(P_1);
		}
		if (P_0 == typeof(string))
		{
			return Method8110_Bk(P_1);
		}
		return null;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type P_0, JsonSerializerOptions P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Virtual_a
		return this.Virtual_a(P_0, P_1);
	}
}
